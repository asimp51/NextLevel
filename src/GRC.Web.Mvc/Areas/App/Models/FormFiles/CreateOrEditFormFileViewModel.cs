using GRC.DocumentControl.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.FormFiles
{
    public class CreateOrEditFormFileModalViewModel
    {
        public CreateOrEditFormFileDto FormFile { get; set; }

        public string FormEntryFormName { get; set; }

        public List<FormFileFormEntryLookupTableDto> FormFileFormEntryList { get; set; }

        public bool IsEditMode => FormFile.Id.HasValue;
    }
}