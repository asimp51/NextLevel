using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;


namespace GRC.LookUps
{
    public interface IObjectiveLevelsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetObjectiveLevelForViewDto>> GetAll(GetAllObjectiveLevelsInput input);
        Task<PagedResultDto<GetObjectiveLevelForViewDto>> GetAllInitiative(GetAllObjectiveLevelsInput input);
        Task<GetObjectiveLevelForViewDto> GetObjectiveLevelForView(int id);

		Task<GetObjectiveLevelForEditOutput> GetObjectiveLevelForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditObjectiveLevelDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetObjectiveLevelsToExcel(GetAllObjectiveLevelsForExcelInput input);

		
    }
}