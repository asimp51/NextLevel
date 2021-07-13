//using GRC.Improvement;
//					using System.Collections.Generic;
//using GRC.LookUps;
//					using System.Collections.Generic;


//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.Improvement.Exporting;
//using GRC.Improvement.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.Improvement
//{
//	[AbpAuthorize(AppPermissions.Pages_ProjectResources)]
//    public class ProjectResourcesAppService : GRCAppServiceBase, IProjectResourcesAppService
//    {
//		 private readonly IRepository<ProjectResource> _projectResourceRepository;
//		 private readonly IProjectResourcesExcelExporter _projectResourcesExcelExporter;
//		 private readonly IRepository<ImprovementProject,int> _lookup_improvementProjectRepository;
//		 private readonly IRepository<RequiredResouse,int> _lookup_requiredResouseRepository;
		 

//		  public ProjectResourcesAppService(IRepository<ProjectResource> projectResourceRepository, IProjectResourcesExcelExporter projectResourcesExcelExporter , IRepository<ImprovementProject, int> lookup_improvementProjectRepository, IRepository<RequiredResouse, int> lookup_requiredResouseRepository) 
//		  {
//			_projectResourceRepository = projectResourceRepository;
//			_projectResourcesExcelExporter = projectResourcesExcelExporter;
//			_lookup_improvementProjectRepository = lookup_improvementProjectRepository;
//		_lookup_requiredResouseRepository = lookup_requiredResouseRepository;
		
//		  }

//		 public async Task<PagedResultDto<GetProjectResourceForViewDto>> GetAll(GetAllProjectResourcesInput input)
//         {
			
//			var filteredProjectResources = _projectResourceRepository.GetAll()
//						.Include( e => e.ImprovementProjectFk)
//						.Include( e => e.RequiredResouseFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ImprovementProjectTitleFilter), e => e.ImprovementProjectFk != null && e.ImprovementProjectFk.Title == input.ImprovementProjectTitleFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.RequiredResouseTitleFilter), e => e.RequiredResouseFk != null && e.RequiredResouseFk.Title == input.RequiredResouseTitleFilter);

//			var pagedAndFilteredProjectResources = filteredProjectResources
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var projectResources = from o in pagedAndFilteredProjectResources
//                         join o1 in _lookup_improvementProjectRepository.GetAll() on o.ImprovementProjectId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_requiredResouseRepository.GetAll() on o.RequiredResouseId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         select new GetProjectResourceForViewDto() {
//							ProjectResource = new ProjectResourceDto
//							{
//                                Description = o.Description,
//                                Id = o.Id
//							},
//                         	ImprovementProjectTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
//                         	RequiredResouseTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
//						};

//            var totalCount = await filteredProjectResources.CountAsync();

//            return new PagedResultDto<GetProjectResourceForViewDto>(
//                totalCount,
//                await projectResources.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetProjectResourceForViewDto> GetProjectResourceForView(int id)
//         {
//            var projectResource = await _projectResourceRepository.GetAsync(id);

//            var output = new GetProjectResourceForViewDto { ProjectResource = ObjectMapper.Map<ProjectResourceDto>(projectResource) };

//		    if (output.ProjectResource.ImprovementProjectId != null)
//            {
//                var _lookupImprovementProject = await _lookup_improvementProjectRepository.FirstOrDefaultAsync((int)output.ProjectResource.ImprovementProjectId);
//                output.ImprovementProjectTitle = _lookupImprovementProject?.Title?.ToString();
//            }

//		    if (output.ProjectResource.RequiredResouseId != null)
//            {
//                var _lookupRequiredResouse = await _lookup_requiredResouseRepository.FirstOrDefaultAsync((int)output.ProjectResource.RequiredResouseId);
//                output.RequiredResouseTitle = _lookupRequiredResouse?.Title?.ToString();
//            }
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_ProjectResources_Edit)]
//		 public async Task<GetProjectResourceForEditOutput> GetProjectResourceForEdit(EntityDto input)
//         {
//            var projectResource = await _projectResourceRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetProjectResourceForEditOutput {ProjectResource = ObjectMapper.Map<CreateOrEditProjectResourceDto>(projectResource)};

