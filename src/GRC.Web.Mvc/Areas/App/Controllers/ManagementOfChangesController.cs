using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ManagementOfChanges;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MOC;
using GRC.MOC.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges)]
    public class ManagementOfChangesController : GRCControllerBase
    {
        private readonly IManagementOfChangesAppService _managementOfChangesAppService;

        public ManagementOfChangesController(IManagementOfChangesAppService managementOfChangesAppService)
        {
            _managementOfChangesAppService = managementOfChangesAppService;
        }

        public ActionResult Index()
        {
            var model = new ManagementOfChangesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges_Create, AppPermissions.Pages_ManagementOfChanges_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetManagementOfChangeForEditOutput getManagementOfChangeForEditOutput;

				if (id.HasValue){
					getManagementOfChangeForEditOutput = await _managementOfChangesAppService.GetManagementOfChangeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getManagementOfChangeForEditOutput = new GetManagementOfChangeForEditOutput{
						ManagementOfChange = new CreateOrEditManagementOfChangeDto()
					};
				getManagementOfChangeForEditOutput.ManagementOfChange.ImplementationDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditManagementOfChangeViewModel()
				{
					ManagementOfChange = getManagementOfChangeForEditOutput.ManagementOfChange,
					OrganizationUnitDisplayName = getManagementOfChangeForEditOutput.OrganizationUnitDisplayName,
					UserName = getManagementOfChangeForEditOutput.UserName,
					UserName2 = getManagementOfChangeForEditOutput.UserName2,
					ManagementOfChangeUserList = await _managementOfChangesAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewManagementOfChange(int id)
        {
			var getManagementOfChangeForViewDto = await _managementOfChangesAppService.GetManagementOfChangeForView(id);

            var model = new ManagementOfChangeViewModel()
            {
                ManagementOfChange = getManagementOfChangeForViewDto.ManagementOfChange
                , OrganizationUnitDisplayName = getManagementOfChangeForViewDto.OrganizationUnitDisplayName 

                , UserName = getManagementOfChangeForViewDto.UserName 

                , UserName2 = getManagementOfChangeForViewDto.UserName2 

            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges_Create, AppPermissions.Pages_ManagementOfChanges_Edit)]
        public PartialViewResult OrganizationUnitLookupTableModal(long? id, string displayName)
        {
            var viewModel = new ManagementOfChangeOrganizationUnitLookupTableViewModel()
            {
                Id = id,
                DisplayName = displayName,
                FilterText = ""
            };

            return PartialView("_ManagementOfChangeOrganizationUnitLookupTableModal", viewModel);
        }

    }
}