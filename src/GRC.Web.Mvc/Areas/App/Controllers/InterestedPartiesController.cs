using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InterestedParties;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InterestedParties)]
    public class InterestedPartiesController : GRCControllerBase
    {
        private readonly IInterestedPartiesAppService _interestedPartiesAppService;

        public InterestedPartiesController(IInterestedPartiesAppService interestedPartiesAppService)
        {
            _interestedPartiesAppService = interestedPartiesAppService;
        }

        public ActionResult Index()
        {
            var model = new InterestedPartiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InterestedParties_Create, AppPermissions.Pages_InterestedParties_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInterestedPartyForEditOutput getInterestedPartyForEditOutput;

				if (id.HasValue){
					getInterestedPartyForEditOutput = await _interestedPartiesAppService.GetInterestedPartyForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInterestedPartyForEditOutput = new GetInterestedPartyForEditOutput{
						InterestedParty = new CreateOrEditInterestedPartyDto()
					};
				}

				var viewModel = new CreateOrEditInterestedPartyViewModel()
				{
					InterestedParty = getInterestedPartyForEditOutput.InterestedParty,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInterestedParty(int id)
        {
			var getInterestedPartyForViewDto = await _interestedPartiesAppService.GetInterestedPartyForView(id);

            var model = new InterestedPartyViewModel()
            {
                InterestedParty = getInterestedPartyForViewDto.InterestedParty
            };

            return View(model);
        }


    }
}