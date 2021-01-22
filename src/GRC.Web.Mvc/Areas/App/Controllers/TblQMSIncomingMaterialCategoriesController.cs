using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSIncomingMaterialCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.Operations;
using GRC.QMS.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSIncomingMaterialCategories)]
    public class TblQMSIncomingMaterialCategoriesController : GRCControllerBase
    {
        private readonly ITblQMSIncomingMaterialCategoriesAppService _tblQMSIncomingMaterialCategoriesAppService;

        public TblQMSIncomingMaterialCategoriesController(ITblQMSIncomingMaterialCategoriesAppService tblQMSIncomingMaterialCategoriesAppService)
        {
            _tblQMSIncomingMaterialCategoriesAppService = tblQMSIncomingMaterialCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSIncomingMaterialCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblQMSIncomingMaterialCategories_Create, AppPermissions.Pages_TblQMSIncomingMaterialCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblQMSIncomingMaterialCategoryForEditOutput getTblQMSIncomingMaterialCategoryForEditOutput;

				if (id.HasValue){
					getTblQMSIncomingMaterialCategoryForEditOutput = await _tblQMSIncomingMaterialCategoriesAppService.GetTblQMSIncomingMaterialCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSIncomingMaterialCategoryForEditOutput = new GetTblQMSIncomingMaterialCategoryForEditOutput{
						TblQMSIncomingMaterialCategory = new CreateOrEditTblQMSIncomingMaterialCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSIncomingMaterialCategoryViewModel()
				{
					TblQMSIncomingMaterialCategory = getTblQMSIncomingMaterialCategoryForEditOutput.TblQMSIncomingMaterialCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblQMSIncomingMaterialCategory(int id)
        {
			var getTblQMSIncomingMaterialCategoryForViewDto = await _tblQMSIncomingMaterialCategoriesAppService.GetTblQMSIncomingMaterialCategoryForView(id);

            var model = new TblQMSIncomingMaterialCategoryViewModel()
            {
                TblQMSIncomingMaterialCategory = getTblQMSIncomingMaterialCategoryForViewDto.TblQMSIncomingMaterialCategory
            };

            return View(model);
        }


    }
}