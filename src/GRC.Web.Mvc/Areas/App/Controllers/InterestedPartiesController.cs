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
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InterestedParties)]
    public class InterestedPartiesController : GRCControllerBase
    {
        private readonly IInterestedPartiesAppService _interestedPartiesAppService;
        private readonly IInterestedPartyIssuesAppService _interestedPartyIssuesAppService;

        public InterestedPartiesController(IInterestedPartyIssuesAppService interestedPartyIssuesAppService,IInterestedPartiesAppService interestedPartiesAppService)
        {
            _interestedPartiesAppService = interestedPartiesAppService;
            _interestedPartyIssuesAppService = interestedPartyIssuesAppService;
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
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetInterestedPartyForEditOutput getInterestedPartyForEditOutput;
            List<InterestedPartyIssueDto> InterestedParties = null;

            if (id.HasValue){
					getInterestedPartyForEditOutput = await _interestedPartiesAppService.GetInterestedPartyForEdit(new EntityDto { Id = (int) id });
                InterestedParties = await _interestedPartiesAppService.GetAllInterestedPartiesIssues((int)id);

            }
            else {
					getInterestedPartyForEditOutput = new GetInterestedPartyForEditOutput{
						InterestedParty = new CreateOrEditInterestedPartyDto()
					};
				}

				var viewModel = new CreateOrEditInterestedPartyModalViewModel()
				{
					InterestedParty = getInterestedPartyForEditOutput.InterestedParty,
                    InterestedPartiesIssueList= InterestedParties,
                    InterestedPartiesOrganizationUnitList =await _interestedPartiesAppService.GetAllOrganizationUnitForTableDropdown(),

                };

				return PartialView("_CreateOrEditModal", viewModel);
			}

       

        public async Task<PartialViewResult> ViewInterestedPartyModal(int id)
        {
			var getInterestedPartyForViewDto = await _interestedPartiesAppService.GetInterestedPartyForView(id);

            var model = new InterestedPartyViewModel()
            {
                InterestedParty = getInterestedPartyForViewDto.InterestedParty
            };

            return PartialView("_ViewInterestedPartyModal", model);
        }


    }
}