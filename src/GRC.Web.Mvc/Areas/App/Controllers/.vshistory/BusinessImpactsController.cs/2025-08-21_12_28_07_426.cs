using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BusinessImpacts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Web.Areas.App.Models.Incidents;
using static Abp.Zero.Configuration.AbpZeroSettingNames;
using GRC.TrainingManagement.Dtos;
using System.Linq;
using GRC.Inspection.Dtos;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BusinessImpacts)]
    public class BusinessImpactsController : GRCControllerBase
    {
        private readonly IBusinessImpactsAppService _businessImpactsAppService;

        public BusinessImpactsController(IBusinessImpactsAppService businessImpactsAppService)
        {
            _businessImpactsAppService = businessImpactsAppService;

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
                OrganizationUnits = await _businessImpactsAppService.GetCompanies();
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

        public async Task<PartialViewResult> GetDepartmentDependencies(long Id)
        {
            var viewModel = new BusinessImpactsViewModel()
            {
                // Get departments for the selected company
                DepartmentList = await _businessImpactsAppService.GetAllOrganizationUnitDepartmentsForTableDropdown(Id),
            };

            return PartialView("_GetDepartmentDependencies", viewModel);
        }

        public async Task<PartialViewResult> GetDepartmentDependencyContent(int departmentId, string departmentName)
        {
            var viewModel = new BusinessImpactsViewModel()
            {
                // Get processes for the selected department
                ProcessesList = await _businessImpactsAppService.GetProcessesByDepartment(departmentId),
                SelectedDepartmentId = departmentId,
                SelectedDepartmentName = departmentName
            };

            return PartialView("_GetDepartmentDependencyContent", viewModel);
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
        public async Task<JsonResult> SaveProcessDependencies(int processId, string upstreamDependencies, string downstreamDependencies)
        {
            try
            {
                // Save dependencies to BIGeneral table (authoritative source)
                // This will make ProcessVC load from BIGeneral on subsequent visits
                await _businessImpactsAppService.SaveProcessDependencies(processId, upstreamDependencies, downstreamDependencies);
                return Json(new { success = true, message = "Dependencies saved successfully to BIGeneral table" });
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
        public async Task<JsonResult> GetProcessesByDepartments(int[] departmentIds)
        {
            try
            {
                var processes = await _businessImpactsAppService.GetProcessesByDepartments(departmentIds);
                return Json(new { success = true, result = processes });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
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
    }
}