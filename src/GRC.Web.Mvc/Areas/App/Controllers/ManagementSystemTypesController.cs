using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ManagementSystemTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementSystemTypes)]
    public class ManagementSystemTypesController : GRCControllerBase
    {
        private readonly IManagementSystemTypesAppService _managementSystemTypesAppService;

        public ManagementSystemTypesController(IManagementSystemTypesAppService managementSystemTypesAppService)
        {
            _managementSystemTypesAppService = managementSystemTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new ManagementSystemTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ManagementSystemTypes_Create, AppPermissions.Pages_ManagementSystemTypes_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetManagementSystemTypeForEditOutput getManagementSystemTypeForEditOutput;

				if (id.HasValue){
					getManagementSystemTypeForEditOutput = await _managementSystemTypesAppService.GetManagementSystemTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getManagementSystemTypeForEditOutput = new GetManagementSystemTypeForEditOutput{
						ManagementSystemType = new CreateOrEditManagementSystemTypeDto()
					};
				}

				var viewModel = new CreateOrEditManagementSystemTypeModalViewModel()
				{
					ManagementSystemType = getManagementSystemTypeForEditOutput.ManagementSystemType,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewManagementSystemTypeModal(int id)
        {
			var getManagementSystemTypeForViewDto = await _managementSystemTypesAppService.GetManagementSystemTypeForView(id);

            var model = new ManagementSystemTypeViewModel()
            {
                ManagementSystemType = getManagementSystemTypeForViewDto.ManagementSystemType
            };

            return PartialView("_ViewManagementSystemTypeModal", model);
        }


    }
}