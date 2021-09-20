using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSDocumentCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.DocumentControl;
using GRC.QMS.Master.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSDocumentCategories)]
    public class TblQMSDocumentCategoriesController : GRCControllerBase
    {
        private readonly ITblQMSDocumentCategoriesAppService _tblQMSDocumentCategoriesAppService;

        public TblQMSDocumentCategoriesController(ITblQMSDocumentCategoriesAppService tblQMSDocumentCategoriesAppService)
        {
            _tblQMSDocumentCategoriesAppService = tblQMSDocumentCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSDocumentCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TblQMSDocumentCategories_Create, AppPermissions.Pages_TblQMSDocumentCategories_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTblQMSDocumentCategoryForEditOutput getTblQMSDocumentCategoryForEditOutput;

				if (id.HasValue){
					getTblQMSDocumentCategoryForEditOutput = await _tblQMSDocumentCategoriesAppService.GetTblQMSDocumentCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSDocumentCategoryForEditOutput = new GetTblQMSDocumentCategoryForEditOutput{
						TblQMSDocumentCategory = new CreateOrEditTblQMSDocumentCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSDocumentCategoryModalViewModel()
				{
					TblQMSDocumentCategory = getTblQMSDocumentCategoryForEditOutput.TblQMSDocumentCategory,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTblQMSDocumentCategoryModal(int id)
        {
			var getTblQMSDocumentCategoryForViewDto = await _tblQMSDocumentCategoriesAppService.GetTblQMSDocumentCategoryForView(id);

            var model = new TblQMSDocumentCategoryViewModel()
            {
                TblQMSDocumentCategory = getTblQMSDocumentCategoryForViewDto.TblQMSDocumentCategory
            };

            return PartialView("_ViewTblQMSDocumentCategoryModal", model);
        }


    }
}