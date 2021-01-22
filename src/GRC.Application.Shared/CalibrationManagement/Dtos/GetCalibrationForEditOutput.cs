using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CalibrationManagement.Dtos
{
    public class GetCalibrationForEditOutput
    {
		public CreateOrEditCalibrationDto Calibration { get; set; }

		public string EquipmentEquipmentName { get; set;}


    }
}