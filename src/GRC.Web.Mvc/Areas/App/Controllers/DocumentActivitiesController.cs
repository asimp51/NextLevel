using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentActivities;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentActivities)]
    public class DocumentActivitiesController : GRCControllerBase
    {
        private readonly IDocumentActivitiesAppService _documentActivitiesAppService;

        public DocumentActivitiesController(IDocumentActivitiesAppService documentActivitiesAppService)
        {
            _documentActivitiesAppService = documentActivitiesAppService;
        }

        public ActionResult Index()
        {
            var model = new DocumentActivitiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_DocumentActivities_Create, AppPermissions.Pages_DocumentActivities_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetDocumentActivityForEditOutput getDocumentActivityForEditOutput;

				if (id.HasValue){
					getDocumentActivityForEditOutput = await _documentActivitiesAppService.GetDocumentActivityForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDocumentActivityForEditOutput = new GetDocumentActivityForEditOutput{
						DocumentActivity = new CreateOrEditDocumentActivityDto()
					};
				}

				var viewModel = new CreateOrEditDocumentActivityViewModel()
				{
					DocumentActivity = getDocumentActivityForEditOutput.DocumentActivity,
					DocumentProcessProcessName = getDocumentActivityForEditOutput.DocumentProcessProcessName,
					LTDesignationDesignationTitle = getDocumentActivityForEditOutput.LTDesignationDesignationTitle,
					DocumentActivityDocumentProcessList = await _documentActivitiesAppService.GetAllDocumentProcessForTableDropdown(),
					DocumentActivityLTDesignationList = await _documentActivitiesAppService.GetAllLTDesignationForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewDocumentActivity(int id)
        {
			var getDocumentActivityForViewDto = await _documentActivitiesAppService.GetDocumentActivityForView(id);

            var model = new DocumentActivityViewModel()
            {
                DocumentActivity = getDocumentActivityForViewDto.DocumentActivity
                , DocumentProcessProcessName = getDocumentActivityForViewDto.DocumentProcessProcessName 

                , LTDesignationDesignationTitle = getDocumentActivityForViewDto.LTDesignationDesignationTitle 

            };

            return View(model);
        }


    }
}