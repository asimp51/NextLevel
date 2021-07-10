//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblHSEWaterWasteUnits;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.HSE.Master.WasteManagement;
//using GRC.HSE.Master.WasteManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEWaterWasteUnits)]
//    public class TblHSEWaterWasteUnitsController : GRCControllerBase
//    {
//        private readonly ITblHSEWaterWasteUnitsAppService _tblHSEWaterWasteUnitsAppService;

//        public TblHSEWaterWasteUnitsController(ITblHSEWaterWasteUnitsAppService tblHSEWaterWasteUnitsAppService)
//        {
//            _tblHSEWaterWasteUnitsAppService = tblHSEWaterWasteUnitsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblHSEWaterWasteUnitsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_TblHSEWaterWasteUnits_Create, AppPermissions.Pages_TblHSEWaterWasteUnits_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblHSEWaterWasteUnitForEditOutput getTblHSEWaterWasteUnitForEditOutput;

//				if (id.HasValue){
//					getTblHSEWaterWasteUnitForEditOutput = await _tblHSEWaterWasteUnitsAppService.GetTblHSEWaterWasteUnitForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblHSEWaterWasteUnitForEditOutput = new GetTblHSEWaterWasteUnitForEditOutput{
//						TblHSEWaterWasteUnit = new CreateOrEditTblHSEWaterWasteUnitDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblHSEWaterWasteUnitViewModel()
//				{
//					TblHSEWaterWasteUnit = getTblHSEWaterWasteUnitForEditOutput.TblHSEWaterWasteUnit,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblHSEWaterWasteUnit(int id)
//        {
//			var getTblHSEWaterWasteUnitForViewDto = await _tblHSEWaterWasteUnitsAppService.GetTblHSEWaterWasteUnitForView(id);

//            var model = new TblHSEWaterWasteUnitViewModel()
//            {
//                TblHSEWaterWasteUnit = getTblHSEWaterWasteUnitForViewDto.TblHSEWaterWasteUnit
//            };

//            return View(model);
//        }


//    }
//}