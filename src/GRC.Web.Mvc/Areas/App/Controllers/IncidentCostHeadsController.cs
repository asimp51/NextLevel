using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentCostHeads;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using GRC.Web.Areas.App.Models.IncidentEstimators;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class IncidentCostHeadsController : GRCControllerBase
    {
        private readonly IIncidentCostHeadsAppService _incidentCostHeadsAppService;
		private readonly IIncidentEstimatorsAppService _incidentEstimatorsAppService;

		public IncidentCostHeadsController(IIncidentEstimatorsAppService incidentEstimatorsAppService,IIncidentCostHeadsAppService incidentCostHeadsAppService)
        {
            _incidentCostHeadsAppService = incidentCostHeadsAppService;
			_incidentEstimatorsAppService = incidentEstimatorsAppService;

		}

        public ActionResult Index()
        {
            var model = new IncidentCostHeadsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
			GetIncidentEstimatorForEditOutput getIncidentEstimatorForEditOutput;

			if (id.HasValue)
			{
				getIncidentEstimatorForEditOutput = await _incidentEstimatorsAppService.GetIncidentEstimatorForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getIncidentEstimatorForEditOutput = new GetIncidentEstimatorForEditOutput
				{
					IncidentEstimator = new CreateOrEditIncidentEstimatorDto()
				};
			}

			var viewModel = new CreateOrEditIncidentEstimatorModalViewModel()
			{
				IncidentEstimator = getIncidentEstimatorForEditOutput.IncidentEstimator,
				
			};

			return View(viewModel);
			}


		public async Task<ActionResult> ViewIncidentCostHead(int id)
        {
			var getIncidentCostHeadForViewDto = await _incidentCostHeadsAppService.GetIncidentCostHeadForView(id);

            var model = new IncidentCostHeadViewModel()
            {
                IncidentCostHead = getIncidentCostHeadForViewDto.IncidentCostHead
            };

            return View(model);
        }


    }
}