using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.CAR.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.CAR
{
    public interface ICorrectiveActionFilesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetCorrectiveActionFileForViewDto>> GetAll(GetAllCorrectiveActionFilesInput input);

        Task<GetCorrectiveActionFileForViewDto> GetCorrectiveActionFileForView(int id);

		Task<GetCorrectiveActionFileForEditOutput> GetCorrectiveActionFileForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditCorrectiveActionFileDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetCorrectiveActionFilesToExcel(GetAllCorrectiveActionFilesForExcelInput input);

		
		Task<List<CorrectiveActionFileCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown();
		
    }
}