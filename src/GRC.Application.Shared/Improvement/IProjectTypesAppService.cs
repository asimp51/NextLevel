using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Improvement.Dtos;
using GRC.Dto;


namespace GRC.Improvement
{
    public interface IProjectTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectTypeForViewDto>> GetAll(GetAllProjectTypesInput input);

        Task<GetProjectTypeForViewDto> GetProjectTypeForView(int id);

		Task<GetProjectTypeForEditOutput> GetProjectTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProjectTypesToExcel(GetAllProjectTypesForExcelInput input);

		
    }
}