using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;


namespace GRC.MRM
{
    public interface ITaskStatusesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTaskStatusForViewDto>> GetAll(GetAllTaskStatusesInput input);

        Task<GetTaskStatusForViewDto> GetTaskStatusForView(int id);

		Task<GetTaskStatusForEditOutput> GetTaskStatusForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTaskStatusDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTaskStatusesToExcel(GetAllTaskStatusesForExcelInput input);

		
    }
}