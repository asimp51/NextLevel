using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RequiredResouses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RequiredResouses)]
    public class RequiredResousesController : GRCControllerBase
    {
        private readonly IRequiredResousesAppService _requiredResousesAppService;

        public RequiredResousesController(IRequiredResousesAppService requiredResousesAppService)
        {
            _requiredResousesAppService = requiredResousesAppService;
        }

        public ActionResult Index()
        {
            var model = new RequiredResousesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_RequiredResouses_Create, AppPermissions.Pages_RequiredResouses_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetRequiredResouseForEditOutput getRequiredResouseForEditOutput;

				if (id.HasValue){
					getRequiredResouseForEditOutput = await _requiredResousesAppService.GetRequiredResouseForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRequiredResouseForEditOutput = new GetRequiredResouseForEditOutput{
						RequiredResouse = new CreateOrEditRequiredResouseDto()
					};
				}

				var viewModel = new CreateOrEditRequiredResouseViewModel()
				{
					RequiredResouse = getRequiredResouseForEditOutput.RequiredResouse,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewRequiredResouse(int id)
        {
			var getRequiredResouseForViewDto = await _requiredResousesAppService.GetRequiredResouseForView(id);

            var model = new RequiredResouseViewModel()
            {
                RequiredResouse = getRequiredResouseForViewDto.RequiredResouse
            };

            return View(model);
        }


    }
}