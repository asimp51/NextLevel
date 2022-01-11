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
	[AbpAuthorize(AppPermissions.Pages_IncidentOtherCosts)]
    public class IncidentOtherCostsAppService : GRCAppServiceBase, IIncidentOtherCostsAppService
    {
		 private readonly IRepository<IncidentOtherCost> _incidentOtherCostRepository;
		 private readonly IIncidentOtherCostsExcelExporter _incidentOtherCostsExcelExporter;
		 private readonly IRepository<IncidentCostHead,int> _lookup_incidentCostHeadRepository;
		 

		  public IncidentOtherCostsAppService(IRepository<IncidentOtherCost> incidentOtherCostRepository, IIncidentOtherCostsExcelExporter incidentOtherCostsExcelExporter , IRepository<IncidentCostHead, int> lookup_incidentCostHeadRepository) 
		  {
			_incidentOtherCostRepository = incidentOtherCostRepository;
			_incidentOtherCostsExcelExporter = incidentOtherCostsExcelExporter;
			_lookup_incidentCostHeadRepository = lookup_incidentCostHeadRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentOtherCostForViewDto>> GetAll(GetAllIncidentOtherCostsInput input)
         {
			
			var filteredIncidentOtherCosts = _incidentOtherCostRepository.GetAll()
						.Include( e => e.IncidentCostHeadFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(input.MinCostFilter != null, e => e.Cost >= input.MinCostFilter)
						.WhereIf(input.MaxCostFilter != null, e => e.Cost <= input.MaxCostFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCostHeadHeadNameFilter), e => e.IncidentCostHeadFk != null && e.IncidentCostHeadFk.HeadName == input.IncidentCostHeadHeadNameFilter);

			var pagedAndFilteredIncidentOtherCosts = filteredIncidentOtherCosts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentOtherCosts = from o in pagedAndFilteredIncidentOtherCosts
                         join o1 in _lookup_incidentCostHeadRepository.GetAll() on o.IncidentCostHeadId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentOtherCostForViewDto() {
							IncidentOtherCost = new IncidentOtherCostDto
							{
                                Cost = o.Cost,
                                Description = o.Description,
                                Id = o.Id
							},
                         	IncidentCostHeadHeadName = s1 == null || s1.HeadName == null ? "" : s1.HeadName.ToString()
						};

            var totalCount = await filteredIncidentOtherCosts.CountAsync();

            return new PagedResultDto<GetIncidentOtherCostForViewDto>(
                totalCount,
                await incidentOtherCosts.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentOtherCostForViewDto> GetIncidentOtherCostForView(int id)
         {
            var incidentOtherCost = await _incidentOtherCostRepository.GetAsync(id);

            var output = new GetIncidentOtherCostForViewDto { IncidentOtherCost = ObjectMapper.Map<IncidentOtherCostDto>(incidentOtherCost) };

		    if (output.IncidentOtherCost.IncidentCostHeadId != null)
            {
                var _lookupIncidentCostHead = await _lookup_incidentCostHeadRepository.FirstOrDefaultAsync((int)output.IncidentOtherCost.IncidentCostHeadId);
                output.IncidentCostHeadHeadName = _lookupIncidentCostHead?.HeadName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentOtherCosts_Edit)]
		 public async Task<GetIncidentOtherCostForEditOutput> GetIncidentOtherCostForEdit(EntityDto input)
         {
            var incidentOtherCost = await _incidentOtherCostRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentOtherCostForEditOutput {IncidentOtherCost = ObjectMapper.Map<CreateOrEditIncidentOtherCostDto>(incidentOtherCost)};

		    if (output.IncidentOtherCost.IncidentCostHeadId != null)
            {
                var _lookupIncidentCostHead = await _lookup_incidentCostHeadRepository.FirstOrDefaultAsync((int)output.IncidentOtherCost.IncidentCostHeadId);
                output.IncidentCostHeadHeadName = _lookupIncidentCostHead?.HeadName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentOtherCostDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentOtherCosts_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentOtherCostDto input)
         {
            var incidentOtherCost = ObjectMapper.Map<IncidentOtherCost>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentOtherCost.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentOtherCostRepository.InsertAsync(incidentOtherCost);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentOtherCosts_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentOtherCostDto input)
         {
            var incidentOtherCost = await _incidentOtherCostRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentOtherCost);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentOtherCosts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentOtherCostRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentOtherCostsToExcel(GetAllIncidentOtherCostsForExcelInput input)
         {
			
			var filteredIncidentOtherCosts = _incidentOtherCostRepository.GetAll()
						.Include( e => e.IncidentCostHeadFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(input.MinCostFilter != null, e => e.Cost >= input.MinCostFilter)
						.WhereIf(input.MaxCostFilter != null, e => e.Cost <= input.MaxCostFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCostHeadHeadNameFilter), e => e.IncidentCostHeadFk != null && e.IncidentCostHeadFk.HeadName == input.IncidentCostHeadHeadNameFilter);

			var query = (from o in filteredIncidentOtherCosts
                         join o1 in _lookup_incidentCostHeadRepository.GetAll() on o.IncidentCostHeadId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentOtherCostForViewDto() { 
							IncidentOtherCost = new IncidentOtherCostDto
							{
                                Cost = o.Cost,
                                Description = o.Description,
                                Id = o.Id
							},
                         	IncidentCostHeadHeadName = s1 == null || s1.HeadName == null ? "" : s1.HeadName.ToString()
						 });


            var incidentOtherCostListDtos = await query.ToListAsync();

            return _incidentOtherCostsExcelExporter.ExportToFile(incidentOtherCostListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentOtherCosts)]
			public async Task<List<IncidentOtherCostIncidentCostHeadLookupTableDto>> GetAllIncidentCostHeadForTableDropdown()
			{
				return await _lookup_incidentCostHeadRepository.GetAll()
					.Select(incidentCostHead => new IncidentOtherCostIncidentCostHeadLookupTableDto
					{
						Id = incidentCostHead.Id,
						DisplayName = incidentCostHead == null || incidentCostHead.HeadName == null ? "" : incidentCostHead.HeadName.ToString()
					}).ToListAsync();
			}
							
    }
}