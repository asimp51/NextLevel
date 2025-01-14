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