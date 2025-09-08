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
                VendorUserList = await _vendorsAppService.UserListWithDepartment(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        [HttpPost]
        public async Task<JsonResult> GetServicesForVendors(int[] vendorIds)
        {
            try
            {
                var services = await _vendorsAppService.GetServicesForVendors(vendorIds);
                return Json(new { success = true, result = services });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}