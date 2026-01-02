using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AutidTypeTranslates;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_AutidTypeTranslates)]
    public class AutidTypeTranslatesController : GRCControllerBase
    {
        private readonly IAutidTypeTranslatesAppService _autidTypeTranslatesAppService;

        public AutidTypeTranslatesController(IAutidTypeTranslatesAppService autidTypeTranslatesAppService)
        {
            _autidTypeTranslatesAppService = autidTypeTranslatesAppService;

        }

        public ActionResult Index()
        {
            var model = new AutidTypeTranslatesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Administration_AutidTypeTranslates_Create, AppPermissions.Pages_Administration_AutidTypeTranslates_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetAutidTypeTranslateForEditOutput getAutidTypeTranslateForEditOutput;

            if (id.HasValue)
            {
                getAutidTypeTranslateForEditOutput = await _autidTypeTranslatesAppService.GetAutidTypeTranslateForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getAutidTypeTranslateForEditOutput = new GetAutidTypeTranslateForEditOutput
                {
                    AutidTypeTranslate = new CreateOrEditAutidTypeTranslateDto()
                };
            }

            var viewModel = new CreateOrEditAutidTypeTranslateModalViewModel()
            {
                AutidTypeTranslate = getAutidTypeTranslateForEditOutput.AutidTypeTranslate,
                LTAuditTypeAuditTypeName = getAutidTypeTranslateForEditOutput.LTAuditTypeAuditTypeName,
                AutidTypeTranslateLTAuditTypeList = await _autidTypeTranslatesAppService.GetAllLTAuditTypeForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewAutidTypeTranslateModal(int id)
        {
            var getAutidTypeTranslateForViewDto = await _autidTypeTranslatesAppService.GetAutidTypeTranslateForView(id);

            var model = new AutidTypeTranslateViewModel()
            {
                AutidTypeTranslate = getAutidTypeTranslateForViewDto.AutidTypeTranslate
                ,
                LTAuditTypeAuditTypeName = getAutidTypeTranslateForViewDto.LTAuditTypeAuditTypeName

            };

            return PartialView("_ViewAutidTypeTranslateModal", model);
        }

    }
}