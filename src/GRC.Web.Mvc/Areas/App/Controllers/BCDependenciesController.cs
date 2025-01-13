using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCDependencies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCDependencies)]
    public class BCDependenciesController : GRCControllerBase
    {
        private readonly IBCDependenciesAppService _bcDependenciesAppService;

        public BCDependenciesController(IBCDependenciesAppService bcDependenciesAppService)
        {
            _bcDependenciesAppService = bcDependenciesAppService;

        }

        public ActionResult Index()
        {
            var model = new BCDependenciesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BCDependencies_Create, AppPermissions.Pages_BCDependencies_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCDependencyForEditOutput getBCDependencyForEditOutput;

            if (id.HasValue)
            {
                getBCDependencyForEditOutput = await _bcDependenciesAppService.GetBCDependencyForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCDependencyForEditOutput = new GetBCDependencyForEditOutput
                {
                    BCDependency = new CreateOrEditBCDependencyDto()
                };
            }

            var viewModel = new CreateOrEditBCDependencyModalViewModel()
            {
                BCDependency = getBCDependencyForEditOutput.BCDependency,
                BIProcessTitle = getBCDependencyForEditOutput.BIProcessTitle,
                BCDependencyBIProcessList = await _bcDependenciesAppService.GetAllBIProcessForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}