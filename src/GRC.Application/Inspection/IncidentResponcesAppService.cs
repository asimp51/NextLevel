using GRC.Authorization.Users;
					using System.Collections.Generic;
using GRC.Inspection;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Exporting;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_IncidentResponces)]
    public class IncidentResponcesAppService : GRCAppServiceBase, IIncidentResponcesAppService
    {
		 private readonly IRepository<IncidentResponce> _incidentResponceRepository;
		 private readonly IIncidentResponcesExcelExporter _incidentResponcesExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		 

		  public IncidentResponcesAppService(IRepository<IncidentResponce> incidentResponceRepository, IIncidentResponcesExcelExporter incidentResponcesExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<Incident, int> lookup_incidentRepository) 
		  {
			_incidentResponceRepository = incidentResponceRepository;
			_incidentResponcesExcelExporter = incidentResponcesExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_incidentRepository = lookup_incidentRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentResponceForViewDto>> GetAll(GetAllIncidentResponcesInput input)
         {
			
			var filteredIncidentResponces = _incidentResponceRepository.GetAll()
						.Include( e => e.AssignedToFk)
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ExternalOrganization.Contains(input.Filter) || e.RCADescription.Contains(input.Filter))
						.WhereIf(input.MinReportableFilter != null, e => e.Reportable >= input.MinReportableFilter)
						.WhereIf(input.MaxReportableFilter != null, e => e.Reportable <= input.MaxReportableFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ExternalOrganizationFilter),  e => e.ExternalOrganization == input.ExternalOrganizationFilter)
						.WhereIf(input.MinWhoNoifiedFilter != null, e => e.WhoNoified >= input.MinWhoNoifiedFilter)
						.WhereIf(input.MaxWhoNoifiedFilter != null, e => e.WhoNoified <= input.MaxWhoNoifiedFilter)
						.WhereIf(input.MinNotifiedDateFilter != null, e => e.NotifiedDate >= input.MinNotifiedDateFilter)
						.WhereIf(input.MaxNotifiedDateFilter != null, e => e.NotifiedDate <= input.MaxNotifiedDateFilter)
						.WhereIf(input.MinPriorIncidentFilter != null, e => e.PriorIncident >= input.MinPriorIncidentFilter)
						.WhereIf(input.MaxPriorIncidentFilter != null, e => e.PriorIncident <= input.MaxPriorIncidentFilter)
						.WhereIf(input.MinIncidentConditionFilter != null, e => e.IncidentCondition >= input.MinIncidentConditionFilter)
						.WhereIf(input.MaxIncidentConditionFilter != null, e => e.IncidentCondition <= input.MaxIncidentConditionFilter)
						.WhereIf(input.MinIncidentRiskFilter != null, e => e.IncidentRisk >= input.MinIncidentRiskFilter)
						.WhereIf(input.MaxIncidentRiskFilter != null, e => e.IncidentRisk <= input.MaxIncidentRiskFilter)
						.WhereIf(input.MinDirectCauseFilter != null, e => e.DirectCause >= input.MinDirectCauseFilter)
						.WhereIf(input.MaxDirectCauseFilter != null, e => e.DirectCause <= input.MaxDirectCauseFilter)
						.WhereIf(input.MinRCAFilter != null, e => e.RCA >= input.MinRCAFilter)
						.WhereIf(input.MaxRCAFilter != null, e => e.RCA <= input.MaxRCAFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RCADescriptionFilter),  e => e.RCADescription == input.RCADescriptionFilter)
						.WhereIf(input.MinLWDFilter != null, e => e.LWD >= input.MinLWDFilter)
						.WhereIf(input.MaxLWDFilter != null, e => e.LWD <= input.MaxLWDFilter)
						.WhereIf(input.MinIncidentCostIdFilter != null, e => e.IncidentCostId >= input.MinIncidentCostIdFilter)
						.WhereIf(input.MaxIncidentCostIdFilter != null, e => e.IncidentCostId <= input.MaxIncidentCostIdFilter)
						.WhereIf(input.MinInvestigationRequiredFilter != null, e => e.InvestigationRequired >= input.MinInvestigationRequiredFilter)
						.WhereIf(input.MaxInvestigationRequiredFilter != null, e => e.InvestigationRequired <= input.MaxInvestigationRequiredFilter)
						.WhereIf(input.MinTargetDateFilter != null, e => e.TargetDate >= input.MinTargetDateFilter)
						.WhereIf(input.MaxTargetDateFilter != null, e => e.TargetDate <= input.MaxTargetDateFilter)
						.WhereIf(input.MinIncidentCalculatorIdFilter != null, e => e.IncidentCalculatorId >= input.MinIncidentCalculatorIdFilter)
						.WhereIf(input.MaxIncidentCalculatorIdFilter != null, e => e.IncidentCalculatorId <= input.MaxIncidentCalculatorIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentCodeFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentCode == input.IncidentIncidentCodeFilter);

			var pagedAndFilteredIncidentResponces = filteredIncidentResponces
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentResponces = from o in pagedAndFilteredIncidentResponces
                         join o1 in _lookup_userRepository.GetAll() on o.AssignedToId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentResponceForViewDto() {
							IncidentResponce = new IncidentResponceDto
							{
                                Reportable = o.Reportable,
                                ExternalOrganization = o.ExternalOrganization,
                                WhoNoified = o.WhoNoified,
                                NotifiedDate = o.NotifiedDate,
                                PriorIncident = o.PriorIncident,
                                IncidentCondition = o.IncidentCondition,
                                IncidentRisk = o.IncidentRisk,
                                DirectCause = o.DirectCause,
                                RCA = o.RCA,
                                RCADescription = o.RCADescription,
                                LWD = o.LWD,
                                IncidentCostId = o.IncidentCostId,
                                InvestigationRequired = o.InvestigationRequired,
                                TargetDate = o.TargetDate,
                                IncidentCalculatorId = o.IncidentCalculatorId,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	IncidentIncidentCode = s2 == null || s2.IncidentCode == null ? "" : s2.IncidentCode.ToString()
						};

            var totalCount = await filteredIncidentResponces.CountAsync();

            return new PagedResultDto<GetIncidentResponceForViewDto>(
                totalCount,
                await incidentResponces.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentResponceForViewDto> GetIncidentResponceForView(int id)
         {
            var incidentResponce = await _incidentResponceRepository.GetAsync(id);

            var output = new GetIncidentResponceForViewDto { IncidentResponce = ObjectMapper.Map<IncidentResponceDto>(incidentResponce) };

		    if (output.IncidentResponce.AssignedToId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.IncidentResponce.AssignedToId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.IncidentResponce.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentResponce.IncidentId);
                output.IncidentIncidentCode = _lookupIncident?.IncidentCode?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentResponces_Edit)]
		 public async Task<GetIncidentResponceForEditOutput> GetIncidentResponceForEdit(EntityDto input)
         {
			var incidentResponce = (from i in await _incidentResponceRepository.GetAllListAsync()
									where i.IncidentId == (input.Id)
									select i).FirstOrDefault();

			var output = new GetIncidentResponceForEditOutput {IncidentResponce = ObjectMapper.Map<CreateOrEditIncidentResponceDto>(incidentResponce)};
			if (output.IncidentResponce != null)
			{
				if (output.IncidentResponce.AssignedToId != null)
				{
					var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.IncidentResponce.AssignedToId);
					output.UserName = _lookupUser?.Name?.ToString();
				}

				if (output.IncidentResponce.IncidentId != null)
				{
					var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentResponce.IncidentId);
					output.IncidentIncidentCode = _lookupIncident?.IncidentCode?.ToString();
				}
			}
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentResponceDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentResponces_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentResponceDto input)
         {
            var incidentResponce = ObjectMapper.Map<IncidentResponce>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentResponce.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentResponceRepository.InsertAsync(incidentResponce);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentResponces_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentResponceDto input)
         {
            var incidentResponce = await _incidentResponceRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentResponce);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentResponces_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentResponceRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentResponcesToExcel(GetAllIncidentResponcesForExcelInput input)
         {
			
			var filteredIncidentResponces = _incidentResponceRepository.GetAll()
						.Include( e => e.AssignedToFk)
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ExternalOrganization.Contains(input.Filter) || e.RCADescription.Contains(input.Filter))
						.WhereIf(input.MinReportableFilter != null, e => e.Reportable >= input.MinReportableFilter)
						.WhereIf(input.MaxReportableFilter != null, e => e.Reportable <= input.MaxReportableFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ExternalOrganizationFilter),  e => e.ExternalOrganization == input.ExternalOrganizationFilter)
						.WhereIf(input.MinWhoNoifiedFilter != null, e => e.WhoNoified >= input.MinWhoNoifiedFilter)
						.WhereIf(input.MaxWhoNoifiedFilter != null, e => e.WhoNoified <= input.MaxWhoNoifiedFilter)
						.WhereIf(input.MinNotifiedDateFilter != null, e => e.NotifiedDate >= input.MinNotifiedDateFilter)
						.WhereIf(input.MaxNotifiedDateFilter != null, e => e.NotifiedDate <= input.MaxNotifiedDateFilter)
						.WhereIf(input.MinPriorIncidentFilter != null, e => e.PriorIncident >= input.MinPriorIncidentFilter)
						.WhereIf(input.MaxPriorIncidentFilter != null, e => e.PriorIncident <= input.MaxPriorIncidentFilter)
						.WhereIf(input.MinIncidentConditionFilter != null, e => e.IncidentCondition >= input.MinIncidentConditionFilter)
						.WhereIf(input.MaxIncidentConditionFilter != null, e => e.IncidentCondition <= input.MaxIncidentConditionFilter)
						.WhereIf(input.MinIncidentRiskFilter != null, e => e.IncidentRisk >= input.MinIncidentRiskFilter)
						.WhereIf(input.MaxIncidentRiskFilter != null, e => e.IncidentRisk <= input.MaxIncidentRiskFilter)
						.WhereIf(input.MinDirectCauseFilter != null, e => e.DirectCause >= input.MinDirectCauseFilter)
						.WhereIf(input.MaxDirectCauseFilter != null, e => e.DirectCause <= input.MaxDirectCauseFilter)
						.WhereIf(input.MinRCAFilter != null, e => e.RCA >= input.MinRCAFilter)
						.WhereIf(input.MaxRCAFilter != null, e => e.RCA <= input.MaxRCAFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RCADescriptionFilter),  e => e.RCADescription == input.RCADescriptionFilter)
						.WhereIf(input.MinLWDFilter != null, e => e.LWD >= input.MinLWDFilter)
						.WhereIf(input.MaxLWDFilter != null, e => e.LWD <= input.MaxLWDFilter)
						.WhereIf(input.MinIncidentCostIdFilter != null, e => e.IncidentCostId >= input.MinIncidentCostIdFilter)
						.WhereIf(input.MaxIncidentCostIdFilter != null, e => e.IncidentCostId <= input.MaxIncidentCostIdFilter)
						.WhereIf(input.MinInvestigationRequiredFilter != null, e => e.InvestigationRequired >= input.MinInvestigationRequiredFilter)
						.WhereIf(input.MaxInvestigationRequiredFilter != null, e => e.InvestigationRequired <= input.MaxInvestigationRequiredFilter)
						.WhereIf(input.MinTargetDateFilter != null, e => e.TargetDate >= input.MinTargetDateFilter)
						.WhereIf(input.MaxTargetDateFilter != null, e => e.TargetDate <= input.MaxTargetDateFilter)
						.WhereIf(input.MinIncidentCalculatorIdFilter != null, e => e.IncidentCalculatorId >= input.MinIncidentCalculatorIdFilter)
						.WhereIf(input.MaxIncidentCalculatorIdFilter != null, e => e.IncidentCalculatorId <= input.MaxIncidentCalculatorIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentCodeFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentCode == input.IncidentIncidentCodeFilter);

			var query = (from o in filteredIncidentResponces
                         join o1 in _lookup_userRepository.GetAll() on o.AssignedToId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentResponceForViewDto() { 
							IncidentResponce = new IncidentResponceDto
							{
                                Reportable = o.Reportable,
                                ExternalOrganization = o.ExternalOrganization,
                                WhoNoified = o.WhoNoified,
                                NotifiedDate = o.NotifiedDate,
                                PriorIncident = o.PriorIncident,
                                IncidentCondition = o.IncidentCondition,
                                IncidentRisk = o.IncidentRisk,
                                DirectCause = o.DirectCause,
                                RCA = o.RCA,
                                RCADescription = o.RCADescription,
                                LWD = o.LWD,
                                IncidentCostId = o.IncidentCostId,
                                InvestigationRequired = o.InvestigationRequired,
                                TargetDate = o.TargetDate,
                                IncidentCalculatorId = o.IncidentCalculatorId,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	IncidentIncidentCode = s2 == null || s2.IncidentCode == null ? "" : s2.IncidentCode.ToString()
						 });


            var incidentResponceListDtos = await query.ToListAsync();

            return _incidentResponcesExcelExporter.ExportToFile(incidentResponceListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentResponces)]
			public async Task<List<IncidentResponceUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new IncidentResponceUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentResponces)]
			public async Task<List<IncidentResponceIncidentLookupTableDto>> GetAllIncidentForTableDropdown()
			{
				return await _lookup_incidentRepository.GetAll()
					.Select(incident => new IncidentResponceIncidentLookupTableDto
					{
						Id = incident.Id,
						DisplayName = incident == null || incident.IncidentCode == null ? "" : incident.IncidentCode.ToString()
					}).ToListAsync();
			}
							
    }
}