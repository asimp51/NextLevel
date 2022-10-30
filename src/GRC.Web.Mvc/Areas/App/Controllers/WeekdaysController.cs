using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Weekdays;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Weekdays)]
    public class WeekdaysController : GRCControllerBase
    {
        private readonly IWeekdaysAppService _weekdaysAppService;

        public WeekdaysController(IWeekdaysAppService weekdaysAppService)
        {
            _weekdaysAppService = weekdaysAppService;
        }

        public ActionResult Index()
        {
            var model = new WeekdaysViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Weekdays_Create, AppPermissions.Pages_Weekdays_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetWeekdayForEditOutput getWeekdayForEditOutput;

				if (id.HasValue){
					getWeekdayForEditOutput = await _weekdaysAppService.GetWeekdayForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getWeekdayForEditOutput = new GetWeekdayForEditOutput{
						Weekday = new CreateOrEditWeekdayDto()
					};
				}

				var viewModel = new CreateOrEditWeekdayViewModel()
				{
					Weekday = getWeekdayForEditOutput.Weekday,
					ProjectName = getWeekdayForEditOutput.ProjectName,
					WeekdayProjectList = await _weekdaysAppService.GetAllProjectForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewWeekday(int id)
        {
			var getWeekdayForViewDto = await _weekdaysAppService.GetWeekdayForView(id);

            var model = new WeekdayViewModel()
            {
                Weekday = getWeekdayForViewDto.Weekday
                , ProjectName = getWeekdayForViewDto.ProjectName 

            };

            return View(model);
        }


    }
}