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
    public interface IMeetingAttendeesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetMeetingAttendeeForViewDto>> GetAll(GetAllMeetingAttendeesInput input);

        Task<GetMeetingAttendeeForViewDto> GetMeetingAttendeeForView(int id);

		Task<GetMeetingAttendeeForEditOutput> GetMeetingAttendeeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditMeetingAttendeeDto input);

		Task Delete(MeetingAttendeeDto input);

		Task<FileDto> GetMeetingAttendeesToExcel(GetAllMeetingAttendeesForExcelInput input);

		
		Task<List<MeetingAttendeeManagementReviewLookupTableDto>> GetAllManagementReviewForTableDropdown();
		
		Task<List<MeetingAttendeeUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}