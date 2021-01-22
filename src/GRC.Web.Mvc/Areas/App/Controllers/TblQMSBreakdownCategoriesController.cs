using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSBreakdownCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.Operations;
using GRC.QMS.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSBreakdownCategories)]
    public class TblQMSBreakdownCategoriesController : GRCControllerBase
    {
        private readonly ITblQMSBreakdownCategoriesAppService _tblQMSBreakdownCategoriesAppService;

        public TblQMSBreakdownCategoriesController(ITblQMSBreakdownCategoriesAppService tblQMSBreakdownCategoriesAppService)
        {
            _tblQMSBreakdownCategoriesAppService = tblQMSBreakdownCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSBreakdownCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblQMSBreakdownCategories_Create, AppPermissions.Pages_TblQMSBreakdownCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblQMSBreakdownCategoryForEditOutput getTblQMSBreakdownCategoryForEditOutput;

				if (id.HasValue){
					getTblQMSBreakdownCategoryForEditOutput = await _tblQMSBreakdownCategoriesAppService.GetTblQMSBreakdownCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSBreakdownCategoryForEditOutput = new GetTblQMSBreakdownCategoryForEditOutput{
						TblQMSBreakdownCategory = new CreateOrEditTblQMSBreakdownCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSBreakdownCategoryViewModel()
				{
					TblQMSBreakdownCategory = getTblQMSBreakdownCategoryForEditOutput.TblQMSBreakdownCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblQMSBreakdownCategory(int id)
        {
			var getTblQMSBreakdownCategoryForViewDto = await _tblQMSBreakdownCategoriesAppService.GetTblQMSBreakdownCategoryForView(id);

            var model = new TblQMSBreakdownCategoryViewModel()
            {
                TblQMSBreakdownCategory = getTblQMSBreakdownCategoryForViewDto.TblQMSBreakdownCategory
            };

            return View(model);
        }


    }
}