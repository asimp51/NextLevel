using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblTeams;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblTeams)]
    public class TblTeamsController : GRCControllerBase
    {
        private readonly ITblTeamsAppService _tblTeamsAppService;

        public TblTeamsController(ITblTeamsAppService tblTeamsAppService)
        {
            _tblTeamsAppService = tblTeamsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblTeamsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TblTeams_Create, AppPermissions.Pages_TblTeams_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTblTeamForEditOutput getTblTeamForEditOutput;

				if (id.HasValue){
					getTblTeamForEditOutput = await _tblTeamsAppService.GetTblTeamForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblTeamForEditOutput = new GetTblTeamForEditOutput{
						TblTeam = new CreateOrEditTblTeamDto()
					};
				}

				var viewModel = new CreateOrEditTblTeamModalViewModel()
				{
					TblTeam = getTblTeamForEditOutput.TblTeam,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTblTeamModal(int id)
        {
			var getTblTeamForViewDto = await _tblTeamsAppService.GetTblTeamForView(id);

            var model = new TblTeamViewModel()
            {
                TblTeam = getTblTeamForViewDto.TblTeam
            };

            return PartialView("_ViewTblTeamModal", model);
        }


    }
}