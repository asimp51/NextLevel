using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GRC.Configuration.Host.Dto
{
    public class HostBillingSettingsEditDto
    {
        public string LegalName { get; set; }

        public string Address { get; set; }

        public List<SelectListItem> FileStorageCategory { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Azure" },
        new SelectListItem { Value = "2", Text = "AWS" },

    };
    }
}