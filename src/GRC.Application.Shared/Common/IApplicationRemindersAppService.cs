using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.MRM.Dtos;
using System.Collections.Generic;


namespace GRC.Common
{
    public interface IApplicationRemindersAppService : IApplicationService 
    {
        Task<PagedResultDto<GetApplicationReminderForViewDto>> GetAll(GetAllApplicationRemindersInput input);

        Task<GetApplicationReminderForViewDto> GetApplicationReminderForView(int id);

		Task<GetApplicationReminderForEditOutput> GetApplicationReminderForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditApplicationReminderDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetApplicationRemindersToExcel(GetAllApplicationRemindersForExcelInput input);

		
		Task<List<ApplicationReminderTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();

		Task<List<ApplicationReminderDto>> GetRemindersByRecordId(int recordId, int moduleId);

		Task<IEnumerable<Employee>> UserListWithDepartment();

    }
}