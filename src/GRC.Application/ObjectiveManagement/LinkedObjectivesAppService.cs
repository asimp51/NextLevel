using GRC.ObjectiveManagement;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.ObjectiveManagement.Exporting;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.ObjectiveManagement
{
	[AbpAuthorize(AppPermissions.Pages_LinkedObjectives)]
    public class LinkedObjectivesAppService : GRCAppServiceBase, ILinkedObjectivesAppService
    {
		 private readonly IRepository<LinkedObjective> _linkedObjectiveRepository;
		 private readonly ILinkedObjectivesExcelExporter _linkedObjectivesExcelExporter;
		 private readonly IRepository<Objective,int> _lookup_objectiveRepository;
		 

		  public LinkedObjectivesAppService(IRepository<LinkedObjective> linkedObjectiveRepository, ILinkedObjectivesExcelExporter linkedObjectivesExcelExporter , IRepository<Objective, int> lookup_objectiveRepository) 
		  {
			_linkedObjectiveRepository = linkedObjectiveRepository;
			_linkedObjectivesExcelExporter = linkedObjectivesExcelExporter;
			_lookup_objectiveRepository = lookup_objectiveRepository;
		
		  }

		 public async Task<PagedResultDto<GetLinkedObjectiveForViewDto>> GetAll(GetAllLinkedObjectivesInput input)
         {
			
			var filteredLinkedObjectives = _linkedObjectiveRepository.GetAll()
						.Include( e => e.ObjectiveFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinLinkedObjectiveIdFilter != null, e => e.LinkedObjectiveId >= input.MinLinkedObjectiveIdFilter)
						.WhereIf(input.MaxLinkedObjectiveIdFilter != null, e => e.LinkedObjectiveId <= input.MaxLinkedObjectiveIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveDescriptionFilter), e => e.ObjectiveFk != null && e.ObjectiveFk.Description == input.ObjectiveDescriptionFilter);

			var pagedAndFilteredLinkedObjectives = filteredLinkedObjectives
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var linkedObjectives = from o in pagedAndFilteredLinkedObjectives
                         join o1 in _lookup_objectiveRepository.GetAll() on o.ObjectiveId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetLinkedObjectiveForViewDto() {
							LinkedObjective = new LinkedObjectiveDto
							{
                                LinkedObjectiveId = o.LinkedObjectiveId,
                                Id = o.Id
							},
                         	ObjectiveDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
						};

            var totalCount = await filteredLinkedObjectives.CountAsync();

            return new PagedResultDto<GetLinkedObjectiveForViewDto>(
                totalCount,
                await linkedObjectives.ToListAsync()
            );
         }
		 
		 public async Task<GetLinkedObjectiveForViewDto> GetLinkedObjectiveForView(int id)
         {
            var linkedObjective = await _linkedObjectiveRepository.GetAsync(id);

            var output = new GetLinkedObjectiveForViewDto { LinkedObjective = ObjectMapper.Map<LinkedObjectiveDto>(linkedObjective) };

		    if (output.LinkedObjective.ObjectiveId != null)
            {
                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.LinkedObjective.ObjectiveId);
                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_LinkedObjectives_Edit)]
		 public async Task<GetLinkedObjectiveForEditOutput> GetLinkedObjectiveForEdit(EntityDto input)
         {
            var linkedObjective = await _linkedObjectiveRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetLinkedObjectiveForEditOutput {LinkedObjective = ObjectMapper.Map<CreateOrEditLinkedObjectiveDto>(linkedObjective)};

		    if (output.LinkedObjective.ObjectiveId != null)
            {
                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.LinkedObjective.ObjectiveId);
                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLinkedObjectiveDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_LinkedObjectives_Create)]
		 protected virtual async Task Create(CreateOrEditLinkedObjectiveDto input)
         {
            var linkedObjective = ObjectMapper.Map<LinkedObjective>(input);

			
			if (AbpSession.TenantId != null)
			{
				linkedObjective.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _linkedObjectiveRepository.InsertAsync(linkedObjective);
         }

		 [AbpAuthorize(AppPermissions.Pages_LinkedObjectives_Edit)]
		 protected virtual async Task Update(CreateOrEditLinkedObjectiveDto input)
         {
            var linkedObjective = await _linkedObjectiveRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, linkedObjective);
         }

		 [AbpAuthorize(AppPermissions.Pages_LinkedObjectives_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _linkedObjectiveRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLinkedObjectivesToExcel(GetAllLinkedObjectivesForExcelInput input)
         {
			
			var filteredLinkedObjectives = _linkedObjectiveRepository.GetAll()
						.Include( e => e.ObjectiveFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinLinkedObjectiveIdFilter != null, e => e.LinkedObjectiveId >= input.MinLinkedObjectiveIdFilter)
						.WhereIf(input.MaxLinkedObjectiveIdFilter != null, e => e.LinkedObjectiveId <= input.MaxLinkedObjectiveIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveDescriptionFilter), e => e.ObjectiveFk != null && e.ObjectiveFk.Description == input.ObjectiveDescriptionFilter);

			var query = (from o in filteredLinkedObjectives
                         join o1 in _lookup_objectiveRepository.GetAll() on o.ObjectiveId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetLinkedObjectiveForViewDto() { 
							LinkedObjective = new LinkedObjectiveDto
							{
                                LinkedObjectiveId = o.LinkedObjectiveId,
                                Id = o.Id
							},
                         	ObjectiveDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
						 });


            var linkedObjectiveListDtos = await query.ToListAsync();

            return _linkedObjectivesExcelExporter.ExportToFile(linkedObjectiveListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_LinkedObjectives)]
			public async Task<List<LinkedObjectiveObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown()
			{
				return await _lookup_objectiveRepository.GetAll()
					.Select(objective => new LinkedObjectiveObjectiveLookupTableDto
					{
						Id = objective.Id,
						DisplayName = objective == null || objective.Description == null ? "" : objective.Description.ToString()
					}).ToListAsync();
			}
							
    }
}