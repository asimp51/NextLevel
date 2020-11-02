using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentViewRights;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentViewRights)]
    public class DocumentViewRightsController : GRCControllerBase
    {
        private readonly IDocumentViewRightsAppService _documentViewRightsAppService;

        public DocumentViewRightsController(IDocumentViewRightsAppService documentViewRightsAppService)
        {
            _documentViewRightsAppService = documentViewRightsAppService;
        }

        public ActionResult Index()
        {
            var model = new DocumentViewRightsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_DocumentViewRights_Create, AppPermissions.Pages_DocumentViewRights_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetDocumentViewRightForEditOutput getDocumentViewRightForEditOutput;

				if (id.HasValue){
					getDocumentViewRightForEditOutput = await _documentViewRightsAppService.GetDocumentViewRightForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDocumentViewRightForEditOutput = new GetDocumentViewRightForEditOutput{
						DocumentViewRight = new CreateOrEditDocumentViewRightDto()
					};
				}

				var viewModel = new CreateOrEditDocumentViewRightModalViewModel()
				{
					DocumentViewRight = getDocumentViewRightForEditOutput.DocumentViewRight,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewDocumentViewRightModal(int id)
        {
			var getDocumentViewRightForViewDto = await _documentViewRightsAppService.GetDocumentViewRightForView(id);

            var model = new DocumentViewRightViewModel()
            {
                DocumentViewRight = getDocumentViewRightForViewDto.DocumentViewRight
            };

            return PartialView("_ViewDocumentViewRightModal", model);
        }


    }
}