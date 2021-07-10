//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblHSEHealthRisks;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.HSE.Master.Planning;
//using GRC.HSE.Master.Planning.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEHealthRisks)]
//    public class TblHSEHealthRisksController : GRCControllerBase
//    {
//        private readonly ITblHSEHealthRisksAppService _tblHSEHealthRisksAppService;

//        public TblHSEHealthRisksController(ITblHSEHealthRisksAppService tblHSEHealthRisksAppService)
//        {
//            _tblHSEHealthRisksAppService = tblHSEHealthRisksAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblHSEHealthRisksViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_TblHSEHealthRisks_Create, AppPermissions.Pages_TblHSEHealthRisks_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblHSEHealthRiskForEditOutput getTblHSEHealthRiskForEditOutput;

//				if (id.HasValue){
//					getTblHSEHealthRiskForEditOutput = await _tblHSEHealthRisksAppService.GetTblHSEHealthRiskForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblHSEHealthRiskForEditOutput = new GetTblHSEHealthRiskForEditOutput{
//						TblHSEHealthRisk = new CreateOrEditTblHSEHealthRiskDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblHSEHealthRiskViewModel()
//				{
//					TblHSEHealthRisk = getTblHSEHealthRiskForEditOutput.TblHSEHealthRisk,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblHSEHealthRisk(int id)
//        {
//			var getTblHSEHealthRiskForViewDto = await _tblHSEHealthRisksAppService.GetTblHSEHealthRiskForView(id);

//            var model = new TblHSEHealthRiskViewModel()
//            {
//                TblHSEHealthRisk = getTblHSEHealthRiskForViewDto.TblHSEHealthRisk
//            };

//            return View(model);
//        }


//    }
//}