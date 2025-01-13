using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BIVendors;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BIVendors)]
    public class BIVendorsController : GRCControllerBase
    {
        private readonly IBIVendorsAppService _biVendorsAppService;

        public BIVendorsController(IBIVendorsAppService biVendorsAppService)
        {
            _biVendorsAppService = biVendorsAppService;

        }

        public ActionResult Index()
        {
            var model = new BIVendorsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BIVendors_Create, AppPermissions.Pages_BIVendors_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBIVendorForEditOutput getBIVendorForEditOutput;

            if (id.HasValue)
            {
                getBIVendorForEditOutput = await _biVendorsAppService.GetBIVendorForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBIVendorForEditOutput = new GetBIVendorForEditOutput
                {
                    BIVendor = new CreateOrEditBIVendorDto()
                };
            }

            var viewModel = new CreateOrEditBIVendorModalViewModel()
            {
                BIVendor = getBIVendorForEditOutput.BIVendor,
                BIProcessTitle = getBIVendorForEditOutput.BIProcessTitle,
                VendorSupplierName = getBIVendorForEditOutput.VendorSupplierName,
                VendorSupplierName2 = getBIVendorForEditOutput.VendorSupplierName2,
                BIVendorBIProcessList = await _biVendorsAppService.GetAllBIProcessForTableDropdown(),
                BIVendorVendorList = await _biVendorsAppService.GetAllVendorForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}