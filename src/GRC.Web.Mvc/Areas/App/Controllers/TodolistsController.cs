using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Todolists;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Text;
using System.Linq;
using GRC.Authorization.Users;
using System.Dynamic;
using Abp.Domain.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualBasic;
using OpenXmlPowerTools;
using Azure.AI.OpenAI;
using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using DevExpress.DashboardWeb;
using Microsoft.Extensions.Hosting.Internal;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Rest.Azure;
using OpenAI.Chat;
using System.ClientModel;
using GRC.TrainingManagement.Dtos;
using GRC.WorkManagement.Dtos;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Inspection.Dtos;
using GRC.Web.Areas.App.DataSources;
using NPOI.SS.Formula.Functions;
using System.Windows.Forms;
using GRC.Authorization.Users.Dto;
using GRC.Sessions.Dto;
using Abp.Organizations;
using DocumentFormat.OpenXml.Bibliography;
using GRC.BCM;
using Abp.Collections.Extensions;
using Abp.Authorization.Users;
using Microsoft.AspNetCore.Identity;
using DevExpress.Xpo;
using GRC.Notifications.Dto;
using Syncfusion.EJ2.Linq;
using DevExpress.XtraReports.UI;
using System.Drawing;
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

        public TodolistsController(IWebHostEnvironment hostingEnvironment, IAbpSession session, IHttpContextAccessor contextAccessor, IAppConfigurationAccessor configurationAccessor, IRepository<TodoStatus> todoStatusRepository, ITodolistsAppService todolistsAppService, UserManager userManager, IManagementReviewsAppService managementReviewsAppService, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<User, long> lookup_userRepository)
        {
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
            var model = new TodolistsViewModel
            {
                FilterText = "",
                TodolistUserList = await _todolistsAppService.GetAllUserForTableDropdown(),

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
        public async Task GetPriority()
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");

            var getTodolistForViewDto = await _todolistsAppService.GetMyTasks();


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

              new UserChatMessage("I have a list of tasks with varying priorities and due dates. I need your help to prioritize them effectively. The criteria for prioritization are as follows: tasks should be sorted first by their level of priority (high to low) and then within each priority level by the nearest due dates. Please prioritize the following tasks based on these criteria: Task Description Priority Due Date" + string.Join(",", getTodolistForViewDto.Select(c => new { c.Description, c.PriorityName, c.DueDate })))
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

              new UserChatMessage("Create an action plan list of 8 (titles only ) for the following task " + Task + ".Please provide your response in a number list and do not use asterisk")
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
        public async Task<ActionResult> GetTasks(int? Assignedby, int? Assignedto, int? Status, int? Priority, DateTime? From, DateTime? To, DateTime? DueTo, DateTime? DueFrom,string Title)
        {
           
            var TaskStatusList = new List<TaskStatuses>
    {
        new TaskStatuses { Id = 1,  StatusName= "New" },
        new TaskStatuses { Id = 2, StatusName = "In Progress" },
        new TaskStatuses { Id = 3, StatusName = "On Hold" },
        new TaskStatuses { Id = 5, StatusName = "Overdue" },
        new TaskStatuses { Id = 4, StatusName = "Completed" },


    };

            var viewModel = (from at in TaskStatusList
                             join tl in await _todolistsAppService.GetTasks() on at.Id equals tl.Todolist.Status
                             where tl.Assignees.Count != 0
                             select new TodolistDto
                             {
                                 Title = tl == null ? string.Empty : tl.Todolist.Title,
                                 Description = tl == null ? string.Empty : tl.Todolist.Description,
                                 AutoCode = tl == null ? string.Empty : tl.Todolist.AutoCode,
                                 DueDate = tl == null ? null : tl.Todolist.DueDate,
                                 CreationTime = tl == null ? DateTime.Now : tl.Todolist.CreationTime,
                                 Id = tl == null ? 0 : tl.Todolist.Id,
                                 ParentId = tl == null ? 0 : tl.Todolist.ParentId,
                                 CreatorUserId = tl == null ? null : tl.Todolist.CreatorUserId == null ? null : tl.Todolist.CreatorUserId,
                                 Assignees = tl == null ? null : tl.Assignees,
                                 Status = tl == null ? null : tl.Todolist.Status == null ? null : tl.Todolist.Status,
                                 //  User = tl == null ? null : tl.Todolist.AssignedTo == null ? null : tl.Todolist.AssignedTo,
                                 StatusName = at?.StatusName ?? string.Empty,
                                 RId = at?.Id ?? null,
                                 Favorite= tl == null ? false : tl.Todolist.Favorite,
                                 FileAttachedCount = tl == null ? 0 : tl.FileAttachedCount,
                                 CommentCount= tl == null ? 0 : tl.CommentCount,
                                 SubTaskCount = tl == null ? 0 : tl.SubTaskCount,
                                 Priority = tl == null ? null : tl.Todolist.Priority == null ? null : tl.Todolist.Priority,
                                 Progress = tl == null ? null : tl.Todolist.Progress == null ? null : tl.Todolist.Progress,
                                 CreatedOn = tl == null ? null : tl.Todolist.CreationTime.ToString("dd/MM/yyyy") == null ? null : tl.Todolist.CreationTime.ToString("dd/MM/yyyy"),

                             }).OrderByDescending(c => c.Id).AsQueryable();
            if (Assignedto != null)
            {
                viewModel = viewModel.Where(c => c.Assignees.Any(d=>d.Id == Assignedto)).AsQueryable();
            }
            if (Title != null)
            {
                viewModel = viewModel.Where(c => c.Title.Contains(Title)).AsQueryable();
            }
            if (Assignedby != null)
            {
                viewModel = viewModel.Where(c => c.CreatorUserId == Assignedby).AsQueryable();
            }
            if (Status != null)
            {
                viewModel = viewModel.Where(c => c.Status == Status).AsQueryable();

            }
            if (Priority != null)
            {
                viewModel = viewModel.Where(c => c.Priority == Priority).AsQueryable();

            }
            if (From != null)
            {
                viewModel = viewModel.Where(c => c.CreationTime >= From).AsQueryable();

            }
            if (To != null)
            {
                viewModel = viewModel.Where(c => c.CreationTime <= To).AsQueryable();

            }
            if (DueFrom != null && DueTo != null)
            {
                viewModel = viewModel.Where(c => c.DueDate >= DueFrom && c.DueDate <= DueTo).AsQueryable();

            }
            //if (DueFrom != null)
            //{
            //    viewModel = viewModel.Where(c => c.DueDate == DueTo).AsQueryable();
            //}
            var data = viewModel.GroupBy(x => new { x.StatusName, x.RId });
            var Datakanban = new List<TaskKanban>();

            foreach (var itm in TaskStatusList)
            {
                var kanban = new TaskKanban();

                kanban.id = itm.Id.ToString();
                kanban.title1 = itm.StatusName;
                kanban.title = (itm.StatusName == "New" ? "🆕 " + itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "New").Count() + "</span>" : itm.StatusName == "In Progress" ? "🏃‍ " + itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "In Progress").Count() + "</span>" : itm.StatusName == "On Hold" ? "🚩 " + itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "On Hold").Count() + "</span>" : itm.StatusName == "Overdue" ? "⏰ " + itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "Overdue").Count() + "</span>" : "✅ " + itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "Completed").Count() + "</span>");
                kanban.@class = (itm.StatusName == "New" ? "light-primary" : itm.StatusName == "In Progress" ? "light-warning" : itm.StatusName == "On Hold" ? "light-dark" : itm.StatusName == "Overdue" ? "light-danger" : "light-success");
                Datakanban.Add(kanban);

            }

            foreach (var group1 in data)
            {
                var kanbanlist = new List<TaskKanban>();

                foreach (var sta in group1)
                {

                    var kanban1 = new TaskKanban();
                    kanban1.id = sta.Id.ToString();
                    kanban1.creatorid = sta.CreatorUserId.ToString();
                    // kanban1.userid = sta.User.ToString();
                    kanban1.createdon = sta.CreatedOn.ToString();
                    kanban1.userid = String.Join(",", sta.Assignees.Select(c => c.Id));
                    var user = _userManager.GetUserById(sta.CreatorUserId.Value);

                    var html = "";
                    var html1 = "";
                    var html2 = "";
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
                                    html += "<div class='user-avatar sm bg-info'><span>" + string.Join(" ", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span></div>";

                                    html1 += "      <li>" +
                                         "         <div class='user-card'>" +
                                          "            <div class='user-avatar sm bg-success'>" +
                                           "               <span>" + string.Join(" ", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span>" +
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
                                    html += "<div class='user-avatar sm'><span data-hasmore='" + (i) + "+' class='rounded-circle profile-image-sm'><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span></div>";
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
                                    html += "<div class='user-avatar sm bg-success'><span data-hasmore='" + (i) + "+' class='rounded-circle profile-image-sm'>" + string.Join(" ", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span></div>";

                                    html1 += "      <li>" +
                                              "         <div class='user-card'>" +
                                               "            <div class='user-avatar sm bg-success'>" +
                                                "               <span>" + string.Join(" ", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span>" +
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
                                    html1 += "      <li>" +
                                           "         <div class='user-card'>" +
                                            "            <div class='user-avatar sm bg-success'>" +
                                             "               <span>" + string.Join(" ", itm.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(word => !string.IsNullOrWhiteSpace(word)).Select(word => word[0].ToString().ToUpper())) + "</span>" +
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
                            //   "      <div class='kanban-item-text'>" +
                            ////   "<img class='img-fluid rounded mb-50' src='' height='32'>"+
                            //    "         <p>" + sta.Description + "</p>" +
                            //     "    </div>" +
                            "   <ul class='kanban-item-tags'>" +
                           " <li>" + (sta.DueDate == null ? " " : "<span class='label label-inline label-light-primary font-weight-bold mb-1'>" + sta.DueDate.Value.ToString("dd/MM/yyyy") + "</span>") + "</li> " +
                                 "<li>" + (sta.Priority == null ? " " : sta.Priority == 1 ? "<span class='badge1 ml-2' style='background: rgb(216, 216, 216); color: rgb(35, 109, 56)'>Low</span>" : sta.Priority == 2 ? "<span class='badge1 ml-2' style='background: rgb(111, 221, 255); color: rgb(32, 68, 141)'>Medium</span>" : sta.Priority == 3 ? "<span class='badge1 ml-2' style='background: rgb(255, 204, 0); color: rgb(130, 96, 18)'>High</span>" : "<span class='badge1 ml-2' style='background: rgb(245, 0, 0); color: #fff'>Urgent</span>") + " </li>" +
                              "<li><span class='badge1 border ml-2'>" + sta.SubTaskCount + "</span><a href='' class='mysub' id = '" + kanban1.id + "' ><i class='fas fa-folder-tree ml-1'></i></a></li>" +
                              "<li><a href='' class='"+ (sta.ParentId == null ? "d-none " : "editdata") + "' id = '" + sta.ParentId + "' ><i class='fas fa-link ml-1'></i></a></li>"+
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
                    //"        <li class='text-danger'><em class='icon mi ni-calendar'></em><span>2d Due</span></li>" +
                    //  "       <li><em class=''></em><span>Design</span></li>" +
                    "  </ul>" +
                               " <ul class='kanban-item-meta-list'>" +
                               "<li>" + (sta.Favorite == false ? "<a href='javascript:void(0);' id = '" + kanban1.id + "'class='d-inline-flex align-items-center text-dark ml-auto align-self-start fav'> <i class='fal fa-star ml-1 text-muted'></i> </a>" : "<a href='javascript:void(0);' id = '" + kanban1.id + "'class='d-inline-flex align-items-center text-dark ml-auto align-self-start notfav'> <i class='fas fa-star ml-1 text-danger'></i> </a>") + "</li>"+
                                "    <li><em class='icon mi ni-clip'></em><span>" + sta.FileAttachedCount + "</span></li>" +
                                 "   <li><em class='icon mi ni-comments'></em><span>" + sta.CommentCount + "</span></li>" +
                   "             </ul>" +
                    "        </div>" +
                     "<div class='panel-content rounded-bottom border-faded border-left-0 border-right-0  text-muted d-flex'>" +
                                            //<span class="badge badge-info fw-400 mr-2">
                                            //    Footer badge
                                            //</span>
                                            //<span class="badge badge-pill badge-success fw-400">
                                            //    Pill badge
                                            //</span>
                                            "<a href='javascript: void(0); ' class='btn btn-sm  btn-icon btn-inline-block deletedata' title='Delete Record' data-creator=" + kanban1.creatorid + " id=" + kanban1.id + ">" +
                                           "<i class='fal fa-trash'></i></a>" +
                                            "<a href='javascript: void(0); ' class='btn btn-sm  btn-icon btn-inline-block editdata' title='Edit Record'" + (sta.Assignees.Count() == 0 ? "" : "data-userid=" + kanban1.userid + " data-creator=" + kanban1.creatorid + " id=" + kanban1.id + ">" +
                                           "<i class='fal fa-pencil'></i></a>" +
                                           "<div class='progress mt-2 ml-1' style='width: -webkit-fill-available;'><div class='progress-bar' role='progressbar' style='width:" + sta.Progress + "%;' aria-valuenow='" + sta.Progress + "' aria-valuemin='0' aria-valuemax='100'>" + sta.Progress + "%</div></div>" +
                                        //"<small class='mb-1 d-block'>Completion with:" + sta.Progress + "%</small>"<input class='js-range-slider' id=''  name='progress' />" +
                                        //   "<div class='js-easy-pie-chart color-info-500 position-relative d-inline-flex align-items-center justify-content-center' data-percent="+ sta.Progress + " ><span class='js-percent d-block text-dark'>"+ sta.Progress + "</span></div>" +
                                        "</div>");
                    }
                    else
                    {
                        kanban1.title = "<div class='kanban-item-title'>" +
                   " <span class='text-dark-50 font-weight-bold text-blur'> " + Encoding.UTF8.GetBytes(sta.Title) + "</span>" +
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
               //   "      <div class='kanban-item-text'>" +
               ////   "<img class='img-fluid rounded mb-50' src='' height='32'>"+
               //    "         <p>" + sta.Description + "</p>" +
               //     "    </div>" +
               "   <ul class='kanban-item-tags'>" +
                           " <li>" + (sta.DueDate == null ? " " : "<span class='label label-inline label-light-primary font-weight-bold mb-1'>" + sta.DueDate.Value.ToString("dd/MM/yyyy") + "</span>") + "</li> " +
                                                                             "<li>" + (sta.Priority == null ? " " : sta.Priority == 1 ? "<span class='badge1 ml-2' style='background: rgb(216, 216, 216); color: rgb(35, 109, 56)'>Low</span>" : sta.Priority == 2 ? "<span class='badge1 ml-2' style='background: rgb(111, 221, 255); color: rgb(32, 68, 141)'>Medium</span>" : sta.Priority == 3 ? "<span class='badge1 ml-2' style='background: rgb(255, 204, 0); color: rgb(130, 96, 18)'>High</span>" : "<span class='badge1 ml-2' style='background: rgb(245, 0, 0); color: #fff'>Urgent</span>") + " </li>" +
                              //"<li><span class='badge1 border ml-2'>" + sta.SubTaskCount + "</span><i class='fas fa-link ml-1'></i></li>" +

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
        //"        <li class='text-danger'><em class='icon mi ni-calendar'></em><span>2d Due</span></li>" +
        //  "       <li><em class=''></em><span>Design</span></li>" +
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
        public async Task<PartialViewResult> SendEmail()
        {
            ViewBag.UserList = await _todolistsAppService.UserListWithDepartment();

            return PartialView("_SendEmail");

        }
        //public async Task<ActionResult> Report(int? Assignedby, int? assignedTo1, int? Status, int? Priority, DateTime? From, DateTime? To, DateTime? DueTo, DateTime? DueFrom, string Title)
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


    //        var TaskStatusList = new List<TaskStatuses>
    //{
    //    new TaskStatuses { Id = 1,  StatusName= "New" },
    //    new TaskStatuses { Id = 2, StatusName = "In Progress" },
    //    new TaskStatuses { Id = 3, StatusName = "On Hold" },
    //    new TaskStatuses { Id = 5, StatusName = "Overdue" },
    //    new TaskStatuses { Id = 4, StatusName = "Completed" },


    //};

            var viewModel = await _todolistsAppService.GetTaskByReport(Assignedby, assignedTo1, Status, Priority,From, To, Title, companyID, departmentID);
          
            if(viewModel?.Any()==true) { 

            //string astatName = string.Empty;
            //string cName = string.Empty;
            //string dName = string.Empty;
            //string assignedByName = string.Empty;
            //string assignedToName = string.Empty;
            //string priritName = string.Empty;
            //var alluser = await _lookup_userRepository.GetAllListAsync();
            //var comp = (from u in _lookup_userRepository.GetAll()
            //            join c in _lookup_organizationUnitRepository.GetAll()
            //            on u.ParentOrganizationUnitId equals c.Id
            //            select new
            //            {
            //                UserId = u.Id,
            //                UserName = u.FullName,
            //                CompanyId = c.Id,
            //                CompanyName = c.DisplayName
            //            }).ToList();
            //var dep = (from u in _lookup_userRepository.GetAll()
            //           join c in _lookup_organizationUnitRepository.GetAll()
            //           on u.OrganizationUnitId equals c.Id
            //           select new
            //           {
            //               UserId = u.Id,
            //               UserName = u.FullName,
            //               DepartmentId = c.Id,
            //               DepartmentName = c.DisplayName
            //           }).ToList();
            //if (Assignedby !=null ||  assignedTo1 != null|| Status != null ||  Priority != null || companyID != null || departmentID != null ||
            //                           From != null || To != null || Title != null )
            //{
               

            //    // CompanyName
            //    if (companyID != null)
            //    {
            //        var companyids = companyID.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
            //        var companyName = _lookup_organizationUnitRepository.GetAll().Where(u => companyids.Contains((long)u.Id)).Select(u => u.DisplayName).Where(name => !string.IsNullOrEmpty(name));
            //        cName = string.Join(", ", companyName);
            //    }
                
            //    // DepartmentName
            //    if (departmentID != null)
            //    {
            //        var departids = departmentID.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
            //        var departmentName = _lookup_organizationUnitRepository.GetAll().Where(u => departids.Contains((long)u.Id)).Select(u => u.DisplayName).Where(name => !string.IsNullOrEmpty(name));
            //        dName = string.Join(", ", departmentName);

            //    }

            //    // Assigned By
            //    if (Assignedby != null)
            //    {
            //        try
            //        {
            //            var by = Assignedby.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
            //            var assByName = alluser.Where(u => by.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
            //            assignedByName = string.Join(", ", assByName);
            //        }
            //        catch (Exception ex)
            //        {
            //            var error = ex.Message.ToString();
            //        }
            //    }                
            //    // Assigned to
            //    if (assignedTo1 != null)
            //    {
                    
            //        try
            //        {
            //            var to = assignedTo1.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
            //            var assToName = alluser.Where(u => to.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
            //            assignedToName = string.Join(", ", assToName);
            //        }
            //        catch (Exception ex)
            //        {
            //            var error = ex.Message.ToString();
            //        }
            //    }

            //    // status
            //    if (Status != null)
            //    {
            //        var st = Status.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
            //        var staName = statuses.Where(u => st.Contains(long.Parse(u.Value))).Select(u => u.Text).Where(name => !string.IsNullOrEmpty(name));
            //        astatName = string.Join(", ", staName);

            //    }

            //    // Priority
            //    if (Priority != null)
            //    {
            //        var pri = Priority.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
            //        var priName = priority.Where(u => pri.Contains(long.Parse(u.Value))).Select(u => u.Text).Where(name => !string.IsNullOrEmpty(name));
            //         priritName = string.Join(", ", priName);
            //    }
                

            //    var assignedByList = !string.IsNullOrEmpty(Assignedby) ? Assignedby.Split(',').Select(int.Parse).ToList() : new List<int>();
            //    var assignedToList = !string.IsNullOrEmpty(assignedTo1) ? assignedTo1.Split(',').Select(int.Parse).ToList() : new List<int>();
            //    var statusList = !string.IsNullOrEmpty(Status) ? Status.Split(',').Select(int.Parse).ToList() : new List<int>();
            //    var priorityList = !string.IsNullOrEmpty(Priority) ? Priority.Split(',').Select(int.Parse).ToList() : new List<int>();

               

            //                   var viewModel = (from at in TaskStatusList
            //                     join tl in await _todolistsAppService.GetTasks() on at.Id equals tl.Todolist.Status
            //                     where tl.Assignees.Count != 0
            //                     select new TodolistDto
            //                     {
            //                         Title = tl == null ? string.Empty : tl.Todolist.Title,
            //                         Description = tl == null ? string.Empty : tl.Todolist.Description,
            //                         AutoCode = tl == null ? string.Empty : tl.Todolist.AutoCode,
            //                         TenantId = tl.Todolist.TenantId,
            //                         DueDate = tl == null ? null : tl.Todolist.DueDate,
            //                         CreationTime = tl == null ? DateTime.Now : tl.Todolist.CreationTime,
            //                         Id = tl == null ? 0 : tl.Todolist.Id,
            //                         ParentId = tl == null ? 0 : tl.Todolist.ParentId,
            //                         CreatorUserId = tl == null ? null : tl.Todolist.CreatorUserId == null ? null : tl.Todolist.CreatorUserId,
            //                         Assignees = tl == null ? null : tl.Assignees,
            //                         Status = tl == null ? null : tl.Todolist.Status == null ? null : tl.Todolist.Status,
            //                         StatusName = at?.StatusName ?? string.Empty,
            //                         RId = at?.Id ?? null,
            //                         Favorite = tl == null ? false : tl.Todolist.Favorite,
            //                         FileAttachedCount = tl == null ? 0 : tl.FileAttachedCount,
            //                         CommentCount = tl == null ? 0 : tl.CommentCount,
            //                         SubTaskCount = tl == null ? 0 : tl.SubTaskCount,
            //                         Priority = tl == null ? null : tl.Todolist.Priority == null ? null : tl.Todolist.Priority,
            //                         Progress = tl == null ? null : tl.Todolist.Progress == null ? null : tl.Todolist.Progress,
            //                         CreatedOn = tl == null ? null : tl.Todolist.CreationTime.ToString("dd/MM/yyyy") == null ? null : tl.Todolist.CreationTime.ToString("dd/MM/yyyy"),
            //                         Company = comp.Where(x => x.UserId == tl.Todolist.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
            //                         Department = dep.Where(x => x.UserId == tl.Todolist.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
            //                         RICompany = companyID == null ? "All" : cName,
            //                         RIDepartment = departmentID == null ? "All" : dName,
            //                         AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
            //                         AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
            //                         StautusTypeName = Status == null ? "All" : astatName,
            //                         PriorityTypeName = Priority == null ? "All" : priritName,
            //                         AssignedByName = alluser.Where(x=>x.Id== tl.Todolist.CreatorUserId).Select(x=>x.FullName).FirstOrDefault(),
            //                         DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",

            //                     }).AsQueryable()
            //                 .WhereIf(assignedToList.Any(), c => c.Assignees.Any(d => assignedToList.Contains((int)d.Id)))
            //                 .WhereIf(statusList.Any(), c => statusList.Contains(c.Status ?? 0))
            //                 .WhereIf(priorityList.Any(), c => priorityList.Contains(c.Priority ?? 0))
            //                 .WhereIf(assignedByList.Any(), c => c.CreatorUserId.HasValue && assignedByList.Contains((int)c.CreatorUserId.Value))
            //                 .WhereIf(!string.IsNullOrEmpty(Title), c => c.Title.Contains(Title))
            //                 .WhereIf(From.HasValue, c => c.CreationTime >= From)
            //                 .WhereIf(To.HasValue, c => c.CreationTime <= To)
            //                 .OrderByDescending(c => c.Id).ToList();

            //    var count = viewModel.Count();

            //    if (!viewModel.Any())
            //    {
            //        viewModel.Add(new TodolistDto
            //        {
            //            Title = string.Empty,
            //            Description = string.Empty,
            //            AutoCode = string.Empty,
            //            TenantId = null,
            //            DueDate = null,
            //            CreationTime = DateTime.Now,
            //            Id = 0,
            //            ParentId = 0,
            //            CreatorUserId = null,
            //            Assignees = null,
            //            Status = null,
            //            StatusName = string.Empty,
            //            RId = null,
            //            Favorite = false,
            //            FileAttachedCount = 0,
            //            CommentCount = 0,
            //            SubTaskCount = 0,
            //            Priority = null,
            //            Progress = null,
            //            CreatedOn = null,
            //            Company = null,
            //            Department = null,
            //            RICompany = companyID == null ? "All" : cName,
            //            RIDepartment = departmentID == null ? "All" : dName,
            //            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
            //            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
            //            StautusTypeName = Status == null ? "All" : astatName,
            //            PriorityTypeName = Priority == null ? "All" : priritName,
            //            AssignedByName = null,
            //            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
            //        });
            //    }

                var report = new TaskTodoReport();
                report.DataSource = viewModel;
                return View(report);


            }


            //var viewModel = (from at in TaskStatusList
            //                 join tl in await _todolistsAppService.GetTasks() on at.Id equals tl.Todolist.Status
            //                 where tl.Assignees.Count != 0
            //                 select new TodolistDto
            //                 {
            //                     Title = tl == null ? string.Empty : tl.Todolist.Title,
            //                     Description = tl == null ? string.Empty : tl.Todolist.Description,
            //                     AutoCode = tl == null ? string.Empty : tl.Todolist.AutoCode,
            //                     TenantId = tl.Todolist.TenantId,
            //                     DueDate = tl == null ? null : tl.Todolist.DueDate,
            //                     CreationTime = tl == null ? DateTime.Now : tl.Todolist.CreationTime,
            //                     Id = tl == null ? 0 : tl.Todolist.Id,
            //                     ParentId = tl == null ? 0 : tl.Todolist.ParentId,
            //                     CreatorUserId = tl == null ? null : tl.Todolist.CreatorUserId == null ? null : tl.Todolist.CreatorUserId,
            //                     Assignees = tl == null ? null : tl.Assignees,
            //                     Status = tl == null ? null : tl.Todolist.Status == null ? null : tl.Todolist.Status,
            //                     StatusName = at?.StatusName ?? string.Empty,
            //                     RId = at?.Id ?? null,
            //                     Favorite = tl == null ? false : tl.Todolist.Favorite,
            //                     FileAttachedCount = tl == null ? 0 : tl.FileAttachedCount,
            //                     CommentCount = tl == null ? 0 : tl.CommentCount,
            //                     SubTaskCount = tl == null ? 0 : tl.SubTaskCount,
            //                     Priority = tl == null ? null : tl.Todolist.Priority == null ? null : tl.Todolist.Priority,
            //                     Progress = tl == null ? null : tl.Todolist.Progress == null ? null : tl.Todolist.Progress,
            //                     CreatedOn = tl == null ? null : tl.Todolist.CreationTime.ToString("dd/MM/yyyy") == null ? null : tl.Todolist.CreationTime.ToString("dd/MM/yyyy"),

            //                 }).OrderByDescending(c => c.Id).AsQueryable();
            //if (assignedTo1 != null)
            //{
            //    var taskchart = await _todolistsAppService.TodoSpecificeUserStatus(assignedTo1);

            //    viewModel = viewModel.Where(c => c.Assignees.Any(d => d.Id == assignedTo1)).AsQueryable()
            //         .Select(item => new TodolistDto
            //         {
            //             Title = item.Title,
            //             Description = item.Description,
            //             AutoCode = item.AutoCode,
            //             TenantId = item.TenantId,
            //             DueDate = item.DueDate,
            //             CreationTime = item.CreationTime,
            //             Id = item.Id,
            //             ParentId = item.ParentId,
            //             CreatorUserId = item.CreatorUserId,
            //             Assignees = item.Assignees,
            //             Status = item.Status,
            //             StatusName = item.StatusName,
            //             RId = item.RId,
            //             Favorite = item.Favorite,
            //             FileAttachedCount = item.FileAttachedCount,
            //             CommentCount = item.CommentCount,
            //             SubTaskCount = item.SubTaskCount,
            //             Priority = item.Priority,
            //             Progress = item.Progress,
            //             CreatedOn = item.CreatedOn,
            //             StatusCounts = new List<ChartDataDev> 
            //             { 
            //              new ChartDataDev { StatusName = "New", Count = (int)taskchart.New },
            //              new ChartDataDev { StatusName = "In Progress", Count = (int)taskchart.InProgress },
            //              new ChartDataDev { StatusName = "On Hold", Count = (int)taskchart.OnHold },
            //              new ChartDataDev { StatusName = "Completed", Count = (int)taskchart.Completed },
            //              new ChartDataDev { StatusName = "Overdue", Count = (int)taskchart.OverDue } }

            //         });
            //    var report = new TaskTodoReport();
            //    report.DataSource = viewModel;
            //    return View(report);
            //}
            //if (Title != null)
            //{
            //    var taskchart = await _todolistsAppService.TodoSpecificeUserStatus(assignedTo1);

            //    viewModel = viewModel.Where(c => c.Title.Contains(Title)).AsQueryable()
            //        .Select(item => new TodolistDto
            //        {
            //            Title = item.Title,
            //            Description = item.Description,
            //            AutoCode = item.AutoCode,
            //            TenantId = item.TenantId,
            //            DueDate = item.DueDate,
            //            CreationTime = item.CreationTime,
            //            Id = item.Id,
            //            ParentId = item.ParentId,
            //            CreatorUserId = item.CreatorUserId,
            //            Assignees = item.Assignees,
            //            Status = item.Status,
            //            StatusName = item.StatusName,
            //            RId = item.RId,
            //            Favorite = item.Favorite,
            //            FileAttachedCount = item.FileAttachedCount,
            //            CommentCount = item.CommentCount,
            //            SubTaskCount = item.SubTaskCount,
            //            Priority = item.Priority,
            //            Progress = item.Progress,
            //            CreatedOn = item.CreatedOn,
            //            StatusCounts = new List<ChartDataDev>
            //             {
            //              new ChartDataDev { StatusName = "New", Count = (int)taskchart.New },
            //              new ChartDataDev { StatusName = "In Progress", Count = (int)taskchart.InProgress },
            //              new ChartDataDev { StatusName = "On Hold", Count = (int)taskchart.OnHold },
            //              new ChartDataDev { StatusName = "Completed", Count = (int)taskchart.Completed },
            //              new ChartDataDev { StatusName = "Overdue", Count = (int)taskchart.OverDue }
            //            }

            //        });
            //    var report = new TaskTodoReport();
            //    report.DataSource = viewModel;

            //    return View(report);
            //}
            //if (Assignedby != null)
            //{
            //    viewModel = viewModel.Where(c => c.CreatorUserId == Assignedby).AsQueryable();
            //}
            //if (Status != null)
            //{
            //    var taskchart = await _todolistsAppService.TodoSpecificeUserStatus(assignedTo1);
            //    //viewModel = viewModel.Where(c => c.Status == Status).AsQueryable();
            //    viewModel = viewModel.Where(c => c.Status == Status).AsQueryable()
            //    .Select(item => new TodolistDto
            //    {
            //      Title = item.Title,
            //      Description = item.Description,
            //      AutoCode = item.AutoCode,
            //      TenantId = item.TenantId,
            //      DueDate = item.DueDate,
            //      CreationTime = item.CreationTime,
            //      Id = item.Id,
            //      ParentId = item.ParentId,
            //     CreatorUserId = item.CreatorUserId,
            //     Assignees = item.Assignees,
            //     Status = item.Status,
            //     StatusName = item.StatusName,
            //     RId = item.RId,
            //     Favorite = item.Favorite,
            //     FileAttachedCount = item.FileAttachedCount,
            //     CommentCount = item.CommentCount,
            //     SubTaskCount = item.SubTaskCount,
            //     Priority = item.Priority,
            //     Progress = item.Progress,
            //     CreatedOn = item.CreatedOn,
            //        StatusCounts = new List<ChartDataDev>
            //             {
            //              new ChartDataDev { StatusName = "New", Count = (int)taskchart.New },
            //              new ChartDataDev { StatusName = "In Progress", Count = (int)taskchart.InProgress },
            //              new ChartDataDev { StatusName = "On Hold", Count = (int)taskchart.OnHold },
            //              new ChartDataDev { StatusName = "Completed", Count = (int)taskchart.Completed },
            //              new ChartDataDev { StatusName = "Overdue", Count = (int)taskchart.OverDue }
            //            }
            //    });
            //    var report = new TaskTodoReport();
            //    report.DataSource = viewModel;

            //    return View(report);

            //}
            //if (Priority != null)
            //{
            //    var taskchart = await _todolistsAppService.TodoSpecificeUserStatus(assignedTo1);

            //    viewModel = viewModel.Where(c => c.Priority == Priority).AsQueryable()
            //        .Select(item => new TodolistDto
            //        {
            //            Title = item.Title,
            //            Description = item.Description,
            //            AutoCode = item.AutoCode,
            //            TenantId = item.TenantId,
            //            DueDate = item.DueDate,
            //            CreationTime = item.CreationTime,
            //            Id = item.Id,
            //            ParentId = item.ParentId,
            //            CreatorUserId = item.CreatorUserId,
            //            Assignees = item.Assignees,
            //            Status = item.Status,
            //            StatusName = item.StatusName,
            //            RId = item.RId,
            //            Favorite = item.Favorite,
            //            FileAttachedCount = item.FileAttachedCount,
            //            CommentCount = item.CommentCount,
            //            SubTaskCount = item.SubTaskCount,
            //            Priority = item.Priority,
            //            Progress = item.Progress,
            //            CreatedOn = item.CreatedOn,
            //            StatusCounts = new List<ChartDataDev>
            //             {
            //              new ChartDataDev { StatusName = "New", Count = (int)taskchart.New },
            //              new ChartDataDev { StatusName = "In Progress", Count = (int)taskchart.InProgress },
            //              new ChartDataDev { StatusName = "On Hold", Count = (int)taskchart.OnHold },
            //              new ChartDataDev { StatusName = "Completed", Count = (int)taskchart.Completed },
            //              new ChartDataDev { StatusName = "Overdue", Count = (int)taskchart.OverDue }
            //            }
            //        });
            //    var report = new TaskTodoReport();
            //    report.DataSource = viewModel;

            //    return View(report);

            //}
            ///////
            //if (From != null)
            //{
            //    viewModel = viewModel.Where(c => c.CreationTime >= From).AsQueryable();

            //}
            //if (To != null)
            //{
            //    viewModel = viewModel.Where(c => c.CreationTime <= To).AsQueryable();
            //    var report = new TaskTodoReport();
            //    report.DataSource = viewModel;

            //    return View(report);

            //}
            ///////
            //if (From != null && To != null)
            //{
            //    var taskchart = await _todolistsAppService.TodoSpecificeUserStatus(assignedTo1);

            //    viewModel = viewModel.Where(c => c.CreationTime >= From && c.CreationTime <= To).AsQueryable()
            //        .Select(item => new TodolistDto
            //        {
            //            Title = item.Title,
            //            Description = item.Description,
            //            AutoCode = item.AutoCode,
            //            TenantId = item.TenantId,
            //            DueDate = item.DueDate,
            //            CreationTime = item.CreationTime,
            //            Id = item.Id,
            //            ParentId = item.ParentId,
            //            CreatorUserId = item.CreatorUserId,
            //            Assignees = item.Assignees,
            //            Status = item.Status,
            //            StatusName = item.StatusName,
            //            RId = item.RId,
            //            Favorite = item.Favorite,
            //            FileAttachedCount = item.FileAttachedCount,
            //            CommentCount = item.CommentCount,
            //            SubTaskCount = item.SubTaskCount,
            //            Priority = item.Priority,
            //            Progress = item.Progress,
            //            CreatedOn = item.CreatedOn,
            //            StatusCounts = new List<ChartDataDev>
            //             {
            //              new ChartDataDev { StatusName = "New", Count = (int)taskchart.New },
            //              new ChartDataDev { StatusName = "In Progress", Count = (int)taskchart.InProgress },
            //              new ChartDataDev { StatusName = "On Hold", Count = (int)taskchart.OnHold },
            //              new ChartDataDev { StatusName = "Completed", Count = (int)taskchart.Completed },
            //              new ChartDataDev { StatusName = "Overdue", Count = (int)taskchart.OverDue }
            //            }
            //        });
            //    var report = new TaskTodoReport();
            //    report.DataSource = viewModel;

            //    return View(report);

            //}
            //if (DueFrom != null && DueTo != null)
            //{
            //    var taskchart = await _todolistsAppService.TodoSpecificeUserStatus(assignedTo1);

            //    viewModel = viewModel.Where(c => c.DueDate >= DueFrom && c.DueDate <= DueTo).AsQueryable();
            //    var report = new TaskTodoReport();
            //    report.DataSource = viewModel;

            //    return View(report);

            //}

             return View();
        }
        public ActionResult ReportIndex()
        {
            var model = new ReportViewModel
            {
                FilterItems = GetDataSource(),
                Report = CreateReport(GetDataSource())
            };
            return View(model);
        }
        [HttpPost]
        public async Task<PartialViewResult> FilterReport(List<int> selectedIds)
        {
            var filteredData = GetDataSource().Where(x => selectedIds.Contains(x.Id)).ToList();
            var report = CreateReport(filteredData);

            return PartialView("_ReportPartial", report);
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
        private XtraReport CreateReport(List<ReportData> data)
        {
            var report = new TestMultiSelectReport();
            report.DataSource = data;

           // DetailBand detail = report.Bands[BandKind.Detail] as DetailBand;
           //if (detail == null)
           // {
           //     detail = new DetailBand { HeightF = 40F };
           //     report.Bands.Add(detail);
           // }

            //XRLabel label = new XRLabel
            //{
            //    LocationF = new System.Drawing.PointF(0F, 0F),  // Correct property
            //    WidthF = 200F,  
            //    ExpressionBindings = {
            //    new ExpressionBinding("Text", "[Name]")
            //  }
            //};

           // detail.Controls.Add(label);
            return report;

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