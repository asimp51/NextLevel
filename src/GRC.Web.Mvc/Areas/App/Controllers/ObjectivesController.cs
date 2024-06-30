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
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Rendering;
using Azure.AI.OpenAI;
using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using GRC.MultiTenancy.Dto;
using GRC.MultiTenancy;
using GRC.Web.Areas.App.Models.RiskAppetites;
using DevExpress.DashboardWeb;
using GRC.LookUps.Dtos;
using GRC.WorkManagement.Dtos;
using GRC.RiskManagement.Dtos;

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
		private readonly IRepository<LinkedObjective> _linkedObjectiveRepository;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly TenantManager _tenantManager;

        public ObjectivesController(TenantManager tenantManager,IAppConfigurationAccessor configurationAccessor, IRepository<LinkedObjective> linkedObjectiveRepository,IRepository<KeyResult> keyResultRepository,IRepository<LinkedCorporateObjective> linkedCorporateObjectiveRepository,IRepository<CorporateObjective> corporateObjectiveRepository,ITodolistsAppService todolistsAppService,IApplicationCommentsesAppService applicationCommentsesAppService,IHostEnvironment env, IRepository<User, long> lookup_userRepository, IRepository<ApplicationComments> applicationCommentsRepository,IRepository<AgendaTask> agendaTaskRepository,IObjectivesAppService objectivesAppService)
        {
            _appConfiguration = configurationAccessor.Configuration;
            _objectivesAppService = objectivesAppService;
			_agendaTaskRepository = agendaTaskRepository;
			_tenantManager = tenantManager;
            _applicationCommentsRepository = applicationCommentsRepository;
			_lookup_userRepository = lookup_userRepository;
			_env = env;
			_applicationCommentsesAppService = applicationCommentsesAppService;
			_todolistsAppService = todolistsAppService;
			_corporateObjectiveRepository = corporateObjectiveRepository;
			_linkedCorporateObjectiveRepository = linkedCorporateObjectiveRepository;
			_keyResultRepository = keyResultRepository;
			_linkedObjectiveRepository = linkedObjectiveRepository;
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

        public async Task<ActionResult> StrategyHub(int? id)
        {
            GetObjectiveForEditOutput getObjectiveForEditOutput;


            if (id.HasValue)
            {
                getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int)id });

            }
            else
            {
                getObjectiveForEditOutput = new GetObjectiveForEditOutput
                {
                    Objective = new CreateOrEditObjectiveDto(),

                };
                getObjectiveForEditOutput.Objective.FromDate = DateTime.Now;
                getObjectiveForEditOutput.Objective.ToDate = DateTime.Now;

            }


			var viewModel = new CreateOrEditObjectiveViewModel()
			{
				Objective = getObjectiveForEditOutput.Objective,
				TenantStrategy = ObjectMapper.Map<TenantEditStrategyDto>(_tenantManager.GetById(AbpSession.TenantId.Value)),

            };

            return View(viewModel);
        }
        public async Task<PartialViewResult> MasterStrategyHubSelection(int? id)
        {


            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                KeyResult = await _objectivesAppService.MasterStrategyHub(id),

            };




            return PartialView("_MasterStrategyHubSelection", viewModel);
        }
        public async Task<PartialViewResult> MasterStrategyHub()
        {
           

            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                SpaceList = await _objectivesAppService.GetAllStrategy(),
                TenantStrategy = ObjectMapper.Map<TenantEditStrategyDto>(_tenantManager.GetById(AbpSession.TenantId.Value)),

            };


            
            
            return PartialView("_MasterStrategyHub", viewModel);
        }



        [AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetObjectiveForEditOutput getObjectiveForEditOutput;
			List<ObjectiveUserLookupTableDto> ObjectiveUserList = null;
			List<CreateOrEditObjectiveDto> task = new List<CreateOrEditObjectiveDto>();
            CreateOrEditObjectiveDto Singletask = new CreateOrEditObjectiveDto();
			List<int> CorporateObjective = null;


			if (id.HasValue){
					getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int) id });
				//ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdownByDepartment(getObjectiveForEditOutput.Objective.OrganizationUnitId.Value);
				//task = ObjectMapper.Map<List<CreateOrEditKeyResultDto>>(from m in _agendaTaskRepository.GetAll()
				//														 where m.MasterRecordId == id
				//														 select m).ToList();
				//CorporateObjective = (from m in _linkedCorporateObjectiveRepository.GetAll()
				//					  where m.ObjectiveId == id
				//					  select m.Id).ToList();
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
			//	ObjectiveObjectiveLevelList = await _objectivesAppService.GetAllObjectiveLevelForTableDropdown(),
				ObjectiveOrganizationUnitList = await _objectivesAppService.GetAllOrganizationUnitForTableDropdown(),
				ObjectiveUserList = await _objectivesAppService.UserListWithDepartment(),// await _objectivesAppService.GetAllUserForTableDropdown(),
				ObjectiveTblTeamList = await _objectivesAppService.GetAllTblTeamForTableDropdown(),
				KeyResult = task,
				CorporateObjectiveList= await _objectivesAppService.GetAllCorporateObjectiveForTableDropdown(),
				KeyResultSingle = Singletask,
				LinkedCorporateObjective = CorporateObjective

			};

			return View(viewModel);
			}
        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Strategy");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;

            return View(workingMode);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
		public async Task<PartialViewResult> CreateOrEditModal(int? id,int? type)
		{
			GetObjectiveForEditOutput getObjectiveForEditOutput;
			List<ObjectiveUserLookupTableDto> ObjectiveUserList = null;
			List<int> CorporateObjective = null;
            WeekdayDto[] WeekDays = null;

            ViewBag.data = _linkedObjectiveRepository.GetAll().Where(c => c.ObjectiveId == id && c.LinkedObjectiveType == 1).Select(c => c.LinkedObjectiveId).ToList();

            if (id.HasValue)
			{
				getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int)id });
				//ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdownByDepartment(getObjectiveForEditOutput.Objective.OrganizationUnitId.Value);
				//task = ObjectMapper.Map<List<CreateOrEditKeyResultDto>>(from m in _agendaTaskRepository.GetAll()
				//														 where m.MasterRecordId == id
				//														 select m).ToList();
				//CorporateObjective = (from m in _linkedCorporateObjectiveRepository.GetAll()
				//					  where m.ObjectiveId == id
				//					  select m.Id).ToList();
			}
			else
			{
				getObjectiveForEditOutput = new GetObjectiveForEditOutput
				{
					Objective = new CreateOrEditObjectiveDto(),
                    WorkingDays = WeekDays

                };
				ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdown();
				getObjectiveForEditOutput.Objective.FromDate = DateTime.Now;
				getObjectiveForEditOutput.Objective.ToDate = DateTime.Now;
                getObjectiveForEditOutput.Objective.Type = type;

            }


            var viewModel = new CreateOrEditObjectiveViewModel()
			{
				Objective = getObjectiveForEditOutput.Objective,
				ObjectiveLevelLevelName = getObjectiveForEditOutput.ObjectiveLevelLevelName,
				OrganizationUnitDisplayName = getObjectiveForEditOutput.OrganizationUnitDisplayName,
				UserName = getObjectiveForEditOutput.UserName,
                WorkingDays = getObjectiveForEditOutput.WorkingDays,
                TblTeamTeamName = getObjectiveForEditOutput.TblTeamTeamName,
				ObjectiveObjectiveLevelList = await _objectivesAppService.GetAllObjectiveLevelForTableDropdown(type),
				ObjectiveOrganizationUnitList = await _objectivesAppService.GetAllOrganizationUnitForTableDropdown(),
                StrategyList = await _objectivesAppService.GetAllStrategyList(),
				SpaceList= await _objectivesAppService.GetAllSpaceForTableDropdown(),
                ObjectiveUserList = await _objectivesAppService.UserListWithDepartment(),// await _objectivesAppService.GetAllUserForTableDropdown(),
				ObjectiveTblTeamList = await _objectivesAppService.GetAllTblTeamForTableDropdown(),
				CorporateObjectiveList = await _objectivesAppService.GetAllCorporateObjectiveForTableDropdown(),
				LinkedCorporateObjective = CorporateObjective

			};

			return PartialView("CreateOrEditModal", viewModel);
		}


        [AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
        public async Task<PartialViewResult> AddStrategy(int? id)
        {
            GetObjectiveForEditOutput getObjectiveForEditOutput;


            if (id.HasValue)
            {
                getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int)id });
                ViewBag.data = _linkedObjectiveRepository.GetAll().Where(c => c.ObjectiveId == id && c.LinkedObjectiveType == 1).Select(c => c.LinkedObjectiveId).ToList();


            }
            else
            {
                getObjectiveForEditOutput = new GetObjectiveForEditOutput
                {
                    Objective = new CreateOrEditObjectiveDto()
                };
              //  getObjectiveForEditOutput.Objective.FromDate = DateTime.Now;
              //  getObjectiveForEditOutput.Objective.ToDate = DateTime.Now;

            }


            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                Objective = getObjectiveForEditOutput.Objective,

            };

            return PartialView("AddStrategy", viewModel);
        }

        public async Task<PartialViewResult> AddStrategyObjective(int? Id)
        {
            var model = new ObjectiveViewModel
            {
                Objectives = await _objectivesAppService.GetAllPerspective((int?)GRC.Status.ModuleStatusNames.ObjectiveType.Perspective,Id),
            };

            return PartialView("_AddStrategyObjective", model);
        }

		[HttpPost]
        public async Task<JsonResult> UpdateSpaceDLL()
        {

			var Spaces = await _objectivesAppService.GetAllSpaceForTableDropdown();
           

            return Json(Spaces);
        }

        
        [HttpPost]
		public async Task<PartialViewResult> GetKR(int? id, int? creatorId)
		{
			var KR = await _objectivesAppService.GetAllKeyResults(id);
            
            var TodoList = new CreateOrEditTodolistViewModel()
            {
                Todolist = new CreateOrEditTodolistDto(),
                TodolistUserList = await _todolistsAppService.UserListWithDepartment(),
            };
            var viewModel = new CreateOrEditObjectiveViewModel()
			{
				Objective = new CreateOrEditObjectiveDto { Id= id },
				MasterRecordId= id,
                CreatorId = creatorId,
                KeyResult = KR
            };
			ViewBag.data = _linkedObjectiveRepository.GetAll().Where(c => c.ObjectiveId == id && c.LinkedObjectiveType == 1).Select(c => c.LinkedObjectiveId).ToList();




			return PartialView("_GetKR", viewModel);
		}


        public async Task GetSuggestions(string Activityname)
        {
            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");
  
            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            OpenAIClient client = null;
			var tenant = _tenantManager.GetById(AbpSession.TenantId.Value);
            try
            {
                client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                Messages =
                {
                //  new ChatMessage(ChatRole.System, "assistant is an enterprise risk management specialist familiar with all risk assessment models and methodologies."),
                //    new ChatMessage(ChatRole.User, "When asked about critical risk identification, answer in a comprehensive and concise manner in a list format of up to 8 items. Do not use *"),

                        new ChatMessage(ChatRole.User, "List 3-4 concise strategic goals for " + Activityname + "  over the next  "+ 5 +" year, horizon, aligned with our mission "+tenant.Mission +". Begin each goal with a number (1., 2., etc.) and limit each to a maximum of two sentences without including additional explanations."),
                },
                MaxTokens = 400,
                Temperature = (float)0.7,

                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0,
            };

            await foreach (StreamingChatCompletionsUpdate chatUpdate in client.GetChatCompletionsStreaming(chatCompletionsOptions))
            {
                if (chatUpdate.Role.HasValue)
                {
                    //   await Response.WriteAsync($"data: {chatUpdate.Role.Value.ToString().ToUpperInvariant()}: \n\n");
                }
                if (!string.IsNullOrWhiteSpace(chatUpdate.ContentUpdate))
                {
                    await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");
                    await response.Body.FlushAsync();


                }
                else if (chatUpdate.FinishReason != null && chatUpdate.FinishReason.Value == "stop")
                {
                    await response.WriteAsync($"data: {chatUpdate.FinishReason.Value}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();
                }


            }

           
        }


        [HttpPost]
		public async Task<PartialViewResult> GetReport(CreateOrEditObjectiveDto obj)
		{

           
            return PartialView("_ObjReport", obj);
		}


		[HttpPost]
		public async Task<PartialViewResult> GetComments(ApplicationCommentsDto input)
		{
			input.ModuleId = 2;
			var UserComment = await _applicationCommentsesAppService.GetAllComments(input);

			return PartialView("_GetComments", UserComment);
		}
		[HttpPost]
		public async Task<ViewComponentResult> KeyResultsVC(int? id)
		{


			return ViewComponent("KeyResults", new { MasterRecordId = id });
		}

        public async Task<PartialViewResult> GetActionPlanModal(int? MasterId)
        {
			ViewBag.MasterId= MasterId;

            return PartialView("_GetActionPlanModal");
        }
        public async Task GetActionPlan(string Task)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            OpenAIClient client = null;

            try
            {
                client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                Messages =
                {
    //new ChatMessage(ChatRole.User, "please answer in a two-column table in which first column will for input checkbox with incremental value with no title. Start your answer with the HTML table.No need to write any paragraphs before or after the table."),

                        new ChatMessage(ChatRole.User, "Create an action plan list of 8 (titles only ) for the following task " + Task + "."),                },
                MaxTokens = 250,
                Temperature = (float)0.7,

                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0,

            };

            await foreach (StreamingChatCompletionsUpdate chatUpdate in client.GetChatCompletionsStreaming(chatCompletionsOptions))
            {
                if (chatUpdate.Role.HasValue)
                {
                    //   await Response.WriteAsync($"data: {chatUpdate.Role.Value.ToString().ToUpperInvariant()}: \n\n");
                }
                if (!string.IsNullOrWhiteSpace(chatUpdate.ContentUpdate) && chatUpdate.ContentUpdate!="\n")
                {
                    await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");
                    await response.Body.FlushAsync();


                }
                else if (chatUpdate.FinishReason != null && chatUpdate.FinishReason.Value == "stop")
                {
                    await response.WriteAsync($"data: {chatUpdate.FinishReason.Value}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();
                }
             


            }
         
        }


        public async Task GetObjective(string Strategy)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            OpenAIClient client = null;

            try
            {
                client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                Messages =
                {
    //new ChatMessage(ChatRole.User, "please answer in a two-column table in which first column will for input checkbox with incremental value with no title. Start your answer with the HTML table.No need to write any paragraphs before or after the table."),

                        new ChatMessage(ChatRole.User, "Create objective list of 4 (titles only ) for the following Strategic goal " + Strategy + "."),                },
                MaxTokens = 250,
                Temperature = (float)0.7,

                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0,

            };

            await foreach (StreamingChatCompletionsUpdate chatUpdate in client.GetChatCompletionsStreaming(chatCompletionsOptions))
            {
                if (chatUpdate.Role.HasValue)
                {
                    //   await Response.WriteAsync($"data: {chatUpdate.Role.Value.ToString().ToUpperInvariant()}: \n\n");
                }
                if (!string.IsNullOrWhiteSpace(chatUpdate.ContentUpdate) && chatUpdate.ContentUpdate != "\n")
                {
                    await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");
                    await response.Body.FlushAsync();


                }
                else if (chatUpdate.FinishReason != null && chatUpdate.FinishReason.Value == "stop")
                {
                    await response.WriteAsync($"data: {chatUpdate.FinishReason.Value}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();
                }



            }

        }


        public async Task<PartialViewResult> GetKeyResultModal(int? MasterId)
        {
            ViewBag.MasterId = MasterId;

            return PartialView("_GetKeyResultModal");
        }
        public async Task GetKeyResults(string obj)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            OpenAIClient client = null;

            try
            {
                client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                Messages =
                {
    //new ChatMessage(ChatRole.User, "please answer in a two-column table in which first column will for input checkbox with incremental value with no title. Start your answer with the HTML table.No need to write any paragraphs before or after the table."),

                    new ChatMessage(ChatRole.User, "Suggest 4 key results without number and asterisks for the following objective: " + obj) 
                },
                MaxTokens = 250,
                Temperature = (float)0.7,

                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0,

            };

            await foreach (StreamingChatCompletionsUpdate chatUpdate in client.GetChatCompletionsStreaming(chatCompletionsOptions))
            {
                if (chatUpdate.Role.HasValue)
                {
                    //   await Response.WriteAsync($"data: {chatUpdate.Role.Value.ToString().ToUpperInvariant()}: \n\n");
                }
                if (!string.IsNullOrWhiteSpace(chatUpdate.ContentUpdate) && chatUpdate.ContentUpdate != "\n")
                {
                    await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");
                    await response.Body.FlushAsync();


                }
                else if (chatUpdate.FinishReason != null && chatUpdate.FinishReason.Value == "stop")
                {
                    await response.WriteAsync($"data: {chatUpdate.FinishReason.Value}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();
                }



            }

        }



        [HttpPost]
		public async Task<ViewComponentResult> GetTeamPic(int? id)
		{


			return ViewComponent("ObjectiveTeamListing", new { id = id });
		}
		[HttpPost]
		public async Task<PartialViewResult> LinkedObjectiveModal()
		{


			return PartialView("_LinkedObjectiveModal");
		}
		[HttpPost]
		public async Task<PartialViewResult> UNLinkedObjectiveModal()
		{


			return PartialView("_UNLinkedObjectiveModal");
		}
		[HttpPost]
		public async Task<ViewComponentResult> UNLinkedObjectives(int?[] ObjectiveId)
		{


			return ViewComponent("UNLinkedObjective", new { ObjectiveId = ObjectiveId });
		}
		[HttpPost]
		public async Task<PartialViewResult> UNLinkedObjective(int?[] ObjectiveId)
		{
			ViewBag.data = ObjectiveId;

			return PartialView("UNLinkedObjective");
		}

		[HttpPost]
		public async Task<ViewComponentResult> GetKeyResult(string data)
		{

			return ViewComponent("ObjectiveListing", new { data = data });
		}


		[HttpPost]
		public async Task<ViewComponentResult> LinkedObjective(int?[] ObjectiveId, bool IsList,bool IsSelected)
		{


			return ViewComponent("LinkedObjective", new { ObjectiveId = ObjectiveId, IsList= IsList, IsSelected= IsSelected });
		}
		[HttpPost]
		public async Task<ViewComponentResult> UpdateCommentVC(int? MasterRecordId,int? ModuleId)
		{

			return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = ModuleId });
		}
		[HttpPost]
		public async Task<ViewComponentResult> UpdateTodoVC(int? TaskId, int ModuleId)
		{

			return ViewComponent("AppTodo", new { TaskId = TaskId, ModuleId= ModuleId });
		}

		//[HttpPost]
		//public async Task<ActionResult> ByObjectiveDepartmentCount()
		//{
		//	IEnumerable<dynamic> DMCategoryByDepartmentChart = await _documentManagementsAppService.DMCategoryByDepartmentChart();

		//	if (DMCategoryByDepartmentChart.Count() != 0)
		//	{

		//		ViewBag.DMCategoryByDepartmentChart = JsonConvert.SerializeObject(ChartData(DMCategoryByDepartmentChart));
		//	}
		//	return PartialView("_DMCategoryByDepartmentChart");
		//}


		[HttpPost]
		public async Task<ActionResult> ByObjectiveLevelCount()
		{
			IEnumerable<dynamic> ByObjectiveLevelCount = await _objectivesAppService.ByObjectiveLevelCount();

			if (ByObjectiveLevelCount.Count() != 0)
			{

				ViewBag.ByObjectiveLevelCount = JsonConvert.SerializeObject(ChartData(ByObjectiveLevelCount));
			}
			return PartialView("_ByObjectiveLevelCount");
		}

		[HttpPost]
		public async Task<ActionResult> ByObjectiveDepartmentCount()
		{
			IEnumerable<dynamic> ByObjectiveDepartmentCount = await _objectivesAppService.ByObjectiveDepartmentCount();

			if (ByObjectiveDepartmentCount.Count() != 0)
			{

				ViewBag.ByObjectiveDepartmentCount = JsonConvert.SerializeObject(ChartData(ByObjectiveDepartmentCount));
			}
			return PartialView("_ByObjectiveDepartmentCount");
		}
		[HttpPost]
		public async Task<ViewComponentResult> GetStatsVC()
		{

			return ViewComponent("ObjectiveStats");
		}

        public async Task<PartialViewResult> ViewObjective(int id)
        {
			var model = new ObjectiveDto { Id = id };
           
            	return PartialView("ViewObjective", model);
        }
        //[HttpPost]
        //public async Task<ActionResult> GetTree(int LevelId,string timeline)
        //{
        //	var getObjectiveForViewDto = await _objectivesAppService.GetObjective();
        //	var model = new ObjectiveViewModel()
        //	{
        //		Objectives = getObjectiveForViewDto.Objectives

        //	};
        //	return PartialView("_GetTree", model);
        //}

        public static object[] ChartData(dynamic chartdata)
		{

			object[] array = new object[chartdata.Count + 1];
			for (int i = 0; i < 1; i++)
			{
				IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
				object[] array1 = new object[anonymousDictionary.Count];

				int k = 0;
				foreach (var item in anonymousDictionary)
				{

					array1[k] = item.Key;

					k++;

				}
				array[i] = (array1);

			}
			int j = 1;
			for (int i = 0; i < chartdata.Count; i++)
			{
				IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
				object[] array1 = new object[anonymousDictionary.Count];

				int k = 0;
				foreach (var item in anonymousDictionary)
				{

					array1[k] = item.Value;

					k++;

				}
				array[j] = (array1);
				j++;

			}



			return array;
		}


		        public static object[] ChartDataYTD(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];

            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];
                int k = -1;

                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Key;
                    }
                    // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                    k++;
                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];

                int k = -1;
                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Value;
                    }

                    k++;

                }
                array[j] = (array1);
                j++;
            }



            return array;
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