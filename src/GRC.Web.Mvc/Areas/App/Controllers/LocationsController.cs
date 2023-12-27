using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Locations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Locations)]
    public class LocationsController : GRCControllerBase
    {
        private readonly ILocationsAppService _locationsAppService;

        public LocationsController(ILocationsAppService locationsAppService)
        {
            _locationsAppService = locationsAppService;

        }

        public ActionResult Index()
        {
            var model = new LocationsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Locations_Create, AppPermissions.Pages_Locations_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetLocationForEditOutput getLocationForEditOutput;

            if (id.HasValue)
            {
                getLocationForEditOutput = await _locationsAppService.GetLocationForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getLocationForEditOutput = new GetLocationForEditOutput
                {
                    Location = new CreateOrEditLocationDto()
                };
            }

            var viewModel = new CreateOrEditLocationModalViewModel()
            {
                Location = getLocationForEditOutput.Location,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewLocationModal(int id)
        {
            var getLocationForViewDto = await _locationsAppService.GetLocationForView(id);

            var model = new LocationViewModel()
            {
                Location = getLocationForViewDto.Location
            };

            return PartialView("_ViewLocationModal", model);
        }

    }
}