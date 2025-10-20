using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Dto;
using GRC.Inspection.Dtos;
using GRC.MRM.Dtos;
using GRC.ObjectiveManagement.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GRC.ObjectiveManagement
{
    public interface IObjectivesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetObjectiveForViewDto>> GetAll(GetAllObjectivesInput input);
		Task CreateObjectiveList(CreateOrEditObjectiveDto input);
		Task<List<GetObjectiveForViewDto>> GetKeyResults(int? id);
        Task CreateList(List<CreateOrEditObjectiveDto> input);
        Task<List<CreateOrEditObjectiveDto>> MasterStrategyHub(int? id,long? OrganizationUnitId);
        Task<IEnumerable<SelectListItem>> GetAllStrategyList();
        Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllStrategy();

        Task<PagedResultDto<GetObjectiveForViewDto>> GetAllProjects(GetAllObjectivesInput input);
		Task<List<CreateOrEditObjectiveDto>> GetAllKeyResults(int? ParentId);
        Task<GetObjectiveForEditOutput> GetObjectiveForEdit(EntityDto input);
		Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllStrategicObjective();
		Task UpdateStatus(UpdateObjectiveStatusDto input);
        Task CreateOrEditPerspective(CreateOrEditObjectiveDto input);
		Task CreateOrEditStrategicObjective(CreateOrEditObjectiveDto input);
		Task<List<IncidentFileDto>> GetObjectiveFiles(int? id);
		Task<string> UploadDocument(IFormFile files, string documentFolder);
        Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllSpaceForTableDropdown();
        Task<List<ObjectiveDto>> GetAllPerspective(int? Type,int? Id);
        Task<object> CreateOrEdit(CreateOrEditObjectiveDto input);

		Task Update(ProgressObjectiveDto input);

		Task<IEnumerable<Employee>> UserListWithDepartment();

		Task<object> GetAllObjective(int input);
		Task<List<DashboardStrategyDto>> GetAllData();

        Task<GetObjectiveForViewDto> LinkedObjective(int?[] id);
		Task<GetObjectiveForViewDto> PerspectiveObjective(int? id);


        Task<GetObjectiveForViewDto> GetObjective(int? id);
		//Task<GetObjectiveForViewDto> GetObjective();


		Task<object> Delete(EntityDto input);

        Task<FileDto> GetObjectivesToExcel(GetAllObjectivesForExcelInput input);

		
		Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllObjectiveLevelForTableDropdown(int? Type);
		Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllProjectForTableDropdown();

        Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllCorporateObjectiveForTableDropdown();

		Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown();

		Task<IEnumerable<SelectListItem>> GetAllCompaniesForTableDropdown();

		Task<OrganizationUnitDetailsDto> GetOrganizationUnitDetailsById(long id);

		Task<List<ObjectiveUserLookupTableDto>> GetAllUserForTableDropdownByDepartment(long Id);

		Task<List<ObjectiveUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<ObjectiveTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();

		Task<dynamic> ByObjectiveDepartmentCount();

		Task<dynamic> ByObjectiveLevelCount();
		Task<ObjectiveDto> GetObjectiveTree1(int? id);
        Task<List<ObjectiveDto>> GetObjectiveTree(int Id);

        //Task GetObjectiveTree(int? id);
        Task<List<ObjectiveDto>> GetAllObjective();
		Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllObjectiveLevelForTableDropdown1();
		Task<List<GetOrganizationUnitDto>> GetAllDepartmentForTableDropdown1();

    }
}