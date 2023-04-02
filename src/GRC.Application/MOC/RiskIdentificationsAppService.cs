using GRC.MOC;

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
    [AbpAuthorize(AppPermissions.Pages_RiskIdentifications)]
    public class RiskIdentificationsAppService : GRCAppServiceBase, IRiskIdentificationsAppService
    {
        private readonly IRepository<RiskIdentification> _riskIdentificationRepository;
        private readonly IRiskIdentificationsExcelExporter _riskIdentificationsExcelExporter;
        private readonly IRepository<RiskCategory, int> _lookup_riskCategoryRepository;
        private readonly IRepository<ManagementOfChange, int> _lookup_managementOfChangeRepository;

        public RiskIdentificationsAppService(IRepository<RiskIdentification> riskIdentificationRepository, IRiskIdentificationsExcelExporter riskIdentificationsExcelExporter, IRepository<RiskCategory, int> lookup_riskCategoryRepository, IRepository<ManagementOfChange, int> lookup_managementOfChangeRepository)
        {
            _riskIdentificationRepository = riskIdentificationRepository;
            _riskIdentificationsExcelExporter = riskIdentificationsExcelExporter;
            _lookup_riskCategoryRepository = lookup_riskCategoryRepository;
            _lookup_managementOfChangeRepository = lookup_managementOfChangeRepository;

        }

        public async Task<PagedResultDto<GetRiskIdentificationForViewDto>> GetAll(GetAllRiskIdentificationsInput input)
        {

            var filteredRiskIdentifications = _riskIdentificationRepository.GetAll()
                        .Include(e => e.RiskCategoryFk)
                        .Include(e => e.ManagementOfChangeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Remarks.Contains(input.Filter))
                        .WhereIf(input.MinControlLimitFilter != null, e => e.ControlLimit >= input.MinControlLimitFilter)
                        .WhereIf(input.MaxControlLimitFilter != null, e => e.ControlLimit <= input.MaxControlLimitFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RemarksFilter), e => e.Remarks == input.RemarksFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskCategoryTitleFilter), e => e.RiskCategoryFk != null && e.RiskCategoryFk.Title == input.RiskCategoryTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagementOfChangeDescriptionFilter), e => e.ManagementOfChangeFk != null && e.ManagementOfChangeFk.Description == input.ManagementOfChangeDescriptionFilter);

            var pagedAndFilteredRiskIdentifications = filteredRiskIdentifications
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var riskIdentifications = from o in pagedAndFilteredRiskIdentifications
                                      join o1 in _lookup_riskCategoryRepository.GetAll() on o.RiskCategoryId equals o1.Id into j1
                                      from s1 in j1.DefaultIfEmpty()

                                      join o2 in _lookup_managementOfChangeRepository.GetAll() on o.ManagementOfChangeId equals o2.Id into j2
                                      from s2 in j2.DefaultIfEmpty()

                                      select new
                                      {

                                          o.ControlLimit,
                                          o.Remarks,
                                          Id = o.Id,
                                          RiskCategoryTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                          ManagementOfChangeDescription = s2 == null || s2.Description == null ? "" : s2.Description.ToString()
                                      };

            var totalCount = await filteredRiskIdentifications.CountAsync();

            var dbList = await riskIdentifications.ToListAsync();
            var results = new List<GetRiskIdentificationForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetRiskIdentificationForViewDto()
                {
                    RiskIdentification = new RiskIdentificationDto
                    {

                        ControlLimit = o.ControlLimit,
                        Remarks = o.Remarks,
                        Id = o.Id,
                    },
                    RiskCategoryTitle = o.RiskCategoryTitle,
                    ManagementOfChangeDescription = o.ManagementOfChangeDescription
                };

                results.Add(res);
            }

            return new PagedResultDto<GetRiskIdentificationForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRiskIdentificationForViewDto> GetRiskIdentificationForView(int id)
        {
            var riskIdentification = await _riskIdentificationRepository.GetAsync(id);

            var output = new GetRiskIdentificationForViewDto { RiskIdentification = ObjectMapper.Map<RiskIdentificationDto>(riskIdentification) };

            if (output.RiskIdentification.RiskCategoryId != null)
            {
                var _lookupRiskCategory = await _lookup_riskCategoryRepository.FirstOrDefaultAsync((int)output.RiskIdentification.RiskCategoryId);
                output.RiskCategoryTitle = _lookupRiskCategory?.Title?.ToString();
            }

            if (output.RiskIdentification.ManagementOfChangeId != null)
            {
                var _lookupManagementOfChange = await _lookup_managementOfChangeRepository.FirstOrDefaultAsync((int)output.RiskIdentification.ManagementOfChangeId);
                output.ManagementOfChangeDescription = _lookupManagementOfChange?.Description?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_RiskIdentifications_Edit)]
        public async Task<GetRiskIdentificationForEditOutput> GetRiskIdentificationForEdit(EntityDto input)
        {
            var riskIdentification = await _riskIdentificationRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRiskIdentificationForEditOutput { RiskIdentification = ObjectMapper.Map<CreateOrEditRiskIdentificationDto>(riskIdentification) };

            if (output.RiskIdentification.RiskCategoryId != null)
            {
                var _lookupRiskCategory = await _lookup_riskCategoryRepository.FirstOrDefaultAsync((int)output.RiskIdentification.RiskCategoryId);
                output.RiskCategoryTitle = _lookupRiskCategory?.Title?.ToString();
            }

            if (output.RiskIdentification.ManagementOfChangeId != null)
            {
                var _lookupManagementOfChange = await _lookup_managementOfChangeRepository.FirstOrDefaultAsync((int)output.RiskIdentification.ManagementOfChangeId);
                output.ManagementOfChangeDescription = _lookupManagementOfChange?.Description?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRiskIdentificationDto input)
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

        [AbpAuthorize(AppPermissions.Pages_RiskIdentifications_Create)]
        protected virtual async Task Create(CreateOrEditRiskIdentificationDto input)
        {
            var riskIdentification = ObjectMapper.Map<RiskIdentification>(input);

            if (AbpSession.TenantId != null)
            {
                riskIdentification.TenantId = (int?)AbpSession.TenantId;
            }

            await _riskIdentificationRepository.InsertAsync(riskIdentification);

        }

        [AbpAuthorize(AppPermissions.Pages_RiskIdentifications_Edit)]
        protected virtual async Task Update(CreateOrEditRiskIdentificationDto input)
        {
            var riskIdentification = await _riskIdentificationRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, riskIdentification);

        }

        [AbpAuthorize(AppPermissions.Pages_RiskIdentifications_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _riskIdentificationRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRiskIdentificationsToExcel(GetAllRiskIdentificationsForExcelInput input)
        {

            var filteredRiskIdentifications = _riskIdentificationRepository.GetAll()
                        .Include(e => e.RiskCategoryFk)
                        .Include(e => e.ManagementOfChangeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Remarks.Contains(input.Filter))
                        .WhereIf(input.MinControlLimitFilter != null, e => e.ControlLimit >= input.MinControlLimitFilter)
                        .WhereIf(input.MaxControlLimitFilter != null, e => e.ControlLimit <= input.MaxControlLimitFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RemarksFilter), e => e.Remarks == input.RemarksFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskCategoryTitleFilter), e => e.RiskCategoryFk != null && e.RiskCategoryFk.Title == input.RiskCategoryTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagementOfChangeDescriptionFilter), e => e.ManagementOfChangeFk != null && e.ManagementOfChangeFk.Description == input.ManagementOfChangeDescriptionFilter);

            var query = (from o in filteredRiskIdentifications
                         join o1 in _lookup_riskCategoryRepository.GetAll() on o.RiskCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_managementOfChangeRepository.GetAll() on o.ManagementOfChangeId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         select new GetRiskIdentificationForViewDto()
                         {
                             RiskIdentification = new RiskIdentificationDto
                             {
                                 ControlLimit = o.ControlLimit,
                                 Remarks = o.Remarks,
                                 Id = o.Id
                             },
                             RiskCategoryTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                             ManagementOfChangeDescription = s2 == null || s2.Description == null ? "" : s2.Description.ToString()
                         });

            var riskIdentificationListDtos = await query.ToListAsync();

            return _riskIdentificationsExcelExporter.ExportToFile(riskIdentificationListDtos);
        }

        [AbpAuthorize(AppPermissions.Pages_RiskIdentifications)]
        public async Task<List<RiskIdentificationRiskCategoryLookupTableDto>> GetAllRiskCategoryForTableDropdown()
        {
            return await _lookup_riskCategoryRepository.GetAll()
                .Select(riskCategory => new RiskIdentificationRiskCategoryLookupTableDto
                {
                    Id = riskCategory.Id,
                    DisplayName = riskCategory == null || riskCategory.Title == null ? "" : riskCategory.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_RiskIdentifications)]
        public async Task<List<RiskIdentificationManagementOfChangeLookupTableDto>> GetAllManagementOfChangeForTableDropdown()
        {
            return await _lookup_managementOfChangeRepository.GetAll()
                .Select(managementOfChange => new RiskIdentificationManagementOfChangeLookupTableDto
                {
                    Id = managementOfChange.Id,
                    DisplayName = managementOfChange == null || managementOfChange.Description == null ? "" : managementOfChange.Description.ToString()
                }).ToListAsync();
        }

    }
}