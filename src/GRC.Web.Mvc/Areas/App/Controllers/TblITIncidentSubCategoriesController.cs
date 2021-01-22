using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblITIncidentSubCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ISMS.Master;
using GRC.ISMS.Master.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblITIncidentSubCategories)]
    public class TblITIncidentSubCategoriesController : GRCControllerBase
    {
        private readonly ITblITIncidentSubCategoriesAppService _tblITIncidentSubCategoriesAppService;

        public TblITIncidentSubCategoriesController(ITblITIncidentSubCategoriesAppService tblITIncidentSubCategoriesAppService)
        {
            _tblITIncidentSubCategoriesAppService = tblITIncidentSubCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblITIncidentSubCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblITIncidentSubCategories_Create, AppPermissions.Pages_TblITIncidentSubCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblITIncidentSubCategoryForEditOutput getTblITIncidentSubCategoryForEditOutput;

				if (id.HasValue){
					getTblITIncidentSubCategoryForEditOutput = await _tblITIncidentSubCategoriesAppService.GetTblITIncidentSubCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblITIncidentSubCategoryForEditOutput = new GetTblITIncidentSubCategoryForEditOutput{
						TblITIncidentSubCategory = new CreateOrEditTblITIncidentSubCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblITIncidentSubCategoryViewModel()
				{
					TblITIncidentSubCategory = getTblITIncidentSubCategoryForEditOutput.TblITIncidentSubCategory,
					TblITIncidentCategoryIncidentCategory = getTblITIncidentSubCategoryForEditOutput.TblITIncidentCategoryIncidentCategory,
					TblITIncidentSubCategoryTblITIncidentCategoryList = await _tblITIncidentSubCategoriesAppService.GetAllTblITIncidentCategoryForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblITIncidentSubCategory(int id)
        {
			var getTblITIncidentSubCategoryForViewDto = await _tblITIncidentSubCategoriesAppService.GetTblITIncidentSubCategoryForView(id);

            var model = new TblITIncidentSubCategoryViewModel()
            {
                TblITIncidentSubCategory = getTblITIncidentSubCategoryForViewDto.TblITIncidentSubCategory
                , TblITIncidentCategoryIncidentCategory = getTblITIncidentSubCategoryForViewDto.TblITIncidentCategoryIncidentCategory 

            };

            return View(model);
        }


    }
}