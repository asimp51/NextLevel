using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.EstimatedLossValues;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_EstimatedLossValues)]
    public class EstimatedLossValuesController : GRCControllerBase
    {
        private readonly IEstimatedLossValuesAppService _estimatedLossValuesAppService;

        public EstimatedLossValuesController(IEstimatedLossValuesAppService estimatedLossValuesAppService)
        {
            _estimatedLossValuesAppService = estimatedLossValuesAppService;

        }

        public ActionResult Index()
        {
            var model = new EstimatedLossValuesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_EstimatedLossValues_Create, AppPermissions.Pages_EstimatedLossValues_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetEstimatedLossValueForEditOutput getEstimatedLossValueForEditOutput;

            if (id.HasValue)
            {
                getEstimatedLossValueForEditOutput = await _estimatedLossValuesAppService.GetEstimatedLossValueForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getEstimatedLossValueForEditOutput = new GetEstimatedLossValueForEditOutput
                {
                    EstimatedLossValue = new CreateOrEditEstimatedLossValueDto()
                };
            }

            var viewModel = new CreateOrEditEstimatedLossValueModalViewModel()
            {
                EstimatedLossValue = getEstimatedLossValueForEditOutput.EstimatedLossValue,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewEstimatedLossValueModal(int id)
        {
            var getEstimatedLossValueForViewDto = await _estimatedLossValuesAppService.GetEstimatedLossValueForView(id);

            var model = new EstimatedLossValueViewModel()
            {
                EstimatedLossValue = getEstimatedLossValueForViewDto.EstimatedLossValue
            };

            return PartialView("_ViewEstimatedLossValueModal", model);
        }

    }
}