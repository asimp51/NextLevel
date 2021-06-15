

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
	[AbpAuthorize(AppPermissions.Pages_ProjectTypes)]
    public class ProjectTypesAppService : GRCAppServiceBase, IProjectTypesAppService
    {
		 private readonly IRepository<ProjectType> _projectTypeRepository;
		 private readonly IProjectTypesExcelExporter _projectTypesExcelExporter;
		 

		  public ProjectTypesAppService(IRepository<ProjectType> projectTypeRepository, IProjectTypesExcelExporter projectTypesExcelExporter ) 
		  {
			_projectTypeRepository = projectTypeRepository;
			_projectTypesExcelExporter = projectTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetProjectTypeForViewDto>> GetAll(GetAllProjectTypesInput input)
         {
			
			var filteredProjectTypes = _projectTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Icon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter),  e => e.Icon == input.IconFilter);

			var pagedAndFilteredProjectTypes = filteredProjectTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projectTypes = from o in pagedAndFilteredProjectTypes
                         select new GetProjectTypeForViewDto() {
							ProjectType = new ProjectTypeDto
							{
                                Name = o.Name,
                                Icon = o.Icon,
                                Id = o.Id
							}
						};

            var totalCount = await filteredProjectTypes.CountAsync();

            return new PagedResultDto<GetProjectTypeForViewDto>(
                totalCount,
                await projectTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectTypeForViewDto> GetProjectTypeForView(int id)
         {
            var projectType = await _projectTypeRepository.GetAsync(id);

            var output = new GetProjectTypeForViewDto { ProjectType = ObjectMapper.Map<ProjectTypeDto>(projectType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ProjectTypes_Edit)]
		 public async Task<GetProjectTypeForEditOutput> GetProjectTypeForEdit(EntityDto input)
         {
            var projectType = await _projectTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectTypeForEditOutput {ProjectType = ObjectMapper.Map<CreateOrEditProjectTypeDto>(projectType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectTypes_Create)]
		 protected virtual async Task Create(CreateOrEditProjectTypeDto input)
         {
            var projectType = ObjectMapper.Map<ProjectType>(input);

			
			if (AbpSession.TenantId != null)
			{
				projectType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectTypeRepository.InsertAsync(projectType);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditProjectTypeDto input)
         {
            var projectType = await _projectTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, projectType);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProjectTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProjectTypesToExcel(GetAllProjectTypesForExcelInput input)
         {
			
			var filteredProjectTypes = _projectTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Icon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter),  e => e.Icon == input.IconFilter);

			var query = (from o in filteredProjectTypes
                         select new GetProjectTypeForViewDto() { 
							ProjectType = new ProjectTypeDto
							{
                                Name = o.Name,
                                Icon = o.Icon,
                                Id = o.Id
							}
						 });


            var projectTypeListDtos = await query.ToListAsync();

            return _projectTypesExcelExporter.ExportToFile(projectTypeListDtos);
         }


    }
}