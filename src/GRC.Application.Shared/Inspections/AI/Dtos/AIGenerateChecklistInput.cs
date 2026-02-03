using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspections.AI.Dtos
{
    /// <summary>
    /// Input DTO for AI checklist generation
    /// </summary>
    public class AIGenerateChecklistInput
    {
        /// <summary>
        /// User's description of the checklist they want
        /// e.g., "Fire safety inspection for a warehouse"
        /// </summary>
        [Required]
        [StringLength(2000, MinimumLength = 10)]
        public string Description { get; set; }

        /// <summary>
        /// Industry context for better suggestions
        /// e.g., "Manufacturing", "Healthcare", "Construction"
        /// </summary>
        public string Industry { get; set; }

        /// <summary>
        /// Target language for the checklist
        /// e.g., "en", "ar"
        /// </summary>
        public string Language { get; set; } = "en";

        /// <summary>
        /// Include compliance standards (OSHA, ISO, etc.)
        /// </summary>
        public bool IncludeComplianceStandards { get; set; }

        /// <summary>
        /// Add scoring to questions
        /// </summary>
        public bool IncludeScoring { get; set; } = true;

        /// <summary>
        /// Include media capture requirements
        /// </summary>
        public bool IncludeMediaCapture { get; set; }

        /// <summary>
        /// Approximate number of questions desired
        /// </summary>
        public int? TargetQuestionCount { get; set; } = 20;

        /// <summary>
        /// Specific areas/sections to focus on
        /// </summary>
        public List<string> FocusAreas { get; set; }
    }
}
