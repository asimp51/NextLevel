using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Calibrations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CalibrationManagement;
using GRC.CalibrationManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Calibrations)]
    public class CalibrationsController : GRCControllerBase
    {
        private readonly ICalibrationsAppService _calibrationsAppService;

        public CalibrationsController(ICalibrationsAppService calibrationsAppService)
        {
            _calibrationsAppService = calibrationsAppService;
        }

        public ActionResult Index()
        {
            var model = new CalibrationsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Calibrations_Create, AppPermissions.Pages_Calibrations_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetCalibrationForEditOutput getCalibrationForEditOutput;

				if (id.HasValue){
					getCalibrationForEditOutput = await _calibrationsAppService.GetCalibrationForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getCalibrationForEditOutput = new GetCalibrationForEditOutput{
						Calibration = new CreateOrEditCalibrationDto()
					};
				getCalibrationForEditOutput.Calibration.DateReceived = DateTime.Now;
				getCalibrationForEditOutput.Calibration.VerificationDate = DateTime.Now;
				getCalibrationForEditOutput.Calibration.NextCalibrationDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditCalibrationViewModel()
				{
					Calibration = getCalibrationForEditOutput.Calibration,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewCalibration(int id)
        {
			var getCalibrationForViewDto = await _calibrationsAppService.GetCalibrationForView(id);

            var model = new CalibrationViewModel()
            {
                Calibration = getCalibrationForViewDto.Calibration
            };

            return View(model);
        }


    }
}