using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ContextOfOrganizations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Domain.Repositories;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ContextOfOrganizations)]
    public class ContextOfOrganizationsController : GRCControllerBase
    {
        private readonly IRepository<ContextOfOrganization> _contextOfOrganizationRepository;

        public ContextOfOrganizationsController(IRepository<ContextOfOrganization> contextOfOrganizationRepository)
        {
            _contextOfOrganizationRepository = contextOfOrganizationRepository;
        }
        [AbpMvcAuthorize(AppPermissions.Pages_ContextOfOrganizations_Create, AppPermissions.Pages_ContextOfOrganizations_Edit)]
        public ActionResult Index()
        {

            var ContextOfOrganization =ObjectMapper.Map<List<CreateOrEditContextOfOrganizationDto>>(_contextOfOrganizationRepository.GetAll());

			var viewModel = new CreateOrEditContextOfOrganizationViewModel()
			{
				ContextOfOrganization = ContextOfOrganization,
			};

			return View(viewModel);
		}

        public ActionResult Setup()
        {

            var model = new ContextOfOrganizationViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        //[AbpMvcAuthorize(AppPermissions.Pages_ContextOfOrganizations_Create, AppPermissions.Pages_ContextOfOrganizations_Edit)]
        //			public async Task<ActionResult> CreateOrEdit(int? id)
        //			{
        //				GetContextOfOrganizationForEditOutput getContextOfOrganizationForEditOutput;

        //				if (id.HasValue){
        //					getContextOfOrganizationForEditOutput = await _contextOfOrganizationsAppService.GetContextOfOrganizationForEdit(new EntityDto { Id = (int) id });
        //				}
        //				else {
        //					getContextOfOrganizationForEditOutput = new GetContextOfOrganizationForEditOutput{
        //						ContextOfOrganization = new CreateOrEditContextOfOrganizationDto()
        //					};
        //				}

        //				var viewModel = new CreateOrEditContextOfOrganizationViewModel()
        //				{
        //					ContextOfOrganization = getContextOfOrganizationForEditOutput.ContextOfOrganization,                
        //				};

        //				return View(viewModel);
        //			}


        //     public async Task<ActionResult> ViewContextOfOrganization(int id)
        //     {
        //var getContextOfOrganizationForViewDto = await _contextOfOrganizationsAppService.GetContextOfOrganizationForView(id);

        //         var model = new ContextOfOrganizationViewModel()
        //         {
        //             ContextOfOrganization = getContextOfOrganizationForViewDto.ContextOfOrganization
        //         };

        //         return View(model);
        //     }


    }
}