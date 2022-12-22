using GRC.Authorization.Users;
					using System.Collections.Generic;
using GRC.WorkManagement;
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
	[AbpAuthorize(AppPermissions.Pages_ProjectFileWorkflows)]
    public class ProjectFileWorkflowsAppService : GRCAppServiceBase, IProjectFileWorkflowsAppService
    {
		 private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;
		 private readonly IProjectFileWorkflowsExcelExporter _projectFileWorkflowsExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<ProjectFile,int> _lookup_projectFileRepository;
		 

		  public ProjectFileWorkflowsAppService(IRepository<ProjectFileWorkflow> projectFileWorkflowRepository, IProjectFileWorkflowsExcelExporter projectFileWorkflowsExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<ProjectFile, int> lookup_projectFileRepository) 
		  {
			_projectFileWorkflowRepository = projectFileWorkflowRepository;
			_projectFileWorkflowsExcelExporter = projectFileWorkflowsExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_projectFileRepository = lookup_projectFileRepository;
		
		  }

		 public async Task<PagedResultDto<GetProjectFileWorkflowForViewDto>> GetAll(GetAllProjectFileWorkflowsInput input)
         {
			
			var filteredProjectFileWorkflows = _projectFileWorkflowRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.ProjectFileFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comment.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter),  e => e.Comment == input.CommentFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectFileFileNameFilter), e => e.ProjectFileFk != null && e.ProjectFileFk.FileName == input.ProjectFileFileNameFilter);

			var pagedAndFilteredProjectFileWorkflows = filteredProjectFileWorkflows
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projectFileWorkflows = from o in pagedAndFilteredProjectFileWorkflows
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_projectFileRepository.GetAll() on o.ProjectFileId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetProjectFileWorkflowForViewDto() {
							ProjectFileWorkflow = new ProjectFileWorkflowDto
							{
                                Comment = o.Comment,
                                Status = o.Status,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	ProjectFileFileName = s2 == null || s2.FileName == null ? "" : s2.FileName.ToString()
						};

            var totalCount = await filteredProjectFileWorkflows.CountAsync();

            return new PagedResultDto<GetProjectFileWorkflowForViewDto>(
                totalCount,
                await projectFileWorkflows.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectFileWorkflowForViewDto> GetProjectFileWorkflowForView(int id)
         {
            var projectFileWorkflow = await _projectFileWorkflowRepository.GetAsync(id);

            var output = new GetProjectFileWorkflowForViewDto { ProjectFileWorkflow = ObjectMapper.Map<ProjectFileWorkflowDto>(projectFileWorkflow) };

		    if (output.ProjectFileWorkflow.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ProjectFileWorkflow.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.ProjectFileWorkflow.ProjectFileId != null)
            {
                var _lookupProjectFile = await _lookup_projectFileRepository.FirstOrDefaultAsync((int)output.ProjectFileWorkflow.ProjectFileId);
                output.ProjectFileFileName = _lookupProjectFile?.FileName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ProjectFileWorkflows_Edit)]
		 public async Task<GetProjectFileWorkflowForEditOutput> GetProjectFileWorkflowForEdit(EntityDto input)
         {
            var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectFileWorkflowForEditOutput {ProjectFileWorkflow = ObjectMapper.Map<CreateOrEditProjectFileWorkflowDto>(projectFileWorkflow)};

		    if (output.ProjectFileWorkflow.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ProjectFileWorkflow.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.ProjectFileWorkflow.ProjectFileId != null)
            {
                var _lookupProjectFile = await _lookup_projectFileRepository.FirstOrDefaultAsync((int)output.ProjectFileWorkflow.ProjectFileId);
                output.ProjectFileFileName = _lookupProjectFile?.FileName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectFileWorkflowDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectFileWorkflows_Create)]
		 protected virtual async Task Create(CreateOrEditProjectFileWorkflowDto input)
         {
            var projectFileWorkflow = ObjectMapper.Map<ProjectFileWorkflow>(input);

			
			if (AbpSession.TenantId != null)
			{
				projectFileWorkflow.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectFileWorkflowRepository.InsertAsync(projectFileWorkflow);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectFileWorkflows_Edit)]
		 protected virtual async Task Update(CreateOrEditProjectFileWorkflowDto input)
         {
            var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, projectFileWorkflow);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectFileWorkflows_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectFileWorkflowRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProjectFileWorkflowsToExcel(GetAllProjectFileWorkflowsForExcelInput input)
         {
			
			var filteredProjectFileWorkflows = _projectFileWorkflowRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.ProjectFileFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comment.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter),  e => e.Comment == input.CommentFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectFileFileNameFilter), e => e.ProjectFileFk != null && e.ProjectFileFk.FileName == input.ProjectFileFileNameFilter);

			var query = (from o in filteredProjectFileWorkflows
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_projectFileRepository.GetAll() on o.ProjectFileId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetProjectFileWorkflowForViewDto() { 
							ProjectFileWorkflow = new ProjectFileWorkflowDto
							{
                                Comment = o.Comment,
                                Status = o.Status,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	ProjectFileFileName = s2 == null || s2.FileName == null ? "" : s2.FileName.ToString()
						 });


            var projectFileWorkflowListDtos = await query.ToListAsync();

            return _projectFileWorkflowsExcelExporter.ExportToFile(projectFileWorkflowListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_ProjectFileWorkflows)]
			public async Task<List<ProjectFileWorkflowUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new ProjectFileWorkflowUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_ProjectFileWorkflows)]
			public async Task<List<ProjectFileWorkflowProjectFileLookupTableDto>> GetAllProjectFileForTableDropdown()
			{
				return await _lookup_projectFileRepository.GetAll()
					.Select(projectFile => new ProjectFileWorkflowProjectFileLookupTableDto
					{
						Id = projectFile.Id,
						DisplayName = projectFile == null || projectFile.FileName == null ? "" : projectFile.FileName.ToString()
					}).ToListAsync();
			}
							
    }
}