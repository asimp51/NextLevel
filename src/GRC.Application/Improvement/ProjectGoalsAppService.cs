using GRC.Improvement;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Improvement.Exporting;
using GRC.Improvement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Improvement
{
	[AbpAuthorize(AppPermissions.Pages_ProjectGoals)]
    public class ProjectGoalsAppService : GRCAppServiceBase, IProjectGoalsAppService
    {
		 private readonly IRepository<ProjectGoal> _projectGoalRepository;
		 private readonly IProjectGoalsExcelExporter _projectGoalsExcelExporter;
		 private readonly IRepository<ImprovementProject,int> _lookup_improvementProjectRepository;
		 

		  public ProjectGoalsAppService(IRepository<ProjectGoal> projectGoalRepository, IProjectGoalsExcelExporter projectGoalsExcelExporter , IRepository<ImprovementProject, int> lookup_improvementProjectRepository) 
		  {
			_projectGoalRepository = projectGoalRepository;
			_projectGoalsExcelExporter = projectGoalsExcelExporter;
			_lookup_improvementProjectRepository = lookup_improvementProjectRepository;
		
		  }

		 public async Task<PagedResultDto<GetProjectGoalForViewDto>> GetAll(GetAllProjectGoalsInput input)
         {
			
			var filteredProjectGoals = _projectGoalRepository.GetAll()
						.Include( e => e.ImprovementProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ImprovementProjectTitleFilter), e => e.ImprovementProjectFk != null && e.ImprovementProjectFk.Title == input.ImprovementProjectTitleFilter);

			var pagedAndFilteredProjectGoals = filteredProjectGoals
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projectGoals = from o in pagedAndFilteredProjectGoals
                         join o1 in _lookup_improvementProjectRepository.GetAll() on o.ImprovementProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetProjectGoalForViewDto() {
							ProjectGoal = new ProjectGoalDto
							{
                                Name = o.Name,
                                Id = o.Id
							},
                         	ImprovementProjectTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
						};

            var totalCount = await filteredProjectGoals.CountAsync();

            return new PagedResultDto<GetProjectGoalForViewDto>(
                totalCount,
                await projectGoals.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectGoalForViewDto> GetProjectGoalForView(int id)
         {
            var projectGoal = await _projectGoalRepository.GetAsync(id);

            var output = new GetProjectGoalForViewDto { ProjectGoal = ObjectMapper.Map<ProjectGoalDto>(projectGoal) };

		    if (output.ProjectGoal.ImprovementProjectId != null)
            {
                var _lookupImprovementProject = await _lookup_improvementProjectRepository.FirstOrDefaultAsync((int)output.ProjectGoal.ImprovementProjectId);
                output.ImprovementProjectTitle = _lookupImprovementProject?.Title?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ProjectGoals_Edit)]
		 public async Task<GetProjectGoalForEditOutput> GetProjectGoalForEdit(EntityDto input)
         {
            var projectGoal = await _projectGoalRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectGoalForEditOutput {ProjectGoal = ObjectMapper.Map<CreateOrEditProjectGoalDto>(projectGoal)};

		    if (output.ProjectGoal.ImprovementProjectId != null)
            {
                var _lookupImprovementProject = await _lookup_improvementProjectRepository.FirstOrDefaultAsync((int)output.ProjectGoal.ImprovementProjectId);
                output.ImprovementProjectTitle = _lookupImprovementProject?.Title?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectGoalDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectGoals_Create)]
		 protected virtual async Task Create(CreateOrEditProjectGoalDto input)
         {
            var projectGoal = ObjectMapper.Map<ProjectGoal>(input);

			
			if (AbpSession.TenantId != null)
			{
				projectGoal.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectGoalRepository.InsertAsync(projectGoal);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectGoals_Edit)]
		 protected virtual async Task Update(CreateOrEditProjectGoalDto input)
         {
            var projectGoal = await _projectGoalRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, projectGoal);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectGoals_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectGoalRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProjectGoalsToExcel(GetAllProjectGoalsForExcelInput input)
         {
			
			var filteredProjectGoals = _projectGoalRepository.GetAll()
						.Include( e => e.ImprovementProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ImprovementProjectTitleFilter), e => e.ImprovementProjectFk != null && e.ImprovementProjectFk.Title == input.ImprovementProjectTitleFilter);

			var query = (from o in filteredProjectGoals
                         join o1 in _lookup_improvementProjectRepository.GetAll() on o.ImprovementProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetProjectGoalForViewDto() { 
							ProjectGoal = new ProjectGoalDto
							{
                                Name = o.Name,
                                Id = o.Id
							},
                         	ImprovementProjectTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
						 });


            var projectGoalListDtos = await query.ToListAsync();

            return _projectGoalsExcelExporter.ExportToFile(projectGoalListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_ProjectGoals)]
			public async Task<List<ProjectGoalImprovementProjectLookupTableDto>> GetAllImprovementProjectForTableDropdown()
			{
				return await _lookup_improvementProjectRepository.GetAll()
					.Select(improvementProject => new ProjectGoalImprovementProjectLookupTableDto
					{
						Id = improvementProject.Id,
						DisplayName = improvementProject == null || improvementProject.Title == null ? "" : improvementProject.Title.ToString()
					}).ToListAsync();
			}
							
    }
}