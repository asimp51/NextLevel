using GRC.Inspection;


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
	[AbpAuthorize(AppPermissions.Pages_IncidentHarms)]
    public class IncidentHarmsAppService : GRCAppServiceBase, IIncidentHarmsAppService
    {
		 private readonly IRepository<IncidentHarm> _incidentHarmRepository;
		 private readonly IIncidentHarmsExcelExporter _incidentHarmsExcelExporter;
		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		 

		  public IncidentHarmsAppService(IRepository<IncidentHarm> incidentHarmRepository, IIncidentHarmsExcelExporter incidentHarmsExcelExporter , IRepository<Incident, int> lookup_incidentRepository) 
		  {
			_incidentHarmRepository = incidentHarmRepository;
			_incidentHarmsExcelExporter = incidentHarmsExcelExporter;
			_lookup_incidentRepository = lookup_incidentRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentHarmForViewDto>> GetAll(GetAllIncidentHarmsInput input)
         {
			
			var filteredIncidentHarms = _incidentHarmRepository.GetAll()
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinHarmIdFilter != null, e => e.HarmId >= input.MinHarmIdFilter)
						.WhereIf(input.MaxHarmIdFilter != null, e => e.HarmId <= input.MaxHarmIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var pagedAndFilteredIncidentHarms = filteredIncidentHarms
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentHarms = from o in pagedAndFilteredIncidentHarms
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentHarmForViewDto() {
							IncidentHarm = new IncidentHarmDto
							{
                                HarmId = o.HarmId,
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
						};

            var totalCount = await filteredIncidentHarms.CountAsync();

            return new PagedResultDto<GetIncidentHarmForViewDto>(
                totalCount,
                await incidentHarms.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentHarmForViewDto> GetIncidentHarmForView(int id)
         {
            var incidentHarm = await _incidentHarmRepository.GetAsync(id);

            var output = new GetIncidentHarmForViewDto { IncidentHarm = ObjectMapper.Map<IncidentHarmDto>(incidentHarm) };

		    if (output.IncidentHarm.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentHarm.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentHarms_Edit)]
		 public async Task<GetIncidentHarmForEditOutput> GetIncidentHarmForEdit(EntityDto input)
         {
            var incidentHarm = await _incidentHarmRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentHarmForEditOutput {IncidentHarm = ObjectMapper.Map<CreateOrEditIncidentHarmDto>(incidentHarm)};

		    if (output.IncidentHarm.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentHarm.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentHarmDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentHarms_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentHarmDto input)
         {
            var incidentHarm = ObjectMapper.Map<IncidentHarm>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentHarm.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentHarmRepository.InsertAsync(incidentHarm);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentHarms_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentHarmDto input)
         {
            var incidentHarm = await _incidentHarmRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentHarm);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentHarms_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentHarmRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentHarmsToExcel(GetAllIncidentHarmsForExcelInput input)
         {
			
			var filteredIncidentHarms = _incidentHarmRepository.GetAll()
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinHarmIdFilter != null, e => e.HarmId >= input.MinHarmIdFilter)
						.WhereIf(input.MaxHarmIdFilter != null, e => e.HarmId <= input.MaxHarmIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var query = (from o in filteredIncidentHarms
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentHarmForViewDto() { 
							IncidentHarm = new IncidentHarmDto
							{
                                HarmId = o.HarmId,
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
						 });


            var incidentHarmListDtos = await query.ToListAsync();

            return _incidentHarmsExcelExporter.ExportToFile(incidentHarmListDtos);
         }



		[AbpAuthorize(AppPermissions.Pages_IncidentHarms)]
         public async Task<PagedResultDto<IncidentHarmIncidentLookupTableDto>> GetAllIncidentForLookupTable(GetAllForLookupTableInput input)
         {
             var query = _lookup_incidentRepository.GetAll().WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                   e=> e.IncidentName != null && e.IncidentName.Contains(input.Filter)
                );

            var totalCount = await query.CountAsync();

            var incidentList = await query
                .PageBy(input)
                .ToListAsync();

			var lookupTableDtoList = new List<IncidentHarmIncidentLookupTableDto>();
			foreach(var incident in incidentList){
				lookupTableDtoList.Add(new IncidentHarmIncidentLookupTableDto
				{
					Id = incident.Id,
					DisplayName = incident.IncidentName?.ToString()
				});
			}

            return new PagedResultDto<IncidentHarmIncidentLookupTableDto>(
                totalCount,
                lookupTableDtoList
            );
         }
    }
}