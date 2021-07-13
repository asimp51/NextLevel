//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TaskAssignees;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.MRM;
//using GRC.MRM.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_TaskAssignees)]
//    public class TaskAssigneesController : GRCControllerBase
//    {
//        private readonly ITaskAssigneesAppService _taskAssigneesAppService;

//        public TaskAssigneesController(ITaskAssigneesAppService taskAssigneesAppService)
//        {
//            _taskAssigneesAppService = taskAssigneesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TaskAssigneesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       

//			 [AbpMvcAuthorize(AppPermissions.Pages_TaskAssignees_Create, AppPermissions.Pages_TaskAssignees_Edit)]
//			public async Task<PartialViewResult> CreateOrEditModal(int? id)
//			{
//				GetTaskAssigneeForEditOutput getTaskAssigneeForEditOutput;

//				if (id.HasValue){
//					getTaskAssigneeForEditOutput = await _taskAssigneesAppService.GetTaskAssigneeForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTaskAssigneeForEditOutput = new GetTaskAssigneeForEditOutput{
//						TaskAssignee = new CreateOrEditTaskAssigneeDto()
//					};
//				}

//				var viewModel = new CreateOrEditTaskAssigneeModalViewModel()
//				{
//					TaskAssignee = getTaskAssigneeForEditOutput.TaskAssignee,
//					UserName = getTaskAssigneeForEditOutput.UserName,
//					AgendaTaskTaskTitle = getTaskAssigneeForEditOutput.AgendaTaskTaskTitle,
//					TaskAssigneeUserList = await _taskAssigneesAppService.GetAllUserForTableDropdown(),
//					TaskAssigneeAgendaTaskList = await _taskAssigneesAppService.GetAllAgendaTaskForTableDropdown(),                
//				};

//				return PartialView("_CreateOrEditModal", viewModel);
//			}
			

//        public async Task<PartialViewResult> ViewTaskAssigneeModal(int id)
//        {
//			var getTaskAssigneeForViewDto = await _taskAssigneesAppService.GetTaskAssigneeForView(id);

//            var model = new TaskAssigneeViewModel()
//            {
//                TaskAssignee = getTaskAssigneeForViewDto.TaskAssignee
//                , UserName = getTaskAssigneeForViewDto.UserName 

//                , AgendaTaskTaskTitle = getTaskAssigneeForViewDto.AgendaTaskTaskTitle 

//            };

//            return PartialView("_ViewTaskAssigneeModal", model);
//        }


//    }
//}