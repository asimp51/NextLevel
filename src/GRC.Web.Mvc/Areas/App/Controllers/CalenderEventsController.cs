using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.CalenderEvents;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_CalenderEvents)]
    public class CalenderEventsController : GRCControllerBase
    {
        private readonly ICalenderEventsAppService _calenderEventsAppService;

        public CalenderEventsController(ICalenderEventsAppService calenderEventsAppService)
        {
            _calenderEventsAppService = calenderEventsAppService;
        }

        public ActionResult Index()
        {
            var model = new CalenderEventsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_CalenderEvents_Create, AppPermissions.Pages_CalenderEvents_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetCalenderEventForEditOutput getCalenderEventForEditOutput;

				if (id.HasValue){
					getCalenderEventForEditOutput = await _calenderEventsAppService.GetCalenderEventForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getCalenderEventForEditOutput = new GetCalenderEventForEditOutput{
						CalenderEvent = new CreateOrEditCalenderEventDto()
					};
				getCalenderEventForEditOutput.CalenderEvent.event_start = DateTime.Now;
				getCalenderEventForEditOutput.CalenderEvent.event_end = DateTime.Now;
				}

				var viewModel = new CreateOrEditCalenderEventModalViewModel()
				{
					CalenderEvent = getCalenderEventForEditOutput.CalenderEvent,
					ProjectName = getCalenderEventForEditOutput.ProjectName,
					CalenderEventProjectList = await _calenderEventsAppService.GetAllProjectForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewCalenderEventModal(int id)
        {
			var getCalenderEventForViewDto = await _calenderEventsAppService.GetCalenderEventForView(id);

            var model = new CalenderEventViewModel()
            {
                CalenderEvent = getCalenderEventForViewDto.CalenderEvent
                , ProjectName = getCalenderEventForViewDto.ProjectName 

            };

            return PartialView("_ViewCalenderEventModal", model);
        }


    }
}