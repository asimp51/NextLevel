using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEWaterWasteAdditionalControls;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.WasteManagement;
using GRC.HSE.Master.WasteManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls)]
    public class TblHSEWaterWasteAdditionalControlsController : GRCControllerBase
    {
        private readonly ITblHSEWaterWasteAdditionalControlsAppService _tblHSEWaterWasteAdditionalControlsAppService;

        public TblHSEWaterWasteAdditionalControlsController(ITblHSEWaterWasteAdditionalControlsAppService tblHSEWaterWasteAdditionalControlsAppService)
        {
            _tblHSEWaterWasteAdditionalControlsAppService = tblHSEWaterWasteAdditionalControlsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEWaterWasteAdditionalControlsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls_Create, AppPermissions.Pages_TblHSEWaterWasteAdditionalControls_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEWaterWasteAdditionalControlForEditOutput getTblHSEWaterWasteAdditionalControlForEditOutput;

				if (id.HasValue){
					getTblHSEWaterWasteAdditionalControlForEditOutput = await _tblHSEWaterWasteAdditionalControlsAppService.GetTblHSEWaterWasteAdditionalControlForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEWaterWasteAdditionalControlForEditOutput = new GetTblHSEWaterWasteAdditionalControlForEditOutput{
						TblHSEWaterWasteAdditionalControl = new CreateOrEditTblHSEWaterWasteAdditionalControlDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEWaterWasteAdditionalControlViewModel()
				{
					TblHSEWaterWasteAdditionalControl = getTblHSEWaterWasteAdditionalControlForEditOutput.TblHSEWaterWasteAdditionalControl,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEWaterWasteAdditionalControl(int id)
        {
			var getTblHSEWaterWasteAdditionalControlForViewDto = await _tblHSEWaterWasteAdditionalControlsAppService.GetTblHSEWaterWasteAdditionalControlForView(id);

            var model = new TblHSEWaterWasteAdditionalControlViewModel()
            {
                TblHSEWaterWasteAdditionalControl = getTblHSEWaterWasteAdditionalControlForViewDto.TblHSEWaterWasteAdditionalControl
            };

            return View(model);
        }


    }
}