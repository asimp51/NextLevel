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
				getDocumentManagementForEditOutput.DocumentManagement.EffectiveDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditDocumentManagementViewModel()
				{
					DocumentManagement = getDocumentManagementForEditOutput.DocumentManagement,
					DisposalMethodDisposalMethodName = getDocumentManagementForEditOutput.DisposalMethodDisposalMethodName,
					DocumentTypeDocumentTypeName = getDocumentManagementForEditOutput.DocumentTypeDocumentTypeName,
					DocumentCategoryDocumentCategoryName = getDocumentManagementForEditOutput.DocumentCategoryDocumentCategoryName,
					OrganizationUnitDisplayName = getDocumentManagementForEditOutput.OrganizationUnitDisplayName,
					UserName = getDocumentManagementForEditOutput.UserName,
					UserName2 = getDocumentManagementForEditOutput.UserName2,
					DocumentManagementDisposalMethodList = await _documentManagementsAppService.GetAllDisposalMethodForTableDropdown(),
					DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
					DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
					DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),
					DocumentManagementUserList = await _documentManagementsAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewDocumentManagement(int id)
        {
			var getDocumentManagementForViewDto = await _documentManagementsAppService.GetDocumentManagementForView(id);

            var model = new DocumentManagementViewModel()
            {
                DocumentManagement = getDocumentManagementForViewDto.DocumentManagement
                , DisposalMethodDisposalMethodName = getDocumentManagementForViewDto.DisposalMethodDisposalMethodName 

                , DocumentTypeDocumentTypeName = getDocumentManagementForViewDto.DocumentTypeDocumentTypeName 

                , DocumentCategoryDocumentCategoryName = getDocumentManagementForViewDto.DocumentCategoryDocumentCategoryName 

                , OrganizationUnitDisplayName = getDocumentManagementForViewDto.OrganizationUnitDisplayName 

                , UserName = getDocumentManagementForViewDto.UserName 

                , UserName2 = getDocumentManagementForViewDto.UserName2 

            };

            return View(model);
        }


    }
}