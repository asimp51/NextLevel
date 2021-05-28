using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.MRM
{
    public interface IAgendaTasksAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAgendaTaskForViewDto>> GetAll(GetAllAgendaTasksInput input);

        Task<GetAgendaTaskForViewDto> GetAgendaTaskForView(int id);

		Task<GetAgendaTaskForEditOutput> GetAgendaTaskForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditAgendaTaskDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetAgendaTasksToExcel(GetAllAgendaTasksForExcelInput input);

		
		Task<List<AgendaTaskAgendaMinuteLookupTableDto>> GetAllAgendaMinuteForTableDropdown();
		
		Task<List<AgendaTaskUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}