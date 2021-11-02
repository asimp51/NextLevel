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
using Abp.Domain.Repositories;
using Abp.Organizations;
using GRC.LookUps;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Calibrations)]
    public class CalibrationsController : GRCControllerBase
    {
        private readonly ICalibrationsAppService _calibrationsAppService;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<LTMonitoringFrequency> _ltMonitoringFrequencyRepository;
        public CalibrationsController(IRepository<LTMonitoringFrequency> ltMonitoringFrequencyRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, ICalibrationsAppService calibrationsAppService)
        {
            _calibrationsAppService = calibrationsAppService;
            _organizationUnitRepository = organizationUnitRepository;
            _ltMonitoringFrequencyRepository = ltMonitoringFrequencyRepository;

        }

        public ActionResult Index()
        {
            var model = new CalibrationsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
        public ActionResult Setup()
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
            List<OrganizationUnit> OrganizationUnits = await _organizationUnitRepository.GetAllListAsync();
            List<LTMonitoringFrequency> MonitoringFrequency = await _ltMonitoringFrequencyRepository.GetAllListAsync();

            if (id.HasValue)
            {
                getCalibrationForEditOutput = await _calibrationsAppService.GetCalibrationForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getCalibrationForEditOutput = new GetCalibrationForEditOutput
                {
                    Calibration = new CreateOrEditCalibrationDto()
                };
                //getCalibrationForEditOutput.Calibration.DateReceived = DateTime.Now;
                //getCalibrationForEditOutput.Calibration.VerificationDate = DateTime.Now;
                //getCalibrationForEditOutput.Calibration.NextCalibrationDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditCalibrationViewModel()
            {
                Calibration = getCalibrationForEditOutput.Calibration,
                OrganizationUnits = OrganizationUnits,
                MonitoringFrequency = MonitoringFrequency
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