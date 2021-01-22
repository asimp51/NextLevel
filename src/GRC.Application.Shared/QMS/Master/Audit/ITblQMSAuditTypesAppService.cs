using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.Audit.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.Audit
{
    public interface ITblQMSAuditTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSAuditTypeForViewDto>> GetAll(GetAllTblQMSAuditTypesInput input);

        Task<GetTblQMSAuditTypeForViewDto> GetTblQMSAuditTypeForView(int id);

		Task<GetTblQMSAuditTypeForEditOutput> GetTblQMSAuditTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSAuditTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSAuditTypesToExcel(GetAllTblQMSAuditTypesForExcelInput input);

		
    }
}