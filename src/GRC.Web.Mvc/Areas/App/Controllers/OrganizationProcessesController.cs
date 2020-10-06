using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.OrganizationProcesses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_OrganizationProcesses)]
    public class OrganizationProcessesController : GRCControllerBase
    {
        private readonly IOrganizationProcessesAppService _organizationProcessesAppService;

        public OrganizationProcessesController(IOrganizationProcessesAppService organizationProcessesAppService)
        {
            _organizationProcessesAppService = organizationProcessesAppService;
        }

        public ActionResult Index()
        {
            var model = new OrganizationProcessesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_OrganizationProcesses_Create, AppPermissions.Pages_OrganizationProcesses_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetOrganizationProcessForEditOutput getOrganizationProcessForEditOutput;

				if (id.HasValue){
					getOrganizationProcessForEditOutput = await _organizationProcessesAppService.GetOrganizationProcessForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getOrganizationProcessForEditOutput = new GetOrganizationProcessForEditOutput{
						OrganizationProcess = new CreateOrEditOrganizationProcessDto()
					};
				}

				var viewModel = new CreateOrEditOrganizationProcessModalViewModel()
				{
					OrganizationProcess = getOrganizationProcessForEditOutput.OrganizationProcess,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewOrganizationProcessModal(int id)
        {
			var getOrganizationProcessForViewDto = await _organizationProcessesAppService.GetOrganizationProcessForView(id);

            var model = new OrganizationProcessViewModel()
            {
                OrganizationProcess = getOrganizationProcessForViewDto.OrganizationProcess
            };

            return PartialView("_ViewOrganizationProcessModal", model);
        }


    }
}