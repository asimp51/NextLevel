using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inpection.Dtos
{
    public class GetInspectionForEditOutput
    {
        public CreateOrEditInspectionDto Inspection { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string InspectionTypeTitle { get; set; }

        public string InspectionLocationTitle { get; set; }

    }
}