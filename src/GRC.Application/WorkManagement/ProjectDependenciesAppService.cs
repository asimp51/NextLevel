using GRC.WorkManagement;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.WorkManagement.Exporting;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.WorkManagement
{
	[AbpAuthorize(AppPermissions.Pages_ProjectDependencies)]
    public class ProjectDependenciesAppService : GRCAppServiceBase, IProjectDependenciesAppService
    {
		 private readonly IRepository<ProjectDependency> _projectDependencyRepository;
		 private readonly IProjectDependenciesExcelExporter _projectDependenciesExcelExporter;
		 private readonly IRepository<Project,int> _lookup_projectRepository;
		 

		  public ProjectDependenciesAppService(IRepository<ProjectDependency> projectDependencyRepository, IProjectDependenciesExcelExporter projectDependenciesExcelExporter , IRepository<Project, int> lookup_projectRepository) 
		  {
			_projectDependencyRepository = projectDependencyRepository;
			_projectDependenciesExcelExporter = projectDependenciesExcelExporter;
			_lookup_projectRepository = lookup_projectRepository;
		
		  }

		 public async Task<PagedResultDto<GetProjectDependencyForViewDto>> GetAll(GetAllProjectDependenciesInput input)
         {
			
			var filteredProjectDependencies = _projectDependencyRepository.GetAll()
						.Include( e => e.ProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Dependency.Contains(input.Filter))
						.WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
						.WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DependencyFilter),  e => e.Dependency == input.DependencyFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

			var pagedAndFilteredProjectDependencies = filteredProjectDependencies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projectDependencies = from o in pagedAndFilteredProjectDependencies
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetProjectDependencyForViewDto() {
							ProjectDependency = new ProjectDependencyDto
							{
                                Type = o.Type,
                                Dependency = o.Dependency,
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						};

            var totalCount = await filteredProjectDependencies.CountAsync();

            return new PagedResultDto<GetProjectDependencyForViewDto>(
                totalCount,
                await projectDependencies.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectDependencyForViewDto> GetProjectDependencyForView(int id)
         {
            var projectDependency = await _projectDependencyRepository.GetAsync(id);

            var output = new GetProjectDependencyForViewDto { ProjectDependency = ObjectMapper.Map<ProjectDependencyDto>(projectDependency) };

		    if (output.ProjectDependency.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectDependency.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ProjectDependencies_Edit)]
		 public async Task<GetProjectDependencyForEditOutput> GetProjectDependencyForEdit(EntityDto input)
         {
            var projectDependency = await _projectDependencyRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectDependencyForEditOutput {ProjectDependency = ObjectMapper.Map<CreateOrEditProjectDependencyDto>(projectDependency)};

		    if (output.ProjectDependency.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectDependency.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectDependencyDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectDependencies_Create)]
		 protected virtual async Task Create(CreateOrEditProjectDependencyDto input)
         {
            var projectDependency = ObjectMapper.Map<ProjectDependency>(input);

			
			if (AbpSession.TenantId != null)
			{
				projectDependency.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectDependencyRepository.InsertAsync(projectDependency);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectDependencies_Edit)]
		 protected virtual async Task Update(CreateOrEditProjectDependencyDto input)
         {
            var projectDependency = await _projectDependencyRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, projectDependency);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectDependencies_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectDependencyRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProjectDependenciesToExcel(GetAllProjectDependenciesForExcelInput input)
         {
			
			var filteredProjectDependencies = _projectDependencyRepository.GetAll()
						.Include( e => e.ProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Dependency.Contains(input.Filter))
						.WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
						.WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DependencyFilter),  e => e.Dependency == input.DependencyFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

			var query = (from o in filteredProjectDependencies
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetProjectDependencyForViewDto() { 
							ProjectDependency = new ProjectDependencyDto
							{
                                Type = o.Type,
                                Dependency = o.Dependency,
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						 });


            var projectDependencyListDtos = await query.ToListAsync();

            return _projectDependenciesExcelExporter.ExportToFile(projectDependencyListDtos);
         }



		[AbpAuthorize(AppPermissions.Pages_ProjectDependencies)]
         public async Task<PagedResultDto<ProjectDependencyProjectLookupTableDto>> GetAllProjectForLookupTable(GetAllForLookupTableInput input)
         {
             var query = _lookup_projectRepository.GetAll().WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                   e=> e.Name != null && e.Name.Contains(input.Filter)
                );

            var totalCount = await query.CountAsync();

            var projectList = await query
                .PageBy(input)
                .ToListAsync();

			var lookupTableDtoList = new List<ProjectDependencyProjectLookupTableDto>();
			foreach(var project in projectList){
				lookupTableDtoList.Add(new ProjectDependencyProjectLookupTableDto
				{
					Id = project.Id,
					DisplayName = project.Name?.ToString()
				});
			}

            return new PagedResultDto<ProjectDependencyProjectLookupTableDto>(
                totalCount,
                lookupTableDtoList
            );
         }
    }
}