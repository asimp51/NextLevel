using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InspectionLocations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InspectionLocations)]
    public class InspectionLocationsController : GRCControllerBase
    {
        private readonly IInspectionLocationsAppService _inspectionLocationsAppService;

        public InspectionLocationsController(IInspectionLocationsAppService inspectionLocationsAppService)
        {
            _inspectionLocationsAppService = inspectionLocationsAppService;

        }

        public ActionResult Index()
        {
            var model = new InspectionLocationsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_InspectionLocations_Create, AppPermissions.Pages_InspectionLocations_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetInspectionLocationForEditOutput getInspectionLocationForEditOutput;

            if (id.HasValue)
            {
                getInspectionLocationForEditOutput = await _inspectionLocationsAppService.GetInspectionLocationForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getInspectionLocationForEditOutput = new GetInspectionLocationForEditOutput
                {
                    InspectionLocation = new CreateOrEditInspectionLocationDto()
                };
            }

            var viewModel = new CreateOrEditInspectionLocationModalViewModel()
            {
                InspectionLocation = getInspectionLocationForEditOutput.InspectionLocation,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}