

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
	[AbpAuthorize(AppPermissions.Pages_Objectives)]
    public class ObjectivesAppService : GRCAppServiceBase, IObjectivesAppService
    {
		 private readonly IRepository<Objective> _objectiveRepository;
		 private readonly IObjectivesExcelExporter _objectivesExcelExporter;
		 

		  public ObjectivesAppService(IRepository<Objective> objectiveRepository, IObjectivesExcelExporter objectivesExcelExporter ) 
		  {
			_objectiveRepository = objectiveRepository;
			_objectivesExcelExporter = objectivesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetObjectiveForViewDto>> GetAll(GetAllObjectivesInput input)
         {
			
			var filteredObjectives = _objectiveRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(input.MinObjectiveLevelIdFilter != null, e => e.ObjectiveLevelId >= input.MinObjectiveLevelIdFilter)
						.WhereIf(input.MaxObjectiveLevelIdFilter != null, e => e.ObjectiveLevelId <= input.MaxObjectiveLevelIdFilter)
						.WhereIf(input.MinDepartmentIdFilter != null, e => e.DepartmentId >= input.MinDepartmentIdFilter)
						.WhereIf(input.MaxDepartmentIdFilter != null, e => e.DepartmentId <= input.MaxDepartmentIdFilter)
						.WhereIf(input.MinProcessIdFilter != null, e => e.ProcessId >= input.MinProcessIdFilter)
						.WhereIf(input.MaxProcessIdFilter != null, e => e.ProcessId <= input.MaxProcessIdFilter)
						.WhereIf(input.MinResponsibilityFilter != null, e => e.Responsibility >= input.MinResponsibilityFilter)
						.WhereIf(input.MaxResponsibilityFilter != null, e => e.Responsibility <= input.MaxResponsibilityFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinMonitoringIdFilter != null, e => e.MonitoringId >= input.MinMonitoringIdFilter)
						.WhereIf(input.MaxMonitoringIdFilter != null, e => e.MonitoringId <= input.MaxMonitoringIdFilter);

			var pagedAndFilteredObjectives = filteredObjectives
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var objectives = from o in pagedAndFilteredObjectives
                         select new GetObjectiveForViewDto() {
							Objective = new ObjectiveDto
							{
                                ObjectiveLevelId = o.ObjectiveLevelId,
                                DepartmentId = o.DepartmentId,
                                ProcessId = o.ProcessId,
                                Responsibility = o.Responsibility,
                                Description = o.Description,
                                MonitoringId = o.MonitoringId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredObjectives.CountAsync();

            return new PagedResultDto<GetObjectiveForViewDto>(
                totalCount,
                await objectives.ToListAsync()
            );
         }
		 
		 public async Task<GetObjectiveForViewDto> GetObjectiveForView(int id)
         {
            var objective = await _objectiveRepository.GetAsync(id);

            var output = new GetObjectiveForViewDto { Objective = ObjectMapper.Map<ObjectiveDto>(objective) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Objectives_Edit)]
		 public async Task<GetObjectiveForEditOutput> GetObjectiveForEdit(EntityDto input)
         {
            var objective = await _objectiveRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetObjectiveForEditOutput {Objective = ObjectMapper.Map<CreateOrEditObjectiveDto>(objective)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditObjectiveDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Objectives_Create)]
		 protected virtual async Task Create(CreateOrEditObjectiveDto input)
         {
            var objective = ObjectMapper.Map<Objective>(input);

			
			if (AbpSession.TenantId != null)
			{
				objective.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _objectiveRepository.InsertAsync(objective);
         }

		 [AbpAuthorize(AppPermissions.Pages_Objectives_Edit)]
		 protected virtual async Task Update(CreateOrEditObjectiveDto input)
         {
            var objective = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, objective);
         }

		 [AbpAuthorize(AppPermissions.Pages_Objectives_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _objectiveRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetObjectivesToExcel(GetAllObjectivesForExcelInput input)
         {
			
			var filteredObjectives = _objectiveRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(input.MinObjectiveLevelIdFilter != null, e => e.ObjectiveLevelId >= input.MinObjectiveLevelIdFilter)
						.WhereIf(input.MaxObjectiveLevelIdFilter != null, e => e.ObjectiveLevelId <= input.MaxObjectiveLevelIdFilter)
						.WhereIf(input.MinDepartmentIdFilter != null, e => e.DepartmentId >= input.MinDepartmentIdFilter)
						.WhereIf(input.MaxDepartmentIdFilter != null, e => e.DepartmentId <= input.MaxDepartmentIdFilter)
						.WhereIf(input.MinProcessIdFilter != null, e => e.ProcessId >= input.MinProcessIdFilter)
						.WhereIf(input.MaxProcessIdFilter != null, e => e.ProcessId <= input.MaxProcessIdFilter)
						.WhereIf(input.MinResponsibilityFilter != null, e => e.Responsibility >= input.MinResponsibilityFilter)
						.WhereIf(input.MaxResponsibilityFilter != null, e => e.Responsibility <= input.MaxResponsibilityFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinMonitoringIdFilter != null, e => e.MonitoringId >= input.MinMonitoringIdFilter)
						.WhereIf(input.MaxMonitoringIdFilter != null, e => e.MonitoringId <= input.MaxMonitoringIdFilter);

			var query = (from o in filteredObjectives
                         select new GetObjectiveForViewDto() { 
							Objective = new ObjectiveDto
							{
                                ObjectiveLevelId = o.ObjectiveLevelId,
                                DepartmentId = o.DepartmentId,
                                ProcessId = o.ProcessId,
                                Responsibility = o.Responsibility,
                                Description = o.Description,
                                MonitoringId = o.MonitoringId,
                                Id = o.Id
							}
						 });


            var objectiveListDtos = await query.ToListAsync();

            return _objectivesExcelExporter.ExportToFile(objectiveListDtos);
         }


    }
}