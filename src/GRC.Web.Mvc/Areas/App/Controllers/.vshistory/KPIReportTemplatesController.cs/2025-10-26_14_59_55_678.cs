using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.KPIReportTemplates;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_KPIReportTemplates)]
    public class KPIReportTemplatesController : GRCControllerBase
    {
        private readonly IKPIReportTemplatesAppService _kpiReportTemplatesAppService;

        public KPIReportTemplatesController(IKPIReportTemplatesAppService kpiReportTemplatesAppService)
        {
            _kpiReportTemplatesAppService = kpiReportTemplatesAppService;

        }

        public ActionResult Index()
        {
            var model = new KPIReportTemplatesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_KPIReportTemplates_Create, AppPermissions.Pages_KPIReportTemplates_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetKPIReportTemplateForEditOutput getKPIReportTemplateForEditOutput;

            if (id.HasValue)
            {
                getKPIReportTemplateForEditOutput = await _kpiReportTemplatesAppService.GetKPIReportTemplateForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getKPIReportTemplateForEditOutput = new GetKPIReportTemplateForEditOutput
                {
                    KPIReportTemplate = new CreateOrEditKPIReportTemplateDto()
                };
            }

            var viewModel = new CreateOrEditKPIReportTemplateModalViewModel()
            {
                KPIReportTemplate = getKPIReportTemplateForEditOutput.KPIReportTemplate,
                UserName = getKPIReportTemplateForEditOutput.UserName,
                KPIReportTemplateUserList = await _kpiReportTemplatesAppService.GetAllUserForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}