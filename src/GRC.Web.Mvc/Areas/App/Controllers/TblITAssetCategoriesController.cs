using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblITAssetCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ISMS.Master;
using GRC.ISMS.Master.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblITAssetCategories)]
    public class TblITAssetCategoriesController : GRCControllerBase
    {
        private readonly ITblITAssetCategoriesAppService _tblITAssetCategoriesAppService;

        public TblITAssetCategoriesController(ITblITAssetCategoriesAppService tblITAssetCategoriesAppService)
        {
            _tblITAssetCategoriesAppService = tblITAssetCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblITAssetCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblITAssetCategories_Create, AppPermissions.Pages_TblITAssetCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblITAssetCategoryForEditOutput getTblITAssetCategoryForEditOutput;

				if (id.HasValue){
					getTblITAssetCategoryForEditOutput = await _tblITAssetCategoriesAppService.GetTblITAssetCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblITAssetCategoryForEditOutput = new GetTblITAssetCategoryForEditOutput{
						TblITAssetCategory = new CreateOrEditTblITAssetCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblITAssetCategoryViewModel()
				{
					TblITAssetCategory = getTblITAssetCategoryForEditOutput.TblITAssetCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblITAssetCategory(int id)
        {
			var getTblITAssetCategoryForViewDto = await _tblITAssetCategoriesAppService.GetTblITAssetCategoryForView(id);

            var model = new TblITAssetCategoryViewModel()
            {
                TblITAssetCategory = getTblITAssetCategoryForViewDto.TblITAssetCategory
            };

            return View(model);
        }


    }
}