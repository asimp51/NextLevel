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
    public interface IProposedActionCommunicatesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProposedActionCommunicateForViewDto>> GetAll(GetAllProposedActionCommunicatesInput input);

        Task<GetProposedActionCommunicateForViewDto> GetProposedActionCommunicateForView(int id);

		Task<GetProposedActionCommunicateForEditOutput> GetProposedActionCommunicateForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProposedActionCommunicateDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProposedActionCommunicatesToExcel(GetAllProposedActionCommunicatesForExcelInput input);

		
		Task<List<ProposedActionCommunicateCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown();
		
		Task<List<ProposedActionCommunicateUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}