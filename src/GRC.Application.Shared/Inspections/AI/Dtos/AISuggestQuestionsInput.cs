using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspections.AI.Dtos
{
    /// <summary>
    /// Input DTO for AI question suggestions
    /// </summary>
    public class AISuggestQuestionsInput
    {
        /// <summary>
        /// Section title/context
        /// </summary>
        [Required]
        public string SectionTitle { get; set; }

        /// <summary>
        /// Overall checklist context (name/description)
        /// </summary>
        public string ChecklistContext { get; set; }

        /// <summary>
        /// Existing questions in the section (to avoid duplicates)
        /// </summary>
        public List<string> ExistingQuestions { get; set; }

        /// <summary>
        /// Number of suggestions to generate
        /// </summary>
        public int SuggestionCount { get; set; } = 5;

        /// <summary>
        /// Industry context
        /// </summary>
        public string Industry { get; set; }

        /// <summary>
        /// Language
        /// </summary>
        public string Language { get; set; } = "en";
    }
}
