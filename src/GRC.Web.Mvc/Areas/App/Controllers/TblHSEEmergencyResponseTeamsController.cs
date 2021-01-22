using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEmergencyResponseTeams;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyResponseTeams)]
    public class TblHSEEmergencyResponseTeamsController : GRCControllerBase
    {
        private readonly ITblHSEEmergencyResponseTeamsAppService _tblHSEEmergencyResponseTeamsAppService;

        public TblHSEEmergencyResponseTeamsController(ITblHSEEmergencyResponseTeamsAppService tblHSEEmergencyResponseTeamsAppService)
        {
            _tblHSEEmergencyResponseTeamsAppService = tblHSEEmergencyResponseTeamsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEmergencyResponseTeamsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyResponseTeams_Create, AppPermissions.Pages_TblHSEEmergencyResponseTeams_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEmergencyResponseTeamForEditOutput getTblHSEEmergencyResponseTeamForEditOutput;

				if (id.HasValue){
					getTblHSEEmergencyResponseTeamForEditOutput = await _tblHSEEmergencyResponseTeamsAppService.GetTblHSEEmergencyResponseTeamForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEmergencyResponseTeamForEditOutput = new GetTblHSEEmergencyResponseTeamForEditOutput{
						TblHSEEmergencyResponseTeam = new CreateOrEditTblHSEEmergencyResponseTeamDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEmergencyResponseTeamViewModel()
				{
					TblHSEEmergencyResponseTeam = getTblHSEEmergencyResponseTeamForEditOutput.TblHSEEmergencyResponseTeam,
					TblHSEEmergencyTypeEmergencyTypeName = getTblHSEEmergencyResponseTeamForEditOutput.TblHSEEmergencyTypeEmergencyTypeName,
					TblHSEEmergencyResponseTeamTblHSEEmergencyTypeList = await _tblHSEEmergencyResponseTeamsAppService.GetAllTblHSEEmergencyTypeForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEmergencyResponseTeam(int id)
        {
			var getTblHSEEmergencyResponseTeamForViewDto = await _tblHSEEmergencyResponseTeamsAppService.GetTblHSEEmergencyResponseTeamForView(id);

            var model = new TblHSEEmergencyResponseTeamViewModel()
            {
                TblHSEEmergencyResponseTeam = getTblHSEEmergencyResponseTeamForViewDto.TblHSEEmergencyResponseTeam
                , TblHSEEmergencyTypeEmergencyTypeName = getTblHSEEmergencyResponseTeamForViewDto.TblHSEEmergencyTypeEmergencyTypeName 

            };

            return View(model);
        }


    }
}