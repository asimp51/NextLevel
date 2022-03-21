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
	[AbpAuthorize(AppPermissions.Pages_LinkedCorporateObjectives)]
    public class LinkedCorporateObjectivesAppService : GRCAppServiceBase, ILinkedCorporateObjectivesAppService
    {
		 private readonly IRepository<LinkedCorporateObjective> _linkedCorporateObjectiveRepository;
		 private readonly ILinkedCorporateObjectivesExcelExporter _linkedCorporateObjectivesExcelExporter;
		 private readonly IRepository<Objective,int> _lookup_objectiveRepository;
		 private readonly IRepository<CorporateObjective,int> _lookup_corporateObjectiveRepository;
		 

		  public LinkedCorporateObjectivesAppService(IRepository<LinkedCorporateObjective> linkedCorporateObjectiveRepository, ILinkedCorporateObjectivesExcelExporter linkedCorporateObjectivesExcelExporter , IRepository<Objective, int> lookup_objectiveRepository, IRepository<CorporateObjective, int> lookup_corporateObjectiveRepository) 
		  {
			_linkedCorporateObjectiveRepository = linkedCorporateObjectiveRepository;
			_linkedCorporateObjectivesExcelExporter = linkedCorporateObjectivesExcelExporter;
			_lookup_objectiveRepository = lookup_objectiveRepository;
		_lookup_corporateObjectiveRepository = lookup_corporateObjectiveRepository;
		
		  }

		 public async Task<PagedResultDto<GetLinkedCorporateObjectiveForViewDto>> GetAll(GetAllLinkedCorporateObjectivesInput input)
         {
			
			var filteredLinkedCorporateObjectives = _linkedCorporateObjectiveRepository.GetAll()
						.Include( e => e.ObjectiveFk)
						.Include( e => e.CorporateObjectiveFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveDescriptionFilter), e => e.ObjectiveFk != null && e.ObjectiveFk.Description == input.ObjectiveDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorporateObjectiveObjectiveFilter), e => e.CorporateObjectiveFk != null && e.CorporateObjectiveFk.Objective == input.CorporateObjectiveObjectiveFilter);

			var pagedAndFilteredLinkedCorporateObjectives = filteredLinkedCorporateObjectives
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var linkedCorporateObjectives = from o in pagedAndFilteredLinkedCorporateObjectives
                         join o1 in _lookup_objectiveRepository.GetAll() on o.ObjectiveId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_corporateObjectiveRepository.GetAll() on o.CorporateObjectiveId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetLinkedCorporateObjectiveForViewDto() {
							LinkedCorporateObjective = new LinkedCorporateObjectiveDto
							{
                                Id = o.Id
							},
                         	ObjectiveDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
                         	CorporateObjectiveObjective = s2 == null || s2.Objective == null ? "" : s2.Objective.ToString()
						};

            var totalCount = await filteredLinkedCorporateObjectives.CountAsync();

            return new PagedResultDto<GetLinkedCorporateObjectiveForViewDto>(
                totalCount,
                await linkedCorporateObjectives.ToListAsync()
            );
         }
		 
		 public async Task<GetLinkedCorporateObjectiveForViewDto> GetLinkedCorporateObjectiveForView(int id)
         {
            var linkedCorporateObjective = await _linkedCorporateObjectiveRepository.GetAsync(id);

            var output = new GetLinkedCorporateObjectiveForViewDto { LinkedCorporateObjective = ObjectMapper.Map<LinkedCorporateObjectiveDto>(linkedCorporateObjective) };

		    if (output.LinkedCorporateObjective.ObjectiveId != null)
            {
                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.LinkedCorporateObjective.ObjectiveId);
                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
            }

		    if (output.LinkedCorporateObjective.CorporateObjectiveId != null)
            {
                var _lookupCorporateObjective = await _lookup_corporateObjectiveRepository.FirstOrDefaultAsync((int)output.LinkedCorporateObjective.CorporateObjectiveId);
                output.CorporateObjectiveObjective = _lookupCorporateObjective?.Objective?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_LinkedCorporateObjectives_Edit)]
		 public async Task<GetLinkedCorporateObjectiveForEditOutput> GetLinkedCorporateObjectiveForEdit(EntityDto input)
         {
            var linkedCorporateObjective = await _linkedCorporateObjectiveRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetLinkedCorporateObjectiveForEditOutput {LinkedCorporateObjective = ObjectMapper.Map<CreateOrEditLinkedCorporateObjectiveDto>(linkedCorporateObjective)};

		    if (output.LinkedCorporateObjective.ObjectiveId != null)
            {
                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.LinkedCorporateObjective.ObjectiveId);
                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
            }

		    if (output.LinkedCorporateObjective.CorporateObjectiveId != null)
            {
                var _lookupCorporateObjective = await _lookup_corporateObjectiveRepository.FirstOrDefaultAsync((int)output.LinkedCorporateObjective.CorporateObjectiveId);
                output.CorporateObjectiveObjective = _lookupCorporateObjective?.Objective?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLinkedCorporateObjectiveDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_LinkedCorporateObjectives_Create)]
		 protected virtual async Task Create(CreateOrEditLinkedCorporateObjectiveDto input)
         {
            var linkedCorporateObjective = ObjectMapper.Map<LinkedCorporateObjective>(input);

			
			if (AbpSession.TenantId != null)
			{
				linkedCorporateObjective.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _linkedCorporateObjectiveRepository.InsertAsync(linkedCorporateObjective);
         }

		 [AbpAuthorize(AppPermissions.Pages_LinkedCorporateObjectives_Edit)]
		 protected virtual async Task Update(CreateOrEditLinkedCorporateObjectiveDto input)
         {
            var linkedCorporateObjective = await _linkedCorporateObjectiveRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, linkedCorporateObjective);
         }

		 [AbpAuthorize(AppPermissions.Pages_LinkedCorporateObjectives_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _linkedCorporateObjectiveRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLinkedCorporateObjectivesToExcel(GetAllLinkedCorporateObjectivesForExcelInput input)
         {
			
			var filteredLinkedCorporateObjectives = _linkedCorporateObjectiveRepository.GetAll()
						.Include( e => e.ObjectiveFk)
						.Include( e => e.CorporateObjectiveFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveDescriptionFilter), e => e.ObjectiveFk != null && e.ObjectiveFk.Description == input.ObjectiveDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorporateObjectiveObjectiveFilter), e => e.CorporateObjectiveFk != null && e.CorporateObjectiveFk.Objective == input.CorporateObjectiveObjectiveFilter);

			var query = (from o in filteredLinkedCorporateObjectives
                         join o1 in _lookup_objectiveRepository.GetAll() on o.ObjectiveId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_corporateObjectiveRepository.GetAll() on o.CorporateObjectiveId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetLinkedCorporateObjectiveForViewDto() { 
							LinkedCorporateObjective = new LinkedCorporateObjectiveDto
							{
                                Id = o.Id
							},
                         	ObjectiveDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
                         	CorporateObjectiveObjective = s2 == null || s2.Objective == null ? "" : s2.Objective.ToString()
						 });


            var linkedCorporateObjectiveListDtos = await query.ToListAsync();

            return _linkedCorporateObjectivesExcelExporter.ExportToFile(linkedCorporateObjectiveListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_LinkedCorporateObjectives)]
			public async Task<List<LinkedCorporateObjectiveObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown()
			{
				return await _lookup_objectiveRepository.GetAll()
					.Select(objective => new LinkedCorporateObjectiveObjectiveLookupTableDto
					{
						Id = objective.Id,
						DisplayName = objective == null || objective.Description == null ? "" : objective.Description.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_LinkedCorporateObjectives)]
			public async Task<List<LinkedCorporateObjectiveCorporateObjectiveLookupTableDto>> GetAllCorporateObjectiveForTableDropdown()
			{
				return await _lookup_corporateObjectiveRepository.GetAll()
					.Select(corporateObjective => new LinkedCorporateObjectiveCorporateObjectiveLookupTableDto
					{
						Id = corporateObjective.Id,
						DisplayName = corporateObjective == null || corporateObjective.Objective == null ? "" : corporateObjective.Objective.ToString()
					}).ToListAsync();
			}
							
    }
}