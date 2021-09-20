using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentCategories)]
    public class DocumentCategoriesController : GRCControllerBase
    {
        private readonly IDocumentCategoriesAppService _documentCategoriesAppService;

        public DocumentCategoriesController(IDocumentCategoriesAppService documentCategoriesAppService)
        {
            _documentCategoriesAppService = documentCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new DocumentCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_DocumentCategories_Create, AppPermissions.Pages_DocumentCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetDocumentCategoryForEditOutput getDocumentCategoryForEditOutput;

				if (id.HasValue){
					getDocumentCategoryForEditOutput = await _documentCategoriesAppService.GetDocumentCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDocumentCategoryForEditOutput = new GetDocumentCategoryForEditOutput{
						DocumentCategory = new CreateOrEditDocumentCategoryDto()
					};
				}

				var viewModel = new CreateOrEditDocumentCategoryViewModel()
				{
					DocumentCategory = getDocumentCategoryForEditOutput.DocumentCategory,                
				};

				return View(viewModel);
			}
		[AbpMvcAuthorize(AppPermissions.Pages_DocumentCategories_Create, AppPermissions.Pages_DocumentCategories_Edit)]
		public async Task<PartialViewResult> CreateOrEditModal(int? id)
		{
			GetDocumentCategoryForEditOutput getDocumentCategoryForEditOutput;

			if (id.HasValue)
			{
				getDocumentCategoryForEditOutput = await _documentCategoriesAppService.GetDocumentCategoryForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getDocumentCategoryForEditOutput = new GetDocumentCategoryForEditOutput
				{
					DocumentCategory = new CreateOrEditDocumentCategoryDto()
				};
			}

			var viewModel = new CreateOrEditDocumentCategoryViewModel()
			{
				DocumentCategory = getDocumentCategoryForEditOutput.DocumentCategory,
			};


			return PartialView("_CreateOrEditModal", viewModel);
		}

		public async Task<ActionResult> ViewDocumentCategory(int id)
        {
			var getDocumentCategoryForViewDto = await _documentCategoriesAppService.GetDocumentCategoryForView(id);

            var model = new DocumentCategoryViewModel()
            {
                DocumentCategory = getDocumentCategoryForViewDto.DocumentCategory
            };

            return View(model);
        }


    }
}