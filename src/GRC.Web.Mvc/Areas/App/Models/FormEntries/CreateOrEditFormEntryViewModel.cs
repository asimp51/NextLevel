using GRC.DocumentControl.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.Sessions.Dto;

namespace GRC.Web.Areas.App.Models.FormEntries
{
    public class CreateOrEditFormEntryModalViewModel
    {
        public CreateOrEditFormEntryDto FormEntry { get; set; }

        public string FormBuilderFormName { get; set; }
        public string FormBuilderFormJson { get; set; }

        public bool IsView { get; set; }

        public List<FormEntryFormBuilderLookupTableDto> FormEntryFormBuilderList { get; set; }
		public List<FormFileDto> FormFileList { get; set; }

        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

        public string GetLogoUrl(string appPath, string logoSkin)
        {
            if (LoginInformations?.Tenant?.LogoId == null)
            {
                return appPath + $"Common/Images/thinkproxlogo.png";
            }

            //id parameter is used to prevent caching only.
            return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
        }
        public bool IsEditMode => FormEntry.Id.HasValue;
    }
}