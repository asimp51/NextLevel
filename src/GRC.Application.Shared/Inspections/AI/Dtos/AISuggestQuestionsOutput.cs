using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GRC.Inspections.AI.Dtos
{
    /// <summary>
    /// Output DTO for AI question suggestions
    /// </summary>
    public class AISuggestQuestionsOutput
    {
        [JsonPropertyName("suggestions")]
        public List<AISuggestedQuestion> Suggestions { get; set; } = new List<AISuggestedQuestion>();
    }

    /// <summary>
    /// A single suggested question
    /// </summary>
    public class AISuggestedQuestion
    {
        [JsonPropertyName("question")]
        public string Question { get; set; }

        [JsonPropertyName("responseType")]
        public string ResponseType { get; set; }

        [JsonPropertyName("required")]
        public bool Required { get; set; }

        [JsonPropertyName("options")]
        public List<AIGeneratedOption> Options { get; set; }

        [JsonPropertyName("settings")]
        public AIQuestionSettings Settings { get; set; }

        /// <summary>
        /// AI explanation of why this question is important
        /// </summary>
        [JsonPropertyName("rationale")]
        public string Rationale { get; set; }

        /// <summary>
        /// Compliance standard reference if applicable
        /// </summary>
        [JsonPropertyName("complianceReference")]
        public string ComplianceReference { get; set; }
    }
}
