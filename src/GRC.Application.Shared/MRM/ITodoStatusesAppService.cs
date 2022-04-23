using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;


namespace GRC.MRM
{
    public interface ITodoStatusesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTodoStatusForViewDto>> GetAll(GetAllTodoStatusesInput input);

        Task<GetTodoStatusForViewDto> GetTodoStatusForView(int id);

		Task<GetTodoStatusForEditOutput> GetTodoStatusForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTodoStatusDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTodoStatusesToExcel(GetAllTodoStatusesForExcelInput input);

		
    }
}