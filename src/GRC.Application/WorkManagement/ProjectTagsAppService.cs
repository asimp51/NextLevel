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
	[AbpAuthorize(AppPermissions.Pages_ProjectTags)]
    public class ProjectTagsAppService : GRCAppServiceBase, IProjectTagsAppService
    {
		 private readonly IRepository<ProjectTag> _projectTagRepository;
		 private readonly IProjectTagsExcelExporter _projectTagsExcelExporter;
		 private readonly IRepository<Project,int> _lookup_projectRepository;
		 

		  public ProjectTagsAppService(IRepository<ProjectTag> projectTagRepository, IProjectTagsExcelExporter projectTagsExcelExporter , IRepository<Project, int> lookup_projectRepository) 
		  {
			_projectTagRepository = projectTagRepository;
			_projectTagsExcelExporter = projectTagsExcelExporter;
			_lookup_projectRepository = lookup_projectRepository;
		
		  }

		 public async Task<PagedResultDto<GetProjectTagForViewDto>> GetAll(GetAllProjectTagsInput input)
         {
			
			var filteredProjectTags = _projectTagRepository.GetAll()
						.Include( e => e.ProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Tag.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TagFilter),  e => e.Tag == input.TagFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

			var pagedAndFilteredProjectTags = filteredProjectTags
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projectTags = from o in pagedAndFilteredProjectTags
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetProjectTagForViewDto() {
							ProjectTag = new ProjectTagDto
							{
                                Tag = o.Tag,
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						};

            var totalCount = await filteredProjectTags.CountAsync();

            return new PagedResultDto<GetProjectTagForViewDto>(
                totalCount,
                await projectTags.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectTagForViewDto> GetProjectTagForView(int id)
         {
            var projectTag = await _projectTagRepository.GetAsync(id);

            var output = new GetProjectTagForViewDto { ProjectTag = ObjectMapper.Map<ProjectTagDto>(projectTag) };

		    if (output.ProjectTag.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectTag.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ProjectTags_Edit)]
		 public async Task<GetProjectTagForEditOutput> GetProjectTagForEdit(EntityDto input)
         {
            var projectTag = await _projectTagRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectTagForEditOutput {ProjectTag = ObjectMapper.Map<CreateOrEditProjectTagDto>(projectTag)};

		    if (output.ProjectTag.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectTag.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectTagDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectTags_Create)]
		 protected virtual async Task Create(CreateOrEditProjectTagDto input)
         {
            var projectTag = ObjectMapper.Map<ProjectTag>(input);

			
			if (AbpSession.TenantId != null)
			{
				projectTag.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectTagRepository.InsertAsync(projectTag);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectTags_Edit)]
		 protected virtual async Task Update(CreateOrEditProjectTagDto input)
         {
            var projectTag = await _projectTagRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, projectTag);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectTags_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectTagRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProjectTagsToExcel(GetAllProjectTagsForExcelInput input)
         {
			
			var filteredProjectTags = _projectTagRepository.GetAll()
						.Include( e => e.ProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Tag.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TagFilter),  e => e.Tag == input.TagFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

			var query = (from o in filteredProjectTags
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetProjectTagForViewDto() { 
							ProjectTag = new ProjectTagDto
							{
                                Tag = o.Tag,
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						 });


            var projectTagListDtos = await query.ToListAsync();

            return _projectTagsExcelExporter.ExportToFile(projectTagListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_ProjectTags)]
			public async Task<List<ProjectTagProjectLookupTableDto>> GetAllProjectForTableDropdown()
			{
				return await _lookup_projectRepository.GetAll()
					.Select(project => new ProjectTagProjectLookupTableDto
					{
						Id = project.Id,
						DisplayName = project == null || project.Name == null ? "" : project.Name.ToString()
					}).ToListAsync();
			}
							
    }
}