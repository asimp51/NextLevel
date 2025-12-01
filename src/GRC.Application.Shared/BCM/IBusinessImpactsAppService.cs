using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Organizations.Dto;
using GRC.RiskManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GRC.BCM
{
    public interface IBusinessImpactsAppService : IApplicationService
    {
        Task<PagedResultDto<GetBusinessImpactForViewDto>> GetAll(GetAllBusinessImpactsInput input);
        Task<List<ObjectiveTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();

        Task<GetBusinessImpactForEditOutput> GetBusinessImpactForEdit(EntityDto input);
        Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown();
        Task<object> CreateOrEdit(CreateOrEditBusinessImpactDto input);
        Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitProcessesForTableDropdown(long Id);
        Task Delete(EntityDto input);
        Task<List<RiskOrganizationUnitLookupTableDto>> GetCompanies();
        // Dependency page methods
        Task<List<OrganizationUnitDto>> GetAllOrganizationUnitDepartmentsForTableDropdown(long companyId);
        Task<List<BIProcessDto>> GetProcessesByDepartment(int departmentId);
        Task<List<BIProcessDto>> GetProcessesByDepartments(int[] departmentIds);
        Task SaveProcessDependencies(int processId, string upstreamDependencies, string downstreamDependencies, string externalDependencies = null);
        Task<GetBIProcessForEditOutput> GetAllBIProcess(int? id);
        Task<List<BIProcessGroupDto>> GetAllDepartmentWithBIProcess(long[] Departments, int? type);

    }
}