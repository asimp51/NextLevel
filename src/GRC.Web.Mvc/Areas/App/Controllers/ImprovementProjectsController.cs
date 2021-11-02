using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ImprovementProjects;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Improvement;
using GRC.Improvement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using GRC.MRM.Dtos;
using Abp.Runtime.Validation;
using Abp.Domain.Repositories;
using GRC.MRM;
using GRC.Common;
using GRC.Authorization.Users;
using Microsoft.Extensions.Hosting;
using System.Linq;
using GRC.Web.Areas.App.Models.Todolists;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ImprovementProjects)]
    public class ImprovementProjectsController : GRCControllerBase
    {
        private readonly IImprovementProjectsAppService _improvementProjectsAppService;
		private readonly IRepository<AgendaTask> _agendaTaskRepository;
		private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
		private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IHostEnvironment _env;
		private readonly IApplicationCommentsesAppService _applicationCommentsesAppService;
		private readonly ITodolistsAppService _todolistsAppService;
		public ImprovementProjectsController(ITodolistsAppService todolistsAppService, IApplicationCommentsesAppService applicationCommentsesAppService, IHostEnvironment env, IRepository<User, long> lookup_userRepository, IRepository<ApplicationComments> applicationCommentsRepository, IRepository<AgendaTask> agendaTaskRepository, IImprovementProjectsAppService improvementProjectsAppService)
        {
            _improvementProjectsAppService = improvementProjectsAppService;
			_agendaTaskRepository = agendaTaskRepository;
			_applicationCommentsRepository = applicationCommentsRepository;
			_lookup_userRepository = lookup_userRepository;
			_env = env;
			_applicationCommentsesAppService = applicationCommentsesAppService;
			_todolistsAppService = todolistsAppService;
		}

        public ActionResult Index()
        {
            var model = new ImprovementProjectsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

		public ActionResult Setup()
		{

			var model = new ImprovementProjectsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}
		[AbpMvcAuthorize(AppPermissions.Pages_ImprovementProjects_Create, AppPermissions.Pages_ImprovementProjects_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetImprovementProjectForEditOutput getImprovementProjectForEditOutput;

				if (id.HasValue){
					getImprovementProjectForEditOutput = await _improvementProjectsAppService.GetImprovementProjectForEdit(new EntityDto { Id = (int) id });
				}
				else {
				getImprovementProjectForEditOutput = new GetImprovementProjectForEditOutput {
					ImprovementProject = new CreateOrEditImprovementProjectDto(),
					

				};
				getImprovementProjectForEditOutput.ImprovementProject.StartDate = DateTime.Now;
				getImprovementProjectForEditOutput.ImprovementProject.EndDate = DateTime.Now;
				}

			var viewModel = new CreateOrEditImprovementProjectViewModel()
			{
				ImprovementProject = getImprovementProjectForEditOutput.ImprovementProject,
				TblTeamTeamName = getImprovementProjectForEditOutput.TblTeamTeamName,
				UserName = getImprovementProjectForEditOutput.UserName,
				UserName2 = getImprovementProjectForEditOutput.UserName2,
				OrganizationUnitDisplayName = getImprovementProjectForEditOutput.OrganizationUnitDisplayName,
				UserName3 = getImprovementProjectForEditOutput.UserName3,
				ProjectTypeName = getImprovementProjectForEditOutput.ProjectTypeName,
				ProjectSubTypeName = getImprovementProjectForEditOutput.ProjectSubTypeName,
				ImprovementProjectTblTeamList = await _improvementProjectsAppService.GetAllTblTeamForTableDropdown(),
				ImprovementProjectUserList = await _improvementProjectsAppService.GetAllUserForTableDropdown(),
				ImprovementProjectOrganizationUnitList = await _improvementProjectsAppService.GetAllOrganizationUnitForTableDropdown(),
				ImprovementProjectProjectTypeList = await _improvementProjectsAppService.GetAllProjectTypeForTableDropdown(),
				ImprovementProjectProjectSubTypeList = await _improvementProjectsAppService.GetAllProjectSubTypeForTableDropdown(),
				GoalList = await _improvementProjectsAppService.GetAllGoalForTableDropdown(),
				RequiredResouseList = await _improvementProjectsAppService.GetAllRequiredResouseForTableDropdown(),
				ProjectBudget = new CreateOrEditProjectBudgetDto(),
				TaskList = new List<CreateOrEditAgendaTaskDto>(),
				ProjectBudgetList = new List<CreateOrEditProjectBudgetDto>(),
				TodoList = new List<CreateOrEditTodolistDto>(),
				TaskSingle = new CreateOrEditAgendaTaskDto()

		};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewImprovementProject(int id)
        {
			var getImprovementProjectForViewDto = await _improvementProjectsAppService.GetImprovementProjectForView(id);

            var model = new ImprovementProjectViewModel()
            {
                ImprovementProject = getImprovementProjectForViewDto.ImprovementProject
                , TblTeamTeamName = getImprovementProjectForViewDto.TblTeamTeamName 

                , UserName = getImprovementProjectForViewDto.UserName 

                , UserName2 = getImprovementProjectForViewDto.UserName2 

                , OrganizationUnitDisplayName = getImprovementProjectForViewDto.OrganizationUnitDisplayName 

                , UserName3 = getImprovementProjectForViewDto.UserName3 

                , ProjectTypeName = getImprovementProjectForViewDto.ProjectTypeName 

                , ProjectSubTypeName = getImprovementProjectForViewDto.ProjectSubTypeName 

            };

            return View(model);
        }
		[HttpPost]
		public async Task<ViewComponentResult> UpdateListing()
		{


			return ViewComponent("ProjectListing", 10);
		}

		[HttpPost]
		public async Task<PartialViewResult> GetProjectKR(int? id)
		{
			
			//foreach (var itm in AgendaTask)
			//{
			//	var data = await _todolistsAppService.GetAllTodo(itm.Id.Value);
			//	var abc = data;
			//}
			//var TodoList = new CreateOrEditTodolistViewModel()
			//{
			//	Todolist = new CreateOrEditTodolistDto(),
			//	TodolistUserList = await _todolistsAppService.GetAllUserForTableDropdown(),
			//};
			var viewModel = new CreateOrEditImprovementProjectViewModel()
			{
				ImprovementProject = new CreateOrEditImprovementProjectDto { Id = id },

				MasterRecordId = id,
			};




			return PartialView("_GetProjectKR", viewModel);
		}

		[HttpPost]
		[DisableValidation]
		public async Task<PartialViewResult> GetReport(CreateOrEditImprovementProjectDto obj)
		{
			
			return PartialView("_ImpReport", obj);
		}
		[HttpPost]
		public async Task<ViewComponentResult> GetTeamPic(int? id)
		{


			return ViewComponent("ImprovementProjectTeamListing", new { id = id });
		}
	}
}