using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentFlowLines;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentFlowLines)]
    public class DocumentFlowLinesController : GRCControllerBase
    {
        private readonly IDocumentFlowLinesAppService _documentFlowLinesAppService;

        public DocumentFlowLinesController(IDocumentFlowLinesAppService documentFlowLinesAppService)
        {
            _documentFlowLinesAppService = documentFlowLinesAppService;
        }

        public ActionResult Index()
        {
            var model = new DocumentFlowLinesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_DocumentFlowLines_Create, AppPermissions.Pages_DocumentFlowLines_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetDocumentFlowLineForEditOutput getDocumentFlowLineForEditOutput;

				if (id.HasValue){
					getDocumentFlowLineForEditOutput = await _documentFlowLinesAppService.GetDocumentFlowLineForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDocumentFlowLineForEditOutput = new GetDocumentFlowLineForEditOutput{
						DocumentFlowLine = new CreateOrEditDocumentFlowLineDto()
					};
				}

				var viewModel = new CreateOrEditDocumentFlowLineModalViewModel()
				{
					DocumentFlowLine = getDocumentFlowLineForEditOutput.DocumentFlowLine,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewDocumentFlowLineModal(int id)
        {
			var getDocumentFlowLineForViewDto = await _documentFlowLinesAppService.GetDocumentFlowLineForView(id);

            var model = new DocumentFlowLineViewModel()
            {
                DocumentFlowLine = getDocumentFlowLineForViewDto.DocumentFlowLine
            };

            return PartialView("_ViewDocumentFlowLineModal", model);
        }


    }
}