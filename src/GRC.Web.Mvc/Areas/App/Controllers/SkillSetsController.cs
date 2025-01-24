using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SkillSets;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.RiskManagement;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using GRC.Inspection.Dtos;
using System.Linq;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SkillSets)]
    public class SkillSetsController : GRCControllerBase
    {
        private readonly ISkillSetsAppService _skillSetsAppService;
        private readonly IRiskAppetitesAppService _riskAppetitesAppService;


        public SkillSetsController(ISkillSetsAppService skillSetsAppService, IRiskAppetitesAppService riskAppetitesAppService)
        {
            _skillSetsAppService = skillSetsAppService;
            _riskAppetitesAppService = riskAppetitesAppService;

        }

        public ActionResult Index()
        {
            var model = new SkillSetsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SkillSets_Create, AppPermissions.Pages_SkillSets_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSkillSetForEditOutput getSkillSetForEditOutput;
           

            if (id.HasValue)
            {
                getSkillSetForEditOutput = await _skillSetsAppService.GetSkillSetForEdit(new EntityDto { Id = (int)id });

            }
            else
            {
                getSkillSetForEditOutput = new GetSkillSetForEditOutput
                {
                    SkillSet = new CreateOrEditSkillSetDto()
                };
            }
            
            var viewModel = new CreateOrEditSkillSetModalViewModel()
            {
                SkillSet = getSkillSetForEditOutput.SkillSet,
                SkillSetUserListByDesignation = await _skillSetsAppService.UserListWithDesignation(),
               // SkillSetUserListByRole = await _skillSetsAppService.UserListWithRole(),
                SkillSetUserList = await _skillSetsAppService.UserListWithDepartment(),
                SkillCategoryList = await _skillSetsAppService.GetAllCategoryForTableDropdown(),
                SkillSetList = await _skillSetsAppService.GetAllSkillSetForTableDropdown(),
                Users = (getSkillSetForEditOutput.SkillSet.Id!=null ? await _skillSetsAppService.GetAllUserForTableDropdown(getSkillSetForEditOutput.SkillSet.Id.Value) : null),
                // Roles = (getSkillSetForEditOutput.SkillSet.Id != null ? await _skillSetsAppService.GetAllRoleForTableDropdown(getSkillSetForEditOutput.SkillSet.Id.Value) : null)
                OrganizationUnitList = await _skillSetsAppService.GetAllOrganizationUnitForTableDropdown(),
                // WhoNoifiedList = (long)getSkillSetForEditOutput.SkillSet.SkillSetOrganizationUnitIds != null ? getSkillSetForEditOutput.SkillSet.SkillSetOrganizationUnitIds.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                WhoNoifiedList = !string.IsNullOrEmpty(getSkillSetForEditOutput.SkillSet.SkillSetOrganizationUnitIds)
                                 ? getSkillSetForEditOutput.SkillSet.SkillSetOrganizationUnitIds.Split(',')
                           .Select(item => long.TryParse(item.Trim(), out long result) ? result : (long?)null) // Parse to long
                           .Where(id => id.HasValue) // Ensure only valid long values are included
                           .Select(id => id.Value) // Extract the value from Nullable<long>
                          .ToArray(): null,
            };
            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewSkillSetModal(int id)
        {
            var getSkillSetForViewDto = await _skillSetsAppService.GetSkillSetForView(id);

            var model = new SkillSetViewModel()
            {
                SkillSet = getSkillSetForViewDto.SkillSet
            };

            return PartialView("_ViewSkillSetModal", model);
        }

        public async Task<JsonResult> GetSkillSet(string search)
        {
            var getSkillSetForViewDto = await _skillSetsAppService.GetAllSkillSetDropdown(search);

            return Json(getSkillSetForViewDto);
        }
        [HttpGet]
        public async Task<JsonResult> GetDataCompany(string companyId)
        {
            var viewModel = new SkillSetCompanyWiseDto()
            {
                SkillSetUserListByDesignation = await _skillSetsAppService.UserListWithDesignationByCompany(companyId),
                SkillSetUserList = await _skillSetsAppService.UserListWithDepartmentCompany(companyId),

            };
            return Json(viewModel);
        }
        
    }
}