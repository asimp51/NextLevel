using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ERMAssessments;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ERMAssessments)]
    public class ERMAssessmentsController : GRCControllerBase
    {
        private readonly IERMAssessmentsAppService _ermAssessmentsAppService;

        public ERMAssessmentsController(IERMAssessmentsAppService ermAssessmentsAppService)
        {
            _ermAssessmentsAppService = ermAssessmentsAppService;

        }

        public ActionResult Index()
        {
            var model = new ERMAssessmentsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ERMAssessments_Create, AppPermissions.Pages_ERMAssessments_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetERMAssessmentForEditOutput getERMAssessmentForEditOutput;

            if (id.HasValue)
            {
                getERMAssessmentForEditOutput = await _ermAssessmentsAppService.GetERMAssessmentForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getERMAssessmentForEditOutput = new GetERMAssessmentForEditOutput
                {
                    ERMAssessment = new CreateOrEditERMAssessmentDto()
                };
            }

            var viewModel = new CreateOrEditERMAssessmentViewModel()
            {
                ERMAssessment = getERMAssessmentForEditOutput.ERMAssessment,
                OrganizationUnitDisplayName = getERMAssessmentForEditOutput.OrganizationUnitDisplayName,
                ERMAssessmentOrganizationUnitList = await _ermAssessmentsAppService.GetAllOrganizationUnitForTableDropdown(),
            };

            return View(viewModel);
        }

    }
}