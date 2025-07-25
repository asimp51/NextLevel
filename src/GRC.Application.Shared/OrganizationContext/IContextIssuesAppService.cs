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
using GRC.Organizations.Dto;
using GRC.MRM.Dtos;

namespace GRC.OrganizationContext
{
    public interface IContextIssuesAppService : IApplicationService 
    {
		Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllSector();
        Task<GetBIProcessForEditOutput> GetAllBIProcess(long? id);
		Task<GetOrganizationUnitForEditOutput> GetContextOfOrganization(long? id);
        Task<PagedResultDto<GetContextIssueForViewDto>> GetAll(GetAllContextIssuesInput input);
		Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitDepartmentsForTableDropdown(long Id);
        Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

        Task<GetContextIssueForViewDto> GetContextIssueForView(int id);

		Task<GetContextIssueForEditOutput> GetContextIssueForEdit(EntityDto input);
        Task UpdateContextofOrganization(OrganizationUnitDto input);

        Task CreateOrEdit(CreateOrEditContextIssueDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetContextIssuesToExcel(GetAllContextIssuesForExcelInput input);

		
		Task<List<ContextIssueIssueTypeLookupTableDto>> GetAllIssueTypeForTableDropdown();
		
		Task<List<ContextIssueIssueCategoryLookupTableDto>> GetAllIssueCategoryForTableDropdown();
		Task<List<ContextImpactDto>> GetAllContextImpact(int id);

        Task<IEnumerable<Employee>> UserListWithDepartment();
        Task<GetOrganizationUnitForEditOutput> GetContextOfOrganizationReport(long? id);
        Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitDepartmentsForTableDropdown1(long? Id);
        Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitDepartmentsForTableDropdown2(long? Id);
        
        // Organizational Chart Methods
        Task<List<object>> GetAvailableUsersForOrgChart(long organizationUnitId, string excludeUserIds = "");
        Task<bool> SaveOrgChartData(long organizationUnitId, string chartData);
        Task<(bool HasData, string Data)> LoadOrgChartData(long organizationUnitId);
    }
}