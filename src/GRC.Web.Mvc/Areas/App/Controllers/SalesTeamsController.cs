using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesTeams;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesTeams)]
    public class SalesTeamsController : GRCControllerBase
    {
        private readonly ISalesTeamsAppService _salesTeamsAppService;

        public SalesTeamsController(ISalesTeamsAppService salesTeamsAppService)
        {
            _salesTeamsAppService = salesTeamsAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesTeamsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesTeams_Create, AppPermissions.Pages_SalesTeams_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesTeamForEditOutput getSalesTeamForEditOutput;

            if (id.HasValue)
            {
                getSalesTeamForEditOutput = await _salesTeamsAppService.GetSalesTeamForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesTeamForEditOutput = new GetSalesTeamForEditOutput
                {
                    SalesTeam = new CreateOrEditSalesTeamDto()
                };
            }

            var viewModel = new CreateOrEditSalesTeamModalViewModel()
            {
                SalesTeam = getSalesTeamForEditOutput.SalesTeam,
                UserName = getSalesTeamForEditOutput.UserName,
                SalesTeamUserList = await _salesTeamsAppService.GetAllUserForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}