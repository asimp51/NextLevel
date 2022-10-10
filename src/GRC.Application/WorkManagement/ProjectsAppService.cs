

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
	[AbpAuthorize(AppPermissions.Pages_Projects)]
    public class ProjectsAppService : GRCAppServiceBase, IProjectsAppService
    {
		 private readonly IRepository<Project> _projectRepository;
		 private readonly IProjectsExcelExporter _projectsExcelExporter;
		 

		  public ProjectsAppService(IRepository<Project> projectRepository, IProjectsExcelExporter projectsExcelExporter ) 
		  {
			_projectRepository = projectRepository;
			_projectsExcelExporter = projectsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetProjectForViewDto>> GetAll(GetAllProjectsInput input)
         {
			
			var filteredProjects = _projectRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Icon.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinAccessTypeFilter != null, e => e.AccessType >= input.MinAccessTypeFilter)
						.WhereIf(input.MaxAccessTypeFilter != null, e => e.AccessType <= input.MaxAccessTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter),  e => e.Icon == input.IconFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(input.MinStartdateFilter != null, e => e.Startdate >= input.MinStartdateFilter)
						.WhereIf(input.MaxStartdateFilter != null, e => e.Startdate <= input.MaxStartdateFilter)
						.WhereIf(input.MinEnddateFilter != null, e => e.Enddate >= input.MinEnddateFilter)
						.WhereIf(input.MaxEnddateFilter != null, e => e.Enddate <= input.MaxEnddateFilter);

			var pagedAndFilteredProjects = filteredProjects
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projects = from o in pagedAndFilteredProjects
                         select new GetProjectForViewDto() {
							Project = new ProjectDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                AccessType = o.AccessType,
                                Icon = o.Icon,
                                Color = o.Color,
                                Startdate = o.Startdate,
                                Enddate = o.Enddate,
                                Id = o.Id
							}
						};

            var totalCount = await filteredProjects.CountAsync();

            return new PagedResultDto<GetProjectForViewDto>(
                totalCount,
                await projects.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectForViewDto> GetProjectForView(int id)
         {
            var project = await _projectRepository.GetAsync(id);

            var output = new GetProjectForViewDto { Project = ObjectMapper.Map<ProjectDto>(project) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Projects_Edit)]
		 public async Task<GetProjectForEditOutput> GetProjectForEdit(EntityDto input)
         {
            var project = await _projectRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectForEditOutput {Project = ObjectMapper.Map<CreateOrEditProjectDto>(project)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Projects_Create)]
		 protected virtual async Task Create(CreateOrEditProjectDto input)
         {
            var project = ObjectMapper.Map<Project>(input);

			
			if (AbpSession.TenantId != null)
			{
				project.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectRepository.InsertAsync(project);
         }

		 [AbpAuthorize(AppPermissions.Pages_Projects_Edit)]
		 protected virtual async Task Update(CreateOrEditProjectDto input)
         {
            var project = await _projectRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, project);
         }

		 [AbpAuthorize(AppPermissions.Pages_Projects_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProjectsToExcel(GetAllProjectsForExcelInput input)
         {
			
			var filteredProjects = _projectRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Icon.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinAccessTypeFilter != null, e => e.AccessType >= input.MinAccessTypeFilter)
						.WhereIf(input.MaxAccessTypeFilter != null, e => e.AccessType <= input.MaxAccessTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter),  e => e.Icon == input.IconFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(input.MinStartdateFilter != null, e => e.Startdate >= input.MinStartdateFilter)
						.WhereIf(input.MaxStartdateFilter != null, e => e.Startdate <= input.MaxStartdateFilter)
						.WhereIf(input.MinEnddateFilter != null, e => e.Enddate >= input.MinEnddateFilter)
						.WhereIf(input.MaxEnddateFilter != null, e => e.Enddate <= input.MaxEnddateFilter);

			var query = (from o in filteredProjects
                         select new GetProjectForViewDto() { 
							Project = new ProjectDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                AccessType = o.AccessType,
                                Icon = o.Icon,
                                Color = o.Color,
                                Startdate = o.Startdate,
                                Enddate = o.Enddate,
                                Id = o.Id
							}
						 });


            var projectListDtos = await query.ToListAsync();

            return _projectsExcelExporter.ExportToFile(projectListDtos);
         }


    }
}