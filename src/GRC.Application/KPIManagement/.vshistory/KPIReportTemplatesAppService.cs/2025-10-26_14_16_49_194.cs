using GRC.Authorization.Users;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.KPIManagement
{
    [AbpAuthorize(AppPermissions.Pages_KPIReportTemplates)]
    public class KPIReportTemplatesAppService : GRCAppServiceBase, IKPIReportTemplatesAppService
    {
        private readonly IRepository<KPIReportTemplate> _kpiReportTemplateRepository;
        private readonly IRepository<User, long> _lookup_userRepository;

        public KPIReportTemplatesAppService(IRepository<KPIReportTemplate> kpiReportTemplateRepository, IRepository<User, long> lookup_userRepository)
        {
            _kpiReportTemplateRepository = kpiReportTemplateRepository;
            _lookup_userRepository = lookup_userRepository;

        }

        public async Task<PagedResultDto<GetKPIReportTemplateForViewDto>> GetAll(GetAllKPIReportTemplatesInput input)
        {

            var filteredKPIReportTemplates = _kpiReportTemplateRepository.GetAll()
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.ConfigJson.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ConfigJsonFilter), e => e.ConfigJson == input.ConfigJsonFilter)
                        .WhereIf(input.IsSharedFilter.HasValue && input.IsSharedFilter > -1, e => (input.IsSharedFilter == 1 && e.IsShared) || (input.IsSharedFilter == 0 && !e.IsShared))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var pagedAndFilteredKPIReportTemplates = filteredKPIReportTemplates
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var kpiReportTemplates = from o in pagedAndFilteredKPIReportTemplates
                                     join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                     from s1 in j1.DefaultIfEmpty()

                                     select new
                                     {

                                         o.Name,
                                         o.ConfigJson,
                                         o.IsShared,
                                         Id = o.Id,
                                         UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                                     };

            var totalCount = await filteredKPIReportTemplates.CountAsync();

            var dbList = await kpiReportTemplates.ToListAsync();
            var results = new List<GetKPIReportTemplateForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetKPIReportTemplateForViewDto()
                {
                    KPIReportTemplate = new KPIReportTemplateDto
                    {

                        Name = o.Name,
                        ConfigJson = o.ConfigJson,
                        IsShared = o.IsShared,
                        Id = o.Id,
                    },
                    UserName = o.UserName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetKPIReportTemplateForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_KPIReportTemplates_Edit)]
        public async Task<GetKPIReportTemplateForEditOutput> GetKPIReportTemplateForEdit(EntityDto input)
        {
            var kpiReportTemplate = await _kpiReportTemplateRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetKPIReportTemplateForEditOutput { KPIReportTemplate = ObjectMapper.Map<CreateOrEditKPIReportTemplateDto>(kpiReportTemplate) };

            if (output.KPIReportTemplate.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.KPIReportTemplate.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditKPIReportTemplateDto input)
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

        [AbpAuthorize(AppPermissions.Pages_KPIReportTemplates_Create)]
        protected virtual async Task Create(CreateOrEditKPIReportTemplateDto input)
        {
            var kpiReportTemplate = ObjectMapper.Map<KPIReportTemplate>(input);

            if (AbpSession.TenantId != null)
            {
                kpiReportTemplate.TenantId = (int?)AbpSession.TenantId;
            }

            await _kpiReportTemplateRepository.InsertAsync(kpiReportTemplate);

        }

        [AbpAuthorize(AppPermissions.Pages_KPIReportTemplates_Edit)]
        protected virtual async Task Update(CreateOrEditKPIReportTemplateDto input)
        {
            var kpiReportTemplate = await _kpiReportTemplateRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, kpiReportTemplate);

        }

        [AbpAuthorize(AppPermissions.Pages_KPIReportTemplates_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _kpiReportTemplateRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_KPIReportTemplates)]
        public async Task<List<KPIReportTemplateUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new KPIReportTemplateUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

    }
}