using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MOC.Exporting;
using GRC.MOC.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.MOC
{
    [AbpAuthorize(AppPermissions.Pages_RiskCategories)]
    public class RiskCategoriesAppService : GRCAppServiceBase, IRiskCategoriesAppService
    {
        private readonly IRepository<RiskCategory> _riskCategoryRepository;
        private readonly IRiskCategoriesExcelExporter _riskCategoriesExcelExporter;

        public RiskCategoriesAppService(IRepository<RiskCategory> riskCategoryRepository, IRiskCategoriesExcelExporter riskCategoriesExcelExporter)
        {
            _riskCategoryRepository = riskCategoryRepository;
            _riskCategoriesExcelExporter = riskCategoriesExcelExporter;

        }

        public async Task<PagedResultDto<GetRiskCategoryForViewDto>> GetAll(GetAllRiskCategoriesInput input)
        {

            var filteredRiskCategories = _riskCategoryRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredRiskCategories = filteredRiskCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var riskCategories = from o in pagedAndFilteredRiskCategories
                                 select new
                                 {

                                     o.Title,
                                     o.Description,
                                     Id = o.Id
                                 };

            var totalCount = await filteredRiskCategories.CountAsync();

            var dbList = await riskCategories.ToListAsync();
            var results = new List<GetRiskCategoryForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetRiskCategoryForViewDto()
                {
                    RiskCategory = new RiskCategoryDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetRiskCategoryForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRiskCategoryForViewDto> GetRiskCategoryForView(int id)
        {
            var riskCategory = await _riskCategoryRepository.GetAsync(id);

            var output = new GetRiskCategoryForViewDto { RiskCategory = ObjectMapper.Map<RiskCategoryDto>(riskCategory) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_RiskCategories_Edit)]
        public async Task<GetRiskCategoryForEditOutput> GetRiskCategoryForEdit(EntityDto input)
        {
            var riskCategory = await _riskCategoryRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRiskCategoryForEditOutput { RiskCategory = ObjectMapper.Map<CreateOrEditRiskCategoryDto>(riskCategory) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRiskCategoryDto input)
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

        [AbpAuthorize(AppPermissions.Pages_RiskCategories_Create)]
        protected virtual async Task Create(CreateOrEditRiskCategoryDto input)
        {
            var riskCategory = ObjectMapper.Map<RiskCategory>(input);

            if (AbpSession.TenantId != null)
            {
                riskCategory.TenantId = (int?)AbpSession.TenantId;
            }

            await _riskCategoryRepository.InsertAsync(riskCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_RiskCategories_Edit)]
        protected virtual async Task Update(CreateOrEditRiskCategoryDto input)
        {
            var riskCategory = await _riskCategoryRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, riskCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_RiskCategories_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _riskCategoryRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRiskCategoriesToExcel(GetAllRiskCategoriesForExcelInput input)
        {

            var filteredRiskCategories = _riskCategoryRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredRiskCategories
                         select new GetRiskCategoryForViewDto()
                         {
                             RiskCategory = new RiskCategoryDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });

            var riskCategoryListDtos = await query.ToListAsync();

            return _riskCategoriesExcelExporter.ExportToFile(riskCategoryListDtos);
        }

    }
}