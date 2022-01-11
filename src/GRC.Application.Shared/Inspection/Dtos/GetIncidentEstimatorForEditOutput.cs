using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentEstimatorForEditOutput
    {
		public CreateOrEditIncidentEstimatorDto IncidentEstimator { get; set; }


    }
}