using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.DocumentControl
{
    public interface IDocumentActivitiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentActivityForViewDto>> GetAll(GetAllDocumentActivitiesInput input);

        Task<GetDocumentActivityForViewDto> GetDocumentActivityForView(int id);

		Task<GetDocumentActivityForEditOutput> GetDocumentActivityForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDocumentActivityDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetDocumentActivitiesToExcel(GetAllDocumentActivitiesForExcelInput input);

		
		Task<List<DocumentActivityDocumentProcessLookupTableDto>> GetAllDocumentProcessForTableDropdown();
		
		Task<List<DocumentActivityLTDesignationLookupTableDto>> GetAllLTDesignationForTableDropdown();
		
    }
}