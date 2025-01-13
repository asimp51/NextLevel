using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BIDepartments;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BIDepartments)]
    public class BIDepartmentsController : GRCControllerBase
    {
        private readonly IBIDepartmentsAppService _biDepartmentsAppService;

        public BIDepartmentsController(IBIDepartmentsAppService biDepartmentsAppService)
        {
            _biDepartmentsAppService = biDepartmentsAppService;

        }

        public ActionResult Index()
        {
            var model = new BIDepartmentsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BIDepartments_Create, AppPermissions.Pages_BIDepartments_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBIDepartmentForEditOutput getBIDepartmentForEditOutput;

            if (id.HasValue)
            {
                getBIDepartmentForEditOutput = await _biDepartmentsAppService.GetBIDepartmentForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBIDepartmentForEditOutput = new GetBIDepartmentForEditOutput
                {
                    BIDepartment = new CreateOrEditBIDepartmentDto()
                };
            }

            var viewModel = new CreateOrEditBIDepartmentModalViewModel()
            {
                BIDepartment = getBIDepartmentForEditOutput.BIDepartment,
                BusinessImpactTitle = getBIDepartmentForEditOutput.BusinessImpactTitle,
                OrganizationUnitDisplayName = getBIDepartmentForEditOutput.OrganizationUnitDisplayName,
                UserName = getBIDepartmentForEditOutput.UserName,
                UserName2 = getBIDepartmentForEditOutput.UserName2,
                BIDepartmentBusinessImpactList = await _biDepartmentsAppService.GetAllBusinessImpactForTableDropdown(),
                BIDepartmentOrganizationUnitList = await _biDepartmentsAppService.GetAllOrganizationUnitForTableDropdown(),
                BIDepartmentUserList = await _biDepartmentsAppService.GetAllUserForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}