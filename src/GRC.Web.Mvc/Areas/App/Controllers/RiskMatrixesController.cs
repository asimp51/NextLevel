using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskMatrixes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskMatrixes)]
    public class RiskMatrixesController : GRCControllerBase
    {
        private readonly IRiskMatrixesAppService _riskMatrixesAppService;

        public RiskMatrixesController(IRiskMatrixesAppService riskMatrixesAppService)
        {
            _riskMatrixesAppService = riskMatrixesAppService;
        }

        public ActionResult Index()
        {
            var model = new RiskMatrixesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_RiskMatrixes_Create, AppPermissions.Pages_RiskMatrixes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetRiskMatrixForEditOutput getRiskMatrixForEditOutput;

				if (id.HasValue){
					getRiskMatrixForEditOutput = await _riskMatrixesAppService.GetRiskMatrixForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRiskMatrixForEditOutput = new GetRiskMatrixForEditOutput{
						RiskMatrix = new CreateOrEditRiskMatrixDto()
					};
				}

				var viewModel = new CreateOrEditRiskMatrixViewModel()
				{
					RiskMatrix = getRiskMatrixForEditOutput.RiskMatrix,                
				};

				return View(viewModel);
			}

		public async Task<PartialViewResult> CreateOrEditModal(int? id)
		{
			GetRiskMatrixForEditOutput getRiskMatrixForEditOutput;

			if (id.HasValue)
			{
				getRiskMatrixForEditOutput = await _riskMatrixesAppService.GetRiskMatrixForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getRiskMatrixForEditOutput = new GetRiskMatrixForEditOutput
				{
					RiskMatrix = new CreateOrEditRiskMatrixDto()
				};
			}

			var viewModel = new CreateOrEditRiskMatrixViewModel()
			{
				RiskMatrix = getRiskMatrixForEditOutput.RiskMatrix,
			};

			return PartialView("_CreateOrEditModal", viewModel);
		}


        public async Task<PartialViewResult> CreateOrEditModal1(int? id)
        {
            GetRiskMatrixForEditOutput getRiskMatrixForEditOutput;

            if (id.HasValue)
            {
                getRiskMatrixForEditOutput = await _riskMatrixesAppService.GetRiskMatrixForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRiskMatrixForEditOutput = new GetRiskMatrixForEditOutput
                {
                    RiskMatrix = new CreateOrEditRiskMatrixDto()
                };
            }

            var viewModel = new CreateOrEditRiskMatrixViewModel()
            {
                RiskMatrix = getRiskMatrixForEditOutput.RiskMatrix,
            };

            return PartialView("_CreateOrEditModal1", viewModel);
        }


        public async Task<ActionResult> ViewRiskMatrix(int id)
        {
			var getRiskMatrixForViewDto = await _riskMatrixesAppService.GetRiskMatrixForView(id);

            var model = new RiskMatrixViewModel()
            {
                RiskMatrix = getRiskMatrixForViewDto.RiskMatrix
            };

            return View(model);
        }
        public async Task<ViewComponentResult> UpdateLegendKeysVC(bool IsReset,int? id)
        {

            return ViewComponent("LegendKeys",new { IsReset=IsReset, id= id });
        }
        public async Task<ViewComponentResult> UpdateRiskMatrixToolVC(bool IsReset,int? id, string jdata)
        {

            return ViewComponent("RiskMatrixTool", new { IsReset=IsReset, id = id,  jdata= jdata });
        }

    }
}