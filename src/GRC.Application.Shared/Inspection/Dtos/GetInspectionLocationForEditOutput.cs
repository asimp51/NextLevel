using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetInspectionLocationForEditOutput
    {
        public CreateOrEditInspectionLocationDto InspectionLocation { get; set; }

    }
}