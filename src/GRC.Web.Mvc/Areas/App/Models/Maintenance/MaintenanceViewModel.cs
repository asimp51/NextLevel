using System.Collections.Generic;
using GRC.Caching.Dto;

namespace GRC.Web.Areas.App.Models.Maintenance
{
    public class MaintenanceViewModel
    {
        public IReadOnlyList<CacheDto> Caches { get; set; }
    }
}