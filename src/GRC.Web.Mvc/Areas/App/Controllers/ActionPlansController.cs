//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.ActionPlans;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.ObjectiveManagement;
//using GRC.ObjectiveManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_ActionPlans)]
//    public class ActionPlansController : GRCControllerBase
//    {
//        private readonly IActionPlansAppService _actionPlansAppService;

//        public ActionPlansController(IActionPlansAppService actionPlansAppService)
//        {
//            _actionPlansAppService = actionPlansAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new ActionPlansViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_ActionPlans_Create, AppPermissions.Pages_ActionPlans_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetActionPlanForEditOutput getActionPlanForEditOutput;

//				if (id.HasValue){
//					getActionPlanForEditOutput = await _actionPlansAppService.GetActionPlanForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getActionPlanForEditOutput = new GetActionPlanForEditOutput{
//						ActionPlan = new CreateOrEditActionPlanDto()
//					};
//				getActionPlanForEditOutput.ActionPlan.TargetDate = DateTime.Now;
//				}

//				var viewModel = new CreateOrEditActionPlanViewModel()
//				{
//					ActionPlan = getActionPlanForEditOutput.ActionPlan,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewActionPlan(int id)
//        {
//			var getActionPlanForViewDto = await _actionPlansAppService.GetActionPlanForView(id);

//            var model = new ActionPlanViewModel()
//            {
//                ActionPlan = getActionPlanForViewDto.ActionPlan
//            };

//            return View(model);
//        }


//    }
//}