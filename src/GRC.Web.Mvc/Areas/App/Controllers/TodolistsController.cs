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

        public TodolistsController(IWebHostEnvironment hostingEnvironment,IAbpSession session,IHttpContextAccessor contextAccessor,IAppConfigurationAccessor configurationAccessor,IRepository<TodoStatus> todoStatusRepository, ITodolistsAppService todolistsAppService, UserManager userManager)
        {
            _appConfiguration = configurationAccessor.Configuration;
            _contextAccessor = contextAccessor;
            _session = session;
            _todolistsAppService = todolistsAppService;
            _userManager = userManager;
            _todoStatusRepository = todoStatusRepository;
            _hostingEnvironment = hostingEnvironment;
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

				if (id.HasValue){
					getTodolistForEditOutput = await _todolistsAppService.GetTodolistForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTodolistForEditOutput = new GetTodolistForEditOutput{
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
        public async Task<PartialViewResult> CreateOrEditModal(int? id, int MasterRecordId, int ModuleId,int? ParentId)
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

            }

            var viewModel = new CreateOrEditTodolistViewModel()
            {
                Todolist = getTodolistForEditOutput.Todolist,
                UserName = getTodolistForEditOutput.UserName,
                TodolistUserList = await _todolistsAppService.UserListWithDepartment(),
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }


        public async Task<ActionResult> ViewTodolist(int id)
        {
			var getTodolistForViewDto = await _todolistsAppService.GetTodolistForView(id);

            var model = new TodolistViewModel()
            {
                Todolist = getTodolistForViewDto.Todolist
                , UserName = getTodolistForViewDto.UserName 

            };

            return View(model);
        }
        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC()
        {

            return ViewComponent("TodoStats");
        }
        [HttpPost]
        public async Task<ViewComponentResult> UpdateTodoVC(int? TaskId,int ModuleId)
        {

            return ViewComponent("AppTodo", new { TaskId = TaskId , ModuleId = ModuleId });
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
                if (!string.IsNullOrEmpty(chatUpdate.ContentUpdate) && chatUpdate.ContentUpdate != "\n")
                {
                    await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");
                    await response.Body.FlushAsync();


                }
                else if (chatUpdate.FinishReason != null && chatUpdate.FinishReason.Value == "stop")
                {
                    await response.WriteAsync($"data: {chatUpdate.ContentUpdate}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();
                }



            }

        }


        [HttpPost]
        //    [AbpAllowAnonymous]
        public async Task<ActionResult> GetTasks(int? Assignedby,int? Assignedto, int? Status, int? Priority,DateTime? From,DateTime? To, DateTime? DueTo, DateTime? DueFrom)
        {
            //  var TaskStatusList = _todoStatusRepository.GetAll();
            //        var viewModel = (from at in _todoStatusRepository.GetAll()
            //                         join tl in await _todolistsAppService.GetTasks() on at.Id equals tl.Status
            //                         //into gj
            //                         //from subpet in gj.DefaultIfEmpty()
            //                         //where subpet != null
            //                         select new
            //                         {
            //                             Title = tl == null ? string.Empty : tl.Title,
            //                             DueDate = tl == null ? string.Empty : tl.DueDate.ToString("dd/MM/yyyy"),
            //                             RId = tl == null ? 0 : tl.Id,
            //                             Creator = tl == null ? null : tl.CreatorUserId,
            //                             TaskStatus = tl == null ? null : tl.Status,
            //                             User = tl == null ? null : tl.AssignedTo,
            //                             StatusName = at.Name ,
            //                             Id = at.Id ,
            //                             Prioriy = tl == null ? null : tl.Priority
            //                         }).AsQueryable();
            var TaskStatusList = new List<TaskStatuses>
    {
        new TaskStatuses { Id = 1,  StatusName= "New" },
        new TaskStatuses { Id = 2, StatusName = "In Progress" },
        new TaskStatuses { Id = 3, StatusName = "On Hold" },
        new TaskStatuses { Id = 5, StatusName = "Overdue" },
        new TaskStatuses { Id = 4, StatusName = "Completed" },


    };
            var viewModel = (from at in TaskStatusList
                             join tl in await _todolistsAppService.GetTasks() on at.Id equals tl.Status
                             where tl.AssignedTo!=null
                             //into gj
                             //from subpet in gj.DefaultIfEmpty()
                             //where subpet != null
                             select new {
                                 Title = tl == null ? string.Empty : tl.Title,
                                 AutoCode= tl == null ? string.Empty : tl.AutoCode,
                                 DueDate = tl == null ? null : tl.DueDate,
                                 CreationDate= tl ==null ?  DateTime.Now : tl.CreationTime ,
                                 RId = tl == null ? 0 : tl.Id,
                                 Creator = tl == null ? null : tl.CreatorUserId == null ? null : tl.CreatorUserId,
                                 Assignee= tl == null ? null : tl.AssignedToFk == null ? null : String.Format("{0}{1}",tl.AssignedToFk.Name[0], tl.AssignedToFk.Surname[0]),
                                 TaskStatus = tl == null ? null : tl.Status == null ? null : tl.Status,
                                 User = tl == null ? null : tl.AssignedTo == null ? null : tl.AssignedTo,
                                 StatusName = at?.StatusName ?? string.Empty,
                                 Id = at?.Id ?? null,
                                 Prioriy = tl == null ? null : tl.Priority == null ? null : tl.Priority,
                                 Progress = tl == null ? null : tl.Progress == null ? null : tl.Progress,
                                 CreatedOn = tl == null ? null : tl.CreationTime.ToString("dd/MM/yyyy") == null ? null : tl.CreationTime.ToString("dd/MM/yyyy"),

                             }).OrderByDescending(c=>c.RId).AsQueryable();
            if (Assignedto != null)
            {
                viewModel = viewModel.Where(c => c.User == Assignedto).AsQueryable();
            }
            if (Assignedby != null)
            {
                viewModel = viewModel.Where(c => c.Creator == Assignedby).AsQueryable();
            }
            if (Status != null)
            {
                viewModel = viewModel.Where(c => c.TaskStatus == Status).AsQueryable();

            }
            if (Priority != null)
            {
                viewModel = viewModel.Where(c => c.Prioriy == Priority).AsQueryable();

            }
            if (From != null)
            {
                viewModel = viewModel.Where(c => c.CreationDate >= From).AsQueryable();

            }
            if (To != null)
            {
                viewModel = viewModel.Where(c => c.CreationDate <= To).AsQueryable();

            }
            if (DueFrom != null && DueTo != null)
            {
                viewModel = viewModel.Where(c => c.DueDate >= DueFrom && c.DueDate <= DueTo).AsQueryable();

            }
            //if (DueFrom != null)
            //{
            //    viewModel = viewModel.Where(c => c.DueDate == DueTo).AsQueryable();
            //}
            var data = viewModel.GroupBy(x => new { x.StatusName, x.Id });
            var Datakanban = new List<TaskKanban>();

            foreach (var itm in TaskStatusList)
            {
                var kanban = new TaskKanban();

                kanban.id = itm.Id.ToString();
                kanban.title1 = itm.StatusName;
                kanban.title = (itm.StatusName == "New" ? "🆕 "+itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>"+ viewModel.Where(c => c.StatusName == "New").Count() + "</span>" : itm.StatusName == "In Progress" ? "🏃‍ "+itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "In Progress").Count() + "</span>" : itm.StatusName == "On Hold" ? "🚩 "+itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "On Hold").Count() + "</span>" : itm.StatusName == "Overdue" ? "⏰ "+itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "Overdue").Count() + "</span>" : "✅ "+itm.StatusName + "<span class='badge1 bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "Completed").Count() + "</span>");
                kanban.@class = (itm.StatusName == "New" ? "light-primary" : itm.StatusName == "In Progress" ? "light-warning" : itm.StatusName == "On Hold" ? "light-dark" :  itm.StatusName == "Overdue" ? "light-danger" : "light-success");
                Datakanban.Add(kanban);

            }

            foreach (var group1 in data)
            {
                var kanbanlist = new List<TaskKanban>();

                foreach (var sta in group1)
                {

                    var kanban1 = new TaskKanban();
                    kanban1.id = sta.RId.ToString();
                    kanban1.creatorid = sta.Creator.ToString();
                    kanban1.userid = sta.User.ToString();
                    kanban1.createdon=sta.CreatedOn.ToString();
                    var profilePicture = sta.User==null ? "/Profile/GetDefaultProfilePicture" : "/Profile/GetProfilePictureByUser?userId=" + sta.User;
                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + sta.Creator;
                    var user = _userManager.GetUserById(sta.Creator.Value);
                    if (AbpSession.UserId == sta.User || AbpSession.UserId == sta.Creator)
                    {

                        kanban1.title = 
                //            "<div class='panel-toolbar' style='float: right;'>" +
                //                                            "<button class='btn btn-toolbar-master waves-effect waves-themed' data-toggle='dropdown' aria-expanded='false'>" +
                //                                                "<i class='fal fa-ellipsis-v'></i>" +
                //                                            "</button>" +
                //                                            "<div class='dropdown-menu dropdown-menu-animated dropdown-menu-right' >" +
                //                                                "<a href='javascript: void(0); ' class='dropdown-item mr-1 deletedata' title='Delete Record' data-creator=" + kanban1.creatorid + " id=" + kanban1.id + ">" +
                //                           "<i class='fal fa-trash'>"+ L("Delete") + "</i></a>" +
                //                                               "<a href='javascript: void(0); ' class='dropdown-item mr-1 editdata' title='Edit Record' data-userid=" + kanban1.userid + " data-creator=" + kanban1.creatorid + " id=" + kanban1.id + ">" +
                //                           "<i class='fal fa-pencil'>" + L("Edit") + "</i></a>" +

                //                                            "</div>" +
                       
                    
                //"</div>" +
                            "<div class='d-flex align-items-center mb-2'>" +
                                   "<div class='symbol symbol-success mr-3' data-tooltip='" + user.FullName + "'>" +
                                       "<img alt='Pic' src='" + profilePicture + "' />" +
                                  " </div>" +
                                  " <div class='d-flex flex-column align-items-start'>" +
                                       "<span class='text-dark-50 font-weight-bold mb-1' >" + sta.Title + "</span>" +

                              (sta.DueDate==null ? " " :"<span class='label label-inline label-light-primary font-weight-bold mb-1'>" + sta.DueDate.Value.ToString("dd/MM/yyyy") + "</span>") +
                              (sta.Prioriy == null ? " " : sta.Prioriy ==1 ? "<span class='badge1 ml-2' style='background: rgb(216, 216, 216); color: rgb(35, 109, 56)'>Low</span>" : sta.Prioriy == 2 ? "<span class='badge1 ml-2' style='background: rgb(111, 221, 255); color: rgb(32, 68, 141)'>Medium</span>" : sta.Prioriy == 3 ? "<span class='badge1 ml-2' style='background: rgb(255, 204, 0); color: rgb(130, 96, 18)'>High</span>" : "<span class='badge1 ml-2' style='background: rgb(245, 0, 0); color: #fff'>Urgent</span>") +

                                   "</div>" +
                               "</div>" + "<span style='white-space: nowrap;font-size: 12px;'>Assigned By: " + user.FullName + "</span></br>"+
                               "<span style=\"white-space: nowrap;font-size: 12px;\">Assigned On: "+ kanban1.createdon + " </span>"+
                               "<div class='panel-content rounded-bottom border-faded border-left-0 border-right-0  text-muted d-flex'>"+
                                            //<span class="badge badge-info fw-400 mr-2">
                                            //    Footer badge
                                            //</span>
                                            //<span class="badge badge-pill badge-success fw-400">
                                            //    Pill badge
                                            //</span>
                                            "<a href='javascript: void(0); ' class='btn btn-sm  btn-icon btn-inline-block deletedata' title='Delete Record' data-creator=" + kanban1.creatorid + " id=" + kanban1.id + ">" +
                                           "<i class='fal fa-trash'></i></a>" +
                                            "<a href='javascript: void(0); ' class='btn btn-sm  btn-icon btn-inline-block editdata' title='Edit Record'" +(sta.User == null ? "" : "data-userid=" + kanban1.userid)+ " data-creator=" + kanban1.creatorid + " id=" + kanban1.id + ">" +
                                           "<i class='fal fa-pencil'></i></a>" +
                                           "<div class='progress mt-2 ml-1' style='width: -webkit-fill-available;'><div class='progress-bar' role='progressbar' style='width:" + sta.Progress + "%;' aria-valuenow='" + sta.Progress + "' aria-valuemin='0' aria-valuemax='100'>" + sta.Progress + "%</div></div>" +
                                        //"<small class='mb-1 d-block'>Completion with:" + sta.Progress + "%</small>"<input class='js-range-slider' id=''  name='progress' />" +
                                        //   "<div class='js-easy-pie-chart color-info-500 position-relative d-inline-flex align-items-center justify-content-center' data-percent="+ sta.Progress + " ><span class='js-percent d-block text-dark'>"+ sta.Progress + "</span></div>" +
                                        "</div><script> $('.js-easy-pie-chart').easyPieChart({animate: 2000,lineWidth:3, size:60, barColor:\"#1dc9b7\"    });</script>";
                    }
                    else
                    {
                        kanban1.title =  "<div class='d-flex align-items-center mb-2'>" +
                                   "<div class='symbol symbol-success mr-3' data-tooltip='" + user.FullName + "'>" +
                                       "<img alt='Pic' src='" + profilePicture + "' />" +
                                  " </div>" +
                                  " <div class='d-flex flex-column align-items-start'>" +
                                       "<span class='text-dark-50 font-weight-bold mb-1 text-blur' >" + Encoding.UTF8.GetBytes(sta.Title) + "</span>" +

                                 (sta.DueDate == null ? " " : "<span class='label label-inline label-light-primary font-weight-bold mb-1'>" + sta.DueDate.Value.ToString("dd/MM/yyyy") + "</span>") +
                              (sta.Prioriy == null ? " " : sta.Prioriy == 1 ? "<span class='badge1 ml-2' style='background: rgb(216, 216, 216); color: rgb(35, 109, 56)'>Low</span>" : sta.Prioriy == 2 ? "<span class='badge1 ml-2' style='background: rgb(111, 221, 255); color: rgb(32, 68, 141)'>Medium</span>" : sta.Prioriy == 3 ? "<span class='badge1 ml-2' style='background: rgb(255, 204, 0); color: rgb(130, 96, 18)'>High</span>" : "<span class='badge1 ml-2' style='background: rgb(245, 0, 0); color: #fff'>Urgent</span>") +

                                 "</div>" +
                               "</div>" + "<span style='white-space: nowrap;font-size: 12px;'>Assigned By: " + user.FullName + "</span></br>" +
                               "<span style=\"white-space: nowrap;font-size: 12px;\">Assigned On: "+ kanban1.createdon +  "</span>";
                    }

                    kanban1.userid = sta.User.ToString();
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

            //   var jdata = System.Text.Json.JsonSerializer.Serialize(Datakanban);

            //  var jdata1 = JsonConvert.SerializeObject(Datakanban,Formatting.Indented);
            //JSON Validator
            // JObject user = JObject.Parse(@jdata);
            //  var dat1a= jdata.TrimStart('"').TrimEnd('"');
            return Json(json);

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