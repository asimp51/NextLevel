using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.DocumentControl
{
    public interface ITblQMSDocumentTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSDocumentTypeForViewDto>> GetAll(GetAllTblQMSDocumentTypesInput input);

        Task<GetTblQMSDocumentTypeForViewDto> GetTblQMSDocumentTypeForView(int id);

		Task<GetTblQMSDocumentTypeForEditOutput> GetTblQMSDocumentTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSDocumentTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSDocumentTypesToExcel(GetAllTblQMSDocumentTypesForExcelInput input);

		
    }
}