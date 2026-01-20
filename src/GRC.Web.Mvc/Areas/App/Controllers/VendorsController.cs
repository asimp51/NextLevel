using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
                VendorTypeSelectList = new SelectList(GetVendorTypes(), "Value", "Text", getVendorForEditOutput.Vendor.VendorType)
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        private List<SelectListItem> GetVendorTypes()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "1", Text = L("VendorType_Manufacturer") },
                new SelectListItem { Value = "2", Text = L("VendorType_GoodsMaterialsSupplier") },
                new SelectListItem { Value = "3", Text = L("VendorType_WholesalerDistributor") },
                new SelectListItem { Value = "4", Text = L("VendorType_ProfessionalServicesFirm") },
                new SelectListItem { Value = "5", Text = L("VendorType_TechnologyITServices") },
                new SelectListItem { Value = "6", Text = L("VendorType_IndustrialServices") },
                new SelectListItem { Value = "7", Text = L("VendorType_FacilitiesOperations") },
                new SelectListItem { Value = "8", Text = L("VendorType_LogisticsTransportation") },
                new SelectListItem { Value = "9", Text = L("VendorType_FinancialServicesProvider") },
                new SelectListItem { Value = "10", Text = L("VendorType_ConstructionEngineeringContractor") },
                new SelectListItem { Value = "11", Text = L("VendorType_HealthcareMedicalSupplier") },
                new SelectListItem { Value = "12", Text = L("VendorType_MarketingCreativeAgency") },
                new SelectListItem { Value = "13", Text = L("VendorType_StaffingHRServices") },
                new SelectListItem { Value = "14", Text = L("VendorType_UtilityTelecomProvider") },
                new SelectListItem { Value = "15", Text = L("VendorType_Retailer") },
                new SelectListItem { Value = "16", Text = L("VendorType_FreelancerIndependentContractor") },
                new SelectListItem { Value = "17", Text = L("VendorType_GovernmentPublicEntity") },
                new SelectListItem { Value = "18", Text = L("VendorType_NonProfitAssociation") }
            };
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