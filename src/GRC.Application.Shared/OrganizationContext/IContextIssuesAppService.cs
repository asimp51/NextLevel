using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using GRC.RiskManagement.Dtos;
using GRC.BCM.Dtos;

namespace GRC.OrganizationContext
{
    public interface IContextIssuesAppService : IApplicationService 
    {
        Task<GetBIProcessForEditOutput> GetAllBIProcess(long? id);

        Task<PagedResultDto<GetContextIssueForViewDto>> GetAll(GetAllContextIssuesInput input);
		Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitDepartmentsForTableDropdown(long Id);
        Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

        Task<GetContextIssueForViewDto> GetContextIssueForView(int id);

		Task<GetContextIssueForEditOutput> GetContextIssueForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditContextIssueDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetContextIssuesToExcel(GetAllContextIssuesForExcelInput input);

		
		Task<List<ContextIssueIssueTypeLookupTableDto>> GetAllIssueTypeForTableDropdown();
		
		Task<List<ContextIssueIssueCategoryLookupTableDto>> GetAllIssueCategoryForTableDropdown();
		Task<List<ContextImpactDto>> GetAllContextImpact(int id);


	}
}