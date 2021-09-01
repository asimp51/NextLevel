using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.CorrectiveActionFiles;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActionFiles)]
    public class CorrectiveActionFilesController : GRCControllerBase
    {
        private readonly ICorrectiveActionFilesAppService _correctiveActionFilesAppService;

        public CorrectiveActionFilesController(ICorrectiveActionFilesAppService correctiveActionFilesAppService)
        {
            _correctiveActionFilesAppService = correctiveActionFilesAppService;
        }

        public ActionResult Index()
        {
            var model = new CorrectiveActionFilesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActionFiles_Create, AppPermissions.Pages_CorrectiveActionFiles_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetCorrectiveActionFileForEditOutput getCorrectiveActionFileForEditOutput;

				if (id.HasValue){
					getCorrectiveActionFileForEditOutput = await _correctiveActionFilesAppService.GetCorrectiveActionFileForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getCorrectiveActionFileForEditOutput = new GetCorrectiveActionFileForEditOutput{
						CorrectiveActionFile = new CreateOrEditCorrectiveActionFileDto()
					};
				}

				var viewModel = new CreateOrEditCorrectiveActionFileViewModel()
				{
					CorrectiveActionFile = getCorrectiveActionFileForEditOutput.CorrectiveActionFile,
					CorrectiveActionNCSubject = getCorrectiveActionFileForEditOutput.CorrectiveActionNCSubject,
					CorrectiveActionFileCorrectiveActionList = await _correctiveActionFilesAppService.GetAllCorrectiveActionForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewCorrectiveActionFile(int id)
        {
			var getCorrectiveActionFileForViewDto = await _correctiveActionFilesAppService.GetCorrectiveActionFileForView(id);

            var model = new CorrectiveActionFileViewModel()
            {
                CorrectiveActionFile = getCorrectiveActionFileForViewDto.CorrectiveActionFile
                , CorrectiveActionNCSubject = getCorrectiveActionFileForViewDto.CorrectiveActionNCSubject 

            };

            return View(model);
        }


    }
}