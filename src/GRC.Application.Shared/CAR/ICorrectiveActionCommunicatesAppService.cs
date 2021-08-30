using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.CAR.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.CAR
{
    public interface ICorrectiveActionCommunicatesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetCorrectiveActionCommunicateForViewDto>> GetAll(GetAllCorrectiveActionCommunicatesInput input);

        Task<GetCorrectiveActionCommunicateForViewDto> GetCorrectiveActionCommunicateForView(int id);

		Task<GetCorrectiveActionCommunicateForEditOutput> GetCorrectiveActionCommunicateForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditCorrectiveActionCommunicateDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetCorrectiveActionCommunicatesToExcel(GetAllCorrectiveActionCommunicatesForExcelInput input);

		
		Task<List<CorrectiveActionCommunicateUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<CorrectiveActionCommunicateCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown();
		
    }
}