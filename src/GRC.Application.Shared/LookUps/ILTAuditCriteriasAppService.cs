using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.LookUps
{
    public interface ILTAuditCriteriasAppService : IApplicationService 
    {
        Task<PagedResultDto<GetLTAuditCriteriaForViewDto>> GetAll(GetAllLTAuditCriteriasInput input);

        Task<GetLTAuditCriteriaForViewDto> GetLTAuditCriteriaForView(int id);

		Task<GetLTAuditCriteriaForEditOutput> GetLTAuditCriteriaForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditLTAuditCriteriaDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetLTAuditCriteriasToExcel(GetAllLTAuditCriteriasForExcelInput input);

		
		Task<List<LTAuditCriteriaLTAuditTypeLookupTableDto>> GetAllLTAuditTypeForTableDropdown();
		
    }
}