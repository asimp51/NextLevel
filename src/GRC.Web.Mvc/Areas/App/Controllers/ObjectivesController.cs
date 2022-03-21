using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Objectives;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using GRC.MRM;
using Abp.Domain.Repositories;
using GRC.MRM.Dtos;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using GRC.Common;
using GRC.Authorization.Users;
using Microsoft.Extensions.Hosting;
using GRC.Common.Dtos;
using System.IO;
using GRC.Web.Areas.App.Models.Todolists;
using System.Globalization;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Objectives)]
    public class ObjectivesController : GRCControllerBase
    {
        private readonly IObjectivesAppService _objectivesAppService;
		private readonly IRepository<AgendaTask> _agendaTaskRepository;
		private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
		private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IHostEnvironment _env;
		private readonly IApplicationCommentsesAppService _applicationCommentsesAppService;
		private readonly ITodolistsAppService _todolistsAppService;
		private readonly IRepository<CorporateObjective> _corporateObjectiveRepository;
		private readonly IRepository<LinkedCorporateObjective> _linkedCorporateObjectiveRepository;
		private readonly IRepository<KeyResult> _keyResultRepository;

		public ObjectivesController(IRepository<KeyResult> keyResultRepository,IRepository<LinkedCorporateObjective> linkedCorporateObjectiveRepository,IRepository<CorporateObjective> corporateObjectiveRepository,ITodolistsAppService todolistsAppService,IApplicationCommentsesAppService applicationCommentsesAppService,IHostEnvironment env, IRepository<User, long> lookup_userRepository, IRepository<ApplicationComments> applicationCommentsRepository,IRepository<AgendaTask> agendaTaskRepository,IObjectivesAppService objectivesAppService)
        {
            _objectivesAppService = objectivesAppService;
			_agendaTaskRepository = agendaTaskRepository;
			_applicationCommentsRepository = applicationCommentsRepository;
			_lookup_userRepository = lookup_userRepository;
			_env = env;
			_applicationCommentsesAppService = applicationCommentsesAppService;
			_todolistsAppService = todolistsAppService;
			_corporateObjectiveRepository = corporateObjectiveRepository;
			_linkedCorporateObjectiveRepository = linkedCorporateObjectiveRepository;
			_keyResultRepository = keyResultRepository;
		}

        public ActionResult Index()
        {
            var model = new ObjectivesViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

		public ActionResult Setup()
		{

			var model = new ObjectivesViewModel
			{
				FilterText = ""
			};

			return View(model);
		}
		[AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetObjectiveForEditOutput getObjectiveForEditOutput;
			List<ObjectiveUserLookupTableDto> ObjectiveUserList = null;
			List<CreateOrEditKeyResultDto> task = new List<CreateOrEditKeyResultDto>();
			CreateOrEditKeyResultDto Singletask = new CreateOrEditKeyResultDto();
			List<int> CorporateObjective = null;


			if (id.HasValue){
					getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int) id });
				ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdownByDepartment(getObjectiveForEditOutput.Objective.OrganizationUnitId.Value);
				task = ObjectMapper.Map<List<CreateOrEditKeyResultDto>>(from m in _agendaTaskRepository.GetAll()
																		 where m.MasterRecordId == id
																		 select m).ToList();
				CorporateObjective = (from m in _linkedCorporateObjectiveRepository.GetAll()
									  where m.ObjectiveId == id
									  select m.Id).ToList();
			}
			else {
					getObjectiveForEditOutput = new GetObjectiveForEditOutput{
						Objective = new CreateOrEditObjectiveDto()
					};
				ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdown();
				getObjectiveForEditOutput.Objective.FromDate = DateTime.Now;
				getObjectiveForEditOutput.Objective.ToDate = DateTime.Now;
				
				}
			

			var viewModel = new CreateOrEditObjectiveViewModel()
			{
				Objective = getObjectiveForEditOutput.Objective,
				ObjectiveLevelLevelName = getObjectiveForEditOutput.ObjectiveLevelLevelName,
				OrganizationUnitDisplayName = getObjectiveForEditOutput.OrganizationUnitDisplayName,
				UserName = getObjectiveForEditOutput.UserName,
				TblTeamTeamName = getObjectiveForEditOutput.TblTeamTeamName,
				ObjectiveObjectiveLevelList = await _objectivesAppService.GetAllObjectiveLevelForTableDropdown(),
				ObjectiveOrganizationUnitList = await _objectivesAppService.GetAllOrganizationUnitForTableDropdown(),
				ObjectiveUserList = ObjectiveUserList,// await _objectivesAppService.GetAllUserForTableDropdown(),
				ObjectiveTblTeamList = await _objectivesAppService.GetAllTblTeamForTableDropdown(),
				KeyResult = task,
				CorporateObjectiveList= await _objectivesAppService.GetAllCorporateObjectiveForTableDropdown(),
				KeyResultSingle = Singletask,
				LinkedCorporateObjective = CorporateObjective

			};

				return View(viewModel);
			}

		[HttpPost]
		public async Task<PartialViewResult> GetKR(int? id)
		{
            var AgendaTask = ObjectMapper.Map<List<CreateOrEditKeyResultDto>>(from o in await _keyResultRepository.GetAllListAsync()
                                                                               where o.ObjectiveId == id 
                                                                               select o).ToList();
            foreach (var itm in AgendaTask)
            {
                var data = await _todolistsAppService.GetAllTodo(itm.Id.Value);
                var abc = data;
            }
            var TodoList = new CreateOrEditTodolistViewModel()
            {
                Todolist = new CreateOrEditTodolistDto(),
                TodolistUserList = await _todolistsAppService.GetAllUserForTableDropdown(),
            };
            var viewModel = new CreateOrEditObjectiveViewModel()
			{
				Objective = new CreateOrEditObjectiveDto { Id= id },
				MasterRecordId= id,
			};




			return PartialView("_GetKR", viewModel);
		}

		[HttpPost]
		public async Task<PartialViewResult> GetReport(CreateOrEditObjectiveDto obj)
		{

           
            return PartialView("_ObjReport", obj);
		}

		[HttpPost]
		public async Task<PartialViewResult> GetComments(int? MasterRecordId)
		{
			var UserComment = await _applicationCommentsesAppService.GetAllComments(MasterRecordId,2);

			return PartialView("_GetComments", UserComment);
		}

		[HttpPost]
		public async Task<ViewComponentResult> GetTeamPic(int? id)
		{


			return ViewComponent("ObjectiveTeamListing", new { id = id });
		}
		[HttpPost]
		public async Task<ViewComponentResult> UpdateCommentVC(int? MasterRecordId,int? ModuleId)
		{

			return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = ModuleId });
		}
		[HttpPost]
		public async Task<ViewComponentResult> UpdateTodoVC(int? TaskId)
		{

			return ViewComponent("AppTodo", new { TaskId = TaskId });
		}
		//[HttpPost]
		//public async Task<PartialViewResult> GetKR(int id)
		//{
		//	AgendaCommentsDto agendaComments = new AgendaCommentsDto();
		//	agendaComments.Agenda = ObjectMapper.Map<List<AgendaTaskDto>>(from o in await _agendaTaskRepository.GetAllListAsync()
		//																  where o.MasterRecordId == id && o.ModuleId == 2
		//																  select o).ToList();
		//	agendaComments.Comments = ObjectMapper.Map<List<GetApplicationCommentsForViewDto>>(await _applicationCommentsesAppService.GetAllComments(id, 2));

		//	return PartialView("_GetKR", agendaComments);
		//}
	}
}