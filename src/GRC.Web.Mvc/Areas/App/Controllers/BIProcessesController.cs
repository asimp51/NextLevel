using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BIProcesses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BIProcesses)]
    public class BIProcessesController : GRCControllerBase
    {
        private readonly IBIProcessesAppService _biProcessesAppService;

        public BIProcessesController(IBIProcessesAppService biProcessesAppService)
        {
            _biProcessesAppService = biProcessesAppService;

        }

        public ActionResult Index()
        {
            var model = new BIProcessesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BIProcesses_Create, AppPermissions.Pages_BIProcesses_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;

            if (id.HasValue)
            {
                getBIProcessForEditOutput = await _biProcessesAppService.GetBIProcessForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBIProcessForEditOutput = new GetBIProcessForEditOutput
                {
                    BIProcess = new CreateOrEditBIProcessDto()
                };
            }

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcess = getBIProcessForEditOutput.BIProcess,
                OrganizationUnitDisplayName = getBIProcessForEditOutput.OrganizationUnitDisplayName,
                BusinessImpactTitle = getBIProcessForEditOutput.BusinessImpactTitle,
                BIProcessOrganizationUnitList = await _biProcessesAppService.GetAllOrganizationUnitForTableDropdown(),
                BIProcessBusinessImpactList = await _biProcessesAppService.GetAllBusinessImpactForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> AddOrEdit(int? id, string Activityname)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;

            getBIProcessForEditOutput = await _biProcessesAppService.GetAllBIProcess(new EntityDto { Id = (int)id });

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcesses = getBIProcessForEditOutput.BIProcesses,
                RiskActivityId = id,
                RiskActivityActivity = Activityname,
            };


            return PartialView("AddOrEdit", viewModel);
        }

    }
}