using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.UI;
using Azure;
using Azure.AI.OpenAI;
using DevExpress.DashboardWeb;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Native;
using DevExpress.XtraReports.Native.CodeCompletion;
using DevExpress.XtraReports.Native.CodeCompletion;
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.UI;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Packaging;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.Configuration;
using GRC.Inspection.Dtos;
using GRC.Inspection.Dtos;
using GRC.LookUps.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.MultiTenancy;
using GRC.MultiTenancy.Dto;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using GRC.OrganizationContext;
using GRC.OrganizationContext;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.Objectives;
using GRC.Web.Areas.App.Models.RiskAppetites;
using GRC.Web.Areas.App.Models.Todolists;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using NPOI.HSSF.Record;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAbpSession _abpSession;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly ICurrentUnitOfWorkProvider _currentUnitOfWork;
        private const string LeftBorderTag = "FakeLeftBorder";
        public ObjectivesController(IAbpSession abpSession,IHttpContextAccessor httpContextAccessor,TenantManager tenantManager, IAppConfigurationAccessor configurationAccessor, IRepository<LinkedObjective> linkedObjectiveRepository, IRepository<KeyResult> keyResultRepository, IRepository<LinkedCorporateObjective> linkedCorporateObjectiveRepository, IRepository<CorporateObjective> corporateObjectiveRepository, ITodolistsAppService todolistsAppService, IApplicationCommentsesAppService applicationCommentsesAppService, IHostEnvironment env, IRepository<User, long> lookup_userRepository, IRepository<ApplicationComments> applicationCommentsRepository, IRepository<AgendaTask> agendaTaskRepository, IObjectivesAppService objectivesAppService, IUnitOfWorkManager unitOfWorkManager,
        ICurrentUnitOfWorkProvider currentUnitOfWork)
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
            _httpContextAccessor = httpContextAccessor;
            _abpSession = abpSession;
            _unitOfWorkManager = unitOfWorkManager;
            _currentUnitOfWork = currentUnitOfWork;
        }

        public async Task<ActionResult> Index()
        {
            var model = new ObjectivesViewModel
            {
                FilterText = "",
                ObjectiveLevelList =  await _objectivesAppService.GetAllObjectiveLevelForDropdown(),
                OrganizationUnitList = await _objectivesAppService.GetAllObjectiveDepartmentForDropdown()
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
                //   TenantStrategy = ObjectMapper.Map<TenantEditStrategyDto>(_tenantManager.GetById(AbpSession.TenantId.Value)),
                StrategyHubOrganizationUnitList = await _objectivesAppService.GetAllCompaniesForTableDropdown(),

            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<JsonResult> GetOrganizationUnitDetails(long id)
        {
            try
            {
                var organizationUnit = await _objectivesAppService.GetOrganizationUnitDetailsById(id);

                return Json(new
                {
                    success = true,
                    data = organizationUnit
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        public async Task<PartialViewResult> MasterStrategyHubSelection(int? id,long? organizationUnitId)
        {


            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                KeyResult = await _objectivesAppService.MasterStrategyHub(id, organizationUnitId),

            };




            return PartialView("_MasterStrategyHubSelection", viewModel);
        }
        public async Task<PartialViewResult> MasterStrategyHub(long? organizationUnitId)
        {
            // Get Vision, Mission, Values from Objectives table instead of tenant table
            var organizationStrategy = new TenantEditStrategyDto();
            if (organizationUnitId.HasValue)
            {
                var organizationData = await _objectivesAppService.GetOrganizationUnitDetailsById(organizationUnitId.Value);
                if (organizationData != null)
                {
                    organizationStrategy.Vision = organizationData.Vision ?? "";
                    organizationStrategy.Mission = organizationData.Mission ?? "";
                    organizationStrategy.Values = organizationData.Values ?? "";
                }
            }

            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                SpaceList = await _objectivesAppService.GetAllStrategy(),
                TenantStrategy = organizationStrategy,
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
                CorporateObjectiveList = await _objectivesAppService.GetAllCorporateObjectiveForTableDropdown(),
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

        /// <summary>
        /// Comprehensive Visual Report - All-in-one objectives report with tree, charts, timeline, and tables
        /// </summary>
        public async Task<ActionResult> ComprehensiveReport()
        {
            var viewModel = new ComprehensiveReportViewModel();

            // Get hierarchical strategy data
            var strategies = await _objectivesAppService.GetAllData();
            viewModel.Strategies = strategies ?? new List<MRM.Dtos.DashboardStrategyDto>();
            viewModel.HierarchyJson = JsonConvert.SerializeObject(strategies);

            // Get department distribution data
            IEnumerable<dynamic> deptData = await _objectivesAppService.ByObjectiveDepartmentCount();
            if (deptData != null && deptData.Any())
            {
                viewModel.DepartmentCountsJson = JsonConvert.SerializeObject(deptData.Select(c => (int)c.Series).ToArray());
                viewModel.DepartmentLabelsJson = JsonConvert.SerializeObject(deptData.Select(c => (string)c.DisplayName).ToArray());
            }

            // Get level distribution data
            IEnumerable<dynamic> levelData = await _objectivesAppService.ByObjectiveLevelCount();
            if (levelData != null && levelData.Any())
            {
                viewModel.LevelCountsJson = JsonConvert.SerializeObject(levelData.Select(c => (int)c.Series).ToArray());
                viewModel.LevelLabelsJson = JsonConvert.SerializeObject(levelData.Select(c => (string)c.LevelName).ToArray());
            }

            // Get all objectives for summary statistics
            var allObjectives = await _objectivesAppService.GetAll(new GetAllObjectivesInput
            {
                MaxResultCount = int.MaxValue,
                SkipCount = 0
            });

            if (allObjectives?.Items != null)
            {
                viewModel.AllObjectives = allObjectives.Items.ToList();
                viewModel.TotalObjectives = allObjectives.TotalCount;

                // Calculate status counts
                viewModel.CompletedCount = allObjectives.Items.Count(o => o.Objective?.Status == 4 || o.Objective?.Progress == 100);
                viewModel.InProgressCount = allObjectives.Items.Count(o => o.Objective?.Status == 2 || (o.Objective?.Progress > 0 && o.Objective?.Progress < 100));
                viewModel.NotStartedCount = allObjectives.Items.Count(o => o.Objective?.Status == 1 || o.Objective?.Progress == 0 || o.Objective?.Progress == null);

                // At risk: in progress but past due date
                viewModel.AtRiskCount = allObjectives.Items.Count(o =>
                    o.Objective?.DueDate.HasValue == true &&
                    o.Objective.DueDate.Value < DateTime.Now &&
                    o.Objective?.Progress < 100);

                // On track: in progress and on schedule
                viewModel.OnTrackCount = allObjectives.Items.Count(o =>
                    o.Objective?.Progress > 0 &&
                    o.Objective?.Progress < 100 &&
                    (o.Objective?.DueDate == null || o.Objective.DueDate.Value >= DateTime.Now));

                // Overdue: past due date and not completed
                viewModel.OverdueCount = allObjectives.Items.Count(o =>
                    o.Objective?.DueDate.HasValue == true &&
                    o.Objective.DueDate.Value < DateTime.Now &&
                    o.Objective?.Status != 4 &&
                    o.Objective?.Progress < 100);

                // Average progress
                var progressValues = allObjectives.Items
                    .Where(o => o.Objective?.Progress.HasValue == true)
                    .Select(o => o.Objective.Progress.Value);
                viewModel.AverageProgress = progressValues.Any() ? (decimal)progressValues.Average() : 0;

                // Total budget - property not available on ObjectiveDto
                viewModel.TotalBudget = 0;

                // Build timeline data for Gantt
                var timelineData = allObjectives.Items
                    .Where(o => o.Objective?.FromDate.HasValue == true || o.Objective?.ToDate.HasValue == true)
                    .Select(o => new
                    {
                        id = o.Objective.Id,
                        title = o.Objective.Title ?? o.Objective.Description,
                        start = o.Objective.FromDate?.ToString("yyyy-MM-dd") ?? o.Objective.StartDate?.ToString("yyyy-MM-dd"),
                        end = o.Objective.ToDate?.ToString("yyyy-MM-dd") ?? o.Objective.EndDate?.ToString("yyyy-MM-dd"),
                        progress = o.Objective.Progress ?? 0,
                        level = o.ObjectiveLevelLevelName,
                        parentId = o.Objective.ParentId,
                        status = o.Objective.Status
                    }).ToList();
                viewModel.TimelineJson = JsonConvert.SerializeObject(timelineData);
            }

            return View(viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? type)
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
                ObjectiveProjectList = await _objectivesAppService.GetAllProjectForTableDropdown(),

                ObjectiveOrganizationUnitList = await _objectivesAppService.GetAllOrganizationUnitForTableDropdown(),
                StrategyList = (type == 4 ? null : await _objectivesAppService.GetAllStrategyList()),
                SpaceList = (type == 4 ? null : await _objectivesAppService.GetAllSpaceForTableDropdown()),
                ObjectiveUserList = await _objectivesAppService.UserListWithDepartment(),// await _objectivesAppService.GetAllUserForTableDropdown(),
                ObjectiveTblTeamList = await _objectivesAppService.GetAllTblTeamForTableDropdown(),
                CorporateObjectiveList = await _objectivesAppService.GetAllCorporateObjectiveForTableDropdown(),
                LinkedCorporateObjective = CorporateObjective

            };

            return PartialView("CreateOrEditModal", viewModel);
        }

        public async Task<ViewComponentResult> ObjectiveCommunication(int? MasterRecordId, int? ModuleId)
        {

            return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = ModuleId });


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
                Objectives = await _objectivesAppService.GetAllPerspective((int?)GRC.Status.ModuleStatusNames.ObjectiveType.Perspective, Id),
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
                Objective = new CreateOrEditObjectiveDto { Id = id },
                MasterRecordId = id,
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
            var tenant = _tenantManager.GetById(AbpSession.TenantId.Value);

            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
            string FinishReason = "stop";
            //ChatMessage[] messages =
            //[
            //    new SystemChatMessage("You are a helpful assistant that helps describe images."),
            //    new UserChatMessage(imagePart, ChatMessageContentPart.CreateTextMessageContentPart("describe this image"))
            //];

            //ChatCompletionOptions options = new ChatCompletionOptions()
            //{
            //    MaxTokens= 2048,
            //    // Other properties can be set here as needed
            //};

            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(
              // System messages represent instructions or other guidance about how the assistant should behave
              //new SystemChatMessage("You are a helpful assistant that talks like a pirate."),
              //// User messages represent user input, whether historical or the most recen tinput
              //new UserChatMessage("Hi, can you help me?"),
              //// Assistant messages in a request represent conversation history for responses
              //new AssistantChatMessage("Arrr! Of course, me hearty! What can I do for ye?"),
              new UserChatMessage("List 3-4 concise strategic goals for " + Activityname + "  over the next  " + 5 + " year, horizon, aligned with our mission " + tenant.Mission + ". Begin each goal with a number (1., 2., etc.) and limit each to a maximum of two sentences without including additional explanations.")
          );

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();

                }
                else
                {
                    foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
                    {

                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();


                        }


                    }
                    //Console.Write(contentPart.Text);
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
            ViewBag.MasterId = MasterId;

            return PartialView("_GetActionPlanModal");
        }
        public async Task GetActionPlan(string Task)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
            string FinishReason = "stop";
            //ChatMessage[] messages =


            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(
              //                new UserChatMessage(@"Please generate an action plan list for: " + Task + @". 
              //Requirements:
              //- Exactly 8 steps
              //- Titles only (no descriptions)
              //")
              new UserChatMessage("Create an action plan list of 8 (Titles only no description) for the following task " + Task + ".")
          );

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();

                }
                else
                {
                    foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
                    {

                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();


                        }


                    }
                }
            }


        }


        public async Task GetObjective(string Strategy)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
            string FinishReason = "stop";
            //ChatMessage[] messages =


            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(

              new UserChatMessage("Create objective list of 4 (titles only ) for the following Strategic goal " + Strategy + ".")
          );

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();

                }
                else
                {
                    foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
                    {

                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();


                        }


                    }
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
            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
            string FinishReason = "stop";
            //ChatMessage[] messages =


            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(

              new UserChatMessage("Suggest 4 key results without number and asterisks for the following objective: " + obj)
          );

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();

                }
                else
                {
                    foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
                    {

                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();


                        }


                    }
                }
            }


        }



      //  [HttpPost]
        //public async Task<ActionResult> UploadFile(IFormCollection form)
        //{

        //    var Id = Convert.ToInt32(form["id"]);
         
        //    var AutoCode = form["autoCode"];


        //    int projectId;
           
          

        //    if (Request.Form.Files.Count > 0)
        //    {
        //        foreach (var itm in Request.Form.Files)
        //        {
        //            ProjectFile Pf = new ProjectFile();
        //            var file = itm;

        //            //Check input
        //            if (file == null)
        //            {
        //                throw new UserFriendlyException(L("File_Empty_Error"));
        //            }

        //            if (file.Length > 10000000) //10MB
        //            {
        //                throw new UserFriendlyException(L("File_SizeLimit_Error"));
        //            }

        //            var URL = await _objectivesAppService.UploadDocument(file, "Objective/" + AutoCode);

        //            Pf.FileExtension = Path.GetExtension(file.FileName);
        //            Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL); ;
        //            Pf.ContentType = file.ContentType;
        //            Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
        //            Pf.DocumentName = Path.GetFileNameWithoutExtension(file.FileName);
        //            Pf.FileSize = file.Length;
        //            Pf.RecordId = (int)Id; //subfolders.FirstOrDefault().Project.Id;
        //            //Pf.DocumentTemplateType = obj.DocumentTemplateType;
        //            //Pf.OrganizationUnitId = obj.OrganizationUnitId;
        //            //Pf.DocumentCategoryId = obj.DocumentCategoryId;
        //            //Pf.DocumentTypeId = obj.DocumentTypeId;
        //            Pf.ProjectId = projectId;
        //            Pf.OldProjectId = projectId;
        //            Pf.Hierarchy = "Objectve";
        //            Pf.ActiveFile = true;
        //            Pf.CurrentFile = false;
        //            Pf.RetentionType = 1;
        //            Pf.ResolutionStatus = 4;
        //            //    Pf.DocumentNo = obj.DocumentNo;
        //            //  Pf.Version = "1";
        //            Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.KeyResult;
        //            if (_session.TenantId != null)
        //            {
        //                Pf.TenantId = (int?)_session.TenantId;
        //            }
        //            await _projectFileRepository.InsertAsync(Pf);
        //            await CurrentUnitOfWork.SaveChangesAsync();
                   
        //        }
        //    }


        //    return Json(true);
        //}
    



        public ActionResult GetAttachments(string autoCode, string name)
        {
            //var data = (from caf in _incidentFileRepository.GetAll()
            //            where caf.IncidentId == id
            //            select caf).ToList();
            //Get the images list from repository
            var attachmentsList = new List<AttachmentsModel>();
            //foreach (var itm in data)
            //{
            //    attachmentsList.Add(new AttachmentsModel
            //    {
            //        AttachmentID = itm.Id,
            //        FileName = itm.FileName,
            //        FileSize = itm.FileSize,
            //        FileExtention = itm.FileExtension,
            //        FilePath = itm.FilePath,
            //        Status = itm.Status
            //    });

            //}



            return Json(attachmentsList);
        }

        public async Task<PartialViewResult> UploadFiles(int id, string autoCode)
        {
            ViewBag.id = id;
           
            ViewBag.autoCode = autoCode;
            return PartialView("_UploadFiles");
        }
        //public async Task<PartialViewResult> UploadFile(int id)
        //{
        //    ViewBag.Id = id;

        //    return PartialView("_UploadFile");
        //}

        public async Task<PartialViewResult> FileExplorer(int id)
        {
            var Files = await _objectivesAppService.GetObjectiveFiles(id);


            return PartialView("_FileExplorer", Files);

        }

        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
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
        public async Task<ViewComponentResult> LinkedObjective(int?[] ObjectiveId, bool IsList, bool IsSelected)
        {


            return ViewComponent("LinkedObjective", new { ObjectiveId = ObjectiveId, IsList = IsList, IsSelected = IsSelected });
        }
        [HttpPost]
        public async Task<ViewComponentResult> UpdateCommentVC(int? MasterRecordId, int? ModuleId)
        {

            return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = ModuleId });
        }
        [HttpPost]
        public async Task<ViewComponentResult> UpdateTodoVC(int? TaskId, int ModuleId)
        {

            return ViewComponent("AppTodo", new { TaskId = TaskId, ModuleId = ModuleId });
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
        //Excutation Plan
        //public async Task<IActionResult> Report()
        //{

        //    var report = new StrategyReport();
        //    report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
        //    report.Parameters["UserId"].Value = AbpSession.UserId ?? 0;

        //    return View(report);
        //}
        //  Standalone Objective
        //public async Task<IActionResult> Report1()
        //{

        //    var report = new ObjectiveReport();
        //    report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
        //    report.Parameters["UserId"].Value = AbpSession.UserId ?? 0;

        //    return View(report);
        //}

        [HttpPost]
        public async Task<ActionResult> GetObjectiveTree(int id)
        {
           
            var treeData = await _objectivesAppService.GetObjectiveTree(id);
            var rootNodes = BuildObjectiveTree(treeData, id);

            // Convert to ApexCharts format for dependency diagram
            var apexSeries = ConvertToApexSeries(rootNodes);

            return Json(apexSeries);
        }

        private List<ObjectiveDto> BuildObjectiveTree(List<ObjectiveDto> flatNodes, int requestedObjectiveId)
        {
            if (flatNodes == null || !flatNodes.Any())
                return new List<ObjectiveDto>();

            // Step 1: Find the specific objective we requested (regardless of ParentId)
            var mainObjective = flatNodes.FirstOrDefault(node => node.Id == requestedObjectiveId);

            if (mainObjective == null)
                return new List<ObjectiveDto>();

            // Step 2: Find KeyResults (from Objectives table where ParentId = RequestedObjectiveId)
            var keyResults = flatNodes.Where(node => node.ParentId == requestedObjectiveId).ToList();

            // Step 3: For each KeyResult, find its Tasks and build task hierarchy recursively
            foreach (var keyResult in keyResults)
            {
                var tasks = flatNodes.Where(node => node.ParentId == keyResult.Id).ToList();

                // Step 3a: For each task, recursively find its sub-tasks
                BuildTaskHierarchy(tasks, flatNodes);

                keyResult.Children = tasks.Any() ? tasks : new List<ObjectiveDto>();
            }

            // Step 4: Assign KeyResults as children of the main objective
            mainObjective.Children = keyResults.Any() ? keyResults : new List<ObjectiveDto>();

            return new List<ObjectiveDto> { mainObjective };
        }

        private void BuildTaskHierarchy(List<ObjectiveDto> tasks, List<ObjectiveDto> allNodes)
        {
            foreach (var task in tasks)
            {
                // Find sub-tasks for this task (from Todolists where ParentId = TaskId)
                var subTasks = allNodes.Where(node => node.ParentId == task.Id).ToList();

                if (subTasks.Any())
                {
                    // Recursively build hierarchy for sub-tasks
                    BuildTaskHierarchy(subTasks, allNodes);
                    task.Children = subTasks;
                }
                else
                {
                    task.Children = new List<ObjectiveDto>();
                }
            }
        }

        private List<object> ConvertToApexSeries(List<ObjectiveDto> nodes)
        {
            var series = new List<object>();

            foreach (var node in nodes)
            {
                series.Add(new
                {
                    id = node.Id,
                    data = new
                    {
                        title = node.Title,
                        description = node.Description,
                        progress = node.Progress ?? 0,
                        assignedTo = node.AssignedToName,
                        assignedToUserId = node.AssignedTo,
                        startValue = node.StartValue,
                        targetValue = node.TargetValue,
                        dueDate = node.DueDate?.ToString("yyyy-MM-dd"),
                        status = node.Status
                    },
                    children = node.Children?.Any() == true ? ConvertToApexSeries(node.Children) : new List<object>()
                });
            }

            return series;
        }

        //public async Task<IActionResult> Report()
        //{
        //    var report = new ObjectiveReport();
        //    int tenantId = 0;
        //    long userId = 0;
        //    tenantId = (int)_abpSession.TenantId;
        //    userId = (long)_abpSession.UserId;

        //    report.Parameters["TenantId"].Value = tenantId;
        //    report.Parameters["UserId"].Value = userId;
        //    report.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

        //    // Get objectives for dropdown
        //    var allObjectives = await _objectivesAppService.GetAllObjective();
        //  //  report.Tag = new { TenantId = tenantId, UserId = userId };
        //    // Configure the parameter with lookup settings
        //    var objParam = report.Parameters["objDescriptionId"];
        //    if (objParam != null)
        //    {
        //        objParam.LookUpSettings = new DynamicListLookUpSettings
        //        {
        //            DataSource = allObjectives,
        //            DisplayMember = "Description",
        //            ValueMember = "Id"
        //        };
        //        objParam.Visible = true; // Ensure parameter is visible
        //        objParam.MultiValue = true; // Ensure single selection
        //        objParam.Type = typeof(string);
        //        objParam.Description = "Select Objective"; // Optional: Friendly name
        //        // Set default value if available
        //        if (allObjectives.Any())
        //        {
        //            //  objParam.Value = allObjectives.First().Id;
        //           // objParam.Value = allObjectives.Take(1).Select(x => x.Id).ToArray();
        //            objParam.Value = allObjectives.Take(1).Select(x => x.Id.ToString()).ToArray();
        //        }
        //    }
        //    report.RequestParameters = true;

        //    // Handle parameter submission
        //    report.ParametersRequestSubmit += async (s, e) =>
        //    {
        //        int tenantId = 0;
        //        long userId = 0;
        //        tenantId = (int)_abpSession.TenantId;
        //        userId = (long)_abpSession.UserId;

        //        report.Parameters["TenantId"].Value = tenantId;
        //        report.Parameters["UserId"].Value = userId;
        //        UpdateReportData(s as ObjectiveReport, e);
        //    };
        //    report.DataSourceDemanded +=  (s, e) =>
        //    {
        //        int tenantId = 0;
        //        long userId = 0;
        //        tenantId = (int)_abpSession.TenantId;
        //        userId = (long)_abpSession.UserId;

        //        report.Parameters["TenantId"].Value = tenantId;
        //        report.Parameters["UserId"].Value = userId;
        //        UpdateReportData(s as ObjectiveReport, null);
        //    };
        //    // Handle initial load
        //    if (!string.IsNullOrWhiteSpace(objParam?.Value?.ToString()))
        //    {
        //        UpdateReportData(report, null);
        //    }



        //    var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
        //    var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
        //    var uiCulture = requestCulture?.RequestCulture.UICulture.Name;

        //    if (uiCulture == "ar")
        //    {
        //        report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
        //        Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
        //        Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
        //        report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
        //        var toc = report.Bands.SelectMany(b => b.Controls.OfType<XRTableOfContents>()).FirstOrDefault();
        //        toc.LevelTitle.Text = "فهرس المحتويات";
        //        toc.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        var pageInfo = report.Bands.SelectMany(b => b.Controls.OfType<XRPageInfo>()).FirstOrDefault();
        //        if (pageInfo != null)
        //        {
        //            pageInfo.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;                    
        //            pageInfo.BeforePrint += (sender, e) =>
        //            {
        //                var info = sender as XRPageInfo;
        //                if (info != null)
        //                {
        //                    string ConvertToArabicDigits(string input)
        //                    {
        //                        return input.Replace('0', '٠')
        //                                    .Replace('1', '١')
        //                                    .Replace('2', '٢')
        //                                    .Replace('3', '٣')
        //                                    .Replace('4', '٤')
        //                                    .Replace('5', '٥')
        //                                    .Replace('6', '٦')
        //                                    .Replace('7', '٧')
        //                                    .Replace('8', '٨')
        //                                    .Replace('9', '٩');
        //                    }
        //                    info.Text = ConvertToArabicDigits(info.Text);
        //                }
        //            };
        //        }
        //        return View(report);
        //    }
        //    return View(report);
        //}

        //private void UpdateReportData(ObjectiveReport report, ParametersRequestEventArgs e)
        //{
        //    int selectedId = 0;

        //    if (e != null)
        //    {
        //        var parameter = e.ParametersInformation
        //            .FirstOrDefault(p => p.Parameter.Name == "objDescriptionId");

        //        if (parameter != null)
        //            selectedId = Convert.ToInt32(parameter.Parameter.Value);
        //    }
        //    else if (report.Parameters["objDescriptionId"]?.Value != null)
        //    {
        //        selectedId = Convert.ToInt32(report.Parameters["objDescriptionId"].Value);
        //    }

        //    if (selectedId <= 0)
        //        return;

        //    ObjectiveDto objective =
        //        _objectivesAppService.GetObjectiveTree1(selectedId)
        //            .GetAwaiter().GetResult();

        //    // Main report datasource
        //    report.DataSource = new List<ObjectiveDto> { objective };

        //    var subreportControl = report.FindControl("xrSubreport1", true) as XRSubreport;
        //    if (subreportControl == null)
        //        return;

        //    var subReport = new ObjectiveKeyResultSubReport();

        //    subReport.Parameters["objId"].Value = selectedId;
        //    subReport.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
        //    subReport.RequestParameters = false;
        //    subReport.DataSource = new List<ObjectiveDto> { objective };

        //    // 🔴 CRITICAL: Apply RTL & Culture explicitly to subreport
        //    var culture = Thread.CurrentThread.CurrentUICulture;

        //    if (culture.TwoLetterISOLanguageName == "ar")
        //    {
        //        subReport.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        subReport.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;

        //        Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
        //        Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");

        //        subReport.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
        //        subReport.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

        //        // Apply RTL to all controls inside subreport
        //        foreach (var table in subReport.Bands
        //                     .SelectMany(b => b.Controls.OfType<XRTable>()))
        //        {
        //            table.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        }

        //        foreach (var panel in subReport.Bands
        //                     .SelectMany(b => b.Controls.OfType<XRPanel>()))
        //        {
        //            panel.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        }

        //        foreach (var cell in subReport.Bands
        //                     .SelectMany(b => b.Controls.OfType<XRTableCell>()))
        //        {
        //            cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        //        }
        //    }

        //    subreportControl.ReportSource = subReport;
        //}

        public async Task<IActionResult> Report()
        {
            var report = new ObjectiveReport();

            // Capture current session context
            var tenantId = _abpSession.TenantId ?? 0;
            var userId = _abpSession.UserId ?? 0L;

            // Store context in report tag for callbacks
            report.Tag = new ReportContext
            {
                TenantId = tenantId,
                UserId = userId
            };

            // Set report parameters
            report.Parameters["TenantId"].Value = tenantId;
            report.Parameters["UserId"].Value = userId;
            report.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

            // Get objectives for dropdown (uses controller's UoW)
            var allObjectives = await _objectivesAppService.GetAllObjective();

            // Configure multi-select parameter
            var objParam = report.Parameters["objDescriptionId"];
            if (objParam != null)
            {
                objParam.Value = null;
                objParam.LookUpSettings = new DynamicListLookUpSettings
                {
                    DataSource = allObjectives,
                    DisplayMember = "Description",
                    ValueMember = "Id"
                };
                objParam.Visible = true;
                objParam.MultiValue = true;
                objParam.Type = typeof(string);
                objParam.Description = "Select Objective";
                // Set default selection
                objParam.AllowNull = true;
                
                //if (allObjectives.Any())
                //{
                //    objParam.Value = allObjectives.Take(1).Select(x => x.Id.ToString()).ToArray();
                //}
            }

            report.RequestParameters = true;

            // Synchronous event handlers (DevExpress requirement)
            report.ParametersRequestSubmit += Report_ParametersRequestSubmit;
            report.DataSourceDemanded += Report_DataSourceDemanded;

            var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
            var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
            var uiCulture = requestCulture?.RequestCulture.UICulture.Name;
           

            if (uiCulture == "ar")
            {
                report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
                report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
                var toc = report.Bands.SelectMany(b => b.Controls.OfType<XRTableOfContents>()).FirstOrDefault();
                toc.LevelTitle.Text = "فهرس المحتويات";
                toc.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;

                var pageInfo = report.Bands.SelectMany(b => b.Controls.OfType<XRPageInfo>()).FirstOrDefault();
                if (pageInfo != null)
                {
                    pageInfo.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                    pageInfo.BeforePrint += PageInfo_BeforePrint;
                }
                return View(report);
            }
         
            // var panel = report.Bands.SelectMany(b => b.Controls.OfType<DevExpress.XtraReports.UI.XRPanel>())
            //    .FirstOrDefault(x => x.Name == "xrPanel3");
            //if (panel != null)
            //{
            //    // Set basic XRPanel properties (uniform width applies to all borders)
            //    panel.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            //    panel.BorderColor = Color.Black;  
            //    panel.BorderWidth = 1f;
            //    panel.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
            //    panel.BorderColor = Color.Black;
            //    panel.BorderWidth = 1f;
            //    panel.Borders = DevExpress.XtraPrinting.BorderSide.Right;
            //    panel.BorderColor = Color.Black;
            //    panel.BorderWidth = 1f;
            //    panel.Borders = DevExpress.XtraPrinting.BorderSide.Left; // Example left position
            //    panel.BorderColor = Color.DarkBlue;  
            //    panel.BorderWidth = 3f;
            //    panel.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            //}

            return View(report);
        }

        private void Report_ParametersRequestSubmit(object sender, ParametersRequestEventArgs e)
        {
            LoadReportData(sender as ObjectiveReport, e);
        }

        private void Report_DataSourceDemanded(object sender, EventArgs e)
        {
            LoadReportData(sender as ObjectiveReport, null);
        }

        private void LoadReportData(ObjectiveReport report, ParametersRequestEventArgs e)
        {
            if (report?.Tag == null) return;

            var context = (ReportContext)report.Tag;

            // Extract selected objective IDs from parameter
            List<int> selectedIds = ReadMultiValueIds(
                e?.ParametersInformation?
                    .FirstOrDefault(p => p.Parameter.Name == "objDescriptionId")?.Parameter.Value
                ?? report.Parameters["objDescriptionId"]?.Value);

            if (!selectedIds.Any()) return;

            try
            {
                // **CRITICAL**: Use ABP's Use() method for session context
                using (_abpSession.Use(context.TenantId, context.UserId))
                {
                    var objectives = new List<ObjectiveDto>();

                    // Load selected objectives
                    foreach (var id in selectedIds)
                    {
                        try
                        {
                            var obj = _objectivesAppService.GetObjectiveTree1(id).GetAwaiter().GetResult();
                            if (obj != null)
                            {
                                objectives.Add(obj);
                            }
                        }
                        catch (Exception ex)
                        {
                          //  Logger.LogWarning(ex, $"Failed to load objective {id}");
                        }
                    }

                    // Set main report data
                    report.DataSource = objectives;
                    ApplyCustomPanelBorder(report);

                }
            }
            catch (Exception ex)
            {
                //Logger.LogError(ex, "Error loading report data");
            }
        }
        private void ApplyCustomPanelBorder(XtraReport report)
        {
            

        var panel = report.Bands
                .SelectMany(b => b.Controls.OfType<XRPanel>())
                .FirstOrDefault(x => x.Name == "xrPanel3");
            bool leftExists = panel.Controls.OfType<XRPanel>().Any(p => p.Tag?.ToString() == LeftBorderTag);

            if (panel == null) return;

            // ---- MAIN PANEL (LEFT, TOP, RIGHT = 1) ----
            //panel.Controls.Clear();

            panel.Borders = BorderSide.Top | BorderSide.Right | BorderSide.Bottom;
            panel.BorderWidth = 1f;
            panel.BorderColor = Color.Gainsboro;
            panel.BorderDashStyle = BorderDashStyle.Solid;
            if (!leftExists)
            {
                var leftBorder = new XRPanel
                {
                    WidthF = 3f,
                    HeightF = panel.HeightF, // <-- Ensure it matches the parent's height
                    LocationF = new PointF(0, 0), // Align top-left
                   // Dock = (XRDockStyle)DockStyle.Left,
                    Borders = BorderSide.Right,     // Right side of fake panel becomes the left border visually
                    BorderWidth = 3f,
                    BorderColor = Color.DarkBlue,
                    BorderDashStyle = BorderDashStyle.Solid,
                    Tag = LeftBorderTag
                };

                panel.Controls.Add(leftBorder);

                // Make sure all child controls (data) are above this fake border
                leftBorder.SendToBack();
            }
        }


        private void PageInfo_BeforePrint(object sender, PrintEventArgs e)
        {
            var pageInfo = sender as XRPageInfo;
            if (pageInfo != null)
            {
                pageInfo.Text = ConvertToArabicDigits(pageInfo.Text);
            }
        }

        private string ConvertToArabicDigits(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            return input.Replace('0', '٠').Replace('1', '١').Replace('2', '٢').Replace('3', '٣')
                       .Replace('4', '٤').Replace('5', '٥').Replace('6', '٦').Replace('7', '٧')
                       .Replace('8', '٨').Replace('9', '٩');
        }

        private List<int> ReadMultiValueIds(object value)
        {
            if (value == null) return new List<int>();

            if (value is IEnumerable<object> array)
            {
                return array
                    .Select(v => v.ToString())
                    .SelectMany(v => v.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    .Where(v => int.TryParse(v.Trim(), out _))
                    .Select(int.Parse)
                    .ToList();
            }

            return value.ToString()
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Where(v => int.TryParse(v.Trim(), out _))
                .Select(int.Parse)
                .ToList();
        }


    }
    public class ReportContext
    {
        public int TenantId { get; set; }
        public long UserId { get; set; }
    }
}