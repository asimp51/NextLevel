//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.ObjectiveResponsibilities;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.ObjectiveManagement;
//using GRC.ObjectiveManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_ObjectiveResponsibilities)]
//    public class ObjectiveResponsibilitiesController : GRCControllerBase
//    {
//        private readonly IObjectiveResponsibilitiesAppService _objectiveResponsibilitiesAppService;

//        public ObjectiveResponsibilitiesController(IObjectiveResponsibilitiesAppService objectiveResponsibilitiesAppService)
//        {
//            _objectiveResponsibilitiesAppService = objectiveResponsibilitiesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new ObjectiveResponsibilitiesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_ObjectiveResponsibilities_Create, AppPermissions.Pages_ObjectiveResponsibilities_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetObjectiveResponsibilityForEditOutput getObjectiveResponsibilityForEditOutput;

//				if (id.HasValue){
//					getObjectiveResponsibilityForEditOutput = await _objectiveResponsibilitiesAppService.GetObjectiveResponsibilityForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getObjectiveResponsibilityForEditOutput = new GetObjectiveResponsibilityForEditOutput{
//						ObjectiveResponsibility = new CreateOrEditObjectiveResponsibilityDto()
//					};
//				}

//				var viewModel = new CreateOrEditObjectiveResponsibilityViewModel()
//				{
//					ObjectiveResponsibility = getObjectiveResponsibilityForEditOutput.ObjectiveResponsibility,
//					ObjectiveDescription = getObjectiveResponsibilityForEditOutput.ObjectiveDescription,
//					UserName = getObjectiveResponsibilityForEditOutput.UserName,
//					ObjectiveResponsibilityObjectiveList = await _objectiveResponsibilitiesAppService.GetAllObjectiveForTableDropdown(),                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewObjectiveResponsibility(int id)
//        {
//			var getObjectiveResponsibilityForViewDto = await _objectiveResponsibilitiesAppService.GetObjectiveResponsibilityForView(id);

//            var model = new ObjectiveResponsibilityViewModel()
//            {
//                ObjectiveResponsibility = getObjectiveResponsibilityForViewDto.ObjectiveResponsibility
//                , ObjectiveDescription = getObjectiveResponsibilityForViewDto.ObjectiveDescription 

//                , UserName = getObjectiveResponsibilityForViewDto.UserName 

//            };

//            return View(model);
//        }

//        [AbpMvcAuthorize(AppPermissions.Pages_ObjectiveResponsibilities_Create, AppPermissions.Pages_ObjectiveResponsibilities_Edit)]
//        public PartialViewResult UserLookupTableModal(long? id, string displayName)
//        {
//            var viewModel = new ObjectiveResponsibilityUserLookupTableViewModel()
//            {
//                Id = id,
//                DisplayName = displayName,
//                FilterText = ""
//            };

//            return PartialView("_ObjectiveResponsibilityUserLookupTableModal", viewModel);
//        }

//    }
//}