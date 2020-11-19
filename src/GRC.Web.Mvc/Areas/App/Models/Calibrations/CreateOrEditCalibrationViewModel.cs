using GRC.CalibrationManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Calibrations
{
    public class CreateOrEditCalibrationViewModel
    {
       public CreateOrEditCalibrationDto Calibration { get; set; }

	   
       
	   public bool IsEditMode => Calibration.Id.HasValue;
    }
}