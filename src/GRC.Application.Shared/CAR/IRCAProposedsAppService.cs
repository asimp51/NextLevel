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
    public interface IRCAProposedsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRCAProposedForViewDto>> GetAll(GetAllRCAProposedsInput input);

        Task<GetRCAProposedForViewDto> GetRCAProposedForView(int id);

		Task<GetRCAProposedForEditOutput> GetRCAProposedForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRCAProposedDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRCAProposedsToExcel(GetAllRCAProposedsForExcelInput input);

		
		Task<List<RCAProposedUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<RCAProposedCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown();
		
    }
}