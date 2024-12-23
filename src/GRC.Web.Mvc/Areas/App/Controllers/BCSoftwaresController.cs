using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCSoftwares;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCSoftwares)]
    public class BCSoftwaresController : GRCControllerBase
    {
        private readonly IBCSoftwaresAppService _bcSoftwaresAppService;

        public BCSoftwaresController(IBCSoftwaresAppService bcSoftwaresAppService)
        {
            _bcSoftwaresAppService = bcSoftwaresAppService;

        }

        public ActionResult Index()
        {
            var model = new BCSoftwaresViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BCSoftwares_Create, AppPermissions.Pages_BCSoftwares_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCSoftwareForEditOutput getBCSoftwareForEditOutput;

            if (id.HasValue)
            {
                getBCSoftwareForEditOutput = await _bcSoftwaresAppService.GetBCSoftwareForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCSoftwareForEditOutput = new GetBCSoftwareForEditOutput
                {
                    BCSoftware = new CreateOrEditBCSoftwareDto()
                };
            }

            var viewModel = new CreateOrEditBCSoftwareModalViewModel()
            {
                BCSoftware = getBCSoftwareForEditOutput.BCSoftware,
                VendorSupplierName = getBCSoftwareForEditOutput.VendorSupplierName,
                BCSoftwareVendorList = await _bcSoftwaresAppService.GetAllVendorForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}