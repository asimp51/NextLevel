using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Authorization.Users.Dto;
using GRC.LookUps.Dtos;
using GRC.DocumentControl.Dtos;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.TrainingManagement
{
    public interface ITrainingsAppService : IApplicationService
    {
        Task<DepartmentChartData> GetDepartmentChartData();
        Task<DepartmentChartData> GetDesignationChartData();

        Task<PagedResultDto<GetTrainingForViewDto>> GetAll(GetAllTrainingsInput input);
        Task<PagedResultDto<GetTrainingForViewDto>> GetAllUserTraining(GetAllTrainingsInput input);

        Task<PagedResultDto<UserListDto>> GetAllPersonnel(GetUsersInput input);
        //Task<PagedResultDto<GetTrainingForViewDto>> GetAllRole(GetAllTrainingsInput input);

        Task<PagedResultDto<GetLTDesignationForViewDto>> GetAllDesignation(GetAllLTDesignationsInput input);
        Task<PagedResultDto<GetDepartmentForViewDto>> GetAllDepartment(GetAllDepartmentInput input);
        Task<GetTrainingForViewDto> GetTrainingForView(int id);

        Task<dynamic> GetTrainingList(int id);
        Task<dynamic> GetDesignationTrainingList(int id);
        Task<dynamic> GetDepartmentTrainingList(int id);

        Task<List<SkillSetDto>> GetTrainingMatrix(long?[] UserIds, int?[] SkillSetIds, long?[] DepartmentIds, bool isSelf = true, DateTime? from = null, DateTime? to = null);

		Task<GetTrainingForEditOutput> GetTrainingForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditTrainingDto input);

        Task<IEnumerable<SelectListItem>> UserListWithDepartment();
        Task Delete(EntityDto input);
        Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
        Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllSkillSetForTableDropdown();
        Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllCompaniesForTableDropdown();

        Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllTrainingForTableDropdown();

        Task<FileDto> GetTrainingsToExcel(GetAllTrainingsForExcelInput input);

    }
}