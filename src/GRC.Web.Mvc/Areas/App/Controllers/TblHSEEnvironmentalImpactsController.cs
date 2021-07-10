//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblHSEEnvironmentalImpacts;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.HSE.Master.Planning;
//using GRC.HSE.Master.Planning.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEnvironmentalImpacts)]
//    public class TblHSEEnvironmentalImpactsController : GRCControllerBase
//    {
//        private readonly ITblHSEEnvironmentalImpactsAppService _tblHSEEnvironmentalImpactsAppService;

//        public TblHSEEnvironmentalImpactsController(ITblHSEEnvironmentalImpactsAppService tblHSEEnvironmentalImpactsAppService)
//        {
//            _tblHSEEnvironmentalImpactsAppService = tblHSEEnvironmentalImpactsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblHSEEnvironmentalImpactsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEnvironmentalImpacts_Create, AppPermissions.Pages_TblHSEEnvironmentalImpacts_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblHSEEnvironmentalImpactForEditOutput getTblHSEEnvironmentalImpactForEditOutput;

//				if (id.HasValue){
//					getTblHSEEnvironmentalImpactForEditOutput = await _tblHSEEnvironmentalImpactsAppService.GetTblHSEEnvironmentalImpactForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblHSEEnvironmentalImpactForEditOutput = new GetTblHSEEnvironmentalImpactForEditOutput{
//						TblHSEEnvironmentalImpact = new CreateOrEditTblHSEEnvironmentalImpactDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblHSEEnvironmentalImpactViewModel()
//				{
//					TblHSEEnvironmentalImpact = getTblHSEEnvironmentalImpactForEditOutput.TblHSEEnvironmentalImpact,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblHSEEnvironmentalImpact(int id)
//        {
//			var getTblHSEEnvironmentalImpactForViewDto = await _tblHSEEnvironmentalImpactsAppService.GetTblHSEEnvironmentalImpactForView(id);

//            var model = new TblHSEEnvironmentalImpactViewModel()
//            {
//                TblHSEEnvironmentalImpact = getTblHSEEnvironmentalImpactForViewDto.TblHSEEnvironmentalImpact
//            };

//            return View(model);
//        }


//    }
//}