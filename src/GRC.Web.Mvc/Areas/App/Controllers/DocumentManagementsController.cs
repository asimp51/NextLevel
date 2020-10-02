using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentManagements;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GleamTech.FileUltimate.AspNet.UI;
using GleamTech.AspNet.UI;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentManagements)]
    public class DocumentManagementsController : GRCControllerBase
    {
        private readonly IDocumentManagementsAppService _documentManagementsAppService;

        public DocumentManagementsController(IDocumentManagementsAppService documentManagementsAppService)
        {
            _documentManagementsAppService = documentManagementsAppService;
        }

        public ActionResult Index()
        {
            var model = new DocumentManagementsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_DocumentManagements_Create, AppPermissions.Pages_DocumentManagements_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetDocumentManagementForEditOutput getDocumentManagementForEditOutput;

				if (id.HasValue){
					getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDocumentManagementForEditOutput = new GetDocumentManagementForEditOutput{
						DocumentManagement = new CreateOrEditDocumentManagementDto()
					};
				getDocumentManagementForEditOutput.DocumentManagement.Retention = DateTime.Now;
				}

				var viewModel = new CreateOrEditDocumentManagementViewModel()
				{
					DocumentManagement = getDocumentManagementForEditOutput.DocumentManagement,     
                    FileManager= GetFileManagerModel()
                };

				return View(viewModel);
			}

        public async Task<ActionResult> FileManagerPartialView()
        {
            var fileManager = GetFileManagerModel();

            return PartialView(fileManager);
        }

        private FileManager GetFileManagerModel()
        {
            var fileManager = new FileManager
            {
                Width = CssLength.Percentage(100),
                DisplayLanguage = "en"
            };
            fileManager.RootFolders.Add(new FileManagerRootFolder
            {
                Name = "Root Folder 1",
                Location = @"H"
            });
            fileManager.RootFolders[0].AccessControls.Add(new FileManagerAccessControl
            {
                Path = @"\",
                AllowedPermissions = FileManagerPermissions.Full
            });

            return fileManager;
        }

        public async Task<ActionResult> ViewDocumentManagement(int id)
        {
			var getDocumentManagementForViewDto = await _documentManagementsAppService.GetDocumentManagementForView(id);

            var model = new DocumentManagementViewModel()
            {
                DocumentManagement = getDocumentManagementForViewDto.DocumentManagement
            };

            return View(model);
        }


    }
}