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
    public interface IRCAProposedPersonsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRCAProposedPersonForViewDto>> GetAll(GetAllRCAProposedPersonsInput input);

        Task<GetRCAProposedPersonForViewDto> GetRCAProposedPersonForView(int id);

		Task<GetRCAProposedPersonForEditOutput> GetRCAProposedPersonForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRCAProposedPersonDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRCAProposedPersonsToExcel(GetAllRCAProposedPersonsForExcelInput input);

		
		Task<List<RCAProposedPersonCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown();
		
		Task<List<RCAProposedPersonUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}