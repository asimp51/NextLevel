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
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.RiskHazards;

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

        //[AbpMvcAuthorize(AppPermissions.Pages_BIProcesses_Create, AppPermissions.Pages_BIProcesses_Edit)]
        //public async Task<PartialViewResult> CreateOrEditModal(int? id)
        //{
        //    GetBIProcessForEditOutput getBIProcessForEditOutput;

        //    if (id.HasValue)
        //    {
        //        getBIProcessForEditOutput = await _biProcessesAppService.GetBIProcessForEdit(new EntityDto { Id = (int)id });
        //    }
        //    else
        //    {
        //        getBIProcessForEditOutput = new GetBIProcessForEditOutput
        //        {
        //            BIProcess = new CreateOrEditBIProcessDto()
        //        };
        //    }

        //    var viewModel = new CreateOrEditBIProcessModalViewModel()
        //    {
        //        BIProcess = getBIProcessForEditOutput.BIProcess,
        //        OrganizationUnitDisplayName = getBIProcessForEditOutput.OrganizationUnitDisplayName,
        //        BusinessImpactTitle = getBIProcessForEditOutput.BusinessImpactTitle,
        //        BIProcessOrganizationUnitList = await _biProcessesAppService.GetAllOrganizationUnitForTableDropdown(),
        //        BIProcessBusinessImpactList = await _biProcessesAppService.GetAllBusinessImpactForTableDropdown(),

        //    };

        //    return PartialView("_CreateOrEditModal", viewModel);
        //}

        public async Task<PartialViewResult> CreateOrEditModal(int id, string Activityname, int ImpactId)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;
            ViewBag.rId = ImpactId;

            getBIProcessForEditOutput = await _biProcessesAppService.GetAllBIProcess(new EntityDto { Id = (int)id });

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcesses = getBIProcessForEditOutput.BIProcesses,
                RiskActivityId = id,
                RiskActivityActivity = Activityname,
            };
            return PartialView("_CreateOrEditModal", viewModel);
        }

        [HttpPost]
        public async Task<ViewComponentResult> UpdateProcessVC(int Id, int ImpactId)
        {

            return ViewComponent("Process", new { Id = Id, ImpactId = ImpactId });
        }

        //public async Task<PartialViewResult> RiskPartial(int id)
        //{
        //    GetRiskHazardForEditOutput getRiskHazardForEditOutput;
        //    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskHazardForView(id);

        //    var viewModel = new CreateOrEditRiskHazardModalViewModel()
        //    {
        //        RiskHazard = getRiskHazardForEditOutput.RiskHazard,
        //        RiskImpactTitle = getRiskHazardForEditOutput.RiskImpactTitle,
        //        RiskTypeTitle = getRiskHazardForEditOutput.RiskTypeTitle,
        //        //RiskActivityActivity = getRiskHazardForEditOutput.RiskActivityActivity,
        //        EstimatedLossValueList = await _riskHazardsAppService.GetAllEstimatedLossValueForTableDropdown(),
        //        RiskHazardRiskImpactList = await _riskHazardsAppService.GetAllRiskImpactForTableDropdown(),
        //        RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(getRiskHazardForEditOutput.RiskHazard.RiskActivityId),
        //        Participant = await _riskHazardsAppService.UserListWithDepartment(),

        //    };
        //    //ViewBag.Users = new MultiSelectList(await _riskHazardsAppService.UserListWithDepartment(), "Id", "FullName", getRiskHazardForEditOutput.RiskHazard.MemberedParticipant.ToArray(), "Department");

        //    return PartialView("_RiskPartial", viewModel);
        //}

        //public async Task<PartialViewResult> UpdateModal(int id)
        //{
        //    GetRiskHazardForEditOutput getRiskHazardForEditOutput;
        //    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskHazardForView(id);

        //    var viewModel = new CreateOrEditRiskHazardModalViewModel()
        //    {
        //        RiskHazard = getRiskHazardForEditOutput.RiskHazard,
        //        RiskImpactTitle = getRiskHazardForEditOutput.RiskImpactTitle,
        //        RiskTypeTitle = getRiskHazardForEditOutput.RiskTypeTitle,
        //        //RiskActivityActivity = getRiskHazardForEditOutput.RiskActivityActivity,
        //        //  EstimatedLossValueList = await _riskHazardsAppService.GetAllEstimatedLossValueForTableDropdown(),

        //        RiskHazardRiskImpactList = await _riskHazardsAppService.GetAllRiskImpactForTableDropdown(),
        //        RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(getRiskHazardForEditOutput.RiskHazard.RiskActivityId),
        //        Participant = await _riskHazardsAppService.UserListWithDepartment(),

        //    };
        //    //ViewBag.Users = new MultiSelectList(await _riskHazardsAppService.UserListWithDepartment(), "Id", "FullName", getRiskHazardForEditOutput.RiskHazard.MemberedParticipant.ToArray(), "Department");

        //    return PartialView("UpdateModal", viewModel);
        //}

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