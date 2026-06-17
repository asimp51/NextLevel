using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization.Users;
using Abp.Collections.Extensions;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IO.Extensions;
using Abp.Json;
using Abp.Organizations;
using Abp.Runtime.Session;
using Abp.UI;
using Abp.Web.Models;
using OpenAI;
using DevExpress.DashboardWeb;
using DevExpress.Utils;
using DevExpress.Xpo;
using DevExpress.XtraReports.UI;
using DevExpress.XtraRichEdit.Import.Html;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Office2010.Excel;
using GraphQL;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Profile.Dto;
using GRC.BCM;
using GRC.Configuration;
using GRC.Dto;
using GRC.Inspection.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Notifications.Dto;
using GRC.Sessions.Dto;
using GRC.Storage;
using GRC.TrainingManagement.Dtos;
using GRC.Web.Areas.App.DataSources;
using GRC.Web.Areas.App.Models.Todolists;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using GRC.Web.Helpers;
using GRC.WorkManagement.Dtos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Rest.Azure;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using OpenAI.Chat;
using OpenXmlPowerTools;
using Syncfusion.EJ2.Linq;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Formatting = Newtonsoft.Json.Formatting;


namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Todolists)]
    public class TodolistsController : GRCControllerBase
    {

        private readonly ITodolistsAppService _todolistsAppService;
        private readonly UserManager _userManager;
        private readonly IRepository<TodoStatus> _todoStatusRepository;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IAbpSession _session;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IManagementReviewsAppService _managementReviewsAppService;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly ITempFileCacheManager _tempFileCacheManager;
        private const int MaxProfilePictureSize = 5242880; //5MB


        public TodolistsController(ITempFileCacheManager tempFileCacheManager,
IWebHostEnvironment hostingEnvironment, IAbpSession session, IHttpContextAccessor contextAccessor, IAppConfigurationAccessor configurationAccessor, IRepository<TodoStatus> todoStatusRepository, ITodolistsAppService todolistsAppService, UserManager userManager, IManagementReviewsAppService managementReviewsAppService, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<User, long> lookup_userRepository)
        {
            _tempFileCacheManager = tempFileCacheManager;
            _managementReviewsAppService = managementReviewsAppService;
            _appConfiguration = configurationAccessor.Configuration;
            _contextAccessor = contextAccessor;
            _session = session;
            _todolistsAppService = todolistsAppService;
            _userManager = userManager;
            _todoStatusRepository = todoStatusRepository;
            _hostingEnvironment = hostingEnvironment;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_userRepository = lookup_userRepository;

        }

        public async Task<ActionResult> Index()
        {
            // Check if current user is a manager (has subordinates) or admin
            var currentUserId = AbpSession.UserId.Value;
            var currentUserIdString = currentUserId.ToString();
            
            // Check if user is admin
            var currentUser = await _userManager.GetUserByIdAsync(currentUserId);
            var isAdmin = await _userManager.IsInRoleAsync(currentUser, Authorization.Roles.StaticRoleNames.Tenants.Admin);
            
            // Check if user is a manager - has subordinates either through ManagerId or ManagerIds (with proper comma checking)
            var isManager = await _lookup_userRepository.CountAsync(u => 
                u.ManagerId == currentUserId || 
                (!string.IsNullOrEmpty(u.ManagerIds) && 
                 (u.ManagerIds == currentUserIdString || 
                  u.ManagerIds.StartsWith(currentUserIdString + ",") ||
                  u.ManagerIds.EndsWith("," + currentUserIdString) ||
                  u.ManagerIds.Contains("," + currentUserIdString + ",")))
            ) > 0;
            
            // User can see Show All button if they are manager or admin
            var canShowAll = isManager || isAdmin;
            
            var model = new TodolistsViewModel
            {
                FilterText = "",
                TodolistUserList = await _todolistsAppService.GetAllUserForTableDropdown(),
                IsUserManager = canShowAll
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Todolists_Create, AppPermissions.Pages_Todolists_Edit)]
        public async Task<PartialViewResult> CreateOrEdit(int? id)
        {
            GetTodolistForEditOutput getTodolistForEditOutput;

            if (id.HasValue)
            {
                getTodolistForEditOutput = await _todolistsAppService.GetTodolistForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTodolistForEditOutput = new GetTodolistForEditOutput
                {
                    Todolist = new CreateOrEditTodolistDto()
                };
                getTodolistForEditOutput.Todolist.DueDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditTodolistViewModel()
            {
                Todolist = getTodolistForEditOutput.Todolist,
                UserName = getTodolistForEditOutput.UserName,
                TodolistUserList = await _todolistsAppService.UserListWithDepartment(),
            };
            //    ViewBag.User = new SelectList(await _todolistsAppService.UserListWithDepartment(), "Id", "FullName", getTodolistForEditOutput.Todolist.AssignedTo, "Department");

            return PartialView("_CreateOrEdit", viewModel);
        }


        [AbpMvcAuthorize(AppPermissions.Pages_Todolists_Create, AppPermissions.Pages_Todolists_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id,string Title,string Description, int MasterRecordId, int ModuleId, int? ParentId)
        {
            GetTodolistForEditOutput getTodolistForEditOutput;

            if (id.HasValue)
            {
                getTodolistForEditOutput = await _todolistsAppService.GetTodolistForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTodolistForEditOutput = new GetTodolistForEditOutput
                {
                    Todolist = new CreateOrEditTodolistDto()
                };
                getTodolistForEditOutput.Todolist.DueDate = DateTime.Now;
                getTodolistForEditOutput.Todolist.MasterRecordId = MasterRecordId;
                getTodolistForEditOutput.Todolist.ModuleId = ModuleId;
                getTodolistForEditOutput.Todolist.ParentId = ParentId;
                if(Title!=null)
                {
                    getTodolistForEditOutput.Todolist.Title = Title;

                }
                if (Description != null)
                {
                    getTodolistForEditOutput.Todolist.Description = Description;

                }


            }

            var viewModel = new CreateOrEditTodolistViewModel()
            {
                Todolist = getTodolistForEditOutput.Todolist,
                UserName = getTodolistForEditOutput.UserName,
                TodolistUserList = await _todolistsAppService.UserListWithDepartment(),
                Users = (getTodolistForEditOutput.Todolist.Id != null ? await _todolistsAppService.GetAllUserForTableDropdown(getTodolistForEditOutput.Todolist.Id.Value) : null),
            };
         

            char[] value = { 'C', 'h', 'i', 'l', 'd', 'N', 'o', 'd', 'e', 's' };
            string Child = new string(value);
            ViewBag.child = Child;
            return PartialView("_CreateOrEditModal", viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Todolists_Create, AppPermissions.Pages_Todolists_Edit)]
        public async Task<PartialViewResult> CreateInvestigationIncidentModal(int? id, string Title, string Description, int MasterRecordId, int ModuleId, int? ParentId)
        {
            GetTodolistForEditOutput getTodolistForEditOutput;

            if (id.HasValue)
            {
                getTodolistForEditOutput = await _todolistsAppService.GetTodolistForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTodolistForEditOutput = new GetTodolistForEditOutput
                {
                    Todolist = new CreateOrEditTodolistDto()
                };
                getTodolistForEditOutput.Todolist.DueDate = DateTime.Now;
                getTodolistForEditOutput.Todolist.MasterRecordId = MasterRecordId;
                getTodolistForEditOutput.Todolist.ModuleId = ModuleId;
                getTodolistForEditOutput.Todolist.ParentId = ParentId;
                if (Title != null)
                {
                    getTodolistForEditOutput.Todolist.Title = Title;

                }
                if (Description != null)
                {
                    getTodolistForEditOutput.Todolist.Description = Description;

                }


            }

            var viewModel = new CreateOrEditTodolistViewModel()
            {
                Todolist = getTodolistForEditOutput.Todolist,
                UserName = getTodolistForEditOutput.UserName,
                TodolistUserList = await _todolistsAppService.UserListWithDepartment(),
                Users = (getTodolistForEditOutput.Todolist.Id != null ? await _todolistsAppService.GetAllUserForTableDropdown(getTodolistForEditOutput.Todolist.Id.Value) : null),
            };


            char[] value = { 'C', 'h', 'i', 'l', 'd', 'N', 'o', 'd', 'e', 's' };
            string Child = new string(value);
            ViewBag.child = Child;
            return PartialView("_CreateInvestigationIncidentModal", viewModel);
        }

        public async Task<PartialViewResult> GetSubTasks(int? TaskId)
        {
            GetTodolistForEditOutput getTodolistForEditOutput;

           
           getTodolistForEditOutput = await _todolistsAppService.GetTodolistForEdit(new EntityDto { Id = (int)TaskId });
         

            var viewModel = new CreateOrEditTodolistViewModel()
            {
                Todolist = getTodolistForEditOutput.Todolist,
             };


    
            return PartialView("_GetSubTasks", viewModel);
        }


        [AbpMvcAuthorize(AppPermissions.Pages_Todolists_Create, AppPermissions.Pages_Todolists_Edit)]
        public async Task<PartialViewResult> CreateRCAIncidentModal(int? id, string Title, string Description, int MasterRecordId, int ModuleId, int? ParentId)
        {
            GetTodolistForEditOutput getTodolistForEditOutput;

            if (id.HasValue)
            {
                getTodolistForEditOutput = await _todolistsAppService.GetTodolistForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTodolistForEditOutput = new GetTodolistForEditOutput
                {
                    Todolist = new CreateOrEditTodolistDto()
                };
                getTodolistForEditOutput.Todolist.DueDate = DateTime.Now;
                getTodolistForEditOutput.Todolist.MasterRecordId = MasterRecordId;
                getTodolistForEditOutput.Todolist.ModuleId = ModuleId;
                getTodolistForEditOutput.Todolist.ParentId = ParentId;
                if (Title != null)
                {
                    getTodolistForEditOutput.Todolist.Title = Title;

                }
                if (Description != null)
                {
                    getTodolistForEditOutput.Todolist.Description = Description;

                }


            }

            var viewModel = new CreateOrEditTodolistViewModel()
            {
                Todolist = getTodolistForEditOutput.Todolist,
                UserName = getTodolistForEditOutput.UserName,
                TodolistUserList = await _todolistsAppService.UserListWithDepartment(),
                Users = (getTodolistForEditOutput.Todolist.Id != null ? await _todolistsAppService.GetAllUserForTableDropdown(getTodolistForEditOutput.Todolist.Id.Value) : null),
            };


            char[] value = { 'C', 'h', 'i', 'l', 'd', 'N', 'o', 'd', 'e', 's' };
            string Child = new string(value);
            ViewBag.child = Child;
            return PartialView("_CreateRCAIncidentModal", viewModel);
        }


        public class Continents
        {
            public string code;
            public string name;
            public bool expanded;
            public bool selected;
            public List<Countries> child;

        }
        public class Countries
        {
            public string code;
            public string name;
            public bool expanded;
            public bool selected;
        }
        [AbpMvcAuthorize(AppPermissions.Pages_Todolists_Create, AppPermissions.Pages_Todolists_Edit)]
        public async Task<PartialViewResult> EditModal(int? id)
        {
            GetTodolistForEditOutput getTodolistForEditOutput;


            getTodolistForEditOutput = await _todolistsAppService.GetTodolistForEdit(new EntityDto { Id = (int)id });

            var viewModel = new CreateOrEditTodolistViewModel()
            {
                Todolist = getTodolistForEditOutput.Todolist,
                UserName = getTodolistForEditOutput.UserName,
                TodolistUserList = await _todolistsAppService.UserListWithDepartment(),
                Users = (getTodolistForEditOutput.Todolist.Id != null ? await _todolistsAppService.GetAllUserForTableDropdown(getTodolistForEditOutput.Todolist.Id.Value) : null),
            };
            return PartialView("_EditModal", viewModel);
        }
        public async Task<PartialViewResult> ViewSubTasklist()
        {
         
            return PartialView("_ViewSubTasklist");
        }

        public async Task<ActionResult> ViewTodolist(int id)
        {
            var getTodolistForViewDto = await _todolistsAppService.GetTodolistForView(id);

            var model = new TodolistViewModel()
            {
                Todolist = getTodolistForViewDto.Todolist
                ,
                UserName = getTodolistForViewDto.UserName

            };

            return View(model);
        }
        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC()
        {

            return ViewComponent("TodoStats");
        }
        [HttpPost]
        public async Task<ViewComponentResult> UpdateTodoVC(int? TaskId, int ModuleId)
        {

            return ViewComponent("AppTodo", new { TaskId = TaskId, ModuleId = ModuleId });
        }

        public async Task<PartialViewResult> GetActionPlanModal(int? MasterId)
        {
            ViewBag.MasterId = MasterId;

            return PartialView("_GetActionPlanModal");
        }

        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Task");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;
            var dataSourceStorage = new CustomDataSourceStorage(_contextAccessor,_session);
            // Reinitialize or update your data source here  
            DashboardConfigurator.Default.SetDataSourceStorage(dataSourceStorage);
            return View(workingMode);
        }

        public async Task<ActionResult> TaskDashboard()
        {
            HttpContext.Session.SetString("PageName", "Task");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;
           
            return View(workingMode);
        }

        public ActionResult DeleteDashboard(string DashboardID)
        {
            CustomDashboardStorage newDashboardStorage = new CustomDashboardStorage(_session, _hostingEnvironment, _contextAccessor);
            newDashboardStorage.DeleteDashboard(DashboardID);
            return new EmptyResult();
        }

        public async Task<PartialViewResult> GetPrioritizeModal()
        {

            return PartialView("_GetPrioritizeModal");
        }
        [Produces("text/event-stream")]
        [HttpGet]
        public async Task GetPriority()
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");

            var getTodolistForViewDto = await _todolistsAppService.GetMyTasks();


            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            var deployment = _appConfiguration["AzureOpenAI:DeploymentName"] ?? "NextLevelAIDeployment";
            ChatClient chatClient = null;
            try
            {
                chatClient = new ChatClient(
                    credential: new ApiKeyCredential(key),
                    model: deployment,
                    options: new OpenAIClientOptions
                    {
                        Endpoint = new Uri(endpoint),
                        NetworkTimeout = TimeSpan.FromMinutes(25)
                    });
            }
            catch (Exception ex)
            {

            }
            string FinishReason = "stop";
            //ChatMessage[] messages =


            var aiPromptPriority = L("AIPriorityPrompt") + " " + string.Join(",", getTodolistForViewDto.Select(c => new { c.Description, c.PriorityName, c.DueDate }));

            var completionUpdates = chatClient.CompleteChatStreaming(
              new UserChatMessage(aiPromptPriority)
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

        public async Task<IActionResult> DownloadFile(int id)
        {
            var getApplicationCommentsForViewDto = await _todolistsAppService.GetApplicationCommentsForView(id);

            byte[] bytes = getApplicationCommentsForViewDto.ApplicationComments.Bytes;
            return File(bytes, getApplicationCommentsForViewDto.ApplicationComments.ContentType, getApplicationCommentsForViewDto.ApplicationComments.FileName);
        }

        [Produces("text/event-stream")]
        [HttpGet]
        public async Task GetActionPlan(string Task)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            var deployment = _appConfiguration["AzureOpenAI:DeploymentName"] ?? "NextLevelAIDeployment";
            ChatClient chatClient = null;
            try
            {
                chatClient = new ChatClient(
                    credential: new ApiKeyCredential(key),
                    model: deployment,
                    options: new OpenAIClientOptions
                    {
                        Endpoint = new Uri(endpoint),
                        NetworkTimeout = TimeSpan.FromMinutes(25)
                    });
            }
            catch (Exception ex)
            {

            }
            string FinishReason = "stop";
            //ChatMessage[] messages =


            var aiPromptActionPlan = L("AIActionPlanPrompt") + " " + Task + ".";

            var completionUpdates = chatClient.CompleteChatStreaming(
              new UserChatMessage(aiPromptActionPlan)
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


        [HttpPost]
        //    [AbpAllowAnonymous]
        public async Task<ActionResult> GetTasks(int? Assignedby, int? Assignedto, int? Status, int? Priority, DateTime? From, DateTime? To, DateTime? DueTo, DateTime? DueFrom, string Title, bool ShowAllForManager = false)
        {
            // 1. Static task status list - cached for better performance
            var TaskStatusList = GetTaskStatusList();

            // 2. Use optimized filtered method from app service instead of in-memory filtering
            var tasks = await _todolistsAppService.GetFilteredTasks(Assignedby, Assignedto, Status, Priority, From, To, DueFrom, DueTo, Title, ShowAllForManager);

            // 3. Transform to DTOs with minimal object creation
            var viewModel = tasks.Select(tl => new TodolistDto
            {
                Title = tl.Todolist.Title ?? string.Empty,
                Description = tl.Todolist.Description ?? string.Empty,
                AutoCode = tl.Todolist.AutoCode ?? string.Empty,
                FilePath = tl.Todolist.FilePath ?? string.Empty,
                DueDate = tl.Todolist.DueDate,
                CreationTime = tl.Todolist.CreationTime,
                Id = tl.Todolist.Id,
                ParentId = tl.Todolist.ParentId,
                CreatorUserId = tl.Todolist.CreatorUserId,
                Assignees = tl.Assignees,
                Status = tl.Todolist.Status,
                ModuleId = tl.Todolist.ModuleId,
                StatusName = GetStatusName(tl.Todolist.Status),
                RId = tl.Todolist.Status,
                Favorite = tl.Todolist.Favorite,
                FileAttachedCount = tl.FileAttachedCount,
                CommentCount = tl.CommentCount,
                SubTaskCount = tl.SubTaskCount,
                Children = tl.Todolist.Children,
                Priority = tl.Todolist.Priority,
                Progress = tl.Todolist.Progress,
                CreatedOn = tl.Todolist.CreationTime.ToString("dd/MM/yyyy")
            }).OrderByDescending(c => c.Id).ToList();

            // 4. Group tasks by status efficiently
            var tasksByStatus = viewModel.GroupBy(x => new { x.StatusName, x.RId }).ToList();
            
            // 5. Pre-calculate counts to avoid multiple enumerations
            var statusCounts = TaskStatusList.ToDictionary(
                status => status.StatusName,
                status => viewModel.Count(t => t.StatusName == status.StatusName));

            // 6. Initialize Kanban structure
            var Datakanban = TaskStatusList.Select(itm => new TaskKanban
            {
                id = itm.Id.ToString(),
                title1 = itm.StatusName,
                title = BuildKanbanTitle(itm.StatusName, statusCounts[itm.StatusName]),
                @class = GetStatusClass(itm.StatusName)
            }).ToList();

            // 7. Process each status group efficiently
            foreach (var group1 in tasksByStatus)
            {
                var kanbanlist = new List<TaskKanban>();

                foreach (var sta in group1)
                {

                    var kanban1 = new TaskKanban();
                    kanban1.id = sta.Id.ToString();
                    kanban1.creatorid = sta.CreatorUserId.ToString();
                    kanban1.subtaskcount = sta.SubTaskCount.ToString();
                    kanban1.createdon = sta.CreatedOn.ToString();
                    kanban1.userid = String.Join(",", sta.Assignees.Select(c => c.Id));
                    var user = _userManager.GetUserById(sta.CreatorUserId.Value);

                    var html = "";
                    var html1 = "";
                    var html2 = "";
                    var html4 = "";
                    var html5 = "";
                    var html6 = "";
                    if (sta.Assignees.Count > 0)
                    {
                       
                        int i = 1;
                        foreach (var itm in sta.Assignees)
                        {
                           
                            if (i < 2)
                            {
                                if (itm.ProfilePictureId != null)
                                {
                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + itm.Id;
                                    html += "<div class='user-avatar sm'><span><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span></div>";
                                    html1 += "      <li>" +
                                         "         <div class='user-card'>" +
                                          "            <div class='user-avatar sm'>" +
                                           "               <span><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span>" +
                                            "          </div>" +
                                             "         <div class='user-name'>" +
                                              "            <span class='tb-lead'>" + itm.FullName + "</span>" +
                                               "       </div>" +
                                                "  </div>" +
                              "                </li>";

                                }
                                else
                                {
                                    html += "<div class='user-avatar sm bg-info'><span>" + string.Join("", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span></div>";

                                    html1 += "      <li>" +
                                         "         <div class='user-card'>" +
                                          "            <div class='user-avatar sm bg-success'>" +
                                           "               <span>" + string.Join("", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span>" +
                                            "          </div>" +
                                             "         <div class='user-name'>" +
                                              "            <span class='tb-lead'>" + itm.FullName + "</span>" +
                                               "       </div>" +
                                                "  </div>" +
                              "                </li>";
                                }
                            }
                            else if (i == 2)
                            {
                                if (itm.ProfilePictureId != null)
                                {
                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + itm.Id;
                                    if (sta.Assignees.Count > 2)
                                    {
                                        html += "<div class='user-avatar sm'><span data-hasmore='2+' class='rounded-circle profile-image-sm'><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span></div>";

                                    }
                                    else
                                    {
                                        html += "<div class='user-avatar sm'><span class='rounded-circle profile-image-sm'><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span></div>";
                                    }
                                        html1 += "      <li>" +
                                         "         <div class='user-card'>" +
                                          "            <div class='user-avatar sm'>" +
                                           "               <span><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span>" +
                                            "          </div>" +
                                             "         <div class='user-name'>" +
                                              "            <span class='tb-lead'>" + itm.FullName + "</span>" +
                                               "       </div>" +
                                                "  </div>" +
                              "                </li>";

                                }
                                else
                                {
                                    if (sta.Assignees.Count > 2)
                                    {
                                        html += "<div class='user-avatar sm bg-success'><span data-hasmore='2+'  class='rounded-circle'>" + string.Join("", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span></div>";

                                    }
                                    
                                    else
                                    {
                                        html += "<div class='user-avatar sm bg-success'><span  class='rounded-circle'>" + string.Join("", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span></div>";
                                    }

                                    html1 += "      <li>" +
                                              "         <div class='user-card'>" +
                                               "            <div class='user-avatar sm bg-success'>" +
                                                "               <span>" + string.Join("", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span>" +
                                                 "          </div>" +
                                                  "         <div class='user-name'>" +
                                                   "            <span class='tb-lead'>" + itm.FullName + "</span>" +
                                                    "       </div>" +
                                                     "  </div>" +
                                   "                </li>";
                                }
                            }

                            else
                            {

                                if (itm.ProfilePictureId != null)
                                {
                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + itm.Id;

                                    html1 += "      <li>" +
                                           "         <div class='user-card'>" +
                                            "            <div class='user-avatar sm'>" +
                                             "               <span><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span>" +
                                              "          </div>" +
                                               "         <div class='user-name'>" +
                                                "            <span class='tb-lead'>" + itm.FullName + "</span>" +
                                                 "       </div>" +
                                                  "  </div>" +
                                "                </li>";

                                }
                                else
                                {
                                 //   html += "<div class='user-avatar sm bg-success'><span data-hasmore='" + (i) + "+' class='rounded-circle profile-image-sm'></span></div>";

                                    html1 += "      <li>" +
                                           "         <div class='user-card'>" +
                                            "            <div class='user-avatar sm bg-success'>" +
                                             "               <span>" + string.Join("", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span>" +
                                              "          </div>" +
                                               "         <div class='user-name'>" +
                                                "            <span class='tb-lead'>" + itm.FullName + "</span>" +
                                                 "       </div>" +
                                                  "  </div>" +
                                "                </li>";

                                }
                            }
                            i++;
                        }
                    }

                    if (sta.Children.Count > 0)
                    {
                        html4 = "<a class='collapsed' data-toggle='collapse' href='#collapseExample' aria-expanded='false' aria-controls='collapseExample'><i class='fas fa-folder-tree  mr-2 mt-2'></i>Subtasks</a>";

                        foreach (var itm in sta.Children)
                        {
                            html5 += 
                          "<div class='collapse' id='collapseExample'>" +
                                                    "<div class='card card-body' style='background-color:#f3f3f3'>" +
                                                    "<div class='kanban-item-title'> <a class='subT' href='#' id='" + itm.Id + "'><span>" + itm.Description +"</span></a></div>"+
                                                    "</div>" +
                                                "</div>" +
                            "<div>";
                        }
                    }

                    if (sta.FilePath != null) {
                        html6 = "<div style='width: fit-content;'><img src='" + sta.FilePath + "' style='width: 212px;'></div>";
                    }
                    // html;
                    //  var profilePicture = sta.User == null ? "/Profile/GetDefaultProfilePicture" : "/Profile/GetProfilePictureByUser?userId=" + sta.User;
                    //  var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + sta.Creator;
                    //  var user = _userManager.GetUserById(sta.Creator.Value);
                    if (sta.DueDate != null)
                    {
                        var daysDifference = (sta.DueDate.Value.Date - DateTime.Today).Days;

                        if (daysDifference > 0 && daysDifference < 10)
                        {
                            html2 = "<li class='text-danger'><em class='icon mi ni-calendar'></em><span>" + daysDifference + " d Due</span></li>";
                        }
                        else if (daysDifference < 0)
                        {
                            html2 = "<li class='text-danger'><em class='icon mi ni-calendar'></em><span>" + Math.Abs(daysDifference) + " d passed</span></li>";
                        }
                        else
                        {
                            html2 = "<li><em class='icon mi ni-calendar'></em><span>" + sta.DueDate.Value.ToString("dd/MM/yyyy") + "</span></li>";
                        }
                    }

                    if (/*(IsGranted(AppPermissions.Pages_Todolists_Edit) && */(sta.Assignees.Any(c=>c.Id==AbpSession.UserId) || AbpSession.UserId == sta.CreatorUserId))
                    {
                        kanban1.title = "<div class='kanban-item-title'>" +
                               " <span class='text-dark-50 font-weight-bold'> " + sta.Title + "</span>" +
                               " <div class='dropdown'> " +
                                 "   <a href='#' class='dropdown-toggle' data-toggle='dropdown'>" +
                                  "      <div class='user-avatar-group'>" +
                                   html +
                                    "    </div>" +
                                   " </a>" +
                                    "<div class='dropdown-menu dropdown-md'>" +
                                     "   <ul class='link-list-opt no-bdr p-3 g-2'>" +
                                      html1 +
                             "           </ul>" +
                              "      </div>" +
                               " </div>" +
                      //        "<div class='drodown'>" +
                      //" <a href='#' class='btn rounded-circle btn-icon waves-effect waves-themed mb-3' data-toggle='dropdown' aria-expanded='false'><em class='icon mi ni-more-h'></em></a>" +
                      // "<div class='dropdown-menu dropdown-sm'>" +
                      //     "<a class='dropdown-item tblData' id='" + sta.Id + "' href='javascript:void(0)'><i class='fas fa-edit mr-1'></i>Edit this task </ a>" +
                      //     "<a class='dropdown-item markComplete' id='" + sta.Id + "' href='javascript:void(0)'><i class='fas fa-check-square mr-1'></i>Mark Complete </a>" +
                      //                                           //    "<a class='dropdown-item viewDetail' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-eye mr-1'></i>View Details </ a>" +
                      //                                           //      "<a class='dropdown-item openTab' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-expand-arrows-alt mr-1'></i>Open in New Tab</a>" +
                      //                                           //   "<a class='dropdown-item duplicate' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-copy mr-1'></i>Duplicate task</a>" +
                      //                                           //        "<a class='dropdown-item copy' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-link mr-1'></i>Copy task link</a>" +
                      //                                           "<a  id='\" + sta.Id + \"' class='dropdown-item delete' href='javascript:void(0)'><i class='fas fa-trash mr-1'></i>Delete</a>" +

                      //             "</div>" +

                      "  </div>" +
                     "       </div>" +
                     html6+
                            "   <ul class='kanban-item-tags'>" +
                           " <li>" + (sta.DueDate == null ? " " : "<span class='label label-inline label-light-primary font-weight-bold mb-1'>" + sta.DueDate.Value.ToString("dd/MM/yyyy") + "</span>") + "</li> " +
                                 "<li>" + (sta.Priority == null ? " " : sta.Priority == 1 ? "<span class='badge1 ml-2' style='background: rgb(216, 216, 216); color: rgb(35, 109, 56)'>Low</span>" : sta.Priority == 2 ? "<span class='badge1 ml-2' style='background: rgb(111, 221, 255); color: rgb(32, 68, 141)'>Medium</span>" : sta.Priority == 3 ? "<span class='badge1 ml-2' style='background: rgb(255, 204, 0); color: rgb(130, 96, 18)'>High</span>" : "<span class='badge1 ml-2' style='background: rgb(245, 0, 0); color: #fff'>Urgent</span>") + " </li>" +
                             $"<li> {(sta.FilePath == null ? $"<a href='#' class='myimg' id='{kanban1.id}'><i class='fas fa-image'></i></a>" : "")} <span class='badge1 border' style='display: {(sta.ModuleId == 6 ? "none" : "")};'>{sta.SubTaskCount}</span></li>"+
                        "<li><a href='' class='" + (sta.ParentId == null ? "d-none " : "editdata") + "' id = '" + sta.ParentId + "' ><i class='fas fa-link'></i></a></li>"+
                           "</ul>" +
                          "   <ul class='kanban-item-tags'>" +
                           " <li><span style='white-space: nowrap;font-size: 12px;'>Assigned By:" + user.FullName + "</span></li> " +
                             "</ul>" +
                                "   <ul class='kanban-item-tags'>" +
                           " <li><span style='white-space: nowrap;font-size: 12px;'>Assigned On:" + kanban1.createdon + "</span></li> " +
                           "</ul>" +
                          "  <div class='kanban-item-meta'>" +
                           "     <ul class='kanban-item-meta-list'>" +
                           html2 +
                    "  </ul>" +
                               " <ul class='kanban-item-meta-list'>" +
                               "<li>" + (sta.Favorite == false ? "<a href='javascript:void(0);' id = '" + kanban1.id + "'class='d-inline-flex align-items-center text-dark ml-auto align-self-start fav'> <i class='fal fa-star ml-1 text-muted'></i> </a>" : "<a href='javascript:void(0);' id = '" + kanban1.id + "'class='d-inline-flex align-items-center text-dark ml-auto align-self-start notfav'> <i class='fas fa-star ml-1 text-danger'></i> </a>") + "</li>"+
                                "    <li><em class='icon mi ni-clip'></em><span>" + sta.FileAttachedCount + "</span></li>" +
                                 "   <li><em class='icon mi ni-comments'></em><span>" + sta.CommentCount + "</span></li>" +
                   "             </ul>" +
                    "        </div>" +
                     "<div class='panel-content rounded-bottom border-faded border-left-0 border-right-0  text-muted d-flex'>" +
                                            "<a href='javascript: void(0); ' class='btn btn-sm  btn-icon btn-inline-block deletedata' title='Delete Record' data-creator=" + kanban1.creatorid + " id=" + kanban1.id + ">" +
                                           "<i class='fal fa-trash'></i></a>" +
                                            "<a href='javascript: void(0); ' class='btn btn-sm  btn-icon btn-inline-block editdata' title='Edit Record'" + (sta.Assignees.Count() == 0 ? "" : "data-userid=" + kanban1.userid + " data-creator=" + kanban1.creatorid + " id=" + kanban1.id + ">" +
                                           "<i class='fal fa-pencil'></i></a>" +
                                           "<div class='progress mt-2 ml-1' style='width: -webkit-fill-available;'><div class='progress-bar' role='progressbar' style='width:" + sta.Progress + "%;' aria-valuenow='" + sta.Progress + "' aria-valuemin='0' aria-valuemax='100'>" + sta.Progress + "%</div></div>" +
                                        "</div>" +
                                          "<div>" + html4 + html5 + "</div>");
                    }
                    else
                    {
                        kanban1.title = "<div class='kanban-item-title'>" +
                   " <span class='text-dark-50 font-weight-bold text-blur'> " + sta.Title + "</span>" +
                   " <div class='dropdown'> " +
                     "   <a href='#' class='dropdown-toggle' data-toggle='dropdown'>" +
                      "      <div class='user-avatar-group'>" +
                       html +
                        "    </div>" +
                       " </a>" +
                        "<div class='dropdown-menu dropdown-md'>" +
                         "   <ul class='link-list-opt no-bdr p-3 g-2'>" +
                          html1 +
                 "           </ul>" +
                  "      </div>" +
                   " </div>" +
          "  </div>" +
         "       </div>" +
               "   <ul class='kanban-item-tags'>" +
                           " <li>" + (sta.DueDate == null ? " " : "<span class='label label-inline label-light-primary font-weight-bold mb-1'>" + sta.DueDate.Value.ToString("dd/MM/yyyy") + "</span>") + "</li> " +
                                                                             "<li>" + (sta.Priority == null ? " " : sta.Priority == 1 ? "<span class='badge1 ml-2' style='background: rgb(216, 216, 216); color: rgb(35, 109, 56)'>Low</span>" : sta.Priority == 2 ? "<span class='badge1 ml-2' style='background: rgb(111, 221, 255); color: rgb(32, 68, 141)'>Medium</span>" : sta.Priority == 3 ? "<span class='badge1 ml-2' style='background: rgb(255, 204, 0); color: rgb(130, 96, 18)'>High</span>" : "<span class='badge1 ml-2' style='background: rgb(245, 0, 0); color: #fff'>Urgent</span>") + " </li>" +
                           "</ul>" +
              "   <ul class='kanban-item-tags'>" +
               " <li><span style='white-space: nowrap;font-size: 12px;'>Assigned By:" + user.FullName + "</span></li> "     +
                 "</ul>" +
                 "   <ul class='kanban-item-tags'>" +
                           " <li><span style='white-space: nowrap;font-size: 12px;'>Assigned On:" + kanban1.createdon + "</span></li> " +
                             "</ul>" +
              "  <div class='kanban-item-meta'>" +
               "     <ul class='kanban-item-meta-list'>" +
               html2 +
        "  </ul>" +
                   " <ul class='kanban-item-meta-list'>" +
                    "    <li><em class='icon mi ni-clip'></em><span>" + sta.FileAttachedCount + "</span></li>" +
                     "   <li><em class='icon mi ni-comments'></em><span>" + sta.CommentCount + "</span></li>" +
       "             </ul>" +
        "        </div>"; 
        
                    }

                    // kanban1.userid = sta.User.ToString();
                    kanbanlist.Add(kanban1);

                }

                var task = (from tk in Datakanban
                            where tk.title1 == group1.Key.StatusName
                            select tk).FirstOrDefault();

                task.item = kanbanlist;

                // Console.WriteLine(group.Key + " : " + group.Count());
                //Iterate through each student of a group
                //foreach (var student in group)
                //{
                //    Console.WriteLine("  Name :" + student.Id + ", Age: " + student.TaskTitle + ", Gender :" + student.AssignedTo);
                //}



            }



            var Settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                Formatting = Formatting.Indented
            };
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(Datakanban, Settings);

          
            return Json(json);

        }


        public async Task<PartialViewResult> AddImageModal(int Id)
        {
            //var OU = await _todolistsAppService.UpdateDiscriminator(OUId);

            //ViewBag.OULogoId = OU.LogoId;
            //ViewBag.OrganizationId = OUId;
            return PartialView("_AddImageModal");
        }

        public UploadProfilePictureOutput UploadLogo(FileDto input)
        {
            try
            {
                var profilePictureFile = Request.Form.Files.First();

                //Check input
                if (profilePictureFile == null)
                {
                    throw new UserFriendlyException(L("ProfilePicture_Change_Error"));
                }

                if (profilePictureFile.Length > MaxProfilePictureSize)
                {
                    throw new UserFriendlyException(L("ProfilePicture_Warn_SizeLimit", AppConsts.MaxProfilPictureBytesUserFriendlyValue));
                }

                byte[] fileBytes;
                using (var stream = profilePictureFile.OpenReadStream())
                {
                    fileBytes = stream.GetAllBytes();
                }

                if (!ImageFormatHelper.GetRawImageFormat(fileBytes).IsIn(ImageFormat.Jpeg, ImageFormat.Png, ImageFormat.Gif))
                {
                    throw new Exception(L("IncorrectImageFormat"));
                }

                _tempFileCacheManager.SetFile(input.FileToken, fileBytes);

                using (var bmpImage = new Bitmap(new MemoryStream(fileBytes)))
                {
                    return new UploadProfilePictureOutput
                    {
                        FileToken = input.FileToken,
                        FileExtention=input.FileExtention,
                        FileName = input.FileName,
                        FileType = input.FileType,
                        ContentType = profilePictureFile.ContentType,
                        Width = bmpImage.Width,
                        Height = bmpImage.Height,
                        Id = input.Id
                    };
                }
            }
            catch (UserFriendlyException ex)
            {
                return new UploadProfilePictureOutput(new Abp.Web.Models.ErrorInfo(ex.Message));
            }
        }

        public async Task<PartialViewResult> SendEmail()
        {
            ViewBag.UserList = await _todolistsAppService.UserListWithDepartment();

            return PartialView("_SendEmail");

        }
        public async Task<ActionResult> GetTodoTree(int id)
        {
            var treeData = await _todolistsAppService.GetTodoTree(id);
            var rootNodes = BuildTree(treeData);

            // Convert to chart format
          //  var chartSeries = ConvertToChartSeries(rootNodes);

            return Json(rootNodes);
        }

        private List<TodolistDto> BuildTree(List<TodolistDto> flatNodes)
        {
            var nodeMap = flatNodes.ToDictionary(node => node.Id);
            var rootNodes = new List<TodolistDto>();

            foreach (var node in flatNodes)
            {
                if (node.ParentId.HasValue && nodeMap.TryGetValue(node.ParentId.Value, out var parent))
                {
                    parent.Children ??= new List<TodolistDto>();
                    parent.Children.Add(node);
                }
                else
                {
                    rootNodes.Add(node);
                }
            }

            return rootNodes;
        }

        private List<object> ConvertToChartSeries(List<TodolistDto> nodes)
        {
            var series = new List<object>();

            foreach (var node in nodes)
            {
                series.Add(new
                {
                    x = node.Title,
                    y = node.Progress,
                    goals = new[]
                    {
                    new
                    {
                        name = "Status",
                        value = node.IsCompleted ? "Completed" : "In Progress",
                        strokeHeight = 5,
                        strokeColor = node.IsCompleted ? "#00E396" : "#FF4560"
                    },
                    new
                    {
                        name = "Due Date",
                        value = node.DueDate?.ToString("yyyy-MM-dd") ?? "No due date",
                        strokeHeight = 5,
                        strokeColor = "#775DD0"
                    }
                },
                    children = node.Children?.Any() == true ? ConvertToChartSeries(node.Children) : null
                });
            }

            return series;
        }



        //public async Task<ActionResult> Report()
        //{
        public async Task<ActionResult> Report(string? Assignedby, string? assignedTo1, string? Status, string? Priority,
                                       DateTime? From, DateTime? To, string? Title, string? companyID, string? departmentID)
        {
            var users = await _todolistsAppService.GetAllUserForTableDropdownAssignedBy();
            var userSelectList = users.Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.DisplayName }).ToList();
            var company = await _todolistsAppService.GetAllOrganizationUnitForTableDropdown();
            var companySelectList = company.Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.DisplayName }).ToList();
            var department = await _todolistsAppService.GetAllDepartment();
            var departmentSelectList = department.Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.DisplayName }).ToList();

            var assignedTo = await _todolistsAppService.GetAllUserForTableDropdownAssignTo();
            var assignedToSelectList = assignedTo.Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.DisplayName }).ToList();

            var statuses = new List<SelectListItem>
            {
              new SelectListItem { Value = "1",  Text= "New" },
              new SelectListItem { Value = "2", Text = "In Progress" },
              new SelectListItem { Value = "3", Text = "On Hold" },
              new SelectListItem { Value = "5", Text = "Overdue" },
              new SelectListItem { Value = "4", Text = "Completed" },
            };
            var priority = new List<SelectListItem>
            {
              new SelectListItem { Value = "1", Text = "Low" },
              new SelectListItem { Value = "2", Text = "Medium" },
              new SelectListItem { Value = "3", Text = "High" },
              new SelectListItem { Value = "4", Text = "Urgent" }
            };
            ViewData["AssignedBy"] = userSelectList;
            ViewData["TaskStatus"] = statuses;
            ViewData["TaskPriority"] = priority;
            ViewData["Company"] = companySelectList;
            ViewData["Department"] = departmentSelectList;
            ViewData["AssignedTo"] = assignedToSelectList;

            var viewModel = await _todolistsAppService.GetTaskByReport(Assignedby, assignedTo1, Status, Priority, From, To, Title, companyID, departmentID);

            if (viewModel?.Any() == true)
            {



                var report = new TaskTodoReport();
                report.DataSource = viewModel;
                return View(report);


            }

            //var report = new TaskTodoReport();
            //report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
            //report.Parameters["OrganizationUnitTenantId"].Value = AbpSession.TenantId ?? 0;

            return View();
        }

        public async Task<ActionResult> TodoTaskInnerFilterReport()
        {
            var report = new TodoTaskReport();
            report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
            report.Parameters["UserId"].Value = AbpSession.UserId ?? 0;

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
                foreach (var param in report.Parameters)
                {
                    param.Description = ConvertToArabic(param.Description);
                    
                }
                // Page Info localization
                var pageInfo = report.Bands.SelectMany(b => b.Controls.OfType<XRPageInfo>()).FirstOrDefault();
                if (pageInfo != null)
                {
                    pageInfo.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                    
                    // Use custom text format with Arabic words and digits
                    //pageInfo.TextFormatString = "صفحة {0} من {1}";
                    // Convert numbers to Arabic digits (٠١٢٣٤٥٦٧٨٩)
                    pageInfo.BeforePrint += (sender, e) =>
                    {
                        var info = sender as XRPageInfo;
                        if (info != null)
                        {
                            string ConvertToArabicDigits(string input)
                            {
                                return input.Replace('0', '٠')
                                            .Replace('1', '١')
                                            .Replace('2', '٢')
                                            .Replace('3', '٣')
                                            .Replace('4', '٤')
                                            .Replace('5', '٥')
                                            .Replace('6', '٦')
                                            .Replace('7', '٧')
                                            .Replace('8', '٨')
                                            .Replace('9', '٩');
                            }
                            info.Text = ConvertToArabicDigits(info.Text);
                        }
                    };
                }
                return View(report);
            }

            // report.DataSource = viewModel;
            return View(report);
        }
        string ConvertToArabic(string input)
        {
            // optional: translate words to Arabic
            return input; // implement if needed
        }
        public async Task<ActionResult> TestssReport()
        {

            var report = new RiskHazardSubReport();
            report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;            
            report.Parameters["Start"].AllowNull = true;
            report.Parameters["End"].AllowNull = true;
            report.Parameters["date"].AllowNull = true;
            
                return View(report);
        }

        [HttpPost]
        public async Task<PartialViewResult> FilterTodoTaskReport(string? Assignedby, string? assignedTo1, string? Status, string? Priority,
                                       DateTime? From, DateTime? To, string? Title, string? companyID, string? departmentID)
        {
            
            var viewModel = await _todolistsAppService.GetTaskByReport(Assignedby, assignedTo1, Status, Priority, From, To, Title, companyID, departmentID);

            if (viewModel?.Any() == true)
            {
                var report = new TaskTodoReport();
                report.DataSource = viewModel;
                return PartialView("_ReportPartial", report);
            }

            return PartialView("_ReportPartial");
        }
       
       
       
        private List<ReportData> GetDataSource()
        {
            return new List<ReportData>
           {
            new ReportData { Id = 1, Name = "Item 1", Value = 100 },
            new ReportData { Id = 2, Name = "Item 2", Value = 200 },
            // ... more items
            };
        }
       

        [HttpGet]
        public async Task<JsonResult> GetDataCompanyofDeparment(string? companyId)
        {
            if(string.IsNullOrEmpty(companyId))
            {
                var department = await _todolistsAppService.GetAllDepartment();
           //     var departmentSelectList = department.Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.DisplayName }).ToList();
                var viewModel = new TodoListDepartmentUserCompanyDto()
                {
                    Deparment = department,
                };
                return Json(viewModel);
            }
            else
            {
                var viewModel = new TodoListDepartmentUserCompanyDto()
                {
                    Deparment = await _todolistsAppService.GetAllDeparmentByCompany(companyId),
                };
                return Json(viewModel);
            }
           
        }
        [HttpGet]
        public async Task<JsonResult> GetDeparmentofUser(int department, string companyId)
        {
            var viewModel = new TodoListDepartmentUserCompanyDto()
            {
                User = await _todolistsAppService.GetAllUserForDeparmentTableDropdown(department, companyId)
            };
            return Json(viewModel);
        }

        [HttpGet]
        public async Task<JsonResult> GetDeparmentofUserM(string? department, string? companyId)
        {
            if (string.IsNullOrEmpty(department) && string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(department) && !string.IsNullOrEmpty(companyId))
            {
                var assignedTo = await _todolistsAppService.GetAllUserForTableDropdownAssignTo();
                var viewModel = new TodoListDepartmentUserCompanyDto()
                {
                    User = assignedTo
                };
                return Json(viewModel);
            }
            else if(!string.IsNullOrEmpty(department) && string.IsNullOrEmpty(companyId))
            {
                var viewModel = new TodoListDepartmentUserCompanyDto()
                {
                    User = await _todolistsAppService.GetAllUserForDeparmentTableDropdownDep(department)
                };
                return Json(viewModel);
            }
            else
            {
                var viewModel = new TodoListDepartmentUserCompanyDto()
                {
                    User = await _todolistsAppService.GetAllUserForDeparmentTableDropdownM(department, companyId)
                };
                return Json(viewModel);
            }

        }

        #region Helper Methods for Performance Optimization

        private static List<TaskStatuses> GetTaskStatusList()
        {
            return new List<TaskStatuses>
            {
                new TaskStatuses { Id = 1, StatusName = "New" },
                new TaskStatuses { Id = 2, StatusName = "In Progress" },
                new TaskStatuses { Id = 3, StatusName = "On Hold" },
                new TaskStatuses { Id = 5, StatusName = "Overdue" },
                new TaskStatuses { Id = 4, StatusName = "Completed" }
            };
        }

        private static string GetStatusName(int? statusId)
        {
            return statusId switch
            {
                1 => "New",
                2 => "In Progress",
                3 => "On Hold",
                4 => "Completed",
                5 => "Overdue",
                _ => string.Empty
            };
        }

        private string BuildKanbanTitle(string statusName, int count)
        {
            var emoji = statusName switch
            {
                "New" => "🆕",
                "In Progress" => "🏃‍",
                "On Hold" => "🚩",
                "Overdue" => "⏰",
                "Completed" => "✅",
                _ => ""
            };

            // Localize status name
            var localizedStatusName = statusName switch
            {
                "New" => L("New"),
                "In Progress" => L("InProgress"),
                "On Hold" => L("OnHold"),
                "Overdue" => L("Overdue"),
                "Completed" => L("Completed"),
                _ => statusName
            };

            // Determine icon direction based on current language direction
            var isRTL = System.Globalization.CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
            var collapseIcon = isRTL ? "uil-arrow-right" : "uil-arrow-left";

            return $"{emoji} {localizedStatusName}<span class='badge1 bg-primary-500 ml-2'>{count}</span>" +
                   $"<button class='btn kanban-collapse-btn' data-kanban-collapse='true'>" +
                   $"<i class='uil {collapseIcon}'></i></button>";
        }

        private static string GetStatusClass(string statusName)
        {
            return statusName switch
            {
                "New" => "light-primary",
                "In Progress" => "light-warning",
                "On Hold" => "light-dark",
                "Overdue" => "light-danger",
                "Completed" => "light-success",
                _ => "light-primary"
            };
        }

        private string BuildUserAvatarHtml(UserListDto user, bool isFirstTwo, bool hasMore, int totalCount)
        {
            if (user.ProfilePictureId != null)
            {
                var profilePicture = $"/Profile/GetProfilePictureByUser?userId={user.Id}";
                var moreAttribute = isFirstTwo && hasMore ? $" data-hasmore='{totalCount - 1}+'" : "";
                return $"<div class='user-avatar sm'><span{moreAttribute} class='rounded-circle profile-image-sm'>" +
                       $"<img src='{profilePicture}' class='profile-image-sm rounded-circle'></span></div>";
            }
            else
            {
                var initials = GetUserInitials(user.FullName);
                var moreAttribute = isFirstTwo && hasMore ? $" data-hasmore='{totalCount - 1}+'" : "";
                return $"<div class='user-avatar sm bg-info'><span{moreAttribute}>{initials}</span></div>";
            }
        }

        private string BuildUserCardHtml(UserListDto user)
        {
            var avatarHtml = user.ProfilePictureId != null 
                ? $"<img src='/Profile/GetProfilePictureByUser?userId={user.Id}' class='profile-image-sm rounded-circle'>"
                : GetUserInitials(user.FullName);
            
            var avatarClass = user.ProfilePictureId != null ? "user-avatar sm" : "user-avatar sm bg-success";

            return $"<li><div class='user-card'>" +
                   $"<div class='{avatarClass}'><span>{avatarHtml}</span></div>" +
                   $"<div class='user-name'><span class='tb-lead'>{user.FullName}</span></div>" +
                   $"</div></li>";
        }

        private static string GetUserInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "";
            
            return string.Join("", fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(word => !string.IsNullOrWhiteSpace(word))
                .Select(word => word[0].ToString().ToUpper()));
        }

        #endregion

      
    }
}
//"<div class='panel-toolbar' style='float: right;'>" +
//                    "<button class='btn btn-toolbar-master waves-effect waves-themed' data-toggle='dropdown' aria-expanded='false'>" +
//                        "<i class='fal fa-ellipsis-v'></i>" +
//                    "</button>" +
//                    "<div class='dropdown-menu dropdown-menu-animated dropdown-menu-right' >" +
//                        "<button class='dropdown-item' data-action='panel-collapse'>" +
//                            "Collapse" +
//                        "</button>" +
//                        "<button class='dropdown-item' data-action='panel-fullscreen'>" +
//                            "Fullscreen" +
//                        "</button>" +
//                       
//                    "</div>" +
//                "</div>" +


