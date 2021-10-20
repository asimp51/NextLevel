using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentProcesses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentProcesses)]
    public class DocumentProcessesController : GRCControllerBase
    {
        private readonly IDocumentProcessesAppService _documentProcessesAppService;

        public DocumentProcessesController(IDocumentProcessesAppService documentProcessesAppService)
        {
            _documentProcessesAppService = documentProcessesAppService;
        }

        public ActionResult Index()
        {
            var model = new DocumentProcessesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_DocumentProcesses_Create, AppPermissions.Pages_DocumentProcesses_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetDocumentProcessForEditOutput getDocumentProcessForEditOutput;

				if (id.HasValue){
					getDocumentProcessForEditOutput = await _documentProcessesAppService.GetDocumentProcessForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDocumentProcessForEditOutput = new GetDocumentProcessForEditOutput{
						DocumentProcess = new CreateOrEditDocumentProcessDto()
					};
				}

				var viewModel = new CreateOrEditDocumentProcessViewModel()
				{
					DocumentProcess = getDocumentProcessForEditOutput.DocumentProcess,
					DocumentManagementDocumentName = getDocumentProcessForEditOutput.DocumentManagementDocumentName,
					DocumentProcessDocumentManagementList = await _documentProcessesAppService.GetAllDocumentManagementForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewDocumentProcess(int id)
        {
			var getDocumentProcessForViewDto = await _documentProcessesAppService.GetDocumentProcessForView(id);

            var model = new DocumentProcessViewModel()
            {
                DocumentProcess = getDocumentProcessForViewDto.DocumentProcess
                , DocumentManagementDocumentName = getDocumentProcessForViewDto.DocumentManagementDocumentName 

            };

            return View(model);
        }


    }
}