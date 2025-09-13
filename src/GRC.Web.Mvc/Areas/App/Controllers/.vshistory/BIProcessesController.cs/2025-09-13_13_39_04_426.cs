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
using System.Collections.Generic;
using GRC.Dto;
using Abp.Domain.Repositories;
using Abp.Organizations;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.LookUps.Dtos;
using DocumentFormat.OpenXml.Bibliography;
using System.Linq;
using GraphQL;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class BIProcessesController : GRCControllerBase
    {
        private readonly IBIProcessesAppService _biProcessesAppService;
        private readonly IBIGeneralsAppService _biGeneralsAppService;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<BIProcess> _biProcessRepository;


        public BIProcessesController(IRepository<BIProcess> biProcessRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IBIProcessesAppService biProcessesAppService, IBIGeneralsAppService biGeneralsAppService)
        {
            _biProcessesAppService = biProcessesAppService;
            _biGeneralsAppService = biGeneralsAppService;
            _organizationUnitRepository = organizationUnitRepository;
            _biProcessRepository = biProcessRepository;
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

        public async Task<PartialViewResult> CreateOrEditModal(long[] id, string Activityname, int ImpactId)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;
            ViewBag.rId = ImpactId;

            getBIProcessForEditOutput = await _biProcessesAppService.GetAllBIProcess(id,null);

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcesses = getBIProcessForEditOutput.BIProcesses,
                RiskActivityId = (int)id[0],
                RiskActivityActivity = Activityname,
            };
            return PartialView("_CreateOrEditModal", viewModel);
        }

        [HttpPost]
        public async Task<ViewComponentResult> UpdateProcessVC(int Id)
        {

            return ViewComponent("Process", new { Id = Id });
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


        public async Task<PartialViewResult> UpdateDependency(long[] Departments, int? type)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;

            getBIProcessForEditOutput = await _biProcessesAppService.GetAllBIProcess(Departments, type);

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcesses = getBIProcessForEditOutput.BIProcesses,
            };


            return PartialView("_UpdateDependency", viewModel);
        }


        public async Task<PartialViewResult> AddOrEdit(long[] id, string Activityname)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;

            getBIProcessForEditOutput = await _biProcessesAppService.GetAllBIProcess(id, null);

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcesses = getBIProcessForEditOutput.BIProcesses,
                RiskActivityId = (int)id[0],
                RiskActivityActivity = Activityname,
            };


            return PartialView("AddOrEdit", viewModel);
        }

        [HttpPost]
        public async Task<JsonResult> GetProcessesForDependencyDropdown(long[] departmentIds)
        {
            try
            {
                var result = await _biProcessesAppService.GetProcessesGroupedByDepartment(departmentIds);
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<PartialViewResult> ViewDependencyModal(int processId, string processName)
        {
           // GetBIProcessForEditOutput getBIProcessForEditOutput;

           
            //    getBIProcessForEditOutput = await _biProcessesAppService.GetBIProcessForEdit(new EntityDto { Id = (int)processId });
         

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
          //      BIProcess = getBIProcessForEditOutput.BIProcess,
                RiskActivityActivity = processName,
            };

            return PartialView("_ViewDependencyModal", viewModel);
            
        }


        [HttpPost]
        public async Task<JsonResult> GetProcessDependencies(int processId)
        {
            try
           {
                var result = await _biGeneralsAppService.GetProcessDependencies(processId);
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}