// "<div id='c_1' class='card border shadow-0 shadow-sm-hover mb-g ribbon ribbon-left' data-filter-tags='" + user.FullName + "'>+
//  "<div class='ribbon-target bg-primary'>"+sta.DueDate.Value.ToString("dd/MM/yyyy")+ "</div>"
//	<div class="card-body border-faded border-top-0 border-left-0 border-right-0 rounded-top">
//		<div class="d-flex flex-row align-items-center">
//			<span class="status status-success mr-3">
//				<span class="rounded-circle profile-image d-block " style="background-image:url('/img/demo/avatars/avatar-b.png'); background-size: cover;"></span>
//			</span>
//			<div class="info-card-text flex-1">
//				<a href = "javascript:void(0);" class="fs-xl text-truncate text-truncate-lg text-info" data-toggle="dropdown" aria-expanded="false">
//					Oliver Kopyov
//                          <i class="fal fa-angle-down d-inline-block ml-1 fs-md"></i>
//				</a>
//				<div class="dropdown-menu" style="">
//					<a class="dropdown-item" href="#">Send Email</a>
//					<a class="dropdown-item" href="#">Create Appointment</a>
//					<a class="dropdown-item" href="#">Block User</a>
//				</div>
//				<span class="text-truncate text-truncate-xl">IT Director, Gotbootstrap Inc.</span>
//			</div>
//			<button class="js-expand-btn btn btn-sm btn-default d-none waves-effect waves-themed" data-toggle="collapse" data-target="#c_1 > .card-body + .card-body" aria-expanded="false">
//				<span class="collapsed-hidden">+</span>
//				<span class="collapsed-reveal">-</span>
//			</button>
//		</div>
//	</div>
//	<div class="card-body p-0 collapse show">
//		<div class="p-3">
//			<a href = "tel:+13174562564" class="mt-1 d-block fs-sm fw-400 text-dark">
//				<i class="fas fa-mobile-alt text-muted mr-2"></i> +1 317-456-2564</a>
//			<a href = "mailto:oliver.kopyov@smartadminwebapp.com" class="mt-1 d-block fs-sm fw-400 text-dark">
//				<i class="fas fa-mouse-pointer text-muted mr-2"></i> oliver.kopyov @smartadminwebapp.com</a>
//			<address class="fs-sm fw-400 mt-4 text-muted">
//				<i class="fas fa-map-pin mr-2"></i> 15 Charist St, Detroit, MI, 48212, USA</address>
//			<div class="d-flex flex-row">
//				<a href = "javascript:void(0);" class="mr-2 fs-xxl" style="color:#3b5998">
//					<i class="fab fa-facebook-square"></i>
//				</a>
//				<a href = "javascript:void(0);" class="mr-2 fs-xxl" style="color:#38A1F3">
//					<i class="fab fa-twitter-square"></i>
//				</a>
//				<a href = "javascript:void(0);" class="mr-2 fs-xxl" style="color:#0077B5">
//					<i class="fab fa-linkedin"></i>
//				</a>
//			</div>
//		</div>
//	</div>
//</div>"