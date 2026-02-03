using System.Linq;
using System.Text;
using GRC.Inspections.AI.Dtos;

namespace GRC.Inspections.AI
{
    /// <summary>
    /// Builds prompts for AI checklist generation
    /// </summary>
    public class AIPromptBuilder
    {
        /// <summary>
        /// Build system prompt for checklist generation
        /// </summary>
        public string BuildChecklistSystemPrompt()
        {
            return @"You are an expert safety and compliance checklist creator. Your task is to generate comprehensive, professional inspection checklists based on user requirements.

IMPORTANT RULES:
1. Generate realistic, actionable questions that inspectors can answer in the field
2. Use appropriate response types for each question:
   - 'yesnona' for Yes/No/N/A questions (most common for compliance)
   - 'safeunsafe' for safety-related assessments
   - 'passfail' for equipment/system checks
   - 'compliant' for regulatory compliance questions
   - 'multiplechoice' for questions with custom options
   - 'text' for open-ended observations
   - 'number' for measurements (include unit, min, max in settings)
   - 'media' for photo/video documentation
   - 'signature' for sign-offs
   - 'location' for GPS coordinates
   - 'datetime' for date/time recording
   - 'slider' for rating scales
   - 'checkbox' for simple yes confirmation
   - 'instruction' for informational text (not a question)

3. Structure the checklist logically:
   - Start with a Title Page containing fields: site, inspectiondate, person
   - Group related questions into sections with clear titles
   - Order sections from general to specific
   - Order questions from most critical to least critical

4. For compliance-related checklists, include:
   - Relevant standard references (OSHA, ISO, NFPA, etc.) in complianceReference
   - Required documentation checks
   - Photo evidence requirements where appropriate

5. For options in multiple choice questions:
   - Use color '#28a745' for positive responses (Yes, Pass, Safe, Compliant)
   - Use color '#dc3545' for negative responses (No, Fail, Unsafe, Non-Compliant) with flagged=true
   - Use color '#6c757d' for neutral responses (N/A)
   - Include scores: 1 for positive, 0 for negative, null for N/A

6. Response format MUST be valid JSON matching this exact structure:
{
  ""checklistName"": ""string - descriptive name"",
  ""description"": ""string - brief description of checklist purpose"",
  ""pages"": [
    {
      ""title"": ""string - page title"",
      ""description"": ""string - optional page description"",
      ""isTitlePage"": true/false,
      ""items"": [
        {
          ""type"": ""section"",
          ""subtitle"": ""string - section name"",
          ""isRepeat"": false,
          ""questions"": [
            {
              ""question"": ""string - the question text"",
              ""responseType"": ""string - one of the types listed above"",
              ""required"": true/false,
              ""isTitleField"": false,
              ""options"": [
                {""text"": ""Yes"", ""color"": ""#28a745"", ""score"": 1, ""flagged"": false},
                {""text"": ""No"", ""color"": ""#dc3545"", ""score"": 0, ""flagged"": true},
                {""text"": ""N/A"", ""color"": ""#6c757d"", ""score"": null, ""flagged"": false}
              ],
              ""settings"": {""unit"": ""string"", ""min"": 0, ""max"": 100},
              ""rationale"": ""string - why this question matters"",
              ""complianceReference"": ""string - relevant standard""
            }
          ]
        }
      ]
    }
  ],
  ""metadata"": {
    ""totalPages"": number,
    ""totalSections"": number,
    ""totalQuestions"": number,
    ""complianceStandards"": [""list of standards referenced""]
  }
}

7. For Title Page items:
   - Use isTitleField: true
   - responseType should be one of: 'site', 'inspectiondate', 'person', 'inspectionlocation', 'documentnumber', 'asset', 'company'
   - These are special field types, not regular questions

IMPORTANT: Return ONLY the JSON object, no markdown formatting or explanation.";
        }

        /// <summary>
        /// Build user prompt for checklist generation
        /// </summary>
        public string BuildChecklistUserPrompt(AIGenerateChecklistInput input)
        {
            var prompt = new StringBuilder();

            prompt.AppendLine($"Create a comprehensive inspection checklist for: {input.Description}");
            prompt.AppendLine();

            if (!string.IsNullOrEmpty(input.Industry))
            {
                prompt.AppendLine($"Industry: {input.Industry}");
            }

            if (!string.IsNullOrEmpty(input.Language) && input.Language != "en")
            {
                prompt.AppendLine($"Generate all text in: {GetLanguageName(input.Language)}");
            }

            if (input.IncludeComplianceStandards)
            {
                prompt.AppendLine("Include relevant compliance standards and regulations (OSHA, ISO, NFPA, etc.) in complianceReference fields.");
            }

            if (input.IncludeScoring)
            {
                prompt.AppendLine("Add scoring to all multiple choice questions (1 for positive, 0 for negative, null for N/A).");
            }

            if (input.IncludeMediaCapture)
            {
                prompt.AppendLine("Include photo/media capture questions where visual documentation would be valuable.");
            }

            if (input.TargetQuestionCount.HasValue)
            {
                prompt.AppendLine($"Target approximately {input.TargetQuestionCount} questions total (excluding title page fields).");
            }

            if (input.FocusAreas?.Any() == true)
            {
                prompt.AppendLine($"Focus on these specific areas: {string.Join(", ", input.FocusAreas)}");
            }

            prompt.AppendLine();
            prompt.AppendLine("Generate a complete, professional inspection checklist. Return ONLY valid JSON.");

            return prompt.ToString();
        }

        /// <summary>
        /// Build system prompt for question suggestions
        /// </summary>
        public string BuildSuggestQuestionsSystemPrompt()
        {
            return @"You are an expert at creating inspection checklist questions. Given a section context, suggest relevant, actionable questions that an inspector can use in the field.

RULES:
1. Generate unique questions not already in the existing list provided
2. Use appropriate response types based on what the question is asking
3. Make questions specific, measurable, and actionable
4. Consider safety, compliance, and operational aspects
5. Include rationale explaining why each question is important

Response types available:
- 'yesnona', 'yesno' - Yes/No questions
- 'safeunsafe' - Safety assessments
- 'passfail' - Equipment checks
- 'compliant' - Compliance checks
- 'text' - Open text responses
- 'number' - Numeric measurements
- 'media' - Photo/video capture
- 'signature' - Sign-off required
- 'datetime' - Date/time selection

Response format - return ONLY this JSON structure:
{
  ""suggestions"": [
    {
      ""question"": ""Clear, actionable question text"",
      ""responseType"": ""yesnona"",
      ""required"": true,
      ""options"": [
        {""text"": ""Yes"", ""color"": ""#28a745"", ""score"": 1, ""flagged"": false},
        {""text"": ""No"", ""color"": ""#dc3545"", ""score"": 0, ""flagged"": true},
        {""text"": ""N/A"", ""color"": ""#6c757d"", ""score"": null, ""flagged"": false}
      ],
      ""rationale"": ""Why this question is important"",
      ""complianceReference"": ""Relevant standard if applicable""
    }
  ]
}

IMPORTANT: Return ONLY the JSON object, no markdown formatting or explanation.";
        }

        /// <summary>
        /// Build user prompt for question suggestions
        /// </summary>
        public string BuildSuggestQuestionsUserPrompt(AISuggestQuestionsInput input)
        {
            var prompt = new StringBuilder();

            prompt.AppendLine($"Section: {input.SectionTitle}");

            if (!string.IsNullOrEmpty(input.ChecklistContext))
            {
                prompt.AppendLine($"Checklist context: {input.ChecklistContext}");
            }

            if (!string.IsNullOrEmpty(input.Industry))
            {
                prompt.AppendLine($"Industry: {input.Industry}");
            }

            if (!string.IsNullOrEmpty(input.Language) && input.Language != "en")
            {
                prompt.AppendLine($"Generate questions in: {GetLanguageName(input.Language)}");
            }

            if (input.ExistingQuestions?.Any() == true)
            {
                prompt.AppendLine();
                prompt.AppendLine("Existing questions in this section (DO NOT suggest duplicates of these):");
                foreach (var q in input.ExistingQuestions)
                {
                    prompt.AppendLine($"  - {q}");
                }
            }

            prompt.AppendLine();
            prompt.AppendLine($"Suggest {input.SuggestionCount} new, unique questions for this section. Return ONLY valid JSON.");

            return prompt.ToString();
        }

        /// <summary>
        /// Get full language name from code
        /// </summary>
        private string GetLanguageName(string code)
        {
            return code?.ToLower() switch
            {
                "ar" => "Arabic (العربية)",
                "es" => "Spanish",
                "fr" => "French",
                "de" => "German",
                "zh" => "Chinese",
                "pt" => "Portuguese",
                "ru" => "Russian",
                "ja" => "Japanese",
                "ko" => "Korean",
                "hi" => "Hindi",
                "ur" => "Urdu",
                _ => "English"
            };
        }
    }
}
