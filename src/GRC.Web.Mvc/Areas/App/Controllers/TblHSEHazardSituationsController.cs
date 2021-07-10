//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblHSEHazardSituations;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.HSE.Master.Planning;
//using GRC.HSE.Master.Planning.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardSituations)]
//    public class TblHSEHazardSituationsController : GRCControllerBase
//    {
//        private readonly ITblHSEHazardSituationsAppService _tblHSEHazardSituationsAppService;

//        public TblHSEHazardSituationsController(ITblHSEHazardSituationsAppService tblHSEHazardSituationsAppService)
//        {
//            _tblHSEHazardSituationsAppService = tblHSEHazardSituationsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblHSEHazardSituationsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardSituations_Create, AppPermissions.Pages_TblHSEHazardSituations_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblHSEHazardSituationForEditOutput getTblHSEHazardSituationForEditOutput;

//				if (id.HasValue){
//					getTblHSEHazardSituationForEditOutput = await _tblHSEHazardSituationsAppService.GetTblHSEHazardSituationForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblHSEHazardSituationForEditOutput = new GetTblHSEHazardSituationForEditOutput{
//						TblHSEHazardSituation = new CreateOrEditTblHSEHazardSituationDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblHSEHazardSituationViewModel()
//				{
//					TblHSEHazardSituation = getTblHSEHazardSituationForEditOutput.TblHSEHazardSituation,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblHSEHazardSituation(int id)
//        {
//			var getTblHSEHazardSituationForViewDto = await _tblHSEHazardSituationsAppService.GetTblHSEHazardSituationForView(id);

//            var model = new TblHSEHazardSituationViewModel()
//            {
//                TblHSEHazardSituation = getTblHSEHazardSituationForViewDto.TblHSEHazardSituation
//            };

//            return View(model);
//        }


//    }
//}