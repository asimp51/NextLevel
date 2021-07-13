//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.MeetingAttendees;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.MRM;
//using GRC.MRM.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_MeetingAttendees)]
//    public class MeetingAttendeesController : GRCControllerBase
//    {
//        private readonly IMeetingAttendeesAppService _meetingAttendeesAppService;

//        public MeetingAttendeesController(IMeetingAttendeesAppService meetingAttendeesAppService)
//        {
//            _meetingAttendeesAppService = meetingAttendeesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new MeetingAttendeesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_MeetingAttendees_Create, AppPermissions.Pages_MeetingAttendees_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetMeetingAttendeeForEditOutput getMeetingAttendeeForEditOutput;

//				if (id.HasValue){
//					getMeetingAttendeeForEditOutput = await _meetingAttendeesAppService.GetMeetingAttendeeForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getMeetingAttendeeForEditOutput = new GetMeetingAttendeeForEditOutput{
//						MeetingAttendee = new CreateOrEditMeetingAttendeeDto()
//					};
//				}

//				var viewModel = new CreateOrEditMeetingAttendeeViewModel()
//				{
//					MeetingAttendee = getMeetingAttendeeForEditOutput.MeetingAttendee,
//					ManagementReviewMeetingLocation = getMeetingAttendeeForEditOutput.ManagementReviewMeetingLocation,
//					UserName = getMeetingAttendeeForEditOutput.UserName,
//					MeetingAttendeeManagementReviewList = await _meetingAttendeesAppService.GetAllManagementReviewForTableDropdown(),
//					MeetingAttendeeUserList = await _meetingAttendeesAppService.GetAllUserForTableDropdown(),                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewMeetingAttendee(int id)
//        {
//			var getMeetingAttendeeForViewDto = await _meetingAttendeesAppService.GetMeetingAttendeeForView(id);

//            var model = new MeetingAttendeeViewModel()
//            {
//                MeetingAttendee = getMeetingAttendeeForViewDto.MeetingAttendee
//                , ManagementReviewMeetingLocation = getMeetingAttendeeForViewDto.ManagementReviewMeetingLocation 

//                , UserName = getMeetingAttendeeForViewDto.UserName 

//            };

//            return View(model);
//        }


//    }
//}