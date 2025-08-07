using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.KPIFormulaDependencies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_KPIFormulaDependencies)]
    public class KPIFormulaDependenciesController : GRCControllerBase
    {
        private readonly IKPIFormulaDependenciesAppService _kpiFormulaDependenciesAppService;

        public KPIFormulaDependenciesController(IKPIFormulaDependenciesAppService kpiFormulaDependenciesAppService)
        {
            _kpiFormulaDependenciesAppService = kpiFormulaDependenciesAppService;

        }

        public ActionResult Index()
        {
            var model = new KPIFormulaDependenciesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_KPIFormulaDependencies_Create, AppPermissions.Pages_KPIFormulaDependencies_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetKPIFormulaDependencyForEditOutput getKPIFormulaDependencyForEditOutput;

            if (id.HasValue)
            {
                getKPIFormulaDependencyForEditOutput = await _kpiFormulaDependenciesAppService.GetKPIFormulaDependencyForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getKPIFormulaDependencyForEditOutput = new GetKPIFormulaDependencyForEditOutput
                {
                    KPIFormulaDependency = new CreateOrEditKPIFormulaDependencyDto()
                };
            }

            var viewModel = new CreateOrEditKPIFormulaDependencyModalViewModel()
            {
                KPIFormulaDependency = getKPIFormulaDependencyForEditOutput.KPIFormulaDependency,
                KPIKPIName = getKPIFormulaDependencyForEditOutput.KPIKPIName,
                KPIKPIName2 = getKPIFormulaDependencyForEditOutput.KPIKPIName2,
                KPIFormulaDependencyKPIList = await _kpiFormulaDependenciesAppService.GetAllKPIForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}