using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.NCSources;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_NCSources)]
    public class NCSourcesController : GRCControllerBase
    {
        private readonly INCSourcesAppService _ncSourcesAppService;

        public NCSourcesController(INCSourcesAppService ncSourcesAppService)
        {
            _ncSourcesAppService = ncSourcesAppService;
        }

        public ActionResult Index()
        {
            var model = new NCSourcesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_NCSources_Create, AppPermissions.Pages_NCSources_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetNCSourceForEditOutput getNCSourceForEditOutput;

				if (id.HasValue){
					getNCSourceForEditOutput = await _ncSourcesAppService.GetNCSourceForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getNCSourceForEditOutput = new GetNCSourceForEditOutput{
						NCSource = new CreateOrEditNCSourceDto()
					};
				}

				var viewModel = new CreateOrEditNCSourceModalViewModel()
				{
					NCSource = getNCSourceForEditOutput.NCSource,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewNCSourceModal(int id)
        {
			var getNCSourceForViewDto = await _ncSourcesAppService.GetNCSourceForView(id);

            var model = new NCSourceViewModel()
            {
                NCSource = getNCSourceForViewDto.NCSource
            };

            return PartialView("_ViewNCSourceModal", model);
        }


    }
}