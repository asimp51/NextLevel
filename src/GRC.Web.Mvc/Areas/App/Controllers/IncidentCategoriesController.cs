using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentCategories)]
    public class IncidentCategoriesController : GRCControllerBase
    {
        private readonly IIncidentCategoriesAppService _incidentCategoriesAppService;

        public IncidentCategoriesController(IIncidentCategoriesAppService incidentCategoriesAppService)
        {
            _incidentCategoriesAppService = incidentCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentCategories_Create, AppPermissions.Pages_IncidentCategories_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentCategoryForEditOutput getIncidentCategoryForEditOutput;

				if (id.HasValue){
					getIncidentCategoryForEditOutput = await _incidentCategoriesAppService.GetIncidentCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentCategoryForEditOutput = new GetIncidentCategoryForEditOutput{
						IncidentCategory = new CreateOrEditIncidentCategoryDto()
					};
				}

				var viewModel = new CreateOrEditIncidentCategoryModalViewModel()
				{
					IncidentCategory = getIncidentCategoryForEditOutput.IncidentCategory,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentCategoryModal(int id)
        {
			var getIncidentCategoryForViewDto = await _incidentCategoriesAppService.GetIncidentCategoryForView(id);

            var model = new IncidentCategoryViewModel()
            {
                IncidentCategory = getIncidentCategoryForViewDto.IncidentCategory
            };

            return PartialView("_ViewIncidentCategoryModal", model);
        }


    }
}