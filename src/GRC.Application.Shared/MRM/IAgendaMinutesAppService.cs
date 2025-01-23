using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;


namespace GRC.MRM
{
    public interface IAgendaMinutesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAgendaMinuteForViewDto>> GetAll(GetAllAgendaMinutesInput input);

        Task<GetAgendaMinuteForViewDto> GetAgendaMinuteForView(int id);

		Task<GetAgendaMinuteForEditOutput> GetAgendaMinuteForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditManagementReviewAgendaDto input);

		Task Delete(EntityDto input);
        Task<object> UpdateTask(CreateOrEditAgendaMinuteDto input);

        
        Task<FileDto> GetAgendaMinutesToExcel(GetAllAgendaMinutesForExcelInput input);

		
    }
}