using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentTypes)]
    public class DocumentTypesController : GRCControllerBase
    {
        private readonly IDocumentTypesAppService _documentTypesAppService;

        public DocumentTypesController(IDocumentTypesAppService documentTypesAppService)
        {
            _documentTypesAppService = documentTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new DocumentTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_DocumentTypes_Create, AppPermissions.Pages_DocumentTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetDocumentTypeForEditOutput getDocumentTypeForEditOutput;

				if (id.HasValue){
					getDocumentTypeForEditOutput = await _documentTypesAppService.GetDocumentTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDocumentTypeForEditOutput = new GetDocumentTypeForEditOutput{
						DocumentType = new CreateOrEditDocumentTypeDto()
					};
				}

				var viewModel = new CreateOrEditDocumentTypeViewModel()
				{
					DocumentType = getDocumentTypeForEditOutput.DocumentType,                
				};

				return View(viewModel);
			}
		[AbpMvcAuthorize(AppPermissions.Pages_DocumentTypes_Create, AppPermissions.Pages_DocumentTypes_Edit)]
		public async Task<PartialViewResult> CreateOrEditModal(int? id)
		{
			GetDocumentTypeForEditOutput getDocumentTypeForEditOutput;

			if (id.HasValue)
			{
				getDocumentTypeForEditOutput = await _documentTypesAppService.GetDocumentTypeForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getDocumentTypeForEditOutput = new GetDocumentTypeForEditOutput
				{
					DocumentType = new CreateOrEditDocumentTypeDto()
				};
			}

			var viewModel = new CreateOrEditDocumentTypeViewModel()
			{
				DocumentType = getDocumentTypeForEditOutput.DocumentType,
			};

			return PartialView("_CreateOrEditModal", viewModel);
		}

		public async Task<ActionResult> ViewDocumentType(int id)
        {
			var getDocumentTypeForViewDto = await _documentTypesAppService.GetDocumentTypeForView(id);

            var model = new DocumentTypeViewModel()
            {
                DocumentType = getDocumentTypeForViewDto.DocumentType
            };

            return View(model);
        }


    }
}