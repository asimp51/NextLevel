using GRC.OrganizationContext;
using System.Collections.Generic;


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
    [AbpAuthorize(AppPermissions.Pages_InternalIssues)]
    public class InternalIssuesAppService : GRCAppServiceBase, IInternalIssuesAppService
    {
        private readonly IRepository<InternalIssue> _internalIssueRepository;
        private readonly IInternalIssuesExcelExporter _internalIssuesExcelExporter;
        private readonly IRepository<IssueCategory, int> _lookup_issueCategoryRepository;


        public InternalIssuesAppService(IRepository<InternalIssue> internalIssueRepository, IInternalIssuesExcelExporter internalIssuesExcelExporter, IRepository<IssueCategory, int> lookup_issueCategoryRepository)
        {
            _internalIssueRepository = internalIssueRepository;
            _internalIssuesExcelExporter = internalIssuesExcelExporter;
            _lookup_issueCategoryRepository = lookup_issueCategoryRepository;

        }

        public async Task<PagedResultDto<GetInternalIssueForViewDto>> GetAll(GetAllInternalIssuesInput input)
        {

            var filteredInternalIssues = _internalIssueRepository.GetAll()
                        .Include(e => e.IssueCategoryFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(input.MinIssueTypeIdFilter != null, e => e.IssueTypeId >= input.MinIssueTypeIdFilter)
                        .WhereIf(input.MaxIssueTypeIdFilter != null, e => e.IssueTypeId <= input.MaxIssueTypeIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryIssueCategoryNameFilter), e => e.IssueCategoryFk != null && e.IssueCategoryFk.IssueCategoryName == input.IssueCategoryIssueCategoryNameFilter);

            var pagedAndFilteredInternalIssues = filteredInternalIssues
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var internalIssues = from o in pagedAndFilteredInternalIssues
                                 join o1 in _lookup_issueCategoryRepository.GetAll() on o.IssueCategoryId equals o1.Id into j1
                                 from s1 in j1.DefaultIfEmpty()

                                 select new GetInternalIssueForViewDto()
                                 {
                                     InternalIssue = new InternalIssueDto
                                     {
                                         IssueTypeId = o.IssueTypeId,
                                         Id = o.Id
                                     },
                                     IssueCategoryIssueCategoryName = s1 == null || s1.IssueCategoryName == null ? "" : s1.IssueCategoryName.ToString()
                                 };

            var totalCount = await filteredInternalIssues.CountAsync();

            return new PagedResultDto<GetInternalIssueForViewDto>(
                totalCount,
                await internalIssues.ToListAsync()
            );
        }

        public async Task<GetInternalIssueForViewDto> GetInternalIssueForView(int id)
        {
            var internalIssue = await _internalIssueRepository.GetAsync(id);

            var output = new GetInternalIssueForViewDto { InternalIssue = ObjectMapper.Map<InternalIssueDto>(internalIssue) };

            if (output.InternalIssue.IssueCategoryId != null)
            {
                var _lookupIssueCategory = await _lookup_issueCategoryRepository.FirstOrDefaultAsync((int)output.InternalIssue.IssueCategoryId);
                output.IssueCategoryIssueCategoryName = _lookupIssueCategory?.IssueCategoryName?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_InternalIssues_Edit)]
        public async Task<GetInternalIssueForEditOutput> GetInternalIssueForEdit(EntityDto input)
        {
            var internalIssue = await _internalIssueRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetInternalIssueForEditOutput { InternalIssue = ObjectMapper.Map<CreateOrEditInternalIssueDto>(internalIssue) };

            if (output.InternalIssue.IssueCategoryId != null)
            {
                var _lookupIssueCategory = await _lookup_issueCategoryRepository.FirstOrDefaultAsync((int)output.InternalIssue.IssueCategoryId);
                output.IssueCategoryIssueCategoryName = _lookupIssueCategory?.IssueCategoryName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditInternalIssueDto input)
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

        [AbpAuthorize(AppPermissions.Pages_InternalIssues_Create)]
        protected virtual async Task Create(CreateOrEditInternalIssueDto input)
        {
            var internalIssue = ObjectMapper.Map<InternalIssue>(input);


            if (AbpSession.TenantId != null)
            {
                internalIssue.TenantId = (int?)AbpSession.TenantId;
            }


            await _internalIssueRepository.InsertAsync(internalIssue);
        }

        [AbpAuthorize(AppPermissions.Pages_InternalIssues_Edit)]
        protected virtual async Task Update(CreateOrEditInternalIssueDto input)
        {
            var internalIssue = await _internalIssueRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, internalIssue);
        }

        [AbpAuthorize(AppPermissions.Pages_InternalIssues_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _internalIssueRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetInternalIssuesToExcel(GetAllInternalIssuesForExcelInput input)
        {

            var filteredInternalIssues = _internalIssueRepository.GetAll()
                        .Include(e => e.IssueCategoryFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(input.MinIssueTypeIdFilter != null, e => e.IssueTypeId >= input.MinIssueTypeIdFilter)
                        .WhereIf(input.MaxIssueTypeIdFilter != null, e => e.IssueTypeId <= input.MaxIssueTypeIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryIssueCategoryNameFilter), e => e.IssueCategoryFk != null && e.IssueCategoryFk.IssueCategoryName == input.IssueCategoryIssueCategoryNameFilter);

            var query = (from o in filteredInternalIssues
                         join o1 in _lookup_issueCategoryRepository.GetAll() on o.IssueCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetInternalIssueForViewDto()
                         {
                             InternalIssue = new InternalIssueDto
                             {
                                 IssueTypeId = o.IssueTypeId,
                                 Id = o.Id
                             },
                             IssueCategoryIssueCategoryName = s1 == null || s1.IssueCategoryName == null ? "" : s1.IssueCategoryName.ToString()
                         });


            var internalIssueListDtos = await query.ToListAsync();

            return _internalIssuesExcelExporter.ExportToFile(internalIssueListDtos);
        }


        [AbpAuthorize(AppPermissions.Pages_InternalIssues)]
        public async Task<List<InternalIssueIssueCategoryLookupTableDto>> GetAllIssueCategoryForTableDropdown()
        {
            return await _lookup_issueCategoryRepository.GetAll()
                .Select(issueCategory => new InternalIssueIssueCategoryLookupTableDto
                {
                    Id = issueCategory.Id,
                    DisplayName = issueCategory == null || issueCategory.IssueCategoryName == null ? "" : issueCategory.IssueCategoryName.ToString()
                }).ToListAsync();
        }

    }
}