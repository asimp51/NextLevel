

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
    [AbpAuthorize(AppPermissions.Pages_IssueTypes)]
    public class IssueTypesAppService : GRCAppServiceBase, IIssueTypesAppService
    {
        private readonly IRepository<IssueType> _issueTypeRepository;
        private readonly IIssueTypesExcelExporter _issueTypesExcelExporter;


        public IssueTypesAppService(IRepository<IssueType> issueTypeRepository, IIssueTypesExcelExporter issueTypesExcelExporter)
        {
            _issueTypeRepository = issueTypeRepository;
            _issueTypesExcelExporter = issueTypesExcelExporter;

        }

        public async Task<PagedResultDto<GetIssueTypeForViewDto>> GetAll(GetAllIssueTypesInput input)
        {

            var filteredIssueTypes = _issueTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.IssueTypeName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueTypeNameFilter), e => e.IssueTypeName == input.IssueTypeNameFilter);

            var pagedAndFilteredIssueTypes = filteredIssueTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var issueTypes = from o in pagedAndFilteredIssueTypes
                             select new GetIssueTypeForViewDto()
                             {
                                 IssueType = new IssueTypeDto
                                 {
                                     IssueTypeName = o.IssueTypeName,
                                     Id = o.Id
                                 }
                             };

            var totalCount = await filteredIssueTypes.CountAsync();

            return new PagedResultDto<GetIssueTypeForViewDto>(
                totalCount,
                await issueTypes.ToListAsync()
            );
        }

        public async Task<GetIssueTypeForViewDto> GetIssueTypeForView(int id)
        {
            var issueType = await _issueTypeRepository.GetAsync(id);

            var output = new GetIssueTypeForViewDto { IssueType = ObjectMapper.Map<IssueTypeDto>(issueType) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_IssueTypes_Edit)]
        public async Task<GetIssueTypeForEditOutput> GetIssueTypeForEdit(EntityDto input)
        {
            var issueType = await _issueTypeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetIssueTypeForEditOutput { IssueType = ObjectMapper.Map<CreateOrEditIssueTypeDto>(issueType) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditIssueTypeDto input)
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

        [AbpAuthorize(AppPermissions.Pages_IssueTypes_Create)]
        protected virtual async Task Create(CreateOrEditIssueTypeDto input)
        {
            var issueType = ObjectMapper.Map<IssueType>(input);


            if (AbpSession.TenantId != null)
            {
                issueType.TenantId = (int?)AbpSession.TenantId;
            }


            await _issueTypeRepository.InsertAsync(issueType);
        }

        [AbpAuthorize(AppPermissions.Pages_IssueTypes_Edit)]
        protected virtual async Task Update(CreateOrEditIssueTypeDto input)
        {
            var issueType = await _issueTypeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, issueType);
        }

        [AbpAuthorize(AppPermissions.Pages_IssueTypes_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _issueTypeRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetIssueTypesToExcel(GetAllIssueTypesForExcelInput input)
        {

            var filteredIssueTypes = _issueTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.IssueTypeName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueTypeNameFilter), e => e.IssueTypeName == input.IssueTypeNameFilter);

            var query = (from o in filteredIssueTypes
                         select new GetIssueTypeForViewDto()
                         {
                             IssueType = new IssueTypeDto
                             {
                                 IssueTypeName = o.IssueTypeName,
                                 Id = o.Id
                             }
                         });


            var issueTypeListDtos = await query.ToListAsync();

            return _issueTypesExcelExporter.ExportToFile(issueTypeListDtos);
        }


    }
}