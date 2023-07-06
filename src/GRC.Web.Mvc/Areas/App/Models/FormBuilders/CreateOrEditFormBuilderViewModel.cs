using GRC.DocumentControl.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.FormBuilders
{
    public class CreateOrEditFormBuilderViewModel
    {
        public CreateOrEditFormBuilderDto FormBuilder { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public List<FormBuilderOrganizationUnitLookupTableDto> FormBuilderOrganizationUnitList { get; set; }
        public string RecordGroupName { get; set; }

        public List<FormBuilderOrganizationUnitLookupTableDto> FormBuilderRecordGroupList { get; set; }

        public bool IsEditMode => FormBuilder.Id.HasValue;
    }
}