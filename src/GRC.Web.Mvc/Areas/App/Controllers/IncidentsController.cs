using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Incidents;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Incidents)]
    public class IncidentsController : GRCControllerBase
    {
        private readonly IIncidentsAppService _incidentsAppService;

        public IncidentsController(IIncidentsAppService incidentsAppService)
        {
            _incidentsAppService = incidentsAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }


        [HttpPost]
        public async Task<PartialViewResult> Filter()
        {
            //ViewBag.SiteDDL = _hseSiteRepository.GetAll()
            //.Select(site => new HSESubHSECategoryLookupTableDto
            //{
            //    Id = site.Id,
            //    DisplayName = site == null || site.SiteName == null ? "" : site.SiteName.ToString()
            //}).ToList();

            //ViewBag.CategoryDDL = _hseCategoryRepository.GetAll()
            //    .Select(category => new HSESubHSECategoryLookupTableDto
            //    {
            //        Id = category.Id,
            //        DisplayName = category == null || category.Name == null ? "" : category.Name.ToString()
            //    }).ToList();
            return PartialView("_Filter");
        }
        [HttpPost]
        public async Task<PartialViewResult> SelectIcon()
        {

            return PartialView("_SelectIcon");
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC(DateTime? startDate, DateTime? endDate, List<int?> sites, List<int?> categories)
        {

            return ViewComponent("IncidentStats", new { startDate = startDate, endDate = endDate, sites = sites, categories = categories });
        }
        public ActionResult Setup()
        {

            var model = new IncidentsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Incidents_Create, AppPermissions.Pages_Incidents_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetIncidentForEditOutput getIncidentForEditOutput;

				if (id.HasValue){
					getIncidentForEditOutput = await _incidentsAppService.GetIncidentForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentForEditOutput = new GetIncidentForEditOutput{
						Incident = new CreateOrEditIncidentDto()
					};
				getIncidentForEditOutput.Incident.DueDate = DateTime.Now;
				getIncidentForEditOutput.Incident.IncidentDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditIncidentViewModel()
				{
					Incident = getIncidentForEditOutput.Incident,
					UserName = getIncidentForEditOutput.UserName,
					IncidentCategoryCategoryName = getIncidentForEditOutput.IncidentCategoryCategoryName,
					IncidentSubCategoryName = getIncidentForEditOutput.IncidentSubCategoryName,
					UserName2 = getIncidentForEditOutput.UserName2,
					UserName3 = getIncidentForEditOutput.UserName3,
					IncidentAnalysisName = getIncidentForEditOutput.IncidentAnalysisName,
					IncidentTreatmentName = getIncidentForEditOutput.IncidentTreatmentName,
					IncidentUserList = await _incidentsAppService.GetAllUserForTableDropdown(),
					IncidentIncidentCategoryList = await _incidentsAppService.GetAllIncidentCategoryForTableDropdown(),
					IncidentIncidentSubCategoryList = await _incidentsAppService.GetAllIncidentSubCategoryForTableDropdown(),
					IncidentIncidentAnalysisList = await _incidentsAppService.GetAllIncidentAnalysisForTableDropdown(),
					IncidentIncidentTreatmentList = await _incidentsAppService.GetAllIncidentTreatmentForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewIncident(int id)
        {
			var getIncidentForViewDto = await _incidentsAppService.GetIncidentForView(id);

            var model = new IncidentViewModel()
            {
                Incident = getIncidentForViewDto.Incident
                , UserName = getIncidentForViewDto.UserName 

                , IncidentCategoryCategoryName = getIncidentForViewDto.IncidentCategoryCategoryName 

                , IncidentSubCategoryName = getIncidentForViewDto.IncidentSubCategoryName 

                , UserName2 = getIncidentForViewDto.UserName2 

                , UserName3 = getIncidentForViewDto.UserName3 

                , IncidentAnalysisName = getIncidentForViewDto.IncidentAnalysisName 

                , IncidentTreatmentName = getIncidentForViewDto.IncidentTreatmentName 

            };

            return View(model);
        }


    }
}