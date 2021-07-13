//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.InternalAuditPlanChecklists;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.QMS.App.InternalAudit;
//using GRC.QMS.App.InternalAudit.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlanChecklists)]
//    public class InternalAuditPlanChecklistsController : GRCControllerBase
//    {
//        private readonly IInternalAuditPlanChecklistsAppService _internalAuditPlanChecklistsAppService;

//        public InternalAuditPlanChecklistsController(IInternalAuditPlanChecklistsAppService internalAuditPlanChecklistsAppService)
//        {
//            _internalAuditPlanChecklistsAppService = internalAuditPlanChecklistsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new InternalAuditPlanChecklistsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlanChecklists_Create, AppPermissions.Pages_InternalAuditPlanChecklists_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetInternalAuditPlanChecklistForEditOutput getInternalAuditPlanChecklistForEditOutput;

//				if (id.HasValue){
//					getInternalAuditPlanChecklistForEditOutput = await _internalAuditPlanChecklistsAppService.GetInternalAuditPlanChecklistForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getInternalAuditPlanChecklistForEditOutput = new GetInternalAuditPlanChecklistForEditOutput{
//						InternalAuditPlanChecklist = new CreateOrEditInternalAuditPlanChecklistDto()
//					};
//				}

//				var viewModel = new CreateOrEditInternalAuditPlanChecklistViewModel()
//				{
//					InternalAuditPlanChecklist = getInternalAuditPlanChecklistForEditOutput.InternalAuditPlanChecklist,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewInternalAuditPlanChecklist(int id)
//        {
//			var getInternalAuditPlanChecklistForViewDto = await _internalAuditPlanChecklistsAppService.GetInternalAuditPlanChecklistForView(id);

//            var model = new InternalAuditPlanChecklistViewModel()
//            {
//                InternalAuditPlanChecklist = getInternalAuditPlanChecklistForViewDto.InternalAuditPlanChecklist
//            };

//            return View(model);
//        }


//    }
//}