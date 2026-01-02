using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Extensions;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using GRC.Inspection.Dtos;
using GRC.Organizations.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Web.Areas.App.Models.BIProcesses;
using GRC.Web.Areas.App.Models.BusinessImpacts;
using GRC.Web.Areas.App.Models.Incidents;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using static Abp.Zero.Configuration.AbpZeroSettingNames;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BusinessImpacts)]
    public class BusinessImpactsController : GRCControllerBase
    {
        private readonly IBusinessImpactsAppService _businessImpactsAppService;
        private readonly IBIProcessesAppService _biProcessesAppService;
        private readonly IBIVendorsAppService _biVendorsAppService;
        private readonly IBCPlansAppService _bcPlansAppService;

        public BusinessImpactsController(IBIProcessesAppService biProcessesAppService, IBusinessImpactsAppService businessImpactsAppService, IBIVendorsAppService biVendorsAppService, IBCPlansAppService bcPlansAppService)
        {
            _biProcessesAppService = biProcessesAppService;
            _businessImpactsAppService = businessImpactsAppService;
            _biVendorsAppService = biVendorsAppService;
            _bcPlansAppService = bcPlansAppService;

        }
        public ActionResult Setup()
        {

            var model = new BusinessImpactsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
        public ActionResult Index()
        {
            var model = new BusinessImpactsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<ActionResult> Dependency()
        {
            var model = new BusinessImpactsViewModel
            {
                OrganizationUnits = await _businessImpactsAppService.GetCompanies(),
                FilterText = ""
            };

            return View(model);
        }

        public async Task<JsonResult> GetCompanies()
        {
            try
            {
                // Get organization units (companies) for dropdown
                var companies = await _businessImpactsAppService.GetCompanies();
                return Json(new { success = true, result = companies });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<PartialViewResult> GetDepartments(long Id)
        {
            var viewModel = new BusinessImpactsViewModel()
            {
                OrganizationUnits = await _businessImpactsAppService.GetAllOrganizationUnitProcessesForTableDropdown(Id),
            };

            return PartialView("_GetDepartments", viewModel);
        }

        public async Task<PartialViewResult> DependencyBook(int? id)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;

            getBIProcessForEditOutput = await _businessImpactsAppService.GetAllBIProcess(id);

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                Processes = getBIProcessForEditOutput.Processes,
                RiskActivityId = id,
            };

            return PartialView("_DependencyBook", viewModel);
        }

        public async Task<PartialViewResult> DependencyModal(int processId,string processName,int? departmentId,string departmentName)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;
            getBIProcessForEditOutput = await _biProcessesAppService.GetProcessForView(processId);
            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BusinessImpactOrganizationUnitList = await _businessImpactsAppService.GetAllOrganizationUnitForTableDropdown(),
                BIVendorVendorList = await _biVendorsAppService.GetAllVendorForTableDropdown(),
                BIProcess = getBIProcessForEditOutput.BIProcess,
                RiskActivityActivity = departmentName,
                RiskActivityId = departmentId,

            };
            return PartialView("_DependencyModal", viewModel);
        }
       
        public async Task<ActionResult> ExportDependenciesReport(long companyId)
        {
            try
            {
                // Implementation for exporting dependencies report
                var reportUrl = ""; // Generate report and get URL
                return Json(new { success = true, fileUrl = reportUrl });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveProcessDependencies(int processId, string upstreamDependencies, string downstreamDependencies, string externalDependencies)
        {
            try
            {
                // Save dependencies to BIGeneral table (authoritative source)
                // This will make ProcessVC load from BIGeneral on subsequent visits
                await _businessImpactsAppService.SaveProcessDependencies(processId, upstreamDependencies, downstreamDependencies, externalDependencies);
                return Json(new { success = true, message = "All dependencies (upstream, downstream, and external) saved successfully to BIGeneral table" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetAllDepartments(long companyId)
        {
            try
            {
                var departments = await _businessImpactsAppService.GetAllOrganizationUnitDepartmentsForTableDropdown(companyId);
                return Json(new { success = true, result = departments });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> GetProcessesByDepartments([FromBody] GetProcessesByDepartmentsRequest request)
        {
            try
            {
                var departmentIds = request?.DepartmentIds ?? new int[0];
                var processes = await _businessImpactsAppService.GetProcessesByDepartments(departmentIds);
                return Json(new { success = true, result = processes });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class GetProcessesByDepartmentsRequest
        {
            public int[] DepartmentIds { get; set; }
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BusinessImpacts_Create, AppPermissions.Pages_BusinessImpacts_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetBusinessImpactForEditOutput getBusinessImpactForEditOutput;

            if (id.HasValue)
            {
                getBusinessImpactForEditOutput = await _businessImpactsAppService.GetBusinessImpactForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBusinessImpactForEditOutput = new GetBusinessImpactForEditOutput
                {
                    BusinessImpact = new CreateOrEditBusinessImpactDto()
                };
                getBusinessImpactForEditOutput.BusinessImpact.NextReviewDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditBusinessImpactViewModel()
            {
                BusinessImpact = getBusinessImpactForEditOutput.BusinessImpact,
                BusinessImpactOrganizationUnitList = await _businessImpactsAppService.GetAllOrganizationUnitForTableDropdown(),
                OrganizationUnits = getBusinessImpactForEditOutput.BusinessImpact.OrganizationUnits != null ? getBusinessImpactForEditOutput.BusinessImpact.OrganizationUnits.Split(',').Select(item => { long.TryParse(item, out long id); return id; }).ToArray() : null,
                BusinessImpactTblTeamList = await _businessImpactsAppService.GetAllTblTeamForTableDropdown(),
                Teams = getBusinessImpactForEditOutput.BusinessImpact.Teams != null ? getBusinessImpactForEditOutput.BusinessImpact.Teams.Split(',').Select(item => { int.TryParse(item, out int id); return id; }).ToArray() : null

            };
            return View(viewModel);
        }
        [HttpGet]
        public async Task<ViewComponentResult> UpdateDepartmentsVC(string Departments, int? businessImpactId)
        {
            long[] longOrganizationUnits = Departments.Split(',').Select(item => long.TryParse(item.Trim(), out long id) ? id : 0).ToArray();
            return ViewComponent("BusinessImpactDepartments", new { Departments = longOrganizationUnits , businessImpactId= businessImpactId });
        }

        [HttpPost]
        public async Task<JsonResult> GetTeamDetails(int[] teamIds)
        {
            try
            {
                var teamDetails = await _bcPlansAppService.GetTeamDetails(teamIds);
                return Json(new { success = true, data = teamDetails });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        public async Task<IActionResult> BusinessImpactReport(int? id)
        {
            GetBusinessImpactForEditOutput getBusinessImpactForEditOutput;
            getBusinessImpactForEditOutput = await _businessImpactsAppService.GetBusinessImpactForEdit(new EntityDto { Id = (int)id });
            var Team = getBusinessImpactForEditOutput.BusinessImpact.Teams != null ? getBusinessImpactForEditOutput.BusinessImpact.Teams.Split(',').Select(item => { int.TryParse(item, out int id); return id; }).ToArray() : null;
            long[] departemnt = getBusinessImpactForEditOutput.BusinessImpact.Teams != null ? getBusinessImpactForEditOutput.BusinessImpact.OrganizationUnits.Split(',').Select(item => { long.TryParse(item, out long id); return id; }).ToArray() : null;
            var biprocess =  await _businessImpactsAppService.GetAllDepartmentWithBIProcess(departemnt, null) ;
            var obj = JsonConvert.DeserializeObject<DynamicFormRoot>(getBusinessImpactForEditOutput.BusinessImpact.DynamicJson);
            
           

            var teamDetails = await _bcPlansAppService.GetTeamDetails(Team);

            var viewModel = new GetBusinessImpactViewReportDto()
            {
                BusinessImpact = getBusinessImpactForEditOutput.BusinessImpact,
                BusinessImpactOrganizationUnitList = await _businessImpactsAppService.GetAllOrganizationUnitForTableDropdown(),
                OrganizationUnits = getBusinessImpactForEditOutput.BusinessImpact.OrganizationUnits != null ? getBusinessImpactForEditOutput.BusinessImpact.OrganizationUnits.Split(',').Select(item => { long.TryParse(item, out long id); return id; }).ToArray() : null,
                BusinessImpactTblTeamList = await _businessImpactsAppService.GetAllTblTeamForTableDropdown(),
                Teams = getBusinessImpactForEditOutput.BusinessImpact.Teams != null ? getBusinessImpactForEditOutput.BusinessImpact.Teams.Split(',').Select(item => { int.TryParse(item, out int id); return id; }).ToArray() : null,
                BusinessImpactTblTeamMemberList = teamDetails,
                DepartmentWithBIProcesses = biprocess,
                DynamicJsonData = obj,
                TenantId = AbpSession.TenantId,
                UserId = (int?)AbpSession.UserId
            };
            var report = new BusinessImpactAnalysisReport();
            
            report.DataSource = new List<GetBusinessImpactViewReportDto> { viewModel };
            return View(report);
        }
    }
}