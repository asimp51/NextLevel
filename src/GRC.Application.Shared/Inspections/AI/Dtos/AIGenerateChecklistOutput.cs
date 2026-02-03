using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GRC.Inspections.AI.Dtos
{
    /// <summary>
    /// Output DTO for AI-generated checklist
    /// </summary>
    public class AIGenerateChecklistOutput
    {
        [JsonPropertyName("checklistName")]
        public string ChecklistName { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("pages")]
        public List<AIGeneratedPage> Pages { get; set; } = new List<AIGeneratedPage>();

        [JsonPropertyName("metadata")]
        public AIGenerationMetadata Metadata { get; set; }
    }

    /// <summary>
    /// Generated page structure
    /// </summary>
    public class AIGeneratedPage
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("isTitlePage")]
        public bool IsTitlePage { get; set; }

        [JsonPropertyName("items")]
        public List<AIGeneratedItem> Items { get; set; } = new List<AIGeneratedItem>();
    }

    /// <summary>
    /// Generated item (can be section or standalone question)
    /// </summary>
    public class AIGeneratedItem
    {
        /// <summary>
        /// "section" or "question"
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; }

        // Section properties
        [JsonPropertyName("subtitle")]
        public string Subtitle { get; set; }

        [JsonPropertyName("isRepeat")]
        public bool IsRepeat { get; set; }

        [JsonPropertyName("questions")]
        public List<AIGeneratedQuestion> Questions { get; set; }

        // Direct question properties (when Type = "question")
        [JsonPropertyName("question")]
        public string Question { get; set; }

        [JsonPropertyName("responseType")]
        public string ResponseType { get; set; }

        [JsonPropertyName("required")]
        public bool Required { get; set; }

        [JsonPropertyName("isTitleField")]
        public bool IsTitleField { get; set; }

        [JsonPropertyName("options")]
        public List<AIGeneratedOption> Options { get; set; }

        [JsonPropertyName("settings")]
        public AIQuestionSettings Settings { get; set; }
    }

    /// <summary>
    /// Generated question
    /// </summary>
    public class AIGeneratedQuestion
    {
        [JsonPropertyName("question")]
        public string Question { get; set; }

        [JsonPropertyName("responseType")]
        public string ResponseType { get; set; }

        [JsonPropertyName("required")]
        public bool Required { get; set; }

        [JsonPropertyName("isTitleField")]
        public bool IsTitleField { get; set; }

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

    /// <summary>
    /// Multiple choice option
    /// </summary>
    public class AIGeneratedOption
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; }

        [JsonPropertyName("score")]
        public int? Score { get; set; }

        [JsonPropertyName("flagged")]
        public bool Flagged { get; set; }
    }

    /// <summary>
    /// Question-specific settings
    /// </summary>
    public class AIQuestionSettings
    {
        // For number type
        [JsonPropertyName("unit")]
        public string Unit { get; set; }

        [JsonPropertyName("min")]
        public decimal? Min { get; set; }

        [JsonPropertyName("max")]
        public decimal? Max { get; set; }

        // For slider type
        [JsonPropertyName("sliderMin")]
        public int? SliderMin { get; set; }

        [JsonPropertyName("sliderMax")]
        public int? SliderMax { get; set; }

        [JsonPropertyName("sliderStep")]
        public int? SliderStep { get; set; }

        // For instruction type
        [JsonPropertyName("instructionText")]
        public string InstructionText { get; set; }
    }

    /// <summary>
    /// Metadata about the AI generation
    /// </summary>
    public class AIGenerationMetadata
    {
        [JsonPropertyName("totalPages")]
        public int TotalPages { get; set; }

        [JsonPropertyName("totalSections")]
        public int TotalSections { get; set; }

        [JsonPropertyName("totalQuestions")]
        public int TotalQuestions { get; set; }

        [JsonPropertyName("complianceStandards")]
        public List<string> ComplianceStandards { get; set; }

        [JsonPropertyName("modelUsed")]
        public string ModelUsed { get; set; }

        [JsonPropertyName("generatedAt")]
        public DateTime GeneratedAt { get; set; }
    }
}
