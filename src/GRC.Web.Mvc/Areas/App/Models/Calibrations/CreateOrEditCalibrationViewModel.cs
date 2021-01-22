using GRC.CalibrationManagement.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.LookUps;
using Abp.Organizations;

namespace GRC.Web.Areas.App.Models.Calibrations
{
    public class CreateOrEditCalibrationViewModel
    {
       public CreateOrEditCalibrationDto Calibration { get; set; }

        public List<LTMonitoringFrequency> MonitoringFrequency { get; set; }
        public List<OrganizationUnit> OrganizationUnits  { get; set; }


        public bool IsEditMode => Calibration.Id.HasValue;
    }
}