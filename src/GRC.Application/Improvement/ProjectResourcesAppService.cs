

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
	[AbpAuthorize(AppPermissions.Pages_ProjectResources)]
    public class ProjectResourcesAppService : GRCAppServiceBase, IProjectResourcesAppService
    {
		 private readonly IRepository<ProjectResource> _projectResourceRepository;
		 private readonly IProjectResourcesExcelExporter _projectResourcesExcelExporter;
		 

		  public ProjectResourcesAppService(IRepository<ProjectResource> projectResourceRepository, IProjectResourcesExcelExporter projectResourcesExcelExporter ) 
		  {
			_projectResourceRepository = projectResourceRepository;
			_projectResourcesExcelExporter = projectResourcesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetProjectResourceForViewDto>> GetAll(GetAllProjectResourcesInput input)
         {
			
			var filteredProjectResources = _projectResourceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredProjectResources = filteredProjectResources
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projectResources = from o in pagedAndFilteredProjectResources
                         select new GetProjectResourceForViewDto() {
							ProjectResource = new ProjectResourceDto
							{
                                Title = o.Title,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredProjectResources.CountAsync();

            return new PagedResultDto<GetProjectResourceForViewDto>(
                totalCount,
                await projectResources.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectResourceForViewDto> GetProjectResourceForView(int id)
         {
            var projectResource = await _projectResourceRepository.GetAsync(id);

            var output = new GetProjectResourceForViewDto { ProjectResource = ObjectMapper.Map<ProjectResourceDto>(projectResource) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ProjectResources_Edit)]
		 public async Task<GetProjectResourceForEditOutput> GetProjectResourceForEdit(EntityDto input)
         {
            var projectResource = await _projectResourceRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectResourceForEditOutput {ProjectResource = ObjectMapper.Map<CreateOrEditProjectResourceDto>(projectResource)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectResourceDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectResources_Create)]
		 protected virtual async Task Create(CreateOrEditProjectResourceDto input)
         {
            var projectResource = ObjectMapper.Map<ProjectResource>(input);

			
			if (AbpSession.TenantId != null)
			{
				projectResource.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectResourceRepository.InsertAsync(projectResource);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectResources_Edit)]
		 protected virtual async Task Update(CreateOrEditProjectResourceDto input)
         {
            var projectResource = await _projectResourceRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, projectResource);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectResources_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectResourceRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProjectResourcesToExcel(GetAllProjectResourcesForExcelInput input)
         {
			
			var filteredProjectResources = _projectResourceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredProjectResources
                         select new GetProjectResourceForViewDto() { 
							ProjectResource = new ProjectResourceDto
							{
                                Title = o.Title,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var projectResourceListDtos = await query.ToListAsync();

            return _projectResourcesExcelExporter.ExportToFile(projectResourceListDtos);
         }


    }
}