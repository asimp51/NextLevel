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
	[AbpAuthorize(AppPermissions.Pages_IncidentUnsafeWorkplaces)]
    public class IncidentUnsafeWorkplacesAppService : GRCAppServiceBase, IIncidentUnsafeWorkplacesAppService
    {
		 private readonly IRepository<IncidentUnsafeWorkplace> _incidentUnsafeWorkplaceRepository;
		 private readonly IIncidentUnsafeWorkplacesExcelExporter _incidentUnsafeWorkplacesExcelExporter;
		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		 private readonly IRepository<IncidentUnsafeCondition,int> _lookup_incidentUnsafeConditionRepository;
		 

		  public IncidentUnsafeWorkplacesAppService(IRepository<IncidentUnsafeWorkplace> incidentUnsafeWorkplaceRepository, IIncidentUnsafeWorkplacesExcelExporter incidentUnsafeWorkplacesExcelExporter , IRepository<Incident, int> lookup_incidentRepository, IRepository<IncidentUnsafeCondition, int> lookup_incidentUnsafeConditionRepository) 
		  {
			_incidentUnsafeWorkplaceRepository = incidentUnsafeWorkplaceRepository;
			_incidentUnsafeWorkplacesExcelExporter = incidentUnsafeWorkplacesExcelExporter;
			_lookup_incidentRepository = lookup_incidentRepository;
		_lookup_incidentUnsafeConditionRepository = lookup_incidentUnsafeConditionRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentUnsafeWorkplaceForViewDto>> GetAll(GetAllIncidentUnsafeWorkplacesInput input)
         {
			
			var filteredIncidentUnsafeWorkplaces = _incidentUnsafeWorkplaceRepository.GetAll()
						.Include( e => e.IncidentFk)
						.Include( e => e.IncidentUnsafeConditionFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafeConditionNameFilter), e => e.IncidentUnsafeConditionFk != null && e.IncidentUnsafeConditionFk.Name == input.IncidentUnsafeConditionNameFilter);

			var pagedAndFilteredIncidentUnsafeWorkplaces = filteredIncidentUnsafeWorkplaces
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentUnsafeWorkplaces = from o in pagedAndFilteredIncidentUnsafeWorkplaces
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentUnsafeConditionRepository.GetAll() on o.IncidentUnsafeConditionId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentUnsafeWorkplaceForViewDto() {
							IncidentUnsafeWorkplace = new IncidentUnsafeWorkplaceDto
							{
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString(),
                         	IncidentUnsafeConditionName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredIncidentUnsafeWorkplaces.CountAsync();

            return new PagedResultDto<GetIncidentUnsafeWorkplaceForViewDto>(
                totalCount,
                await incidentUnsafeWorkplaces.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentUnsafeWorkplaceForViewDto> GetIncidentUnsafeWorkplaceForView(int id)
         {
            var incidentUnsafeWorkplace = await _incidentUnsafeWorkplaceRepository.GetAsync(id);

            var output = new GetIncidentUnsafeWorkplaceForViewDto { IncidentUnsafeWorkplace = ObjectMapper.Map<IncidentUnsafeWorkplaceDto>(incidentUnsafeWorkplace) };

		    if (output.IncidentUnsafeWorkplace.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentUnsafeWorkplace.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }

		    if (output.IncidentUnsafeWorkplace.IncidentUnsafeConditionId != null)
            {
                var _lookupIncidentUnsafeCondition = await _lookup_incidentUnsafeConditionRepository.FirstOrDefaultAsync((int)output.IncidentUnsafeWorkplace.IncidentUnsafeConditionId);
                output.IncidentUnsafeConditionName = _lookupIncidentUnsafeCondition?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafeWorkplaces_Edit)]
		 public async Task<GetIncidentUnsafeWorkplaceForEditOutput> GetIncidentUnsafeWorkplaceForEdit(EntityDto input)
         {
            var incidentUnsafeWorkplace = await _incidentUnsafeWorkplaceRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentUnsafeWorkplaceForEditOutput {IncidentUnsafeWorkplace = ObjectMapper.Map<CreateOrEditIncidentUnsafeWorkplaceDto>(incidentUnsafeWorkplace)};

		    if (output.IncidentUnsafeWorkplace.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentUnsafeWorkplace.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }

		    if (output.IncidentUnsafeWorkplace.IncidentUnsafeConditionId != null)
            {
                var _lookupIncidentUnsafeCondition = await _lookup_incidentUnsafeConditionRepository.FirstOrDefaultAsync((int)output.IncidentUnsafeWorkplace.IncidentUnsafeConditionId);
                output.IncidentUnsafeConditionName = _lookupIncidentUnsafeCondition?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentUnsafeWorkplaceDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafeWorkplaces_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentUnsafeWorkplaceDto input)
         {
            var incidentUnsafeWorkplace = ObjectMapper.Map<IncidentUnsafeWorkplace>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentUnsafeWorkplace.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentUnsafeWorkplaceRepository.InsertAsync(incidentUnsafeWorkplace);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafeWorkplaces_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentUnsafeWorkplaceDto input)
         {
            var incidentUnsafeWorkplace = await _incidentUnsafeWorkplaceRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentUnsafeWorkplace);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafeWorkplaces_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentUnsafeWorkplaceRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentUnsafeWorkplacesToExcel(GetAllIncidentUnsafeWorkplacesForExcelInput input)
         {
			
			var filteredIncidentUnsafeWorkplaces = _incidentUnsafeWorkplaceRepository.GetAll()
						.Include( e => e.IncidentFk)
						.Include( e => e.IncidentUnsafeConditionFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafeConditionNameFilter), e => e.IncidentUnsafeConditionFk != null && e.IncidentUnsafeConditionFk.Name == input.IncidentUnsafeConditionNameFilter);

			var query = (from o in filteredIncidentUnsafeWorkplaces
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentUnsafeConditionRepository.GetAll() on o.IncidentUnsafeConditionId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentUnsafeWorkplaceForViewDto() { 
							IncidentUnsafeWorkplace = new IncidentUnsafeWorkplaceDto
							{
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString(),
                         	IncidentUnsafeConditionName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var incidentUnsafeWorkplaceListDtos = await query.ToListAsync();

            return _incidentUnsafeWorkplacesExcelExporter.ExportToFile(incidentUnsafeWorkplaceListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentUnsafeWorkplaces)]
			public async Task<List<IncidentUnsafeWorkplaceIncidentLookupTableDto>> GetAllIncidentForTableDropdown()
			{
				return await _lookup_incidentRepository.GetAll()
					.Select(incident => new IncidentUnsafeWorkplaceIncidentLookupTableDto
					{
						Id = incident.Id,
						DisplayName = incident == null || incident.IncidentName == null ? "" : incident.IncidentName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentUnsafeWorkplaces)]
			public async Task<List<IncidentUnsafeWorkplaceIncidentUnsafeConditionLookupTableDto>> GetAllIncidentUnsafeConditionForTableDropdown()
			{
				return await _lookup_incidentUnsafeConditionRepository.GetAll()
					.Select(incidentUnsafeCondition => new IncidentUnsafeWorkplaceIncidentUnsafeConditionLookupTableDto
					{
						Id = incidentUnsafeCondition.Id,
						DisplayName = incidentUnsafeCondition == null || incidentUnsafeCondition.Name == null ? "" : incidentUnsafeCondition.Name.ToString()
					}).ToListAsync();
			}
							
    }
}