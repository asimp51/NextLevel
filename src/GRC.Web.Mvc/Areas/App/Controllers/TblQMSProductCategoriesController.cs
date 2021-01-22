using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSProductCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.Operations;
using GRC.QMS.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSProductCategories)]
    public class TblQMSProductCategoriesController : GRCControllerBase
    {
        private readonly ITblQMSProductCategoriesAppService _tblQMSProductCategoriesAppService;

        public TblQMSProductCategoriesController(ITblQMSProductCategoriesAppService tblQMSProductCategoriesAppService)
        {
            _tblQMSProductCategoriesAppService = tblQMSProductCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSProductCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblQMSProductCategories_Create, AppPermissions.Pages_TblQMSProductCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblQMSProductCategoryForEditOutput getTblQMSProductCategoryForEditOutput;

				if (id.HasValue){
					getTblQMSProductCategoryForEditOutput = await _tblQMSProductCategoriesAppService.GetTblQMSProductCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSProductCategoryForEditOutput = new GetTblQMSProductCategoryForEditOutput{
						TblQMSProductCategory = new CreateOrEditTblQMSProductCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSProductCategoryViewModel()
				{
					TblQMSProductCategory = getTblQMSProductCategoryForEditOutput.TblQMSProductCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblQMSProductCategory(int id)
        {
			var getTblQMSProductCategoryForViewDto = await _tblQMSProductCategoriesAppService.GetTblQMSProductCategoryForView(id);

            var model = new TblQMSProductCategoryViewModel()
            {
                TblQMSProductCategory = getTblQMSProductCategoryForViewDto.TblQMSProductCategory
            };

            return View(model);
        }


    }
}