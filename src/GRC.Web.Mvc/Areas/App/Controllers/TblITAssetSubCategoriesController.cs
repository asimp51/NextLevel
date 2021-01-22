using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblITAssetSubCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ISMS.Master;
using GRC.ISMS.Master.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblITAssetSubCategories)]
    public class TblITAssetSubCategoriesController : GRCControllerBase
    {
        private readonly ITblITAssetSubCategoriesAppService _tblITAssetSubCategoriesAppService;

        public TblITAssetSubCategoriesController(ITblITAssetSubCategoriesAppService tblITAssetSubCategoriesAppService)
        {
            _tblITAssetSubCategoriesAppService = tblITAssetSubCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblITAssetSubCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblITAssetSubCategories_Create, AppPermissions.Pages_TblITAssetSubCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblITAssetSubCategoryForEditOutput getTblITAssetSubCategoryForEditOutput;

				if (id.HasValue){
					getTblITAssetSubCategoryForEditOutput = await _tblITAssetSubCategoriesAppService.GetTblITAssetSubCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblITAssetSubCategoryForEditOutput = new GetTblITAssetSubCategoryForEditOutput{
						TblITAssetSubCategory = new CreateOrEditTblITAssetSubCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblITAssetSubCategoryViewModel()
				{
					TblITAssetSubCategory = getTblITAssetSubCategoryForEditOutput.TblITAssetSubCategory,
					TblAssetCategoryAssetCategory = getTblITAssetSubCategoryForEditOutput.TblAssetCategoryAssetCategory,
					TblITAssetSubCategoryTblAssetCategoryList = await _tblITAssetSubCategoriesAppService.GetAllTblAssetCategoryForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblITAssetSubCategory(int id)
        {
			var getTblITAssetSubCategoryForViewDto = await _tblITAssetSubCategoriesAppService.GetTblITAssetSubCategoryForView(id);

            var model = new TblITAssetSubCategoryViewModel()
            {
                TblITAssetSubCategory = getTblITAssetSubCategoryForViewDto.TblITAssetSubCategory
                , TblAssetCategoryAssetCategory = getTblITAssetSubCategoryForViewDto.TblAssetCategoryAssetCategory 

            };

            return View(model);
        }


    }
}