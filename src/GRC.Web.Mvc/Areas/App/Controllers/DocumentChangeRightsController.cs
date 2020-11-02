using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentChangeRights;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentChangeRights)]
    public class DocumentChangeRightsController : GRCControllerBase
    {
        private readonly IDocumentChangeRightsAppService _documentChangeRightsAppService;

        public DocumentChangeRightsController(IDocumentChangeRightsAppService documentChangeRightsAppService)
        {
            _documentChangeRightsAppService = documentChangeRightsAppService;
        }

        public ActionResult Index()
        {
            var model = new DocumentChangeRightsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_DocumentChangeRights_Create, AppPermissions.Pages_DocumentChangeRights_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetDocumentChangeRightForEditOutput getDocumentChangeRightForEditOutput;

				if (id.HasValue){
					getDocumentChangeRightForEditOutput = await _documentChangeRightsAppService.GetDocumentChangeRightForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDocumentChangeRightForEditOutput = new GetDocumentChangeRightForEditOutput{
						DocumentChangeRight = new CreateOrEditDocumentChangeRightDto()
					};
				}

				var viewModel = new CreateOrEditDocumentChangeRightViewModel()
				{
					DocumentChangeRight = getDocumentChangeRightForEditOutput.DocumentChangeRight,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewDocumentChangeRight(int id)
        {
			var getDocumentChangeRightForViewDto = await _documentChangeRightsAppService.GetDocumentChangeRightForView(id);

            var model = new DocumentChangeRightViewModel()
            {
                DocumentChangeRight = getDocumentChangeRightForViewDto.DocumentChangeRight
            };

            return View(model);
        }


    }
}