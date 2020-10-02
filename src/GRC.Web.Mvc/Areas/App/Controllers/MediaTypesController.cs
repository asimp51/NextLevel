using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.MediaTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_MediaTypes)]
    public class MediaTypesController : GRCControllerBase
    {
        private readonly IMediaTypesAppService _mediaTypesAppService;

        public MediaTypesController(IMediaTypesAppService mediaTypesAppService)
        {
            _mediaTypesAppService = mediaTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new MediaTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_MediaTypes_Create, AppPermissions.Pages_MediaTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetMediaTypeForEditOutput getMediaTypeForEditOutput;

				if (id.HasValue){
					getMediaTypeForEditOutput = await _mediaTypesAppService.GetMediaTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getMediaTypeForEditOutput = new GetMediaTypeForEditOutput{
						MediaType = new CreateOrEditMediaTypeDto()
					};
				}

				var viewModel = new CreateOrEditMediaTypeViewModel()
				{
					MediaType = getMediaTypeForEditOutput.MediaType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewMediaType(int id)
        {
			var getMediaTypeForViewDto = await _mediaTypesAppService.GetMediaTypeForView(id);

            var model = new MediaTypeViewModel()
            {
                MediaType = getMediaTypeForViewDto.MediaType
            };

            return View(model);
        }


    }
}