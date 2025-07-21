using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using GRC.DocumentControl.Dtos;
using GRC.Common.Dtos;
using GRC.InternalAudit.Dtos;
using GRC.Authorization.Users.Profile.Dto;

namespace GRC.MRM
{
    public interface ITodolistsAppService : IApplicationService 
    {
        Task UploadImage(UpdateProfilePictureInput input);
        Task<PagedResultDto<GetTodolistForViewDto>> GetAll(GetAllTodolistsInput input);
        Task<PagedResultDto<GetTodolistForViewDto>> GetAllModule(GetAllTodolistsInput input);
        Task<GetTodolistForViewDto> GetTodolistForView(int id);
        Task<List<TodolistDto>> GetTodoTree(int Id);
        Task<List<GetTodolistForViewDto>> GetTasks();
        Task<List<GetTodolistForViewDto>> GetFilteredTasks(int? assignedBy, int? assignedTo, int? status, int? priority, DateTime? from, DateTime? to, DateTime? dueFrom, DateTime? dueTo, string title, bool showAllForManager = false);
        Task CreateList(List<CreateOrEditTodolistDto1> input);
        Task<List<long?>> GetAllUserForTableDropdown(int taskId);
        Task updateTaskHistory(UpdateHistory input);
        Task<List<MyTodolistDto>> GetMyTasks();
        Task<object> UpdateWeightage(UpdateWeightage input);
        Task UpdateFavorite(UpdateFavorite input);
        Task<object> GetAllTodo(int TaskId, int ModuleId);
        Task<PagedResultDto<GetTodolistForViewDto>> GetModuleTodo(GetAllTodolistsInput input);

        Task<IEnumerable<Employee>> UserListWithDepartment();

        Task<GetApplicationCommentsForViewDto> GetApplicationCommentsForView(int id);


        Task<GetTodolistForEditOutput> GetTodolistForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditTodolistDto1 input);

		Task Delete(EntityDto input);

        Task<object> Update(CreateOrEditTodolistDto1 input);
        Task<object> UpdateTaskProgress(EntityDto Id);

        Task UpdateProgress(CreateOrEditTodolistDto1 input);

        Task AddDocTask(CreateOrEditTodolistDto1 input);


		Task<FileDto> GetTodolistsToExcel(GetAllTodolistsForExcelInput input);

		
		Task<List<TodolistUserLookupTableDto>> GetAllUserForTableDropdown();
        Task<List<GetTodolistForViewDto>> TodoCountbyHazard(int Id);
        Task<dynamic> TodoCountbyStatus();

        Task<dynamic> TodoUserStatus();
        Task<dynamic> TodoRiskCountbyStatus(int RiskId);

        Task<dynamic> TodoRiskUserStatus(int RiskId);
        Task<dynamic> RiskTaskCount(int RiskId);
        Task<TodoUserTaskStatusDto> TodoSpecificeUserStatus(int? assignedTo1);
        Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
        Task<IEnumerable<SelectListItem>> UserListWithDesignationByCompany(string companyId);
        Task<IEnumerable<SelectListItem>> UserListWithDepartmentCompany(string companyId);
        Task<List<TodoListDepartmentDto>> GetAllDeparmentByCompany(string companyId);

        Task<List<TodolistUserLookupTableDto>> GetAllUserForDeparmentTableDropdown(int deparment, string companyId);
        Task<List<TodolistUserLookupTableDto>> GetAllUserForDeparmentTableDropdownM(string deparment, string companyId);

        Task<List<TodoListDepartmentDto>> GetAllDepartment();
        Task<List<TodolistUserLookupTableDto>> GetAllUserForTableDropdownAssignTo();
        Task<List<TodolistUserLookupTableDto>> GetAllUserForTableDropdownAssignedBy();
        Task<List<TodolistUserLookupTableDto>> GetAllUserForDeparmentTableDropdownDep(string deparment);
        //Task<List<TodolistDto>> GetTaskByReport(string? Assignedby, string? assignedTo1, string? Status, string? Priority,
        //                               DateTime? From, DateTime? To, string? Title, string? companyID, string? departmentID);
        Task<List<TodolistDto>> GetTaskByReport(string Assignedby, string assignedTo1, string Status, string Priority,
                                       DateTime? From, DateTime? To, string Title, string companyID, string departmentID);

        Task<List<TodolistDto>> TaskReportFilter(string Assignedby, string assignedTo1, string Status, string Priority,
                                       DateTime? From, DateTime? To, string Title, string companyID, string departmentID);
    }
}