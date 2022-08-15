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
	[AbpAuthorize(AppPermissions.Pages_SuggestedChanges)]
    public class SuggestedChangesAppService : GRCAppServiceBase, ISuggestedChangesAppService
    {
		 private readonly IRepository<SuggestedChange> _suggestedChangeRepository;
		 private readonly ISuggestedChangesExcelExporter _suggestedChangesExcelExporter;
		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		 

		  public SuggestedChangesAppService(IRepository<SuggestedChange> suggestedChangeRepository, ISuggestedChangesExcelExporter suggestedChangesExcelExporter , IRepository<Incident, int> lookup_incidentRepository) 
		  {
			_suggestedChangeRepository = suggestedChangeRepository;
			_suggestedChangesExcelExporter = suggestedChangesExcelExporter;
			_lookup_incidentRepository = lookup_incidentRepository;
		
		  }

		 public async Task<PagedResultDto<GetSuggestedChangeForViewDto>> GetAll(GetAllSuggestedChangesInput input)
         {
			
			var filteredSuggestedChanges = _suggestedChangeRepository.GetAll()
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var pagedAndFilteredSuggestedChanges = filteredSuggestedChanges
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var suggestedChanges = from o in pagedAndFilteredSuggestedChanges
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetSuggestedChangeForViewDto() {
							SuggestedChange = new SuggestedChangeDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
						};

            var totalCount = await filteredSuggestedChanges.CountAsync();

            return new PagedResultDto<GetSuggestedChangeForViewDto>(
                totalCount,
                await suggestedChanges.ToListAsync()
            );
         }
		 
		 public async Task<GetSuggestedChangeForViewDto> GetSuggestedChangeForView(int id)
         {
            var suggestedChange = await _suggestedChangeRepository.GetAsync(id);

            var output = new GetSuggestedChangeForViewDto { SuggestedChange = ObjectMapper.Map<SuggestedChangeDto>(suggestedChange) };

		    if (output.SuggestedChange.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.SuggestedChange.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_SuggestedChanges_Edit)]
		 public async Task<GetSuggestedChangeForEditOutput> GetSuggestedChangeForEdit(EntityDto input)
         {
            var suggestedChange = await _suggestedChangeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetSuggestedChangeForEditOutput {SuggestedChange = ObjectMapper.Map<CreateOrEditSuggestedChangeDto>(suggestedChange)};

		    if (output.SuggestedChange.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.SuggestedChange.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditSuggestedChangeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_SuggestedChanges_Create)]
		 protected virtual async Task Create(CreateOrEditSuggestedChangeDto input)
         {
            var suggestedChange = ObjectMapper.Map<SuggestedChange>(input);

			
			if (AbpSession.TenantId != null)
			{
				suggestedChange.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _suggestedChangeRepository.InsertAsync(suggestedChange);
         }

		 [AbpAuthorize(AppPermissions.Pages_SuggestedChanges_Edit)]
		 protected virtual async Task Update(CreateOrEditSuggestedChangeDto input)
         {
            var suggestedChange = await _suggestedChangeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, suggestedChange);
         }

		 [AbpAuthorize(AppPermissions.Pages_SuggestedChanges_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _suggestedChangeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetSuggestedChangesToExcel(GetAllSuggestedChangesForExcelInput input)
         {
			
			var filteredSuggestedChanges = _suggestedChangeRepository.GetAll()
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var query = (from o in filteredSuggestedChanges
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetSuggestedChangeForViewDto() { 
							SuggestedChange = new SuggestedChangeDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
						 });


            var suggestedChangeListDtos = await query.ToListAsync();

            return _suggestedChangesExcelExporter.ExportToFile(suggestedChangeListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_SuggestedChanges)]
			public async Task<List<SuggestedChangeIncidentLookupTableDto>> GetAllIncidentForTableDropdown()
			{
				return await _lookup_incidentRepository.GetAll()
					.Select(incident => new SuggestedChangeIncidentLookupTableDto
					{
						Id = incident.Id,
						DisplayName = incident == null || incident.IncidentName == null ? "" : incident.IncidentName.ToString()
					}).ToListAsync();
			}
							
    }
}