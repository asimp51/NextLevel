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
	[AbpAuthorize(AppPermissions.Pages_ProjectSubTypes)]
    public class ProjectSubTypesAppService : GRCAppServiceBase, IProjectSubTypesAppService
    {
		 private readonly IRepository<ProjectSubType> _projectSubTypeRepository;
		 private readonly IProjectSubTypesExcelExporter _projectSubTypesExcelExporter;
		 private readonly IRepository<ProjectType,int> _lookup_projectTypeRepository;
		 

		  public ProjectSubTypesAppService(IRepository<ProjectSubType> projectSubTypeRepository, IProjectSubTypesExcelExporter projectSubTypesExcelExporter , IRepository<ProjectType, int> lookup_projectTypeRepository) 
		  {
			_projectSubTypeRepository = projectSubTypeRepository;
			_projectSubTypesExcelExporter = projectSubTypesExcelExporter;
			_lookup_projectTypeRepository = lookup_projectTypeRepository;
		
		  }

		 public async Task<PagedResultDto<GetProjectSubTypeForViewDto>> GetAll(GetAllProjectSubTypesInput input)
         {
			
			var filteredProjectSubTypes = _projectSubTypeRepository.GetAll()
						.Include( e => e.ProjectTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectTypeNameFilter), e => e.ProjectTypeFk != null && e.ProjectTypeFk.Name == input.ProjectTypeNameFilter);

			var pagedAndFilteredProjectSubTypes = filteredProjectSubTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projectSubTypes = from o in pagedAndFilteredProjectSubTypes
                         join o1 in _lookup_projectTypeRepository.GetAll() on o.ProjectTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetProjectSubTypeForViewDto() {
							ProjectSubType = new ProjectSubTypeDto
							{
                                Name = o.Name,
                                Id = o.Id
							},
                         	ProjectTypeName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						};

            var totalCount = await filteredProjectSubTypes.CountAsync();

            return new PagedResultDto<GetProjectSubTypeForViewDto>(
                totalCount,
                await projectSubTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectSubTypeForViewDto> GetProjectSubTypeForView(int id)
         {
            var projectSubType = await _projectSubTypeRepository.GetAsync(id);

            var output = new GetProjectSubTypeForViewDto { ProjectSubType = ObjectMapper.Map<ProjectSubTypeDto>(projectSubType) };

		    if (output.ProjectSubType.ProjectTypeId != null)
            {
                var _lookupProjectType = await _lookup_projectTypeRepository.FirstOrDefaultAsync((int)output.ProjectSubType.ProjectTypeId);
                output.ProjectTypeName = _lookupProjectType?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ProjectSubTypes_Edit)]
		 public async Task<GetProjectSubTypeForEditOutput> GetProjectSubTypeForEdit(EntityDto input)
         {
            var projectSubType = await _projectSubTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectSubTypeForEditOutput {ProjectSubType = ObjectMapper.Map<CreateOrEditProjectSubTypeDto>(projectSubType)};

		    if (output.ProjectSubType.ProjectTypeId != null)
            {
                var _lookupProjectType = await _lookup_projectTypeRepository.FirstOrDefaultAsync((int)output.ProjectSubType.ProjectTypeId);
                output.ProjectTypeName = _lookupProjectType?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectSubTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectSubTypes_Create)]
		 protected virtual async Task Create(CreateOrEditProjectSubTypeDto input)
         {
            var projectSubType = ObjectMapper.Map<ProjectSubType>(input);

			
			if (AbpSession.TenantId != null)
			{
				projectSubType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectSubTypeRepository.InsertAsync(projectSubType);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectSubTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditProjectSubTypeDto input)
         {
            var projectSubType = await _projectSubTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, projectSubType);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectSubTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectSubTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProjectSubTypesToExcel(GetAllProjectSubTypesForExcelInput input)
         {
			
			var filteredProjectSubTypes = _projectSubTypeRepository.GetAll()
						.Include( e => e.ProjectTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectTypeNameFilter), e => e.ProjectTypeFk != null && e.ProjectTypeFk.Name == input.ProjectTypeNameFilter);

			var query = (from o in filteredProjectSubTypes
                         join o1 in _lookup_projectTypeRepository.GetAll() on o.ProjectTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetProjectSubTypeForViewDto() { 
							ProjectSubType = new ProjectSubTypeDto
							{
                                Name = o.Name,
                                Id = o.Id
							},
                         	ProjectTypeName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						 });


            var projectSubTypeListDtos = await query.ToListAsync();

            return _projectSubTypesExcelExporter.ExportToFile(projectSubTypeListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_ProjectSubTypes)]
			public async Task<List<ProjectSubTypeProjectTypeLookupTableDto>> GetAllProjectTypeForTableDropdown()
			{
				return await _lookup_projectTypeRepository.GetAll()
					.Select(projectType => new ProjectSubTypeProjectTypeLookupTableDto
					{
						Id = projectType.Id,
						DisplayName = projectType == null || projectType.Name == null ? "" : projectType.Name.ToString()
					}).ToListAsync();
			}
							
    }
}