using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Inspections;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inpection;
using GRC.Inpection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
    public class InspectionsController : GRCControllerBase
    {
        private readonly IInspectionsAppService _inspectionsAppService;

        public InspectionsController(IInspectionsAppService inspectionsAppService)
        {
            _inspectionsAppService = inspectionsAppService;

        }

        public ActionResult Index()
        {
            var model = new InspectionsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public ActionResult Setup()
        {
            var model = new InspectionsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Create, AppPermissions.Pages_Inspections_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetInspectionForEditOutput getInspectionForEditOutput;

            if (id.HasValue)
            {
                getInspectionForEditOutput = await _inspectionsAppService.GetInspectionForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getInspectionForEditOutput = new GetInspectionForEditOutput
                {
                    Inspection = new CreateOrEditInspectionDto()
                };
                getInspectionForEditOutput.Inspection.Date = DateTime.Now;
            }

            var viewModel = new CreateOrEditInspectionModalViewModel()
            {
                Inspection = getInspectionForEditOutput.Inspection,
                OrganizationUnitDisplayName = getInspectionForEditOutput.OrganizationUnitDisplayName,
                InspectionTypeTitle = getInspectionForEditOutput.InspectionTypeTitle,
                InspectionLocationTitle = getInspectionForEditOutput.InspectionLocationTitle,
                InspectionOrganizationUnitList = await _inspectionsAppService.GetAllOrganizationUnitForTableDropdown(),
                InspectionTypeList = await _inspectionsAppService.GetAllInspectionTypeForTableDropdown(),
                InspectionLocationList = await _inspectionsAppService.GetAllInspectionLocationForTableDropdown(),
                InspectionUserReportList = await _inspectionsAppService.GetAllUserForTableDropdown(),
                InternalUserList = getInspectionForEditOutput.Inspection.InternalUser != null
                    ? getInspectionForEditOutput.Inspection.InternalUser.Split(',').Select(item => item.Trim()).ToArray()
                    : null,
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}