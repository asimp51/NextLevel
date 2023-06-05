using GRC.KPIManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.KPIEntries
{
    public class CreateOrEditKPIEntryModalViewModel
    {
        public CreateOrEditKPIEntryDto KPIEntry { get; set; }

        public string KPIKPIName { get; set; }

        public List<KPIEntryKPILookupTableDto> KPIEntryKPIList { get; set; }

        public bool IsEditMode => KPIEntry.Id.HasValue;
    }
}