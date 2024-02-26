using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditActivityDepartments;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivityDepartments)]
    public class InternalAuditActivityDepartmentsController : GRCControllerBase
    {
        private readonly IInternalAuditActivityDepartmentsAppService _internalAuditActivityDepartmentsAppService;

        public InternalAuditActivityDepartmentsController(IInternalAuditActivityDepartmentsAppService internalAuditActivityDepartmentsAppService)
        {
            _internalAuditActivityDepartmentsAppService = internalAuditActivityDepartmentsAppService;

        }

        public ActionResult Index()
        {
            var model = new InternalAuditActivityDepartmentsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivityDepartments_Create, AppPermissions.Pages_InternalAuditActivityDepartments_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetInternalAuditActivityDepartmentForEditOutput getInternalAuditActivityDepartmentForEditOutput;

            if (id.HasValue)
            {
                getInternalAuditActivityDepartmentForEditOutput = await _internalAuditActivityDepartmentsAppService.GetInternalAuditActivityDepartmentForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getInternalAuditActivityDepartmentForEditOutput = new GetInternalAuditActivityDepartmentForEditOutput
                {
                    InternalAuditActivityDepartment = new CreateOrEditInternalAuditActivityDepartmentDto()
                };
            }

            var viewModel = new CreateOrEditInternalAuditActivityDepartmentModalViewModel()
            {
                InternalAuditActivityDepartment = getInternalAuditActivityDepartmentForEditOutput.InternalAuditActivityDepartment,
                OrganizationUnitDisplayName = getInternalAuditActivityDepartmentForEditOutput.OrganizationUnitDisplayName,
                InternalAuditActivityDescription = getInternalAuditActivityDepartmentForEditOutput.InternalAuditActivityDescription,
                InternalAuditActivityDepartmentOrganizationUnitList = await _internalAuditActivityDepartmentsAppService.GetAllOrganizationUnitForTableDropdown(),
                InternalAuditActivityDepartmentInternalAuditActivityList = await _internalAuditActivityDepartmentsAppService.GetAllInternalAuditActivityForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewInternalAuditActivityDepartmentModal(int id)
        {
            var getInternalAuditActivityDepartmentForViewDto = await _internalAuditActivityDepartmentsAppService.GetInternalAuditActivityDepartmentForView(id);

            var model = new InternalAuditActivityDepartmentViewModel()
            {
                InternalAuditActivityDepartment = getInternalAuditActivityDepartmentForViewDto.InternalAuditActivityDepartment
                ,
                OrganizationUnitDisplayName = getInternalAuditActivityDepartmentForViewDto.OrganizationUnitDisplayName

                ,
                InternalAuditActivityDescription = getInternalAuditActivityDepartmentForViewDto.InternalAuditActivityDescription

            };

            return PartialView("_ViewInternalAuditActivityDepartmentModal", model);
        }

    }
}