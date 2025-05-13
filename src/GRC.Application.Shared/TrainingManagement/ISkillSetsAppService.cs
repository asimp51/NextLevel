using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.Analytics.Dtos;
using GRC.DocumentControl.Dtos;

namespace GRC.TrainingManagement
{
    public interface ISkillSetsAppService : IApplicationService
    {
        
        Task<PagedResultDto<GetSkillSetForViewDto>> GetAll(GetAllSkillSetsInput input);
        Task<PagedResultDto<GetSkillSetForViewDto>> GetAllUserSkillSets(GetAllSkillSetsInput input);

        Task<IEnumerable<SelectListItem>> UserListWithDesignation();
        Task<IEnumerable<SelectListItem>> UserListWithRole();
        Task<IEnumerable<SelectListItem>> UserListWithDepartment();
        Task UpdateSkillSet(CreateOrEditSkillSetDto input);
        Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllCompaniesForTableDropdown();
        Task<List<string>> GetAllSkillSetDropdown(string search);
        Task<List<AnalyticsTwelveHSESiteLookupTableDto>> GetAllCategoryForTableDropdown();
        Task<List<AnalyticsTwelveHSESiteLookupTableDto>> GetAllSkillSetForTableDropdown();
        Task<List<string>> GetAllRoleForTableDropdown(int skillId);
        Task<List<long?>> GetAllUserForTableDropdown(int skillId);
        Task<GetSkillSetForViewDto> GetSkillSetForView(int id);

        Task<GetSkillSetForEditOutput> GetSkillSetForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSkillSetDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetSkillSetsToExcel(GetAllSkillSetsForExcelInput input);
        Task<IEnumerable<SelectListItem>> UserListWithDesignationByCompany(string companyId);
        Task<IEnumerable<SelectListItem>> UserListWithDepartmentCompany(string companyId);

        Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

    }
}