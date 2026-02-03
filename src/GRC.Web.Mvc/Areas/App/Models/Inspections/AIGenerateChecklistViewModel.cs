using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.Inspections
{
    /// <summary>
    /// ViewModel for AI Generate Checklist Modal
    /// </summary>
    public class AIGenerateChecklistViewModel
    {
        public List<SelectListItem> Industries { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Languages { get; set; } = new List<SelectListItem>();
    }
}
