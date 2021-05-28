using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.MRM
{
    public interface IMeetingAgendasAppService : IApplicationService 
    {
        Task<PagedResultDto<GetMeetingAgendaForViewDto>> GetAll(GetAllMeetingAgendasInput input);

  //      Task<GetMeetingAgendaForViewDto> GetMeetingAgendaForView(int id);

		//Task<GetMeetingAgendaForEditOutput> GetMeetingAgendaForEdit(EntityDto input);

		Task CreateOrEdit(List<CreateOrEditMeetingAgendaDto> input);

		Task Delete(EntityDto input);

		Task<FileDto> GetMeetingAgendasToExcel(GetAllMeetingAgendasForExcelInput input);

		
		Task<List<MeetingAgendaLTMeetingTypeLookupTableDto>> GetAllLTMeetingTypeForTableDropdown();
		
    }
}