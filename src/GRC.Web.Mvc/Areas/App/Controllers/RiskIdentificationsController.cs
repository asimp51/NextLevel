using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskIdentifications;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MOC;
using GRC.MOC.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskIdentifications)]
    public class RiskIdentificationsController : GRCControllerBase
    {
        private readonly IRiskIdentificationsAppService _riskIdentificationsAppService;

        public RiskIdentificationsController(IRiskIdentificationsAppService riskIdentificationsAppService)
        {
            _riskIdentificationsAppService = riskIdentificationsAppService;

        }

        public ActionResult Index()
        {
            var model = new RiskIdentificationsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_RiskIdentifications_Create, AppPermissions.Pages_RiskIdentifications_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetRiskIdentificationForEditOutput getRiskIdentificationForEditOutput;

            if (id.HasValue)
            {
                getRiskIdentificationForEditOutput = await _riskIdentificationsAppService.GetRiskIdentificationForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRiskIdentificationForEditOutput = new GetRiskIdentificationForEditOutput
                {
                    RiskIdentification = new CreateOrEditRiskIdentificationDto()
                };
            }

            var viewModel = new CreateOrEditRiskIdentificationModalViewModel()
            {
                RiskIdentification = getRiskIdentificationForEditOutput.RiskIdentification,
                RiskCategoryTitle = getRiskIdentificationForEditOutput.RiskCategoryTitle,
                ManagementOfChangeDescription = getRiskIdentificationForEditOutput.ManagementOfChangeDescription,
                RiskIdentificationRiskCategoryList = await _riskIdentificationsAppService.GetAllRiskCategoryForTableDropdown(),
                RiskIdentificationManagementOfChangeList = await _riskIdentificationsAppService.GetAllManagementOfChangeForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewRiskIdentificationModal(int id)
        {
            var getRiskIdentificationForViewDto = await _riskIdentificationsAppService.GetRiskIdentificationForView(id);

            var model = new RiskIdentificationViewModel()
            {
                RiskIdentification = getRiskIdentificationForViewDto.RiskIdentification
                ,
                RiskCategoryTitle = getRiskIdentificationForViewDto.RiskCategoryTitle

                ,
                ManagementOfChangeDescription = getRiskIdentificationForViewDto.ManagementOfChangeDescription

            };

            return PartialView("_ViewRiskIdentificationModal", model);
        }

    }
}