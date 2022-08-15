using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentFilesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentFileForViewDto>> GetAll(GetAllIncidentFilesInput input);

        Task<GetIncidentFileForViewDto> GetIncidentFileForView(int id);

		Task<GetIncidentFileForEditOutput> GetIncidentFileForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentFileDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentFilesToExcel(GetAllIncidentFilesForExcelInput input);

		
		Task<List<IncidentFileIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
    }
}