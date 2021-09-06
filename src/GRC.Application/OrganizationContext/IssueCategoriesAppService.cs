

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.OrganizationContext.Exporting;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.OrganizationContext
{
    [AbpAuthorize(AppPermissions.Pages_IssueCategories)]
    public class IssueCategoriesAppService : GRCAppServiceBase, IIssueCategoriesAppService
    {
        private readonly IRepository<IssueCategory> _issueCategoryRepository;
        private readonly IIssueCategoriesExcelExporter _issueCategoriesExcelExporter;


        public IssueCategoriesAppService(IRepository<IssueCategory> issueCategoryRepository, IIssueCategoriesExcelExporter issueCategoriesExcelExporter)
        {
            _issueCategoryRepository = issueCategoryRepository;
            _issueCategoriesExcelExporter = issueCategoriesExcelExporter;

        }

        public async Task<PagedResultDto<GetIssueCategoryForViewDto>> GetAll(GetAllIssueCategoriesInput input)
        {

            var filteredIssueCategories = _issueCategoryRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.IssueCategoryName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryNameFilter), e => e.IssueCategoryName == input.IssueCategoryNameFilter);

            var pagedAndFilteredIssueCategories = filteredIssueCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var issueCategories = from o in pagedAndFilteredIssueCategories
                                  select new GetIssueCategoryForViewDto()
                                  {
                                      IssueCategory = new IssueCategoryDto
                                      {
                                          IssueCategoryName = o.IssueCategoryName,
                                          Id = o.Id
                                      }
                                  };

            var totalCount = await filteredIssueCategories.CountAsync();

            return new PagedResultDto<GetIssueCategoryForViewDto>(
                totalCount,
                await issueCategories.ToListAsync()
            );
        }

        public async Task<GetIssueCategoryForViewDto> GetIssueCategoryForView(int id)
        {
            var issueCategory = await _issueCategoryRepository.GetAsync(id);

            var output = new GetIssueCategoryForViewDto { IssueCategory = ObjectMapper.Map<IssueCategoryDto>(issueCategory) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_IssueCategories_Edit)]
        public async Task<GetIssueCategoryForEditOutput> GetIssueCategoryForEdit(EntityDto input)
        {
            var issueCategory = await _issueCategoryRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetIssueCategoryForEditOutput { IssueCategory = ObjectMapper.Map<CreateOrEditIssueCategoryDto>(issueCategory) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditIssueCategoryDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_IssueCategories_Create)]
        protected virtual async Task Create(CreateOrEditIssueCategoryDto input)
        {
            var issueCategory = ObjectMapper.Map<IssueCategory>(input);


            if (AbpSession.TenantId != null)
            {
                issueCategory.TenantId = (int?)AbpSession.TenantId;
            }


            await _issueCategoryRepository.InsertAsync(issueCategory);
        }

        [AbpAuthorize(AppPermissions.Pages_IssueCategories_Edit)]
        protected virtual async Task Update(CreateOrEditIssueCategoryDto input)
        {
            var issueCategory = await _issueCategoryRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, issueCategory);
        }

        [AbpAuthorize(AppPermissions.Pages_IssueCategories_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _issueCategoryRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetIssueCategoriesToExcel(GetAllIssueCategoriesForExcelInput input)
        {

            var filteredIssueCategories = _issueCategoryRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.IssueCategoryName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryNameFilter), e => e.IssueCategoryName == input.IssueCategoryNameFilter);

            var query = (from o in filteredIssueCategories
                         select new GetIssueCategoryForViewDto()
                         {
                             IssueCategory = new IssueCategoryDto
                             {
                                 IssueCategoryName = o.IssueCategoryName,
                                 Id = o.Id
                             }
                         });


            var issueCategoryListDtos = await query.ToListAsync();

            return _issueCategoriesExcelExporter.ExportToFile(issueCategoryListDtos);
        }


    }
}