using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProjectRisks;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ProjectRisks)]
    public class ProjectRisksController : GRCControllerBase
    {
        private readonly IProjectRisksAppService _projectRisksAppService;

        public ProjectRisksController(IProjectRisksAppService projectRisksAppService)
        {
            _projectRisksAppService = projectRisksAppService;

        }

        public ActionResult Index()
        {
            var model = new ProjectRisksViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ProjectRisks_Create, AppPermissions.Pages_ProjectRisks_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetProjectRiskForEditOutput getProjectRiskForEditOutput;

            if (id.HasValue)
            {
                getProjectRiskForEditOutput = await _projectRisksAppService.GetProjectRiskForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getProjectRiskForEditOutput = new GetProjectRiskForEditOutput
                {
                    ProjectRisk = new CreateOrEditProjectRiskDto()
                };
            }

            var viewModel = new CreateOrEditProjectRiskModalViewModel()
            {
                ProjectRisk = getProjectRiskForEditOutput.ProjectRisk,
                ProjectSubTypeTitle = getProjectRiskForEditOutput.ProjectSubTypeTitle,
                ProjectRiskProjectSubTypeList = await _projectRisksAppService.GetAllProjectSubTypeForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        //public async Task<PartialViewResult> ViewProjectRiskModal(int id)
        //{
        //    var getProjectRiskForViewDto = await _projectRisksAppService.GetProjectRiskForView(id);

        //    var model = new ProjectRiskViewModel()
        //    {
        //        ProjectRisk = getProjectRiskForViewDto.ProjectRisk
        //        ,
        //        ProjectSubTypeTitle = getProjectRiskForViewDto.ProjectSubTypeTitle

        //    };

        //    return PartialView("_ViewProjectRiskModal", model);
        //}

    }
}