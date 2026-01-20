using GRC.Inpection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Inspections
{
    public class CreateOrEditInspectionModalViewModel
    {
        public CreateOrEditInspectionDto Inspection { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string InspectionTypeTitle { get; set; }

        public string InspectionLocationTitle { get; set; }

        public List<InspectionOrganizationUnitLookupTableDto> InspectionOrganizationUnitList { get; set; }

        public List<InspectionTypeLookupTableDto> InspectionTypeList { get; set; }

        public List<InspectionLocationLookupTableDto> InspectionLocationList { get; set; }

        public bool IsEditMode => Inspection.Id.HasValue;
    }
}