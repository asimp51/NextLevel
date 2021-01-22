using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.Audit.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.QMS.Master.Audit
{
    public interface ITblQMSAuditCriteriasAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSAuditCriteriaForViewDto>> GetAll(GetAllTblQMSAuditCriteriasInput input);

        Task<GetTblQMSAuditCriteriaForViewDto> GetTblQMSAuditCriteriaForView(int id);

		Task<GetTblQMSAuditCriteriaForEditOutput> GetTblQMSAuditCriteriaForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSAuditCriteriaDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSAuditCriteriasToExcel(GetAllTblQMSAuditCriteriasForExcelInput input);

		
		Task<List<TblQMSAuditCriteriaLTAuditTypeLookupTableDto>> GetAllLTAuditTypeForTableDropdown();
		
    }
}