using GRC.WorkManagement;
					using System.Collections.Generic;
using GRC.Authorization.Users;
					using System.Collections.Generic;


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
	[AbpAuthorize(AppPermissions.Pages_ProjectAssignees)]
    public class ProjectAssigneesAppService : GRCAppServiceBase, IProjectAssigneesAppService
    {
		 private readonly IRepository<ProjectAssignee> _projectAssigneeRepository;
		 private readonly IProjectAssigneesExcelExporter _projectAssigneesExcelExporter;
		 private readonly IRepository<Project,int> _lookup_projectRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 

		  public ProjectAssigneesAppService(IRepository<ProjectAssignee> projectAssigneeRepository, IProjectAssigneesExcelExporter projectAssigneesExcelExporter , IRepository<Project, int> lookup_projectRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_projectAssigneeRepository = projectAssigneeRepository;
			_projectAssigneesExcelExporter = projectAssigneesExcelExporter;
			_lookup_projectRepository = lookup_projectRepository;
		_lookup_userRepository = lookup_userRepository;
		
		  }

		 public async Task<PagedResultDto<GetProjectAssigneeForViewDto>> GetAll(GetAllProjectAssigneesInput input)
         {
			
			var filteredProjectAssignees = _projectAssigneeRepository.GetAll()
						.Include( e => e.ProjectFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var pagedAndFilteredProjectAssignees = filteredProjectAssignees
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projectAssignees = from o in pagedAndFilteredProjectAssignees
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetProjectAssigneeForViewDto() {
							ProjectAssignee = new ProjectAssigneeDto
							{
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredProjectAssignees.CountAsync();

            return new PagedResultDto<GetProjectAssigneeForViewDto>(
                totalCount,
                await projectAssignees.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectAssigneeForViewDto> GetProjectAssigneeForView(int id)
         {
            var projectAssignee = await _projectAssigneeRepository.GetAsync(id);

            var output = new GetProjectAssigneeForViewDto { ProjectAssignee = ObjectMapper.Map<ProjectAssigneeDto>(projectAssignee) };

		    if (output.ProjectAssignee.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectAssignee.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }

		    if (output.ProjectAssignee.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ProjectAssignee.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ProjectAssignees_Edit)]
		 public async Task<GetProjectAssigneeForEditOutput> GetProjectAssigneeForEdit(EntityDto input)
         {
            var projectAssignee = await _projectAssigneeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectAssigneeForEditOutput {ProjectAssignee = ObjectMapper.Map<CreateOrEditProjectAssigneeDto>(projectAssignee)};

		    if (output.ProjectAssignee.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectAssignee.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }

		    if (output.ProjectAssignee.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ProjectAssignee.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectAssigneeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectAssignees_Create)]
		 protected virtual async Task Create(CreateOrEditProjectAssigneeDto input)
         {
            var projectAssignee = ObjectMapper.Map<ProjectAssignee>(input);

			
			if (AbpSession.TenantId != null)
			{
				projectAssignee.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectAssigneeRepository.InsertAsync(projectAssignee);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectAssignees_Edit)]
		 protected virtual async Task Update(CreateOrEditProjectAssigneeDto input)
         {
            var projectAssignee = await _projectAssigneeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, projectAssignee);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectAssignees_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectAssigneeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProjectAssigneesToExcel(GetAllProjectAssigneesForExcelInput input)
         {
			
			var filteredProjectAssignees = _projectAssigneeRepository.GetAll()
						.Include( e => e.ProjectFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var query = (from o in filteredProjectAssignees
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetProjectAssigneeForViewDto() { 
							ProjectAssignee = new ProjectAssigneeDto
							{
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var projectAssigneeListDtos = await query.ToListAsync();

            return _projectAssigneesExcelExporter.ExportToFile(projectAssigneeListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_ProjectAssignees)]
			public async Task<List<ProjectAssigneeProjectLookupTableDto>> GetAllProjectForTableDropdown()
			{
				return await _lookup_projectRepository.GetAll()
					.Select(project => new ProjectAssigneeProjectLookupTableDto
					{
						Id = project.Id,
						DisplayName = project == null || project.Name == null ? "" : project.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_ProjectAssignees)]
			public async Task<List<ProjectAssigneeUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new ProjectAssigneeUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}