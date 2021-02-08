using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InterestedPartyIssues;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InterestedPartyIssues)]
    public class InterestedPartyIssuesController : GRCControllerBase
    {
        private readonly IInterestedPartyIssuesAppService _interestedPartyIssuesAppService;

        public InterestedPartyIssuesController(IInterestedPartyIssuesAppService interestedPartyIssuesAppService)
        {
            _interestedPartyIssuesAppService = interestedPartyIssuesAppService;
        }

        public ActionResult Index()
        {
            var model = new InterestedPartyIssuesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InterestedPartyIssues_Create, AppPermissions.Pages_InterestedPartyIssues_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInterestedPartyIssueForEditOutput getInterestedPartyIssueForEditOutput;

				if (id.HasValue){
					getInterestedPartyIssueForEditOutput = await _interestedPartyIssuesAppService.GetInterestedPartyIssueForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInterestedPartyIssueForEditOutput = new GetInterestedPartyIssueForEditOutput{
						InterestedPartyIssue = new CreateOrEditInterestedPartyIssueDto()
					};
				}

				var viewModel = new CreateOrEditInterestedPartyIssueViewModel()
				{
					InterestedPartyIssue = getInterestedPartyIssueForEditOutput.InterestedPartyIssue,
					InterestedPartyInterestedPartyName = getInterestedPartyIssueForEditOutput.InterestedPartyInterestedPartyName,
					InterestedPartyIssueInterestedPartyList = await _interestedPartyIssuesAppService.GetAllInterestedPartyForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInterestedPartyIssue(int id)
        {
			var getInterestedPartyIssueForViewDto = await _interestedPartyIssuesAppService.GetInterestedPartyIssueForView(id);

            var model = new InterestedPartyIssueViewModel()
            {
                InterestedPartyIssue = getInterestedPartyIssueForViewDto.InterestedPartyIssue
                , InterestedPartyInterestedPartyName = getInterestedPartyIssueForViewDto.InterestedPartyInterestedPartyName 

            };

            return View(model);
        }


    }
}