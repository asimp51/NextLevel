using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.DocumentControl
{
    public interface IDocumentProcessesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentProcessForViewDto>> GetAll(GetAllDocumentProcessesInput input);

        Task<GetDocumentProcessForViewDto> GetDocumentProcessForView(int id);

		Task<GetDocumentProcessForEditOutput> GetDocumentProcessForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDocumentProcessDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetDocumentProcessesToExcel(GetAllDocumentProcessesForExcelInput input);

		
		Task<List<DocumentProcessDocumentManagementLookupTableDto>> GetAllDocumentManagementForTableDropdown();
		
    }
}