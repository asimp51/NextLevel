using System.Collections.Generic;
using Abp.Localization;
using GRC.Install.Dto;

namespace GRC.Web.Models.Install
{
    public class InstallViewModel
    {
        public List<ApplicationLanguage> Languages { get; set; }

        public AppSettingsJsonDto AppSettingsJson { get; set; }
    }
}
