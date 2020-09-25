using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditPlanAuditTeams;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlanAuditTeams)]
    public class InternalAuditPlanAuditTeamsController : GRCControllerBase
    {
        private readonly IInternalAuditPlanAuditTeamsAppService _internalAuditPlanAuditTeamsAppService;

        public InternalAuditPlanAuditTeamsController(IInternalAuditPlanAuditTeamsAppService internalAuditPlanAuditTeamsAppService)
        {
            _internalAuditPlanAuditTeamsAppService = internalAuditPlanAuditTeamsAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalAuditPlanAuditTeamsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlanAuditTeams_Create, AppPermissions.Pages_InternalAuditPlanAuditTeams_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInternalAuditPlanAuditTeamForEditOutput getInternalAuditPlanAuditTeamForEditOutput;

				if (id.HasValue){
					getInternalAuditPlanAuditTeamForEditOutput = await _internalAuditPlanAuditTeamsAppService.GetInternalAuditPlanAuditTeamForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalAuditPlanAuditTeamForEditOutput = new GetInternalAuditPlanAuditTeamForEditOutput{
						InternalAuditPlanAuditTeam = new CreateOrEditInternalAuditPlanAuditTeamDto()
					};
				}

				var viewModel = new CreateOrEditInternalAuditPlanAuditTeamViewModel()
				{
					InternalAuditPlanAuditTeam = getInternalAuditPlanAuditTeamForEditOutput.InternalAuditPlanAuditTeam,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInternalAuditPlanAuditTeam(int id)
        {
			var getInternalAuditPlanAuditTeamForViewDto = await _internalAuditPlanAuditTeamsAppService.GetInternalAuditPlanAuditTeamForView(id);

            var model = new InternalAuditPlanAuditTeamViewModel()
            {
                InternalAuditPlanAuditTeam = getInternalAuditPlanAuditTeamForViewDto.InternalAuditPlanAuditTeam
            };

            return View(model);
        }


    }
}