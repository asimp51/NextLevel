using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEAirEmissionAdditionalControls;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.WasteManagement;
using GRC.HSE.Master.WasteManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls)]
    public class TblHSEAirEmissionAdditionalControlsController : GRCControllerBase
    {
        private readonly ITblHSEAirEmissionAdditionalControlsAppService _tblHSEAirEmissionAdditionalControlsAppService;

        public TblHSEAirEmissionAdditionalControlsController(ITblHSEAirEmissionAdditionalControlsAppService tblHSEAirEmissionAdditionalControlsAppService)
        {
            _tblHSEAirEmissionAdditionalControlsAppService = tblHSEAirEmissionAdditionalControlsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEAirEmissionAdditionalControlsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls_Create, AppPermissions.Pages_TblHSEAirEmissionAdditionalControls_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEAirEmissionAdditionalControlForEditOutput getTblHSEAirEmissionAdditionalControlForEditOutput;

				if (id.HasValue){
					getTblHSEAirEmissionAdditionalControlForEditOutput = await _tblHSEAirEmissionAdditionalControlsAppService.GetTblHSEAirEmissionAdditionalControlForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEAirEmissionAdditionalControlForEditOutput = new GetTblHSEAirEmissionAdditionalControlForEditOutput{
						TblHSEAirEmissionAdditionalControl = new CreateOrEditTblHSEAirEmissionAdditionalControlDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEAirEmissionAdditionalControlViewModel()
				{
					TblHSEAirEmissionAdditionalControl = getTblHSEAirEmissionAdditionalControlForEditOutput.TblHSEAirEmissionAdditionalControl,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEAirEmissionAdditionalControl(int id)
        {
			var getTblHSEAirEmissionAdditionalControlForViewDto = await _tblHSEAirEmissionAdditionalControlsAppService.GetTblHSEAirEmissionAdditionalControlForView(id);

            var model = new TblHSEAirEmissionAdditionalControlViewModel()
            {
                TblHSEAirEmissionAdditionalControl = getTblHSEAirEmissionAdditionalControlForViewDto.TblHSEAirEmissionAdditionalControl
            };

            return View(model);
        }


    }
}