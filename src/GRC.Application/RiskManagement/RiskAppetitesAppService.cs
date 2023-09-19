using GRC.RiskManagement;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.RiskManagement.Exporting;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.RiskManagement
{
    [AbpAuthorize(AppPermissions.Pages_RiskAppetites)]
    public class RiskAppetitesAppService : GRCAppServiceBase, IRiskAppetitesAppService
    {
        private readonly IRepository<RiskAppetite> _riskAppetiteRepository;
        private readonly IRiskAppetitesExcelExporter _riskAppetitesExcelExporter;
        private readonly IRepository<RiskType, int> _lookup_riskTypeRepository;

        public RiskAppetitesAppService(IRepository<RiskAppetite> riskAppetiteRepository, IRiskAppetitesExcelExporter riskAppetitesExcelExporter, IRepository<RiskType, int> lookup_riskTypeRepository)
        {
            _riskAppetiteRepository = riskAppetiteRepository;
            _riskAppetitesExcelExporter = riskAppetitesExcelExporter;
            _lookup_riskTypeRepository = lookup_riskTypeRepository;

        }

        public async Task<PagedResultDto<GetRiskAppetiteForViewDto>> GetAll(GetAllRiskAppetitesInput input)
        {

            var filteredRiskAppetites = _riskAppetiteRepository.GetAll()
                        .Include(e => e.RiskTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Qualitative.Contains(input.Filter) || e.Quantitative.Contains(input.Filter) || e.Custom.Contains(input.Filter))
                        .WhereIf(input.MinAppetiteIdFilter != null, e => e.AppetiteId >= input.MinAppetiteIdFilter)
                        .WhereIf(input.MaxAppetiteIdFilter != null, e => e.AppetiteId <= input.MaxAppetiteIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.QualitativeFilter), e => e.Qualitative == input.QualitativeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.QuantitativeFilter), e => e.Quantitative == input.QuantitativeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CustomFilter), e => e.Custom == input.CustomFilter)
                        .WhereIf(input.MinSelectedIdFilter != null, e => e.SelectedId >= input.MinSelectedIdFilter)
                        .WhereIf(input.MaxSelectedIdFilter != null, e => e.SelectedId <= input.MaxSelectedIdFilter)
                        .WhereIf(input.MinSliderValueFilter != null, e => e.SliderValue >= input.MinSliderValueFilter)
                        .WhereIf(input.MaxSliderValueFilter != null, e => e.SliderValue <= input.MaxSliderValueFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskTypeTitleFilter), e => e.RiskTypeFk != null && e.RiskTypeFk.Title == input.RiskTypeTitleFilter);

            var pagedAndFilteredRiskAppetites = filteredRiskAppetites
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var riskAppetites = from o in pagedAndFilteredRiskAppetites
                                join o1 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o1.Id into j1
                                from s1 in j1.DefaultIfEmpty()

                                select new
                                {

                                    o.AppetiteId,
                                    o.Qualitative,
                                    o.Quantitative,
                                    o.Custom,
                                    o.SelectedId,
                                    o.SliderValue,
                                    Id = o.Id,
                                    RiskTypeTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                                };

            var totalCount = await filteredRiskAppetites.CountAsync();

            var dbList = await riskAppetites.ToListAsync();
            var results = new List<GetRiskAppetiteForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetRiskAppetiteForViewDto()
                {
                    RiskAppetite = new RiskAppetiteDto
                    {

                        AppetiteId = o.AppetiteId,
                        Qualitative = o.Qualitative,
                        Quantitative = o.Quantitative,
                        Custom = o.Custom,
                        SelectedId = o.SelectedId,
                        SliderValue = o.SliderValue,
                        Id = o.Id,
                    },
                    RiskTypeTitle = o.RiskTypeTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetRiskAppetiteForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRiskAppetiteForViewDto> GetRiskAppetiteForView(int Typeid,int AppetiteId)
        {
            var riskAppetite = await _riskAppetiteRepository.FirstOrDefaultAsync(c=>c.RiskTypeId== Typeid && c.AppetiteId== AppetiteId);

            var output = new GetRiskAppetiteForViewDto { RiskAppetite = ObjectMapper.Map<RiskAppetiteDto>(riskAppetite) };

          
            return output;
        }


        public async Task<GetRiskAppetiteForViewDto> GetRiskAppetite(int AppetiteId)
        {
            var riskAppetite = await _riskAppetiteRepository.GetAll().Where(c => c.RiskTypeId == AppetiteId && c.SelectedId != null).FirstOrDefaultAsync();

            var output = new GetRiskAppetiteForViewDto { RiskAppetite = ObjectMapper.Map<RiskAppetiteDto>(riskAppetite) };


            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_RiskAppetites_Edit)]
        public async Task<GetRiskAppetiteForEditOutput> GetRiskAppetiteForEdit(EntityDto input)
        {
            var riskAppetite = await _riskAppetiteRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRiskAppetiteForEditOutput { RiskAppetite = ObjectMapper.Map<CreateOrEditRiskAppetiteDto>(riskAppetite) };

            if (output.RiskAppetite.RiskTypeId != null)
            {
                var _lookupRiskType = await _lookup_riskTypeRepository.FirstOrDefaultAsync((int)output.RiskAppetite.RiskTypeId);
                output.RiskTypeTitle = _lookupRiskType?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRiskAppetiteDto input)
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

        [AbpAuthorize(AppPermissions.Pages_RiskAppetites_Create)]
        protected virtual async Task Create(CreateOrEditRiskAppetiteDto input)
        {
            var riskAppetite = ObjectMapper.Map<RiskAppetite>(input);

            if (AbpSession.TenantId != null)
            {
                riskAppetite.TenantId = (int?)AbpSession.TenantId;
            }

            await _riskAppetiteRepository.InsertAsync(riskAppetite);

        }

        [AbpAuthorize(AppPermissions.Pages_RiskAppetites_Edit)]
        protected virtual async Task Update(CreateOrEditRiskAppetiteDto input)
        {
            var riskAppetite = await _riskAppetiteRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, riskAppetite);

        }

        [AbpAuthorize(AppPermissions.Pages_RiskAppetites_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _riskAppetiteRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRiskAppetitesToExcel(GetAllRiskAppetitesForExcelInput input)
        {

            var filteredRiskAppetites = _riskAppetiteRepository.GetAll()
                        .Include(e => e.RiskTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Qualitative.Contains(input.Filter) || e.Quantitative.Contains(input.Filter) || e.Custom.Contains(input.Filter))
                        .WhereIf(input.MinAppetiteIdFilter != null, e => e.AppetiteId >= input.MinAppetiteIdFilter)
                        .WhereIf(input.MaxAppetiteIdFilter != null, e => e.AppetiteId <= input.MaxAppetiteIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.QualitativeFilter), e => e.Qualitative == input.QualitativeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.QuantitativeFilter), e => e.Quantitative == input.QuantitativeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CustomFilter), e => e.Custom == input.CustomFilter)
                        .WhereIf(input.MinSelectedIdFilter != null, e => e.SelectedId >= input.MinSelectedIdFilter)
                        .WhereIf(input.MaxSelectedIdFilter != null, e => e.SelectedId <= input.MaxSelectedIdFilter)
                        .WhereIf(input.MinSliderValueFilter != null, e => e.SliderValue >= input.MinSliderValueFilter)
                        .WhereIf(input.MaxSliderValueFilter != null, e => e.SliderValue <= input.MaxSliderValueFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskTypeTitleFilter), e => e.RiskTypeFk != null && e.RiskTypeFk.Title == input.RiskTypeTitleFilter);

            var query = (from o in filteredRiskAppetites
                         join o1 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetRiskAppetiteForViewDto()
                         {
                             RiskAppetite = new RiskAppetiteDto
                             {
                                 AppetiteId = o.AppetiteId,
                                 Qualitative = o.Qualitative,
                                 Quantitative = o.Quantitative,
                                 Custom = o.Custom,
                                 SelectedId = o.SelectedId,
                                 SliderValue = o.SliderValue,
                                 Id = o.Id
                             },
                             RiskTypeTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                         });

            var riskAppetiteListDtos = await query.ToListAsync();

            return _riskAppetitesExcelExporter.ExportToFile(riskAppetiteListDtos);
        }

        [AbpAuthorize(AppPermissions.Pages_RiskAppetites)]
        public async Task<List<RiskAppetiteRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown()
        {
            return await _lookup_riskTypeRepository.GetAll()
                .Select(riskType => new RiskAppetiteRiskTypeLookupTableDto
                {
                    Id = riskType.Id,
                    DisplayName = riskType == null || riskType.Title == null ? "" : riskType.Title.ToString()
                }).ToListAsync();
        }

    }
}