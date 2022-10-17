using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Projects;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Newtonsoft.Json;
using GRC.MRM.Dtos;
using System.Linq;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Projects)]
    public class ProjectsController : GRCControllerBase
    {
        private readonly IProjectsAppService _projectsAppService;

        public ProjectsController(IProjectsAppService projectsAppService)
        {
            _projectsAppService = projectsAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

		public ActionResult Setup()
		{
			var model = new ProjectsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}


		[AbpMvcAuthorize(AppPermissions.Pages_Projects_Create, AppPermissions.Pages_Projects_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id,int? type,int? parentId)
			{
				GetProjectForEditOutput getProjectForEditOutput;
			
				if (id.HasValue)
				{
					getProjectForEditOutput = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int)id });

				}
				else
				{
					getProjectForEditOutput = new GetProjectForEditOutput
					{
						Project = new CreateOrEditProjectDto()
					};
					getProjectForEditOutput.Project.Startdate = DateTime.Now;
					getProjectForEditOutput.Project.Enddate = DateTime.Now;
					getProjectForEditOutput.Project.Type = type;
					getProjectForEditOutput.Project.ParentId = parentId;

				}
				


			
			var viewModel = new CreateOrEditProjectModalViewModel()
				{
					Project = getProjectForEditOutput.Project,
                    ProjectUserList = await _projectsAppService.UserListWithDepartment(),
				    SelectedAssigneesId = parentId==null ?  await _projectsAppService.GetSelectedUser(id) : await _projectsAppService.GetSelectedUser(parentId),

                };

				return PartialView("_CreateOrEditModal", viewModel);
			}


		public async Task<PartialViewResult> WorkManagement(int? id)
		{
			GetProjectForEditOutput getProjectForEditOutput;

			if (id.HasValue)
			{
				getProjectForEditOutput = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getProjectForEditOutput = new GetProjectForEditOutput
				{
					Project = new CreateOrEditProjectDto()
				};
				getProjectForEditOutput.Project.Startdate = DateTime.Now;
				getProjectForEditOutput.Project.Enddate = DateTime.Now;
			}

			var viewModel = new CreateOrEditProjectModalViewModel()
			{
				Project = getProjectForEditOutput.Project,
				ProjectUserList = await _projectsAppService.UserListWithDepartment(),

			};

			return PartialView("_WorkManagement", viewModel);
		}




		[HttpPost]
        public async Task<PartialViewResult> SelectIcon()
        {

            return PartialView("_SelectIcon");
        }

        public async Task<PartialViewResult> ViewProjectModal(int id)
        {
			var getProjectForViewDto = await _projectsAppService.GetProjectForView(id);

            var model = new ProjectViewModel()
            {
                Project = getProjectForViewDto.Project
            };

            return PartialView("_ViewProjectModal", model);
        }
		public async Task<PartialViewResult> SpaceTableView(int id,int action)
		{
			var getProjectForViewDto = await _projectsAppService.GetProjectChilds(id);
			ViewBag.action = action;
			//var model = new ProjectViewModel()
			//{
			//	Projects = getProjectForViewDto.Projects
			//};
			return PartialView("_SpaceTableView", getProjectForViewDto);
		}


        [HttpPost]
        public async Task<ActionResult> GetBoard(GetAllProjectsInput input)
        {
			var getProjectForViewDto = await _projectsAppService.GetBoard(input);

            var data = getProjectForViewDto.Where(c=>c.Project.Type==4).GroupBy(x => new { x.Project.Status,x.Project.Id});
            var Datakanban = new List<TaskKanban>();
            var Status = getProjectForViewDto.Select(c => c.ProjectStatus).FirstOrDefault();
            foreach (var itm in Status)
            {
                var kanban = new TaskKanban();

                kanban.id = itm.Id.ToString();
                kanban.title1 = itm.Id.ToString();
                kanban.title = itm.TaskName;//(itm.TaskName == "New" ? itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "New").Count() + "</span>" : itm.StatusName == "In Progress" ? itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "In Progress").Count() + "</span>" : itm.StatusName == "On Hold" ? itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "On Hold").Count() + "</span>" : itm.StatusName == "Overdue" ? itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "Overdue").Count() + "</span>" : itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "Completed").Count() + "</span>");
                kanban.@class = "";//(itm.StatusName == "New" ? "light-primary" : itm.StatusName == "In Progress" ? "light-warning" : itm.StatusName == "On Hold" ? "light-dark" : itm.StatusName == "Overdue" ? "light-danger" : "light-success");
                Datakanban.Add(kanban);

            }

            foreach (var group1 in data)
            {
                var kanbanlist = new List<TaskKanban>();

                foreach (var sta in group1)
                {

                    var kanban1 = new TaskKanban();
                    kanban1.id = sta.Project.Id.ToString();
                    kanban1.creatorid = sta.Project.CreatorUserId.ToString();
                   // kanban1.userid = sta.Project.User.ToString();
                  //  var profilePicture = sta.User == null ? "/Profile/GetDefaultProfilePicture" : "/Profile/GetProfilePictureByUser?userId=" + sta.User;
                  //  var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + sta.Creator;
                  //  var user = _userManager.GetUserById(sta.Creator.Value);

                 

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
                                   "<div class='symbol symbol-success mr-3' data-tooltip='adada'>" +
                                       "<img alt='Pic' src='adadsadas' />" +
                                  " </div>" +
                                  " <div class='d-flex flex-column align-items-start'>" +
                                       "<span class='text-dark-50 font-weight-bold mb-1' >asdasd</span>" +

                       //       (sta.DueDate == "" ? " " : "<span class='label label-inline label-light-primary font-weight-bold mb-1'>" + sta.DueDate + "</span>") +
                        //      (sta.Prioriy == null ? " " : sta.Prioriy == 1 ? "<span style='background: rgb(169, 255, 193); color: rgb(35, 109, 56)'>Low</span>" : sta.Prioriy == 2 ? "<span style='background: rgb(198, 217, 255); color: rgb(32, 68, 141)'>Medium</span>" : "<span style='background: rgb(251, 240, 209); color: rgb(130, 96, 18)'>High</span>") +

                                   "</div>" +
                               "</div>" + "<span style='white-space: nowrap;font-size: 12px;'>Assigned By:Asim Khan</span>" +
                               "<div class='panel-content rounded-bottom border-faded border-left-0 border-right-0 border-bottom-0 text-muted d-flex'>" +
                                            //<span class="badge badge-info fw-400 mr-2">
                                            //    Footer badge
                                            //</span>
                                            //<span class="badge badge-pill badge-success fw-400">
                                            //    Pill badge
                                            //</span>
                                            "<a href='javascript: void(0); ' class='btn btn-sm  btn-icon btn-inline-block deletedata' title='Delete Record' data-creator=" + kanban1.creatorid + " id=" + kanban1.id + ">" +
                                           "<i class='fal fa-trash'></i></a>" +
                                            "<a href='javascript: void(0); ' class='btn btn-sm  btn-icon btn-inline-block editdata' title='Edit Record' >" +
                                           "<i class='fal fa-pencil'></i></a>" +
                                        //"<input class='js-range-slider' id=''  name='progress' />" +

                                        "</div>";
                 

                   // kanban1.userid = sta.User.ToString();
                    kanbanlist.Add(kanban1);

                }

                var task = (from tk in Datakanban
                            where tk.title1 == group1.Key.Status.ToString()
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