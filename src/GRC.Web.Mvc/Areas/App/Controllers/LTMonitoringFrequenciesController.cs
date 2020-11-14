using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.LTMonitoringFrequencies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_LTMonitoringFrequencies)]
    public class LTMonitoringFrequenciesController : GRCControllerBase
    {
        private readonly ILTMonitoringFrequenciesAppService _ltMonitoringFrequenciesAppService;

        public LTMonitoringFrequenciesController(ILTMonitoringFrequenciesAppService ltMonitoringFrequenciesAppService)
        {
            _ltMonitoringFrequenciesAppService = ltMonitoringFrequenciesAppService;
        }

        public ActionResult Index()
        {
            var model = new LTMonitoringFrequenciesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_LTMonitoringFrequencies_Create, AppPermissions.Pages_LTMonitoringFrequencies_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetLTMonitoringFrequencyForEditOutput getLTMonitoringFrequencyForEditOutput;

				if (id.HasValue){
					getLTMonitoringFrequencyForEditOutput = await _ltMonitoringFrequenciesAppService.GetLTMonitoringFrequencyForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getLTMonitoringFrequencyForEditOutput = new GetLTMonitoringFrequencyForEditOutput{
						LTMonitoringFrequency = new CreateOrEditLTMonitoringFrequencyDto()
					};
				}

				var viewModel = new CreateOrEditLTMonitoringFrequencyViewModel()
				{
					LTMonitoringFrequency = getLTMonitoringFrequencyForEditOutput.LTMonitoringFrequency,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewLTMonitoringFrequency(int id)
        {
			var getLTMonitoringFrequencyForViewDto = await _ltMonitoringFrequenciesAppService.GetLTMonitoringFrequencyForView(id);

            var model = new LTMonitoringFrequencyViewModel()
            {
                LTMonitoringFrequency = getLTMonitoringFrequencyForViewDto.LTMonitoringFrequency
            };

            return View(model);
        }


    }
}