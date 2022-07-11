using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskHazards;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Domain.Repositories;
using System.Linq;
using GRC.Authorization.Users;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class RiskHazardsController : GRCControllerBase
    {
        private readonly IRiskHazardsAppService _riskHazardsAppService;
		private readonly IRepository<User, long> _userRepository;

		public RiskHazardsController(IRepository<User, long> userRepository,IRiskHazardsAppService riskHazardsAppService)
        {
            _riskHazardsAppService = riskHazardsAppService;
			_userRepository = userRepository;
		}

        public ActionResult Index()
        {
            var model = new RiskHazardsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			public async Task<PartialViewResult> CreateOrEditModal(int? id, string Activityname)
			{
				GetRiskHazardForEditOutput getRiskHazardForEditOutput;
			List<User> Participants = null;
			Participants = _userRepository.GetAllList();

			if (id.HasValue){
					getRiskHazardForEditOutput = await _riskHazardsAppService.GetAllRiskHazard(new EntityDto { Id = (int) id });
				}
				else {
					getRiskHazardForEditOutput = new GetRiskHazardForEditOutput{
						RiskHazard = new CreateOrEditRiskHazardDto()
					};
				}

				var viewModel = new CreateOrEditRiskHazardModalViewModel()
				{
					RiskHazard = getRiskHazardForEditOutput.RiskHazard,
					RiskHazards = getRiskHazardForEditOutput.RiskHazards,
					RiskImpactTitle = getRiskHazardForEditOutput.RiskImpactTitle,
					RiskTypeTitle = getRiskHazardForEditOutput.RiskTypeTitle,
					//RiskActivityActivity = getRiskHazardForEditOutput.RiskActivityActivity,
					RiskHazardRiskImpactList = await _riskHazardsAppService.GetAllRiskImpactForTableDropdown(),
					RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(),
					Participant = Participants,//await _riskHazardsAppService.UserListWithDepartment(),
					RiskActivityActivity = Activityname

				};
			//ViewBag.Users = new MultiSelectList(await _riskHazardsAppService.UserListWithDepartment(), "Id", "FullName", getRiskHazardForEditOutput.RiskHazard.MemberedParticipant.ToArray(), "Department");

			return PartialView("_CreateOrEditModal", viewModel);
			}


		public async Task<PartialViewResult> AddOrEdit(int? id, string Activityname)
		{
			GetRiskHazardForEditOutput getRiskHazardForEditOutput;

			//if (id.HasValue)
			//{
				getRiskHazardForEditOutput = await _riskHazardsAppService.GetAllRiskHazard(new EntityDto { Id = (int)id });
			//}
			//else
			//{
			//	getRiskHazardForEditOutput = new GetRiskHazardForEditOutput
			//	{
			//		RiskHazard = new CreateOrEditRiskHazardDto()
			//	};
			//	}

			var viewModel = new CreateOrEditRiskHazardModalViewModel()
			{
				RiskHazards = getRiskHazardForEditOutput.RiskHazards,
				RiskActivityId = id,
				RiskActivityActivity = Activityname
			};

			return PartialView("AddOrEdit", viewModel);
		}

		public async Task<PartialViewResult> RiskMatrixTool(bool IsTool = true)
		{
			

			return PartialView("RiskMatrixTool");
		}


		public async Task<ViewComponentResult> GetTool(bool IsTool=true)
		{

			return ViewComponent("RiskMatrixTool",new { IsTool=IsTool });
		}


		public async Task<PartialViewResult> ViewRiskHazardModal(int id)
        {
			var getRiskHazardForViewDto = await _riskHazardsAppService.GetRiskHazardForView(id);

            var model = new RiskHazardViewModel()
            {
                RiskHazard = getRiskHazardForViewDto.RiskHazard
                , RiskImpactTitle = getRiskHazardForViewDto.RiskImpactTitle 

                , RiskTypeTitle = getRiskHazardForViewDto.RiskTypeTitle 

                , RiskActivityActivity = getRiskHazardForViewDto.RiskActivityActivity 

            };

            return PartialView("_ViewRiskHazardModal", model);
        }


    }
}