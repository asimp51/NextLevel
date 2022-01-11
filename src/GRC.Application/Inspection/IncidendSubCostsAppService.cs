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
	[AbpAuthorize(AppPermissions.Pages_IncidendSubCosts)]
    public class IncidendSubCostsAppService : GRCAppServiceBase, IIncidendSubCostsAppService
    {
		 private readonly IRepository<IncidendSubCost> _incidendSubCostRepository;
		 private readonly IIncidendSubCostsExcelExporter _incidendSubCostsExcelExporter;
		 private readonly IRepository<IncidentCostHead,int> _lookup_incidentCostHeadRepository;
		 

		  public IncidendSubCostsAppService(IRepository<IncidendSubCost> incidendSubCostRepository, IIncidendSubCostsExcelExporter incidendSubCostsExcelExporter , IRepository<IncidentCostHead, int> lookup_incidentCostHeadRepository) 
		  {
			_incidendSubCostRepository = incidendSubCostRepository;
			_incidendSubCostsExcelExporter = incidendSubCostsExcelExporter;
			_lookup_incidentCostHeadRepository = lookup_incidentCostHeadRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidendSubCostForViewDto>> GetAll(GetAllIncidendSubCostsInput input)
         {
			
			var filteredIncidendSubCosts = _incidendSubCostRepository.GetAll()
						.Include( e => e.IncidentCostHeadFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinWhoFilter != null, e => e.Who >= input.MinWhoFilter)
						.WhereIf(input.MaxWhoFilter != null, e => e.Who <= input.MaxWhoFilter)
						.WhereIf(input.MinHowManyFilter != null, e => e.HowMany >= input.MinHowManyFilter)
						.WhereIf(input.MaxHowManyFilter != null, e => e.HowMany <= input.MaxHowManyFilter)
						.WhereIf(input.MinHowLongFilter != null, e => e.HowLong >= input.MinHowLongFilter)
						.WhereIf(input.MaxHowLongFilter != null, e => e.HowLong <= input.MaxHowLongFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCostHeadHeadNameFilter), e => e.IncidentCostHeadFk != null && e.IncidentCostHeadFk.HeadName == input.IncidentCostHeadHeadNameFilter);

			var pagedAndFilteredIncidendSubCosts = filteredIncidendSubCosts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidendSubCosts = from o in pagedAndFilteredIncidendSubCosts
                         join o1 in _lookup_incidentCostHeadRepository.GetAll() on o.IncidentCostHeadId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidendSubCostForViewDto() {
							IncidendSubCost = new IncidendSubCostDto
							{
                                Who = o.Who,
                                HowMany = o.HowMany,
                                HowLong = o.HowLong,
                                Id = o.Id
							},
                         	IncidentCostHeadHeadName = s1 == null || s1.HeadName == null ? "" : s1.HeadName.ToString()
						};

            var totalCount = await filteredIncidendSubCosts.CountAsync();

            return new PagedResultDto<GetIncidendSubCostForViewDto>(
                totalCount,
                await incidendSubCosts.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidendSubCostForViewDto> GetIncidendSubCostForView(int id)
         {
            var incidendSubCost = await _incidendSubCostRepository.GetAsync(id);

            var output = new GetIncidendSubCostForViewDto { IncidendSubCost = ObjectMapper.Map<IncidendSubCostDto>(incidendSubCost) };

		    if (output.IncidendSubCost.IncidentCostHeadId != null)
            {
                var _lookupIncidentCostHead = await _lookup_incidentCostHeadRepository.FirstOrDefaultAsync((int)output.IncidendSubCost.IncidentCostHeadId);
                output.IncidentCostHeadHeadName = _lookupIncidentCostHead?.HeadName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidendSubCosts_Edit)]
		 public async Task<GetIncidendSubCostForEditOutput> GetIncidendSubCostForEdit(EntityDto input)
         {
            var incidendSubCost = await _incidendSubCostRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidendSubCostForEditOutput {IncidendSubCost = ObjectMapper.Map<CreateOrEditIncidendSubCostDto>(incidendSubCost)};

		    if (output.IncidendSubCost.IncidentCostHeadId != null)
            {
                var _lookupIncidentCostHead = await _lookup_incidentCostHeadRepository.FirstOrDefaultAsync((int)output.IncidendSubCost.IncidentCostHeadId);
                output.IncidentCostHeadHeadName = _lookupIncidentCostHead?.HeadName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidendSubCostDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidendSubCosts_Create)]
		 protected virtual async Task Create(CreateOrEditIncidendSubCostDto input)
         {
            var incidendSubCost = ObjectMapper.Map<IncidendSubCost>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidendSubCost.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidendSubCostRepository.InsertAsync(incidendSubCost);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidendSubCosts_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidendSubCostDto input)
         {
            var incidendSubCost = await _incidendSubCostRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidendSubCost);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidendSubCosts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidendSubCostRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidendSubCostsToExcel(GetAllIncidendSubCostsForExcelInput input)
         {
			
			var filteredIncidendSubCosts = _incidendSubCostRepository.GetAll()
						.Include( e => e.IncidentCostHeadFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinWhoFilter != null, e => e.Who >= input.MinWhoFilter)
						.WhereIf(input.MaxWhoFilter != null, e => e.Who <= input.MaxWhoFilter)
						.WhereIf(input.MinHowManyFilter != null, e => e.HowMany >= input.MinHowManyFilter)
						.WhereIf(input.MaxHowManyFilter != null, e => e.HowMany <= input.MaxHowManyFilter)
						.WhereIf(input.MinHowLongFilter != null, e => e.HowLong >= input.MinHowLongFilter)
						.WhereIf(input.MaxHowLongFilter != null, e => e.HowLong <= input.MaxHowLongFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCostHeadHeadNameFilter), e => e.IncidentCostHeadFk != null && e.IncidentCostHeadFk.HeadName == input.IncidentCostHeadHeadNameFilter);

			var query = (from o in filteredIncidendSubCosts
                         join o1 in _lookup_incidentCostHeadRepository.GetAll() on o.IncidentCostHeadId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidendSubCostForViewDto() { 
							IncidendSubCost = new IncidendSubCostDto
							{
                                Who = o.Who,
                                HowMany = o.HowMany,
                                HowLong = o.HowLong,
                                Id = o.Id
							},
                         	IncidentCostHeadHeadName = s1 == null || s1.HeadName == null ? "" : s1.HeadName.ToString()
						 });


            var incidendSubCostListDtos = await query.ToListAsync();

            return _incidendSubCostsExcelExporter.ExportToFile(incidendSubCostListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidendSubCosts)]
			public async Task<List<IncidendSubCostIncidentCostHeadLookupTableDto>> GetAllIncidentCostHeadForTableDropdown()
			{
				return await _lookup_incidentCostHeadRepository.GetAll()
					.Select(incidentCostHead => new IncidendSubCostIncidentCostHeadLookupTableDto
					{
						Id = incidentCostHead.Id,
						DisplayName = incidentCostHead == null || incidentCostHead.HeadName == null ? "" : incidentCostHead.HeadName.ToString()
					}).ToListAsync();
			}
							
    }
}