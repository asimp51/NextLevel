//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblQMSAuditCriterias;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.QMS.Master.Audit;
//using GRC.QMS.Master.Audit.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_Administration_TblQMSAuditCriterias)]
//    public class TblQMSAuditCriteriasController : GRCControllerBase
//    {
//        private readonly ITblQMSAuditCriteriasAppService _tblQMSAuditCriteriasAppService;

//        public TblQMSAuditCriteriasController(ITblQMSAuditCriteriasAppService tblQMSAuditCriteriasAppService)
//        {
//            _tblQMSAuditCriteriasAppService = tblQMSAuditCriteriasAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblQMSAuditCriteriasViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_Administration_TblQMSAuditCriterias_Create, AppPermissions.Pages_Administration_TblQMSAuditCriterias_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblQMSAuditCriteriaForEditOutput getTblQMSAuditCriteriaForEditOutput;

//				if (id.HasValue){
//					getTblQMSAuditCriteriaForEditOutput = await _tblQMSAuditCriteriasAppService.GetTblQMSAuditCriteriaForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblQMSAuditCriteriaForEditOutput = new GetTblQMSAuditCriteriaForEditOutput{
//						TblQMSAuditCriteria = new CreateOrEditTblQMSAuditCriteriaDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblQMSAuditCriteriaViewModel()
//				{
//					TblQMSAuditCriteria = getTblQMSAuditCriteriaForEditOutput.TblQMSAuditCriteria,
//					LTAuditTypeAuditTypeName = getTblQMSAuditCriteriaForEditOutput.LTAuditTypeAuditTypeName,
//					TblQMSAuditCriteriaLTAuditTypeList = await _tblQMSAuditCriteriasAppService.GetAllLTAuditTypeForTableDropdown(),                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblQMSAuditCriteria(int id)
//        {
//			var getTblQMSAuditCriteriaForViewDto = await _tblQMSAuditCriteriasAppService.GetTblQMSAuditCriteriaForView(id);

//            var model = new TblQMSAuditCriteriaViewModel()
//            {
//                TblQMSAuditCriteria = getTblQMSAuditCriteriaForViewDto.TblQMSAuditCriteria
//                , LTAuditTypeAuditTypeName = getTblQMSAuditCriteriaForViewDto.LTAuditTypeAuditTypeName 

//            };

//            return View(model);
//        }


//    }
//}