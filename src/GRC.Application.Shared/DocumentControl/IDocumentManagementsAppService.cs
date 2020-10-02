using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.DocumentControl
{
    public interface IDocumentManagementsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentManagementForViewDto>> GetAll(GetAllDocumentManagementsInput input);

        Task<GetDocumentManagementForViewDto> GetDocumentManagementForView(int id);

		Task<GetDocumentManagementForEditOutput> GetDocumentManagementForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDocumentManagementDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetDocumentManagementsToExcel(GetAllDocumentManagementsForExcelInput input);

		
    }
}