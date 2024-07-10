using GRC.DocumentControl.Dtos;
using GRC.MRM.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.FormBuilders
{
    public class FormBuildersViewModel
    {
        public string FilterText { get; set; }
        public List<FormBuilderOrganizationUnitLookupTableDto> FormBuilderOrganizationUnitList { get; set; }

        public List<FormBuilderOrganizationUnitLookupTableDto> FormBuilderRecordGroupList { get; set; }
        public IEnumerable<SelectListItem> UserList { get; set; }



    }
}