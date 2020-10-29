using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.DocumentControl
{
    public interface IDocumentFlowLinesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentFlowLineForViewDto>> GetAll(GetAllDocumentFlowLinesInput input);

        Task<GetDocumentFlowLineForViewDto> GetDocumentFlowLineForView(int id);

		Task<GetDocumentFlowLineForEditOutput> GetDocumentFlowLineForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDocumentFlowLineDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetDocumentFlowLinesToExcel(GetAllDocumentFlowLinesForExcelInput input);

		
    }
}