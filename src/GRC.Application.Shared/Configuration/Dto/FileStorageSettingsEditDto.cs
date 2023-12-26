using Abp.Auditing;
using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GRC.Configuration.Dto
{
    public class FileStorageSettingsEditDto
    {
        public string Provider { get; set; }

        public string ClientId { get; set; }
        public string ClientSecret { get; set; }

        public bool IsValid()
        {
            return !ClientId.IsNullOrWhiteSpace() && !ClientSecret.IsNullOrWhiteSpace();
        }


        
    }
}