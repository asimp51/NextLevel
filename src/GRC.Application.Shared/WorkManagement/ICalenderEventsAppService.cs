using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.WorkManagement
{
    public interface ICalenderEventsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetCalenderEventForViewDto>> GetAll(GetAllCalenderEventsInput input);

        Task<GetCalenderEventForViewDto> GetCalenderEventForView(int id);

		Task<GetCalenderEventForEditOutput> GetCalenderEventForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditCalenderEventDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetCalenderEventsToExcel(GetAllCalenderEventsForExcelInput input);

		
		Task<List<CalenderEventProjectLookupTableDto>> GetAllProjectForTableDropdown();
		
    }
}