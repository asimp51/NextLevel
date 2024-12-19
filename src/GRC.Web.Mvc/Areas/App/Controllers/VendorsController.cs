using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Vendors;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Vendors)]
    public class VendorsController : GRCControllerBase
    {
        private readonly IVendorsAppService _vendorsAppService;

        public VendorsController(IVendorsAppService vendorsAppService)
        {
            _vendorsAppService = vendorsAppService;

        }

        public ActionResult Index()
        {
            var model = new VendorsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Vendors_Create, AppPermissions.Pages_Vendors_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetVendorForEditOutput getVendorForEditOutput;

            if (id.HasValue)
            {
                getVendorForEditOutput = await _vendorsAppService.GetVendorForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getVendorForEditOutput = new GetVendorForEditOutput
                {
                    Vendor = new CreateOrEditVendorDto()
                };
            }

            var viewModel = new CreateOrEditVendorModalViewModel()
            {
                Vendor = getVendorForEditOutput.Vendor,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}