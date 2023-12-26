using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Sectors;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Common;
using GRC.Common.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_Sectors)]
    public class SectorsController : GRCControllerBase
    {
        private readonly ISectorsAppService _sectorsAppService;

        public SectorsController(ISectorsAppService sectorsAppService)
        {
            _sectorsAppService = sectorsAppService;

        }

        public ActionResult Index()
        {
            var model = new SectorsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Administration_Sectors_Create, AppPermissions.Pages_Administration_Sectors_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSectorForEditOutput getSectorForEditOutput;

            if (id.HasValue)
            {
                getSectorForEditOutput = await _sectorsAppService.GetSectorForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSectorForEditOutput = new GetSectorForEditOutput
                {
                    Sector = new CreateOrEditSectorDto()
                };
            }

            var viewModel = new CreateOrEditSectorModalViewModel()
            {
                Sector = getSectorForEditOutput.Sector,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewSectorModal(int id)
        {
            var getSectorForViewDto = await _sectorsAppService.GetSectorForView(id);

            var model = new SectorViewModel()
            {
                Sector = getSectorForViewDto.Sector
            };

            return PartialView("_ViewSectorModal", model);
        }

    }
}