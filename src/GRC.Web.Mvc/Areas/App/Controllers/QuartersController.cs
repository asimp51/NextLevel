//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.Quarters;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.ObjectiveManagement;
//using GRC.ObjectiveManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_Quarters)]
//    public class QuartersController : GRCControllerBase
//    {
//        private readonly IQuartersAppService _quartersAppService;

//        public QuartersController(IQuartersAppService quartersAppService)
//        {
//            _quartersAppService = quartersAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new QuartersViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       

//			 [AbpMvcAuthorize(AppPermissions.Pages_Quarters_Create, AppPermissions.Pages_Quarters_Edit)]
//			public async Task<PartialViewResult> CreateOrEditModal(int? id)
//			{
//				GetQuarterForEditOutput getQuarterForEditOutput;

//				if (id.HasValue){
//					getQuarterForEditOutput = await _quartersAppService.GetQuarterForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getQuarterForEditOutput = new GetQuarterForEditOutput{
//						Quarter = new CreateOrEditQuarterDto()
//					};
//				}

//				var viewModel = new CreateOrEditQuarterModalViewModel()
//				{
//					Quarter = getQuarterForEditOutput.Quarter,                
//				};

//				return PartialView("_CreateOrEditModal", viewModel);
//			}
			

//        public async Task<PartialViewResult> ViewQuarterModal(int id)
//        {
//			var getQuarterForViewDto = await _quartersAppService.GetQuarterForView(id);

//            var model = new QuarterViewModel()
//            {
//                Quarter = getQuarterForViewDto.Quarter
//            };

//            return PartialView("_ViewQuarterModal", model);
//        }


//    }
//}