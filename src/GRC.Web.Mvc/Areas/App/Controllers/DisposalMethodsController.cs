using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DisposalMethods;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DisposalMethods)]
    public class DisposalMethodsController : GRCControllerBase
    {
        private readonly IDisposalMethodsAppService _disposalMethodsAppService;

        public DisposalMethodsController(IDisposalMethodsAppService disposalMethodsAppService)
        {
            _disposalMethodsAppService = disposalMethodsAppService;
        }

        public ActionResult Index()
        {
            var model = new DisposalMethodsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_DisposalMethods_Create, AppPermissions.Pages_DisposalMethods_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetDisposalMethodForEditOutput getDisposalMethodForEditOutput;

				if (id.HasValue){
					getDisposalMethodForEditOutput = await _disposalMethodsAppService.GetDisposalMethodForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getDisposalMethodForEditOutput = new GetDisposalMethodForEditOutput{
						DisposalMethod = new CreateOrEditDisposalMethodDto()
					};
				}

				var viewModel = new CreateOrEditDisposalMethodViewModel()
				{
					DisposalMethod = getDisposalMethodForEditOutput.DisposalMethod,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewDisposalMethod(int id)
        {
			var getDisposalMethodForViewDto = await _disposalMethodsAppService.GetDisposalMethodForView(id);

            var model = new DisposalMethodViewModel()
            {
                DisposalMethod = getDisposalMethodForViewDto.DisposalMethod
            };

            return View(model);
        }


    }
}