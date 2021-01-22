using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblAssetSubCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ISMS.Master;
using GRC.ISMS.Master.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblAssetSubCategories)]
    public class TblAssetSubCategoriesController : GRCControllerBase
    {
        private readonly ITblAssetSubCategoriesAppService _tblAssetSubCategoriesAppService;

        public TblAssetSubCategoriesController(ITblAssetSubCategoriesAppService tblAssetSubCategoriesAppService)
        {
            _tblAssetSubCategoriesAppService = tblAssetSubCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblAssetSubCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblAssetSubCategories_Create, AppPermissions.Pages_TblAssetSubCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblAssetSubCategoryForEditOutput getTblAssetSubCategoryForEditOutput;

				if (id.HasValue){
					getTblAssetSubCategoryForEditOutput = await _tblAssetSubCategoriesAppService.GetTblAssetSubCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblAssetSubCategoryForEditOutput = new GetTblAssetSubCategoryForEditOutput{
						TblAssetSubCategory = new CreateOrEditTblAssetSubCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblAssetSubCategoryViewModel()
				{
					TblAssetSubCategory = getTblAssetSubCategoryForEditOutput.TblAssetSubCategory,
					TblAssetCategoryAssetCategory = getTblAssetSubCategoryForEditOutput.TblAssetCategoryAssetCategory,
					TblAssetSubCategoryTblAssetCategoryList = await _tblAssetSubCategoriesAppService.GetAllTblAssetCategoryForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblAssetSubCategory(int id)
        {
			var getTblAssetSubCategoryForViewDto = await _tblAssetSubCategoriesAppService.GetTblAssetSubCategoryForView(id);

            var model = new TblAssetSubCategoryViewModel()
            {
                TblAssetSubCategory = getTblAssetSubCategoryForViewDto.TblAssetSubCategory
                , TblAssetCategoryAssetCategory = getTblAssetSubCategoryForViewDto.TblAssetCategoryAssetCategory 

            };

            return View(model);
        }


    }
}