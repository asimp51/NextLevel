//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.ActionPlanResposibilities;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.ObjectiveManagement;
//using GRC.ObjectiveManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_ActionPlanResposibilities)]
//    public class ActionPlanResposibilitiesController : GRCControllerBase
//    {
//        private readonly IActionPlanResposibilitiesAppService _actionPlanResposibilitiesAppService;

//        public ActionPlanResposibilitiesController(IActionPlanResposibilitiesAppService actionPlanResposibilitiesAppService)
//        {
//            _actionPlanResposibilitiesAppService = actionPlanResposibilitiesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new ActionPlanResposibilitiesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       

//			 [AbpMvcAuthorize(AppPermissions.Pages_ActionPlanResposibilities_Create, AppPermissions.Pages_ActionPlanResposibilities_Edit)]
//			public async Task<PartialViewResult> CreateOrEditModal(int? id)
//			{
//				GetActionPlanResposibilityForEditOutput getActionPlanResposibilityForEditOutput;

//				if (id.HasValue){
//					getActionPlanResposibilityForEditOutput = await _actionPlanResposibilitiesAppService.GetActionPlanResposibilityForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getActionPlanResposibilityForEditOutput = new GetActionPlanResposibilityForEditOutput{
//						ActionPlanResposibility = new CreateOrEditActionPlanResposibilityDto()
//					};
//				}

//				var viewModel = new CreateOrEditActionPlanResposibilityModalViewModel()
//				{
//					ActionPlanResposibility = getActionPlanResposibilityForEditOutput.ActionPlanResposibility,                
//				};

//				return PartialView("_CreateOrEditModal", viewModel);
//			}
			

//        public async Task<PartialViewResult> ViewActionPlanResposibilityModal(int id)
//        {
//			var getActionPlanResposibilityForViewDto = await _actionPlanResposibilitiesAppService.GetActionPlanResposibilityForView(id);

//            var model = new ActionPlanResposibilityViewModel()
//            {
//                ActionPlanResposibility = getActionPlanResposibilityForViewDto.ActionPlanResposibility
//            };

//            return PartialView("_ViewActionPlanResposibilityModal", model);
//        }


//    }
//}