using GRC.DocumentControl.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.FormEntries
{
    public class CreateOrEditFormEntryModalViewModel
    {
        public CreateOrEditFormEntryDto FormEntry { get; set; }

        public string FormBuilderFormName { get; set; }

        public List<FormEntryFormBuilderLookupTableDto> FormEntryFormBuilderList { get; set; }

        public bool IsEditMode => FormEntry.Id.HasValue;
    }
}