//		    if (output.ProjectResource.ImprovementProjectId != null)
//            {
//                var _lookupImprovementProject = await _lookup_improvementProjectRepository.FirstOrDefaultAsync((int)output.ProjectResource.ImprovementProjectId);
//                output.ImprovementProjectTitle = _lookupImprovementProject?.Title?.ToString();
//            }

//		    if (output.ProjectResource.RequiredResouseId != null)
//            {
//                var _lookupRequiredResouse = await _lookup_requiredResouseRepository.FirstOrDefaultAsync((int)output.ProjectResource.RequiredResouseId);
//                output.RequiredResouseTitle = _lookupRequiredResouse?.Title?.ToString();
//            }
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditProjectResourceDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ProjectResources_Create)]
//		 protected virtual async Task Create(CreateOrEditProjectResourceDto input)
//         {
//            var projectResource = ObjectMapper.Map<ProjectResource>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				projectResource.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _projectResourceRepository.InsertAsync(projectResource);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ProjectResources_Edit)]
//		 protected virtual async Task Update(CreateOrEditProjectResourceDto input)
//         {
//            var projectResource = await _projectResourceRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, projectResource);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ProjectResources_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _projectResourceRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetProjectResourcesToExcel(GetAllProjectResourcesForExcelInput input)
//         {
			
//			var filteredProjectResources = _projectResourceRepository.GetAll()
//						.Include( e => e.ImprovementProjectFk)
//						.Include( e => e.RequiredResouseFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ImprovementProjectTitleFilter), e => e.ImprovementProjectFk != null && e.ImprovementProjectFk.Title == input.ImprovementProjectTitleFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.RequiredResouseTitleFilter), e => e.RequiredResouseFk != null && e.RequiredResouseFk.Title == input.RequiredResouseTitleFilter);

//			var query = (from o in filteredProjectResources
//                         join o1 in _lookup_improvementProjectRepository.GetAll() on o.ImprovementProjectId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_requiredResouseRepository.GetAll() on o.RequiredResouseId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         select new GetProjectResourceForViewDto() { 
//							ProjectResource = new ProjectResourceDto
//							{
//                                Description = o.Description,
//                                Id = o.Id
//							},
//                         	ImprovementProjectTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
//                         	RequiredResouseTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
//						 });


//            var projectResourceListDtos = await query.ToListAsync();

//            return _projectResourcesExcelExporter.ExportToFile(projectResourceListDtos);
//         }


//			[AbpAuthorize(AppPermissions.Pages_ProjectResources)]
//			public async Task<List<ProjectResourceImprovementProjectLookupTableDto>> GetAllImprovementProjectForTableDropdown()
//			{
//				return await _lookup_improvementProjectRepository.GetAll()
//					.Select(improvementProject => new ProjectResourceImprovementProjectLookupTableDto
//					{
//						Id = improvementProject.Id,
//						DisplayName = improvementProject == null || improvementProject.Title == null ? "" : improvementProject.Title.ToString()
//					}).ToListAsync();
//			}
							
//			[AbpAuthorize(AppPermissions.Pages_ProjectResources)]
//			public async Task<List<ProjectResourceRequiredResouseLookupTableDto>> GetAllRequiredResouseForTableDropdown()
//			{
//				return await _lookup_requiredResouseRepository.GetAll()
//					.Select(requiredResouse => new ProjectResourceRequiredResouseLookupTableDto
//					{
//						Id = requiredResouse.Id,
//						DisplayName = requiredResouse == null || requiredResouse.Title == null ? "" : requiredResouse.Title.ToString()
//					}).ToListAsync();
//			}
							
//    }
//}