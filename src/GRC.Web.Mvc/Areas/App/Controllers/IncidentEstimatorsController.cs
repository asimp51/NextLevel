using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentEstimators;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentEstimators)]
    public class IncidentEstimatorsController : GRCControllerBase
    {
        private readonly IIncidentEstimatorsAppService _incidentEstimatorsAppService;

        public IncidentEstimatorsController(IIncidentEstimatorsAppService incidentEstimatorsAppService)
        {
            _incidentEstimatorsAppService = incidentEstimatorsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentEstimatorsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }


		public ActionResult Setup()
		{
			var model = new IncidentEstimatorsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}

		[AbpMvcAuthorize(AppPermissions.Pages_IncidentEstimators_Create, AppPermissions.Pages_IncidentEstimators_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id , int? Type, string Description)
			{
				GetIncidentEstimatorForEditOutput getIncidentEstimatorForEditOutput;

				if (id.HasValue){
					getIncidentEstimatorForEditOutput = await _incidentEstimatorsAppService.GetIncidentEstimatorForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentEstimatorForEditOutput = new GetIncidentEstimatorForEditOutput{
						IncidentEstimator = new CreateOrEditIncidentEstimatorDto
                        {
							Description= Description
						}
					};
				}

				var viewModel = new CreateOrEditIncidentEstimatorModalViewModel()
				{
					IncidentEstimator = getIncidentEstimatorForEditOutput.IncidentEstimator,
					IncidentCostHead = new CreateOrEditIncidentCostHeadDto
					{
						HeadName = Type == 1 ? L("IncidentCost") : Type == 2 ? L("InvestigationCost") : Type == 3 ? L("DamageandReplacementCost") : Type == 4 ? L("LostProductivityCost") : L("LegalCost"),
					}
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentEstimatorModal(int id)
        {
			var getIncidentEstimatorForViewDto = await _incidentEstimatorsAppService.GetIncidentEstimatorForView(id);

            var model = new IncidentEstimatorViewModel()
            {
                IncidentEstimator = getIncidentEstimatorForViewDto.IncidentEstimator
            };

            return PartialView("_ViewIncidentEstimatorModal", model);
        }


    }
}