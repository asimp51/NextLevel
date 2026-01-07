using GRC.MRM.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.RiskHazards
{
    public class ControlEffectivenessModalViewModel
    {
        // Control/Mitigation Identification
        public long ControlId { get; set; }
        public bool IsMitigation { get; set; }

        // Current Effectiveness Data
        public int? ControlLimit { get; set; }  // 1=Ineffective, 2=Weak, 3=Moderate, 4=Strong
        public string ControlName { get; set; }
        public string ControlCategory { get; set; }
        public string ControlType { get; set; }
        public string ControlFrequency { get; set; }
        public long? Responsibility { get; set; }  // UserId
        public string ControlImpact { get; set; }  // 1=Likelihood, 2=Consequences, 3=Both

        // Assessment Data
        public string AssessmentMode { get; set; }  // 'quick' or 'advanced'
        public string Question1Answer { get; set; }
        public string Question2Answer { get; set; }
        public string Question3Answer { get; set; }
        public string Question4Answer { get; set; }

        // Dropdowns
        public IEnumerable<Employee> UserList { get; set; }
        public List<SelectListItemDto> CategoryList { get; set; }
        public List<SelectListItemDto> TypeList { get; set; }
        public List<SelectListItemDto> FrequencyList { get; set; }
        public List<SelectListItemDto> ImpactList { get; set; }

        public ControlEffectivenessModalViewModel()
        {
            UserList = new List<Employee>();
            CategoryList = new List<SelectListItemDto>();
            TypeList = new List<SelectListItemDto>();
            FrequencyList = new List<SelectListItemDto>();
            ImpactList = new List<SelectListItemDto>();
        }
    }

    public class SelectListItemDto
    {
        public string Value { get; set; }
        public string Text { get; set; }
    }

    public class UserHierarchyDto
    {
        public string id { get; set; }
        public string name { get; set; }
        public string hasChild { get; set; }
        public string userId { get; set; }
        public string expanded { get; set; }
    }
}
