using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblAssetCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ISMS;
using GRC.ISMS.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblAssetCategories)]
    public class TblAssetCategoriesController : GRCControllerBase
    {
        private readonly ITblAssetCategoriesAppService _tblAssetCategoriesAppService;

        public TblAssetCategoriesController(ITblAssetCategoriesAppService tblAssetCategoriesAppService)
        {
            _tblAssetCategoriesAppService = tblAssetCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblAssetCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblAssetCategories_Create, AppPermissions.Pages_TblAssetCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblAssetCategoryForEditOutput getTblAssetCategoryForEditOutput;

				if (id.HasValue){
					getTblAssetCategoryForEditOutput = await _tblAssetCategoriesAppService.GetTblAssetCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblAssetCategoryForEditOutput = new GetTblAssetCategoryForEditOutput{
						TblAssetCategory = new CreateOrEditTblAssetCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblAssetCategoryViewModel()
				{
					TblAssetCategory = getTblAssetCategoryForEditOutput.TblAssetCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblAssetCategory(int id)
        {
			var getTblAssetCategoryForViewDto = await _tblAssetCategoriesAppService.GetTblAssetCategoryForView(id);

            var model = new TblAssetCategoryViewModel()
            {
                TblAssetCategory = getTblAssetCategoryForViewDto.TblAssetCategory
            };

            return View(model);
        }


    }
}