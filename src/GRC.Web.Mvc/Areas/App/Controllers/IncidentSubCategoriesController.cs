using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IncidentSubCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IncidentSubCategories)]
    public class IncidentSubCategoriesController : GRCControllerBase
    {
        private readonly IIncidentSubCategoriesAppService _incidentSubCategoriesAppService;

        public IncidentSubCategoriesController(IIncidentSubCategoriesAppService incidentSubCategoriesAppService)
        {
            _incidentSubCategoriesAppService = incidentSubCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new IncidentSubCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_IncidentSubCategories_Create, AppPermissions.Pages_IncidentSubCategories_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetIncidentSubCategoryForEditOutput getIncidentSubCategoryForEditOutput;

				if (id.HasValue){
					getIncidentSubCategoryForEditOutput = await _incidentSubCategoriesAppService.GetIncidentSubCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getIncidentSubCategoryForEditOutput = new GetIncidentSubCategoryForEditOutput{
						IncidentSubCategory = new CreateOrEditIncidentSubCategoryDto()
					};
				}

				var viewModel = new CreateOrEditIncidentSubCategoryModalViewModel()
				{
					IncidentSubCategory = getIncidentSubCategoryForEditOutput.IncidentSubCategory,
					IncidentCategoryCategoryName = getIncidentSubCategoryForEditOutput.IncidentCategoryCategoryName,
					IncidentSubCategoryIncidentCategoryList = await _incidentSubCategoriesAppService.GetAllIncidentCategoryForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewIncidentSubCategoryModal(int id)
        {
			var getIncidentSubCategoryForViewDto = await _incidentSubCategoriesAppService.GetIncidentSubCategoryForView(id);

            var model = new IncidentSubCategoryViewModel()
            {
                IncidentSubCategory = getIncidentSubCategoryForViewDto.IncidentSubCategory
                , IncidentCategoryCategoryName = getIncidentSubCategoryForViewDto.IncidentCategoryCategoryName 

            };

            return PartialView("_ViewIncidentSubCategoryModal", model);
        }


    }
}