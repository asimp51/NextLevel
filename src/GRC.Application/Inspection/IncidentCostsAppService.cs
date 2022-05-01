using GRC.LookUps;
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
using Abp.UI;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_IncidentCosts)]
    public class IncidentCostsAppService : GRCAppServiceBase, IIncidentCostsAppService
    {
		 private readonly IRepository<IncidentCost> _incidentCostRepository;
		 private readonly IIncidentCostsExcelExporter _incidentCostsExcelExporter;
		 private readonly IRepository<Country,int> _lookup_countryRepository;
		 

		  public IncidentCostsAppService(IRepository<IncidentCost> incidentCostRepository, IIncidentCostsExcelExporter incidentCostsExcelExporter , IRepository<Country, int> lookup_countryRepository) 
		  {
			_incidentCostRepository = incidentCostRepository;
			_incidentCostsExcelExporter = incidentCostsExcelExporter;
			_lookup_countryRepository = lookup_countryRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentCostForViewDto>> GetAll(GetAllIncidentCostsInput input)
         {
			
			var filteredIncidentCosts = _incidentCostRepository.GetAll()
						.Include( e => e.CountryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinWorkerRateFilter != null, e => e.WorkerRate >= input.MinWorkerRateFilter)
						.WhereIf(input.MaxWorkerRateFilter != null, e => e.WorkerRate <= input.MaxWorkerRateFilter)
						.WhereIf(input.MinSupervisorRateFilter != null, e => e.SupervisorRate >= input.MinSupervisorRateFilter)
						.WhereIf(input.MaxSupervisorRateFilter != null, e => e.SupervisorRate <= input.MaxSupervisorRateFilter)
						.WhereIf(input.MinManagerRateFilter != null, e => e.ManagerRate >= input.MinManagerRateFilter)
						.WhereIf(input.MaxManagerRateFilter != null, e => e.ManagerRate <= input.MaxManagerRateFilter)
						.WhereIf(input.MinExecutiveManagementFilter != null, e => e.ExecutiveManagement >= input.MinExecutiveManagementFilter)
						.WhereIf(input.MaxExecutiveManagementFilter != null, e => e.ExecutiveManagement <= input.MaxExecutiveManagementFilter)
						.WhereIf(input.IsActiveFilter > -1,  e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.Countrycurrency_nameFilter), e => e.CountryFk != null && e.CountryFk.currency_name == input.Countrycurrency_nameFilter);

			var pagedAndFilteredIncidentCosts = filteredIncidentCosts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentCosts = from o in pagedAndFilteredIncidentCosts
                         join o1 in _lookup_countryRepository.GetAll() on o.CountryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentCostForViewDto() {
							IncidentCost = new IncidentCostDto
							{
                                WorkerRate = o.WorkerRate,
                                SupervisorRate = o.SupervisorRate,
                                ManagerRate = o.ManagerRate,
                                ExecutiveManagement = o.ExecutiveManagement,
                                IsActive = o.IsActive,
                                Id = o.Id
							},
                         	Countrycurrency_name = s1 == null || s1.currency_name == null ? "" : s1.currency_name.ToString()
						};

            var totalCount = await filteredIncidentCosts.CountAsync();

            return new PagedResultDto<GetIncidentCostForViewDto>(
                totalCount,
                await incidentCosts.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentCostForViewDto> GetIncidentCostForView(int id)
         {
            var incidentCost = await _incidentCostRepository.GetAsync(id);

            var output = new GetIncidentCostForViewDto { IncidentCost = ObjectMapper.Map<IncidentCostDto>(incidentCost) };

		    if (output.IncidentCost.CountryId != null)
            {
                var _lookupCountry = await _lookup_countryRepository.FirstOrDefaultAsync((int)output.IncidentCost.CountryId);
                output.Countrycurrency_name = _lookupCountry?.currency_name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentCosts_Edit)]
		 public async Task<GetIncidentCostForEditOutput> GetIncidentCostForEdit(EntityDto input)
         {
            var incidentCost = await _incidentCostRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentCostForEditOutput {IncidentCost = ObjectMapper.Map<CreateOrEditIncidentCostDto>(incidentCost)};

		    if (output.IncidentCost.CountryId != null)
            {
                var _lookupCountry = await _lookup_countryRepository.FirstOrDefaultAsync((int)output.IncidentCost.CountryId);
                output.Countrycurrency_name = _lookupCountry?.currency_name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentCostDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentCosts_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentCostDto input)
         {
			var IsAction=_incidentCostRepository.GetAll().Where(c=>c.IsActive==true);
			var incidentCost = ObjectMapper.Map<IncidentCost>(input);

			if (IsAction.Count() == 0)
			{


				if (AbpSession.TenantId != null)
				{
					incidentCost.TenantId = (int?)AbpSession.TenantId;
				}


				await _incidentCostRepository.InsertAsync(incidentCost);
			}
            else
            {
				throw new UserFriendlyException(L("AlreadyActiveRecordExist"));
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentCosts_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentCostDto input)
         {
            var incidentCost = await _incidentCostRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentCost);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentCosts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentCostRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentCostsToExcel(GetAllIncidentCostsForExcelInput input)
         {
			
			var filteredIncidentCosts = _incidentCostRepository.GetAll()
						.Include( e => e.CountryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinWorkerRateFilter != null, e => e.WorkerRate >= input.MinWorkerRateFilter)
						.WhereIf(input.MaxWorkerRateFilter != null, e => e.WorkerRate <= input.MaxWorkerRateFilter)
						.WhereIf(input.MinSupervisorRateFilter != null, e => e.SupervisorRate >= input.MinSupervisorRateFilter)
						.WhereIf(input.MaxSupervisorRateFilter != null, e => e.SupervisorRate <= input.MaxSupervisorRateFilter)
						.WhereIf(input.MinManagerRateFilter != null, e => e.ManagerRate >= input.MinManagerRateFilter)
						.WhereIf(input.MaxManagerRateFilter != null, e => e.ManagerRate <= input.MaxManagerRateFilter)
						.WhereIf(input.MinExecutiveManagementFilter != null, e => e.ExecutiveManagement >= input.MinExecutiveManagementFilter)
						.WhereIf(input.MaxExecutiveManagementFilter != null, e => e.ExecutiveManagement <= input.MaxExecutiveManagementFilter)
						.WhereIf(input.IsActiveFilter > -1,  e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.Countrycurrency_nameFilter), e => e.CountryFk != null && e.CountryFk.currency_name == input.Countrycurrency_nameFilter);

			var query = (from o in filteredIncidentCosts
                         join o1 in _lookup_countryRepository.GetAll() on o.CountryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentCostForViewDto() { 
							IncidentCost = new IncidentCostDto
							{
                                WorkerRate = o.WorkerRate,
                                SupervisorRate = o.SupervisorRate,
                                ManagerRate = o.ManagerRate,
                                ExecutiveManagement = o.ExecutiveManagement,
                                IsActive = o.IsActive,
                                Id = o.Id
							},
                         	Countrycurrency_name = s1 == null || s1.currency_name == null ? "" : s1.currency_name.ToString()
						 });


            var incidentCostListDtos = await query.ToListAsync();

            return _incidentCostsExcelExporter.ExportToFile(incidentCostListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentCosts)]
		public async Task<List<IncidentCostCountryLookupTableDto>> GetAllCountryForTableDropdown()
		{
			return await _lookup_countryRepository.GetAll()
				.Select(country => new IncidentCostCountryLookupTableDto
				{
					Id = country.Id,
					DisplayName = country == null || country.currency_name == null ? "" : country.currency_name.ToString() + "(" + country.code + ")"
				}).ToListAsync();
		}

	}
}