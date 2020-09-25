using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditActivityAuditTeams;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivityAuditTeams)]
    public class InternalAuditActivityAuditTeamsController : GRCControllerBase
    {
        private readonly IInternalAuditActivityAuditTeamsAppService _internalAuditActivityAuditTeamsAppService;

        public InternalAuditActivityAuditTeamsController(IInternalAuditActivityAuditTeamsAppService internalAuditActivityAuditTeamsAppService)
        {
            _internalAuditActivityAuditTeamsAppService = internalAuditActivityAuditTeamsAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalAuditActivityAuditTeamsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivityAuditTeams_Create, AppPermissions.Pages_InternalAuditActivityAuditTeams_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInternalAuditActivityAuditTeamForEditOutput getInternalAuditActivityAuditTeamForEditOutput;

				if (id.HasValue){
					getInternalAuditActivityAuditTeamForEditOutput = await _internalAuditActivityAuditTeamsAppService.GetInternalAuditActivityAuditTeamForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalAuditActivityAuditTeamForEditOutput = new GetInternalAuditActivityAuditTeamForEditOutput{
						InternalAuditActivityAuditTeam = new CreateOrEditInternalAuditActivityAuditTeamDto()
					};
				}

				var viewModel = new CreateOrEditInternalAuditActivityAuditTeamViewModel()
				{
					InternalAuditActivityAuditTeam = getInternalAuditActivityAuditTeamForEditOutput.InternalAuditActivityAuditTeam,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInternalAuditActivityAuditTeam(int id)
        {
			var getInternalAuditActivityAuditTeamForViewDto = await _internalAuditActivityAuditTeamsAppService.GetInternalAuditActivityAuditTeamForView(id);

            var model = new InternalAuditActivityAuditTeamViewModel()
            {
                InternalAuditActivityAuditTeam = getInternalAuditActivityAuditTeamForViewDto.InternalAuditActivityAuditTeam
            };

            return View(model);
        }


    }
}