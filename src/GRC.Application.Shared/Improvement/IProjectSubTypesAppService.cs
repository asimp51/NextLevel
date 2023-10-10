using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Improvement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.RiskManagement.Dtos;

namespace GRC.Improvement
{
    public interface IProjectSubTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectSubTypeForViewDto>> GetAll(GetAllProjectSubTypesInput input);

        Task<GetProjectSubTypeForViewDto> GetProjectSubTypeForView(int id);

		Task<GetProjectSubTypeForEditOutput> GetProjectSubTypeForEdit(EntityDto input);
        Task<List<RiskActivityDto>> GetAllProject(int? Id);

        Task CreateOrEdit(CreateOrEditProjectSubTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProjectSubTypesToExcel(GetAllProjectSubTypesForExcelInput input);

		
		Task<List<ProjectSubTypeProjectTypeLookupTableDto>> GetAllProjectTypeForTableDropdown();
		
    }
}