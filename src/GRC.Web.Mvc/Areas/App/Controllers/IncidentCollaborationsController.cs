//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.IncidentCollaborations;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.Inspection;
//using GRC.Inspection.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_IncidentCollaborations)]
//    public class IncidentCollaborationsController : GRCControllerBase
//    {
//        private readonly IIncidentCollaborationsAppService _incidentCollaborationsAppService;

//        public IncidentCollaborationsController(IIncidentCollaborationsAppService incidentCollaborationsAppService)
//        {
//            _incidentCollaborationsAppService = incidentCollaborationsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new IncidentCollaborationsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       

//			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentCollaborations_Create, AppPermissions.Pages_IncidentCollaborations_Edit)]
//			public async Task<PartialViewResult> CreateOrEditModal(int? id)
//			{
//				GetIncidentCollaborationForEditOutput getIncidentCollaborationForEditOutput;

//				if (id.HasValue){
//					getIncidentCollaborationForEditOutput = await _incidentCollaborationsAppService.GetIncidentCollaborationForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getIncidentCollaborationForEditOutput = new GetIncidentCollaborationForEditOutput{
//						IncidentCollaboration = new CreateOrEditIncidentCollaborationDto()
//					};
//				}

//				var viewModel = new CreateOrEditIncidentCollaborationModalViewModel()
//				{
//					IncidentCollaboration = getIncidentCollaborationForEditOutput.IncidentCollaboration,
//					IncidentIncidentName = getIncidentCollaborationForEditOutput.IncidentIncidentName,
//					UserName = getIncidentCollaborationForEditOutput.UserName,                
//				};

//				return PartialView("_CreateOrEditModal", viewModel);
//			}
			

//        public async Task<PartialViewResult> ViewIncidentCollaborationModal(int id)
//        {
//			var getIncidentCollaborationForViewDto = await _incidentCollaborationsAppService.GetIncidentCollaborationForView(id);

//            var model = new IncidentCollaborationViewModel()
//            {
//                IncidentCollaboration = getIncidentCollaborationForViewDto.IncidentCollaboration
//                , IncidentIncidentName = getIncidentCollaborationForViewDto.IncidentIncidentName 

//                , UserName = getIncidentCollaborationForViewDto.UserName 

//            };

//            return PartialView("_ViewIncidentCollaborationModal", model);
//        }

//        [AbpMvcAuthorize(AppPermissions.Pages_IncidentCollaborations_Create, AppPermissions.Pages_IncidentCollaborations_Edit)]
//        public PartialViewResult IncidentLookupTableModal(int? id, string displayName)
//        {
//            var viewModel = new IncidentCollaborationIncidentLookupTableViewModel()
//            {
//                Id = id,
//                DisplayName = displayName,
//                FilterText = ""
//            };

//            return PartialView("_IncidentCollaborationIncidentLookupTableModal", viewModel);
//        }
//        [AbpMvcAuthorize(AppPermissions.Pages_IncidentCollaborations_Create, AppPermissions.Pages_IncidentCollaborations_Edit)]
//        public PartialViewResult UserLookupTableModal(long? id, string displayName)
//        {
//            var viewModel = new IncidentCollaborationUserLookupTableViewModel()
//            {
//                Id = id,
//                DisplayName = displayName,
//                FilterText = ""
//            };

//            return PartialView("_IncidentCollaborationUserLookupTableModal", viewModel);
//        }

//    }
//}