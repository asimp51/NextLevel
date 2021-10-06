using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AgendaTasks;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Linq;
using GRC.Authorization.Users;
using GRC.MultiTenancy;
using Abp.Runtime.Session;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AgendaTasks)]
    public class AgendaTasksController : GRCControllerBase
    {
        private readonly IAgendaTasksAppService _agendaTasksAppService;
        private readonly IHostEnvironment _env;
        private readonly UserManager _userManager;
        private readonly TenantManager _tenantManager;
        public AgendaTasksController(TenantManager tenantManager,UserManager userManager,IHostEnvironment env,IAgendaTasksAppService agendaTasksAppService)
        {
            _agendaTasksAppService = agendaTasksAppService;
            _env = env;
            _userManager = userManager;
            _tenantManager = tenantManager;
        }

        public ActionResult Index()
        {
            var model = new AgendaTasksViewModel
			{
				//FilterText = ""
			};

            return View(model);
        }

        [HttpPost]
    //    [AbpAllowAnonymous]
        public async Task<ActionResult> GetTasks()
        {
         	var TaskStatusList= new List<TaskStatuses>
	{
		new TaskStatuses { Id = 1,  StatusName= "New" },
		new TaskStatuses { Id = 2, StatusName = "In Progress" },
		new TaskStatuses { Id = 3, StatusName = "On Hold" },
		new TaskStatuses { Id = 4, StatusName = "Completed" },
		

	};
            var viewModel = from at in TaskStatusList
                            join tl in await _agendaTasksAppService.GetTasks() on at.Id equals tl.TaskStatus into gj
                            from subpet in gj.DefaultIfEmpty()
                            select new { Title = subpet?.TaskTitle ?? string.Empty, TaskStatus = subpet?.TaskStatus ?? null,User =subpet?.AssignedTo ?? null,StatusName=at?.StatusName ?? string.Empty, Id= at?.Id ?? null };
            var data = viewModel.GroupBy(x => new { x.StatusName, x.Id });
            var Datakanban = new List<TaskKanban>();

            foreach (var group in data)
            {
                var kanban = new TaskKanban();
                var kanbanlist = new List<TaskKanban>();

                kanban.id = group.Key.Id.ToString();
                kanban.title = group.Key.StatusName;
                kanban.@class = (group.Key.StatusName == "New" ? "light-primary" : group.Key.StatusName=="In Progress" ? "light-danger" : group.Key.StatusName == "On Hold" ? "light-dark" : "light-success");
                foreach (var sta in group)
                {
                    if (sta.Title != "")
                    {
                        var kanban1 = new TaskKanban();
                        kanban1.id = sta.Id.ToString();
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + sta.User;
                        if(AbpSession.UserId== sta.User)
                        {
                            kanban1.title = "<div class='d-flex align-items-center'>" +
                                       "<div class='symbol symbol-success mr-3'>" +
                                           "<img alt='Pic' src='" + profilePicture + "' />" +
                                      " </div>" +
                                      " <div class='d-flex flex-column align-items-start'>" +
                                           "<span class='text-dark-50 font-weight-bold mb-1' >" + sta.Title + "</span>" +
                                       //   "<span class='label label-inline label-light-primary font-weight-bold'>"+ sta.Title+ "</span>"+
                                       "</div>" +
                                   "</div>";
                        }
                        else
                        {
                            kanban1.title = "<div class='d-flex align-items-center'>" +
                                       "<div class='symbol symbol-success mr-3'>" +
                                           "<img alt='Pic' src='" + profilePicture + "' />" +
                                      " </div>" +
                                      " <div class='d-flex flex-column align-items-start'>" +
                                           "<span class='text-dark-50 font-weight-bold mb-1 text-blur' >" + Encoding.UTF8.GetBytes(sta.Title) + "</span>" +
                                       //   "<span class='label label-inline label-light-primary font-weight-bold'>"+ sta.Title+ "</span>"+
                                       "</div>" +
                                   "</div>";
                        }
                       
                        kanban1.UserId = sta.User.ToString();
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



        [AbpMvcAuthorize(AppPermissions.Pages_AgendaTasks_Create, AppPermissions.Pages_AgendaTasks_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id,int? MasterRecordId ,int? ModuleId)
			{
				GetAgendaTaskForEditOutput getAgendaTaskForEditOutput;

				if (id.HasValue){
					getAgendaTaskForEditOutput = await _agendaTasksAppService.GetAgendaTaskForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getAgendaTaskForEditOutput = new GetAgendaTaskForEditOutput{
						AgendaTask = new CreateOrEditAgendaTaskDto()
					};
				//getAgendaTaskForEditOutput.AgendaTask.TargetDate = DateTime.Now;
				}

            var viewModel = new CreateOrEditAgendaTaskModalViewModel()
            {
                ModuleId = ModuleId,
                MasterRecordId = MasterRecordId,
                    AgendaTask = getAgendaTaskForEditOutput.AgendaTask,
					UserName = getAgendaTaskForEditOutput.UserName,
					AgendaTaskUserList = await _agendaTasksAppService.GetAllUserForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}


       

        [HttpPost]
        public async Task<PartialViewResult> AddTasks(List<CreateOrEditAgendaTaskDto> summaryItems)
        {
            List<CreateOrEditAgendaTaskDto> TaskItem = new List<CreateOrEditAgendaTaskDto>();

            if (summaryItems != null)
            {


                foreach (var items in summaryItems)
                {

                    ///////////////////   Non AjaxBased      /////////////////
                    //var uniqueFileName = GetUniqueFileName(items.FileUpload.FileName);
                    //var dir = Path.Combine(_env.ContentRootPath, "Images");
                    //if (!Directory.Exists(dir))
                    //{
                    //    Directory.CreateDirectory(dir);
                    //}
                    //var filePath = Path.Combine(dir, uniqueFileName);
                    //await items.FileUpload.CopyToAsync(new FileStream(filePath, FileMode.Create));

                    ////////////////////// AjaxBased ///////////////////////////////
                    var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;
                    var AssignedTo = _userManager.FindByIdAsync(items.AssignedTo.ToString()).Result.FullName;

                    string tenant = "Think ISO";

                    if (AbpSession.TenantId != null)
                    {
                        tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
                    }
                  
                    string filePath=string.Empty;
                    string DirPath = "/Clients/" + tenant + "/" + Username + "/Files";
                    string DirPathWithFileName = string.Empty;
                    string fileName =string.Empty;
                    string fileExt= string.Empty;

                    if (Request.Form.Files.Count > 0 && items.IsFile!=0)
                    {
                        var file = Request.Form.Files.First();
                        var uniqueFileName = GetUniqueFileName(file.FileName);
                        DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
                        var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\" + Username, "Files");
                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }
                         filePath = Path.Combine(dir, uniqueFileName);
                        fileName = Path.GetFileName(file.FileName);
                        fileExt = Path.GetExtension(file.FileName);
                        await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
                      //  SaveImagePathToDb(input.Description, filePath);
                    }


                    var Task = new CreateOrEditAgendaTaskDto();
                    Task.Id = items.Id;
                    Task.MasterRecordId = items.MasterRecordId;
                    Task.ModuleId = items.ModuleId;
                    Task.TaskTitle = items.TaskTitle;
                    Task.TaskDetail = items.TaskDetail;
                    Task.TargetDate = items.TargetDate;
                    Task.TargetDateString = items.TargetDate.ToString("dd/MM/yyyy");
                    Task.AssignedTo = items.AssignedTo;
                    Task.AssignedToName= AssignedTo;
                    Task.TaskPriority = items.TaskPriority;
                    Task.TaskStatus = items.TaskStatus;
                    Task.TaskPriorityName = items.TaskPriority == 1 ? "Low" : items.TaskPriority == 2  ? "Medium":"High" ;
                    Task.TaskStatusName = items.TaskStatus == 1 ? "New" : items.TaskStatus == 2 ? "In Progress" : "Done";
                    Task.FilePath = DirPathWithFileName=="" ? items.FilePath :DirPathWithFileName;
                    Task.IsFile = DirPathWithFileName == "" ? 0 : 0;
                    Task.FileExt = fileExt == "" ? items.FileExt : fileExt;
                    Task.FileName = fileName == "" ? items.FileName : fileName;
                    Task.Progress = items.Progress;
                    TaskItem.Add(Task);
                }



            }
            return PartialView("_AgendaTask", TaskItem);
        }

        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }
        public async Task<PartialViewResult> ViewAgendaTaskModal(int id)
        {
			var getAgendaTaskForViewDto = await _agendaTasksAppService.GetAgendaTaskForView(id);

            var model = new AgendaTaskViewModel()
            {
                AgendaTask = getAgendaTaskForViewDto.AgendaTask
                , UserName = getAgendaTaskForViewDto.UserName 

            };

            return PartialView("_ViewAgendaTaskModal", model);
        }


    }
}