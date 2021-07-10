//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblHSEHazardConditions;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.HSE.Master.Planning;
//using GRC.HSE.Master.Planning.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardConditions)]
//    public class TblHSEHazardConditionsController : GRCControllerBase
//    {
//        private readonly ITblHSEHazardConditionsAppService _tblHSEHazardConditionsAppService;

//        public TblHSEHazardConditionsController(ITblHSEHazardConditionsAppService tblHSEHazardConditionsAppService)
//        {
//            _tblHSEHazardConditionsAppService = tblHSEHazardConditionsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblHSEHazardConditionsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardConditions_Create, AppPermissions.Pages_TblHSEHazardConditions_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblHSEHazardConditionForEditOutput getTblHSEHazardConditionForEditOutput;

//				if (id.HasValue){
//					getTblHSEHazardConditionForEditOutput = await _tblHSEHazardConditionsAppService.GetTblHSEHazardConditionForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblHSEHazardConditionForEditOutput = new GetTblHSEHazardConditionForEditOutput{
//						TblHSEHazardCondition = new CreateOrEditTblHSEHazardConditionDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblHSEHazardConditionViewModel()
//				{
//					TblHSEHazardCondition = getTblHSEHazardConditionForEditOutput.TblHSEHazardCondition,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblHSEHazardCondition(int id)
//        {
//			var getTblHSEHazardConditionForViewDto = await _tblHSEHazardConditionsAppService.GetTblHSEHazardConditionForView(id);

//            var model = new TblHSEHazardConditionViewModel()
//            {
//                TblHSEHazardCondition = getTblHSEHazardConditionForViewDto.TblHSEHazardCondition
//            };

//            return View(model);
//        }


//    }
//}