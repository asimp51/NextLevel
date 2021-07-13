//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.KeyResults;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.ObjectiveManagement;
//using GRC.ObjectiveManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_KeyResults)]
//    public class KeyResultsController : GRCControllerBase
//    {
//        private readonly IKeyResultsAppService _keyResultsAppService;

//        public KeyResultsController(IKeyResultsAppService keyResultsAppService)
//        {
//            _keyResultsAppService = keyResultsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new KeyResultsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       

//			 [AbpMvcAuthorize(AppPermissions.Pages_KeyResults_Create, AppPermissions.Pages_KeyResults_Edit)]
//			public async Task<PartialViewResult> CreateOrEditModal(int? id)
//			{
//				GetKeyResultForEditOutput getKeyResultForEditOutput;

//				if (id.HasValue){
//					getKeyResultForEditOutput = await _keyResultsAppService.GetKeyResultForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getKeyResultForEditOutput = new GetKeyResultForEditOutput{
//						KeyResult = new CreateOrEditKeyResultDto()
//					};
//				getKeyResultForEditOutput.KeyResult.DueDate = DateTime.Now;
//				}

//				var viewModel = new CreateOrEditKeyResultModalViewModel()
//				{
//					KeyResult = getKeyResultForEditOutput.KeyResult,
//					ObjectiveDescription = getKeyResultForEditOutput.ObjectiveDescription,
//					UserName = getKeyResultForEditOutput.UserName,
//					KeyResultObjectiveList = await _keyResultsAppService.GetAllObjectiveForTableDropdown(),
//					KeyResultUserList = await _keyResultsAppService.GetAllUserForTableDropdown(),                
//				};

//				return PartialView("_CreateOrEditModal", viewModel);
//			}
			

//        public async Task<PartialViewResult> ViewKeyResultModal(int id)
//        {
//			var getKeyResultForViewDto = await _keyResultsAppService.GetKeyResultForView(id);

//            var model = new KeyResultViewModel()
//            {
//                KeyResult = getKeyResultForViewDto.KeyResult
//                , ObjectiveDescription = getKeyResultForViewDto.ObjectiveDescription 

//                , UserName = getKeyResultForViewDto.UserName 

//            };

//            return PartialView("_ViewKeyResultModal", model);
//        }


//    }
//}