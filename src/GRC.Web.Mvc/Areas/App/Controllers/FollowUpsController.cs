//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.FollowUps;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.ObjectiveManagement;
//using GRC.ObjectiveManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_FollowUps)]
//    public class FollowUpsController : GRCControllerBase
//    {
//        private readonly IFollowUpsAppService _followUpsAppService;

//        public FollowUpsController(IFollowUpsAppService followUpsAppService)
//        {
//            _followUpsAppService = followUpsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new FollowUpsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_FollowUps_Create, AppPermissions.Pages_FollowUps_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetFollowUpForEditOutput getFollowUpForEditOutput;

//				if (id.HasValue){
//					getFollowUpForEditOutput = await _followUpsAppService.GetFollowUpForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getFollowUpForEditOutput = new GetFollowUpForEditOutput{
//						FollowUp = new CreateOrEditFollowUpDto()
//					};
//				getFollowUpForEditOutput.FollowUp.NextFollowUpDate = DateTime.Now;
//				}

//				var viewModel = new CreateOrEditFollowUpViewModel()
//				{
//					FollowUp = getFollowUpForEditOutput.FollowUp,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewFollowUp(int id)
//        {
//			var getFollowUpForViewDto = await _followUpsAppService.GetFollowUpForView(id);

//            var model = new FollowUpViewModel()
//            {
//                FollowUp = getFollowUpForViewDto.FollowUp
//            };

//            return View(model);
//        }


//    }
//}