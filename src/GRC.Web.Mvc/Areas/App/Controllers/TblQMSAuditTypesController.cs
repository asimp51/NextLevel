//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblQMSAuditTypes;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.QMS.Master.Audit;
//using GRC.QMS.Master.Audit.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_Administration_TblQMSAuditTypes)]
//    public class TblQMSAuditTypesController : GRCControllerBase
//    {
//        private readonly ITblQMSAuditTypesAppService _tblQMSAuditTypesAppService;

//        public TblQMSAuditTypesController(ITblQMSAuditTypesAppService tblQMSAuditTypesAppService)
//        {
//            _tblQMSAuditTypesAppService = tblQMSAuditTypesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblQMSAuditTypesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_Administration_TblQMSAuditTypes_Create, AppPermissions.Pages_Administration_TblQMSAuditTypes_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblQMSAuditTypeForEditOutput getTblQMSAuditTypeForEditOutput;

//				if (id.HasValue){
//					getTblQMSAuditTypeForEditOutput = await _tblQMSAuditTypesAppService.GetTblQMSAuditTypeForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblQMSAuditTypeForEditOutput = new GetTblQMSAuditTypeForEditOutput{
//						TblQMSAuditType = new CreateOrEditTblQMSAuditTypeDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblQMSAuditTypeViewModel()
//				{
//					TblQMSAuditType = getTblQMSAuditTypeForEditOutput.TblQMSAuditType,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblQMSAuditType(int id)
//        {
//			var getTblQMSAuditTypeForViewDto = await _tblQMSAuditTypesAppService.GetTblQMSAuditTypeForView(id);

//            var model = new TblQMSAuditTypeViewModel()
//            {
//                TblQMSAuditType = getTblQMSAuditTypeForViewDto.TblQMSAuditType
//            };

//            return View(model);
//        }


//    }
//}