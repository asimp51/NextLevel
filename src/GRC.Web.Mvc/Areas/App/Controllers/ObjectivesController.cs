using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Objectives;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Objectives)]
    public class ObjectivesController : GRCControllerBase
    {
        private readonly IObjectivesAppService _objectivesAppService;

        public ObjectivesController(IObjectivesAppService objectivesAppService)
        {
            _objectivesAppService = objectivesAppService;
        }

        public ActionResult Index()
        {
            var model = new ObjectivesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetObjectiveForEditOutput getObjectiveForEditOutput;
			List<ObjectiveUserLookupTableDto> ObjectiveUserList = null;
				if (id.HasValue){
					getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int) id });
				ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdownByDepartment(getObjectiveForEditOutput.Objective.OrganizationUnitId);
			}
				else {
					getObjectiveForEditOutput = new GetObjectiveForEditOutput{
						Objective = new CreateOrEditObjectiveDto()
					};
				ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdown();
				getObjectiveForEditOutput.Objective.FromDate = DateTime.Now;
				getObjectiveForEditOutput.Objective.ToDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditObjectiveViewModel()
				{
					Objective = getObjectiveForEditOutput.Objective,
					ObjectiveLevelLevelName = getObjectiveForEditOutput.ObjectiveLevelLevelName,
					OrganizationUnitDisplayName = getObjectiveForEditOutput.OrganizationUnitDisplayName,
					UserName = getObjectiveForEditOutput.UserName,
					TblTeamTeamName = getObjectiveForEditOutput.TblTeamTeamName,
					ObjectiveObjectiveLevelList = await _objectivesAppService.GetAllObjectiveLevelForTableDropdown(),
					ObjectiveOrganizationUnitList = await _objectivesAppService.GetAllOrganizationUnitForTableDropdown(),
					ObjectiveUserList = ObjectiveUserList,// await _objectivesAppService.GetAllUserForTableDropdown(),
					ObjectiveTblTeamList = await _objectivesAppService.GetAllTblTeamForTableDropdown(),                
				};

				return View(viewModel);
			}
			



    }
}