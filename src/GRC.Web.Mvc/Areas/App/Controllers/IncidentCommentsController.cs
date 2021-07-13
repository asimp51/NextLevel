//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.IncidentComments;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.Inspection;
//using GRC.Inspection.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_IncidentComments)]
//    public class IncidentCommentsController : GRCControllerBase
//    {
//        private readonly IIncidentCommentsAppService _incidentCommentsAppService;

//        public IncidentCommentsController(IIncidentCommentsAppService incidentCommentsAppService)
//        {
//            _incidentCommentsAppService = incidentCommentsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new IncidentCommentsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_IncidentComments_Create, AppPermissions.Pages_IncidentComments_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetIncidentCommentForEditOutput getIncidentCommentForEditOutput;

//				if (id.HasValue){
//					getIncidentCommentForEditOutput = await _incidentCommentsAppService.GetIncidentCommentForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getIncidentCommentForEditOutput = new GetIncidentCommentForEditOutput{
//						IncidentComment = new CreateOrEditIncidentCommentDto()
//					};
//				}

//				var viewModel = new CreateOrEditIncidentCommentViewModel()
//				{
//					IncidentComment = getIncidentCommentForEditOutput.IncidentComment,
//					IncidentIncidentName = getIncidentCommentForEditOutput.IncidentIncidentName,
//					IncidentCommentIncidentList = await _incidentCommentsAppService.GetAllIncidentForTableDropdown(),                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewIncidentComment(int id)
//        {
//			var getIncidentCommentForViewDto = await _incidentCommentsAppService.GetIncidentCommentForView(id);

//            var model = new IncidentCommentViewModel()
//            {
//                IncidentComment = getIncidentCommentForViewDto.IncidentComment
//                , IncidentIncidentName = getIncidentCommentForViewDto.IncidentIncidentName 

//            };

//            return View(model);
//        }


//    }
//}