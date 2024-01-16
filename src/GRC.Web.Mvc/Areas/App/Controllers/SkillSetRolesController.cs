using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SkillSetRoles;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class SkillSetRolesController : GRCControllerBase
    {
        private readonly ISkillSetRolesAppService _skillSetRolesAppService;

        public SkillSetRolesController(ISkillSetRolesAppService skillSetRolesAppService)
        {
            _skillSetRolesAppService = skillSetRolesAppService;

        }

        public ActionResult Index()
        {
            var model = new SkillSetRolesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSkillSetRoleForEditOutput getSkillSetRoleForEditOutput;

            if (id.HasValue)
            {
                getSkillSetRoleForEditOutput = await _skillSetRolesAppService.GetSkillSetRoleForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSkillSetRoleForEditOutput = new GetSkillSetRoleForEditOutput
                {
                    SkillSetRole = new CreateOrEditSkillSetRoleDto()
                };
            }

            var viewModel = new CreateOrEditSkillSetRoleModalViewModel()
            {
                SkillSetRole = getSkillSetRoleForEditOutput.SkillSetRole,
                SkillSetTitle = getSkillSetRoleForEditOutput.SkillSetTitle,
                RoleName = getSkillSetRoleForEditOutput.RoleName,
                LTDesignationDesignationTitle = getSkillSetRoleForEditOutput.LTDesignationDesignationTitle,
                UserName = getSkillSetRoleForEditOutput.UserName,
                SkillSetRoleSkillSetList = await _skillSetRolesAppService.GetAllSkillSetForTableDropdown(),
                SkillSetRoleRoleList = await _skillSetRolesAppService.GetAllRoleForTableDropdown(),
                SkillSetRoleLTDesignationList = await _skillSetRolesAppService.GetAllLTDesignationForTableDropdown(),
                SkillSetRoleUserList = await _skillSetRolesAppService.GetAllUserForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewSkillSetRoleModal(int id)
        {
            var getSkillSetRoleForViewDto = await _skillSetRolesAppService.GetSkillSetRoleForView(id);

            var model = new SkillSetRoleViewModel()
            {
                SkillSetRole = getSkillSetRoleForViewDto.SkillSetRole
                ,
                SkillSetTitle = getSkillSetRoleForViewDto.SkillSetTitle

                ,
                RoleName = getSkillSetRoleForViewDto.RoleName

                ,
                LTDesignationDesignationTitle = getSkillSetRoleForViewDto.LTDesignationDesignationTitle

                ,
                UserName = getSkillSetRoleForViewDto.UserName

            };

            return PartialView("_ViewSkillSetRoleModal", model);
        }

    }
}