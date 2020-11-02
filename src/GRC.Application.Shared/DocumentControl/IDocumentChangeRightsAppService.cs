using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.DocumentControl
{
    public interface IDocumentChangeRightsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentChangeRightForViewDto>> GetAll(GetAllDocumentChangeRightsInput input);

        Task<GetDocumentChangeRightForViewDto> GetDocumentChangeRightForView(int id);

		Task<GetDocumentChangeRightForEditOutput> GetDocumentChangeRightForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDocumentChangeRightDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetDocumentChangeRightsToExcel(GetAllDocumentChangeRightsForExcelInput input);

		
    }
}