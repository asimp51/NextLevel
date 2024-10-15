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
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Abp.Organizations;
using GRC.DocumentControl.Dtos;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;

namespace GRC.RiskManagement
{
    public class RiskAppetitesAppService : GRCAppServiceBase, IRiskAppetitesAppService
    {
        private readonly IRepository<RiskAppetite> _riskAppetiteRepository;
        private readonly IRiskAppetitesExcelExporter _riskAppetitesExcelExporter;
        private readonly IRepository<RiskType, int> _lookup_riskTypeRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RiskAppetitesAppService(IHttpContextAccessor httpContextAccessor,IRepository<OrganizationUnit, long> lookup_organizationUnitRepository,IRepository<RiskAppetite> riskAppetiteRepository, IRiskAppetitesExcelExporter riskAppetitesExcelExporter, IRepository<RiskType, int> lookup_riskTypeRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _riskAppetiteRepository = riskAppetiteRepository;
            _riskAppetitesExcelExporter = riskAppetitesExcelExporter;
            _lookup_riskTypeRepository = lookup_riskTypeRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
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
            var riskAppetite = await _riskAppetiteRepository.FirstOrDefaultAsync(c => c.SelectedId != null && c.RiskTypeId == AppetiteId);

            var output = new GetRiskAppetiteForViewDto { RiskAppetite = ObjectMapper.Map<RiskAppetiteDto>(riskAppetite) };


            return output;
        }

        public async Task<List<GetRiskAppetiteForViewDto>> GetStrategyHub(long OuId)
        {
            var filteredRiskAppetites = _riskAppetiteRepository.GetAll()
                         .Include(e => e.RiskTypeFk).Where(c => c.SelectedId != null);
                    

            var output = (from o in filteredRiskAppetites
                         join o1 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         where s1.OrganizationUnitId == OuId

                          select new GetRiskAppetiteForViewDto()
                         {
                             RiskAppetite = new RiskAppetiteDto
                             {
                                 AppetiteId = o.AppetiteId,
                                 AppetiteScore=(o.AppetiteId==1 ? 10 : o.AppetiteId == 2 ? 30 : o.AppetiteId == 3 ? 50 : o.AppetiteId == 4 ? 70 : 90),
                                 AppetiteDescription = (o.AppetiteId == 1 ? "Low" : o.AppetiteId == 2 ? "Low-Medium" : o.AppetiteId == 3 ? "Medium" : o.AppetiteId == 4 ? "Medium-High" : "High"),
                                 Description = (o.SelectedId==1 ? o.Qualitative : o.SelectedId == 2 ? o.Quantitative : o.Custom),
                                 Qualitative = o.Qualitative,
                                 Quantitative = o.Quantitative,
                                 Custom = o.Custom,
                                 SelectedId = o.SelectedId,
                                 SliderValue = o.SliderValue,
                                 Id = o.Id,
                                 LastModificationTime = o.LastModificationTime,
                                LastModifierUserId = o.LastModifierUserId,
                                 
                             },
                             RiskTypeTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                         }).ToList();


            return output;
        }

        public async Task<GetRiskAppetiteForViewDto> GetSingleStrategyHub(int TypeId)
        {
            GetRiskAppetiteForViewDto getRiskAppetiteForViewDto=null;

            var riskAppetite = await _riskAppetiteRepository.FirstOrDefaultAsync(c => c.SelectedId != null && c.RiskTypeId == TypeId);
            if (riskAppetite != null)
            {
                getRiskAppetiteForViewDto = new GetRiskAppetiteForViewDto
                {
                    RiskAppetite = new RiskAppetiteDto
                    {
                        AppetiteId = riskAppetite.AppetiteId,
                        AppetiteScore = (riskAppetite.AppetiteId == 1 ? 10 : riskAppetite.AppetiteId == 2 ? 30 : riskAppetite.AppetiteId == 3 ? 50 : riskAppetite.AppetiteId == 4 ? 70 : 90),
                        AppetiteDescription = (riskAppetite.AppetiteId == 1 ? "Low" : riskAppetite.AppetiteId == 2 ? "Low-Medium" : riskAppetite.AppetiteId == 3 ? "Medium" : riskAppetite.AppetiteId == 4 ? "Medium-High" : "High"),
                        Description = (riskAppetite.SelectedId == 1 ? riskAppetite.Qualitative : riskAppetite.SelectedId == 2 ? riskAppetite.Quantitative : riskAppetite.Custom),
                        Qualitative = riskAppetite.Qualitative,
                        Quantitative = riskAppetite.Quantitative,
                        Custom = riskAppetite.Custom,
                        SelectedId = riskAppetite.SelectedId,
                        SliderValue = riskAppetite.SliderValue,
                        Id = riskAppetite.Id,
                        LastModificationTime = riskAppetite.LastModificationTime,
                        LastModifierUserId = riskAppetite.LastModifierUserId,
                        RiskTypeId = riskAppetite.RiskTypeId
                    },
                }; 
                if(getRiskAppetiteForViewDto.RiskAppetite.RiskTypeId != null)
                {
                    var _lookupRiskType = await _lookup_riskTypeRepository.FirstOrDefaultAsync((int)getRiskAppetiteForViewDto.RiskAppetite.RiskTypeId);
                    getRiskAppetiteForViewDto.RiskTypeTitle = _lookupRiskType?.Title?.ToString();
                }
            }
            return getRiskAppetiteForViewDto;

        }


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

        protected virtual async Task Create(CreateOrEditRiskAppetiteDto input)
        {
            var riskAppetite = ObjectMapper.Map<RiskAppetite>(input);

            if (AbpSession.TenantId != null)
            {
                riskAppetite.TenantId = (int?)AbpSession.TenantId;
            }

            await _riskAppetiteRepository.InsertAsync(riskAppetite);

        }

        protected virtual async Task Update(CreateOrEditRiskAppetiteDto input)
        {
            var riskLastAppetite = await _riskAppetiteRepository.FirstOrDefaultAsync(c => c.SelectedId != null && c.RiskTypeId==input.RiskTypeId);
            if (riskLastAppetite != null)
            {
                riskLastAppetite.SelectedId = null;
                riskLastAppetite.Custom = null;
                riskLastAppetite.Quantitative = Regex.Replace(riskLastAppetite.Quantitative, @"\d{2,}", "0");
                riskLastAppetite.SliderValue = 0;
                await _riskAppetiteRepository.UpdateAsync(riskLastAppetite);
            }
            var riskAppetite = await _riskAppetiteRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, riskAppetite);

        }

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

        public async Task<List<RiskAppetiteRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown()
        {
            return await _lookup_riskTypeRepository.GetAll()
                .Select(riskType => new RiskAppetiteRiskTypeLookupTableDto
                {
                    Id = riskType.Id,
                    DisplayName = riskType == null || riskType.Title == null ? "" : riskType.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {
                return await _lookup_organizationUnitRepository.GetAll().Where(c=>c.ParentId==null)
                .Select(organizationUnit => new DocumentManagementOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
            }
            else
            {
                var organizationUnitIds = _httpContextAccessor.HttpContext.User.Claims
             .Where(c => c.Type == "Application_ParentOrganizationUnits").Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value)).FirstOrDefault().ToList();


                return await _lookup_organizationUnitRepository.GetAll().Where(c => organizationUnitIds.Contains(c.Id))
               .Select(organizationUnit => new DocumentManagementOrganizationUnitLookupTableDto
               {
                   Id = organizationUnit.Id,
                   DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
               }).ToListAsync();

            }
        }


    }
}