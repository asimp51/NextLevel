using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.DocumentControl
{
    public interface IDocumentTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentTypeForViewDto>> GetAll(GetAllDocumentTypesInput input);

        Task<GetDocumentTypeForViewDto> GetDocumentTypeForView(int id);

		Task<GetDocumentTypeForEditOutput> GetDocumentTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDocumentTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetDocumentTypesToExcel(GetAllDocumentTypesForExcelInput input);

		
    }
}