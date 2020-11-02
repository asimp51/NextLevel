using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.DocumentControl
{
    public interface IDocumentViewRightsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentViewRightForViewDto>> GetAll(GetAllDocumentViewRightsInput input);

        Task<GetDocumentViewRightForViewDto> GetDocumentViewRightForView(int id);

		Task<GetDocumentViewRightForEditOutput> GetDocumentViewRightForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDocumentViewRightDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetDocumentViewRightsToExcel(GetAllDocumentViewRightsForExcelInput input);

		
    }
}