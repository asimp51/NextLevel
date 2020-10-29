using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentManagementReviewers;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentManagementReviewers)]
    public class DocumentManagementReviewersController : GRCControllerBase
    {
        private readonly IDocumentManagementReviewersAppService _documentManagementReviewersAppService;

        public DocumentManagementReviewersController(IDocumentManagementReviewersAppService documentManagementReviewersAppService)
        {
            _documentManagementReviewersAppService = documentManagementReviewersAppService;
        }

        public ActionResult Index()
        {
            var model = new DocumentManagementReviewersViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_DocumentManagementReviewers_Create, AppPermissions.Pages_DocumentManagementReviewers_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetDocumentManagementReviewerForEditOutput getDocumentManagementReviewerForEditOutput;

				if (id.HasValue){
					getDocumentManagementReviewerForEditOutput = await _documentManagementReviewersAppService.GetDocumentManagementReviewerForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDocumentManagementReviewerForEditOutput = new GetDocumentManagementReviewerForEditOutput{
						DocumentManagementReviewer = new CreateOrEditDocumentManagementReviewerDto()
					};
				}

				var viewModel = new CreateOrEditDocumentManagementReviewerViewModel()
				{
					DocumentManagementReviewer = getDocumentManagementReviewerForEditOutput.DocumentManagementReviewer,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewDocumentManagementReviewer(int id)
        {
			var getDocumentManagementReviewerForViewDto = await _documentManagementReviewersAppService.GetDocumentManagementReviewerForView(id);

            var model = new DocumentManagementReviewerViewModel()
            {
                DocumentManagementReviewer = getDocumentManagementReviewerForViewDto.DocumentManagementReviewer
            };

            return View(model);
        }


    }
}