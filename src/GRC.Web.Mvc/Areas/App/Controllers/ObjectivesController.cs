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

				if (id.HasValue){
					getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getObjectiveForEditOutput = new GetObjectiveForEditOutput{
						Objective = new CreateOrEditObjectiveDto()
					};
				}

				var viewModel = new CreateOrEditObjectiveViewModel()
				{
					Objective = getObjectiveForEditOutput.Objective,
					ObjectiveLevelLevelName = getObjectiveForEditOutput.ObjectiveLevelLevelName,
					OrganizationUnitDisplayName = getObjectiveForEditOutput.OrganizationUnitDisplayName,
					UserName = getObjectiveForEditOutput.UserName,
					LTMonitoringFrequencyFrequencyName = getObjectiveForEditOutput.LTMonitoringFrequencyFrequencyName,
					LTProcessProcessName = getObjectiveForEditOutput.LTProcessProcessName,
					ObjectiveObjectiveLevelList = await _objectivesAppService.GetAllObjectiveLevelForTableDropdown(),
					ObjectiveOrganizationUnitList = await _objectivesAppService.GetAllOrganizationUnitForTableDropdown(),
					ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdown(),
					ObjectiveLTMonitoringFrequencyList = await _objectivesAppService.GetAllLTMonitoringFrequencyForTableDropdown(),
					ObjectiveLTProcessList = await _objectivesAppService.GetAllLTProcessForTableDropdown(),                
				};

				return View(viewModel);
			}


		public async Task<PartialViewResult> ObjectiveWizard(int? id)
		{
			GetObjectiveForEditOutput getObjectiveForEditOutput;

			if (id.HasValue)
			{
				getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getObjectiveForEditOutput = new GetObjectiveForEditOutput
				{
					Objective = new CreateOrEditObjectiveDto()
				};
			}

			var viewModel = new CreateOrEditObjectiveViewModel()
			{
				Objective = getObjectiveForEditOutput.Objective,
				ObjectiveLevelLevelName = getObjectiveForEditOutput.ObjectiveLevelLevelName,
				OrganizationUnitDisplayName = getObjectiveForEditOutput.OrganizationUnitDisplayName,
				UserName = getObjectiveForEditOutput.UserName,
				LTMonitoringFrequencyFrequencyName = getObjectiveForEditOutput.LTMonitoringFrequencyFrequencyName,
				LTProcessProcessName = getObjectiveForEditOutput.LTProcessProcessName,
				ObjectiveObjectiveLevelList = await _objectivesAppService.GetAllObjectiveLevelForTableDropdown(),
				ObjectiveOrganizationUnitList = await _objectivesAppService.GetAllOrganizationUnitForTableDropdown(),
				ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdown(),
				ObjectiveLTMonitoringFrequencyList = await _objectivesAppService.GetAllLTMonitoringFrequencyForTableDropdown(),
				ObjectiveLTProcessList = await _objectivesAppService.GetAllLTProcessForTableDropdown(),
			};

			return PartialView("_ObjectiveWizard", viewModel);
		}



	}
}