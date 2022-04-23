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

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Todolists)]
    public class TodolistsController : GRCControllerBase
    {
        private readonly ITodolistsAppService _todolistsAppService;
        private readonly UserManager _userManager;

        public TodolistsController(ITodolistsAppService todolistsAppService, UserManager userManager)
        {
            _todolistsAppService = todolistsAppService;
            _userManager = userManager;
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
			public async Task<ActionResult> CreateOrEdit(int? id)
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
					TodolistUserList = await _todolistsAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}


        [AbpMvcAuthorize(AppPermissions.Pages_Todolists_Create, AppPermissions.Pages_Todolists_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id, int MasterRecordId, int ModuleId)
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

            }

            var viewModel = new CreateOrEditTodolistViewModel()
            {
                Todolist = getTodolistForEditOutput.Todolist,
                UserName = getTodolistForEditOutput.UserName,
                TodolistUserList = await _todolistsAppService.GetAllUserForTableDropdown(),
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
        //    [AbpAllowAnonymous]
        public async Task<ActionResult> GetTasks(int? Assignedto,int? Status,int? Priority)
        {
            var TaskStatusList = new List<TaskStatuses>
    {
        new TaskStatuses { Id = 1,  StatusName= "New" },
        new TaskStatuses { Id = 2, StatusName = "In Progress" },
        new TaskStatuses { Id = 3, StatusName = "On Hold" },
        new TaskStatuses { Id = 4, StatusName = "Completed" },


    };
            var viewModel = (from at in TaskStatusList
                            join tl in await _todolistsAppService.GetTasks() on at.Id equals tl.Status into gj
                            from subpet in gj.DefaultIfEmpty()
                            select new { 
                                Title = subpet?.Title ?? string.Empty,
                                DueDate = subpet?.DueDate, RId = subpet?.Id,
                                Creator= subpet?.CreatorUserId, 
                                TaskStatus = subpet?.Status ?? null, 
                                User = subpet?.AssignedTo ?? null,
                                StatusName = at?.StatusName ?? string.Empty,
                                Id = at?.Id ?? null,
                                Prioriy = subpet.Priority}).AsQueryable();
            if (Assignedto != null)
            {
                viewModel = viewModel.Where(c => c.User == Assignedto).AsQueryable();
            }
            if (Status != null)
            {
                viewModel = viewModel.Where(c => c.TaskStatus == Status).AsQueryable();

            }
            if (Priority != null)
            {
                viewModel = viewModel.Where(c => c.Prioriy == Priority).AsQueryable();

            }
            var data = viewModel.GroupBy(x => new { x.StatusName, x.Id });
            var Datakanban = new List<TaskKanban>();

            foreach (var group in data)
            {
                var kanban = new TaskKanban();
                var kanbanlist = new List<TaskKanban>();

                kanban.id = group.Key.Id.ToString();
                kanban.title = group.Key.StatusName;
                kanban.@class = (group.Key.StatusName == "New" ? "light-primary" : group.Key.StatusName == "In Progress" ? "light-danger" : group.Key.StatusName == "On Hold" ? "light-dark" : "light-success");
                foreach (var sta in group)
                {
                    if (sta.Title != "")
                    {
                        var kanban1 = new TaskKanban();
                        kanban1.id = sta.RId.ToString();
                        kanban1.creatorid = sta.Creator.ToString();
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + sta.User;
                        var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + sta.Creator;
                        var user =  _userManager.GetUserById(sta.Creator.Value);

                        if (AbpSession.UserId == sta.User)
                        {
                            kanban1.title = "<div class='d-flex align-items-center mb-2'>" +
                                       "<div class='symbol symbol-success mr-3'>" +
                                           "<img alt='Pic' src='" + profilePicture + "' />" +
                                      " </div>" +
                                      " <div class='d-flex flex-column align-items-start'>" +
                                           "<span class='text-dark-50 font-weight-bold mb-1' >" + sta.Title + "</span>" +

                                           "<span class='label label-inline label-light-primary font-weight-bold'>" + sta.DueDate.Value.ToString("dd/MM/yyyy")+ "</span>"+
                                       "</div>"  +
                                   "</div>" + "<span style='white-space: nowrap;font-size: 12px;'>Assigned By: " + user.FullName + "</span>";
                        }
                        else
                        {
                            kanban1.title = "<div class='d-flex align-items-center mb-2'>" +
                                       "<div class='symbol symbol-success mr-3'>" +
                                           "<img alt='Pic' src='" + profilePicture + "' />" +
                                      " </div>" +
                                      " <div class='d-flex flex-column align-items-start'>" +
                                           "<span class='text-dark-50 font-weight-bold mb-1 text-blur' >" + Encoding.UTF8.GetBytes(sta.Title) + "</span>" +

                                           "<span class='label label-inline label-light-primary font-weight-bold'>" + sta.DueDate.Value.ToString("dd/MM/yyyy") + "</span>" +
                                       "</div>"    +
                                   "</div>" + "<span style='white-space: nowrap;font-size: 12px;'>Assigned By: " + user.FullName + "</span>";
                        }

                        kanban1.userid = sta.User.ToString();
                        kanbanlist.Add(kanban1);
                    }
                }
                kanban.item = kanbanlist;
                // Console.WriteLine(group.Key + " : " + group.Count());
                //Iterate through each student of a group
                //foreach (var student in group)
                //{
                //    Console.WriteLine("  Name :" + student.Id + ", Age: " + student.TaskTitle + ", Gender :" + student.AssignedTo);
                //}
                Datakanban.Add(kanban);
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