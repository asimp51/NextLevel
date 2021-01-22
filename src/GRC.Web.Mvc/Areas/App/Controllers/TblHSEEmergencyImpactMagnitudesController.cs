using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEmergencyImpactMagnitudes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes)]
    public class TblHSEEmergencyImpactMagnitudesController : GRCControllerBase
    {
        private readonly ITblHSEEmergencyImpactMagnitudesAppService _tblHSEEmergencyImpactMagnitudesAppService;

        public TblHSEEmergencyImpactMagnitudesController(ITblHSEEmergencyImpactMagnitudesAppService tblHSEEmergencyImpactMagnitudesAppService)
        {
            _tblHSEEmergencyImpactMagnitudesAppService = tblHSEEmergencyImpactMagnitudesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEmergencyImpactMagnitudesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes_Create, AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEmergencyImpactMagnitudeForEditOutput getTblHSEEmergencyImpactMagnitudeForEditOutput;

				if (id.HasValue){
					getTblHSEEmergencyImpactMagnitudeForEditOutput = await _tblHSEEmergencyImpactMagnitudesAppService.GetTblHSEEmergencyImpactMagnitudeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEmergencyImpactMagnitudeForEditOutput = new GetTblHSEEmergencyImpactMagnitudeForEditOutput{
						TblHSEEmergencyImpactMagnitude = new CreateOrEditTblHSEEmergencyImpactMagnitudeDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEmergencyImpactMagnitudeViewModel()
				{
					TblHSEEmergencyImpactMagnitude = getTblHSEEmergencyImpactMagnitudeForEditOutput.TblHSEEmergencyImpactMagnitude,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEmergencyImpactMagnitude(int id)
        {
			var getTblHSEEmergencyImpactMagnitudeForViewDto = await _tblHSEEmergencyImpactMagnitudesAppService.GetTblHSEEmergencyImpactMagnitudeForView(id);

            var model = new TblHSEEmergencyImpactMagnitudeViewModel()
            {
                TblHSEEmergencyImpactMagnitude = getTblHSEEmergencyImpactMagnitudeForViewDto.TblHSEEmergencyImpactMagnitude
            };

            return View(model);
        }


    }
}