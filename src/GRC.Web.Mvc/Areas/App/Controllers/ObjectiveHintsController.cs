//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.ObjectiveHints;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.ObjectiveManagement;
//using GRC.ObjectiveManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_ObjectiveHints)]
//    public class ObjectiveHintsController : GRCControllerBase
//    {
//        private readonly IObjectiveHintsAppService _objectiveHintsAppService;

//        public ObjectiveHintsController(IObjectiveHintsAppService objectiveHintsAppService)
//        {
//            _objectiveHintsAppService = objectiveHintsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new ObjectiveHintsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       

//			 [AbpMvcAuthorize(AppPermissions.Pages_ObjectiveHints_Create, AppPermissions.Pages_ObjectiveHints_Edit)]
//			public async Task<PartialViewResult> CreateOrEditModal(int? id)
//			{
//				GetObjectiveHintForEditOutput getObjectiveHintForEditOutput;

//				if (id.HasValue){
//					getObjectiveHintForEditOutput = await _objectiveHintsAppService.GetObjectiveHintForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getObjectiveHintForEditOutput = new GetObjectiveHintForEditOutput{
//						ObjectiveHint = new CreateOrEditObjectiveHintDto()
//					};
//				}

//				var viewModel = new CreateOrEditObjectiveHintModalViewModel()
//				{
//					ObjectiveHint = getObjectiveHintForEditOutput.ObjectiveHint,                
//				};

//				return PartialView("_CreateOrEditModal", viewModel);
//			}
			

//        public async Task<PartialViewResult> ViewObjectiveHintModal(int id)
//        {
//			var getObjectiveHintForViewDto = await _objectiveHintsAppService.GetObjectiveHintForView(id);

//            var model = new ObjectiveHintViewModel()
//            {
//                ObjectiveHint = getObjectiveHintForViewDto.ObjectiveHint
//            };

//            return PartialView("_ViewObjectiveHintModal", model);
//        }


//    }
//}