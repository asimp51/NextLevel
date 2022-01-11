using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IEnvironmentConditionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetEnvironmentConditionForViewDto>> GetAll(GetAllEnvironmentConditionsInput input);

        Task<GetEnvironmentConditionForViewDto> GetEnvironmentConditionForView(int id);

		Task<GetEnvironmentConditionForEditOutput> GetEnvironmentConditionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditEnvironmentConditionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetEnvironmentConditionsToExcel(GetAllEnvironmentConditionsForExcelInput input);

		
    }
}