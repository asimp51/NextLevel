# AI Checklist Generation - Technical Implementation Plan

## Overview
Implement AI-powered checklist generation for the Visual Checklist Builder, similar to SafetyCulture's AI features. This includes:
- **Feature A**: Generate complete checklist from a description
- **Feature B**: Suggest questions for existing sections

---

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              USER INTERFACE                                  │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                             │
│  ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐         │
│  │  AI Generate    │    │  AI Suggest     │    │  AI Improve     │         │
│  │  Checklist Btn  │    │  Questions Btn  │    │  Question Btn   │         │
│  └────────┬────────┘    └────────┬────────┘    └────────┬────────┘         │
│           │                      │                      │                   │
│           ▼                      ▼                      ▼                   │
│  ┌─────────────────────────────────────────────────────────────────┐       │
│  │              _AIGenerateChecklistModal.cshtml                    │       │
│  │  ┌─────────────────────────────────────────────────────────┐    │       │
│  │  │  "Describe the checklist you want to create..."         │    │       │
│  │  │  ┌─────────────────────────────────────────────────┐    │    │       │
│  │  │  │ Fire safety inspection for a 3-story office     │    │    │       │
│  │  │  │ building with server room and cafeteria         │    │    │       │
│  │  │  └─────────────────────────────────────────────────┘    │    │       │
│  │  │  [Industry: Manufacturing ▼] [Language: English ▼]      │    │       │
│  │  │                                                         │    │       │
│  │  │  [ ] Include compliance standards (OSHA, ISO, etc.)     │    │       │
│  │  │  [ ] Add scoring for each question                      │    │       │
│  │  │  [ ] Include media capture requirements                 │    │       │
│  │  │                                                         │    │       │
│  │  │              [Cancel]  [🤖 Generate Checklist]          │    │       │
│  │  └─────────────────────────────────────────────────────────┘    │       │
│  └─────────────────────────────────────────────────────────────────┘       │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                              CONTROLLER LAYER                                │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                             │
│  InspectionsController.cs                                                   │
│  ├── [POST] GenerateChecklistWithAI(AIGenerateChecklistInput input)         │
│  ├── [POST] SuggestQuestionsWithAI(AISuggestQuestionsInput input)           │
│  └── [POST] ImproveQuestionWithAI(AIImproveQuestionInput input)             │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                           APPLICATION SERVICE LAYER                          │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                             │
│  AIChecklistAppService.cs                                                   │
│  ├── GenerateChecklistAsync(AIGenerateChecklistInput input)                 │
│  │   └── Returns: AIGenerateChecklistOutput (JSON structure)                │
│  ├── SuggestQuestionsAsync(AISuggestQuestionsInput input)                   │
│  │   └── Returns: List<AISuggestedQuestion>                                 │
│  └── ImproveQuestionAsync(AIImproveQuestionInput input)                     │
│      └── Returns: AIImprovedQuestion                                        │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                              AI SERVICE LAYER                                │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                             │
│  IAIProvider.cs (Interface)                                                 │
│  ├── OpenAIProvider.cs      ← GPT-4 / GPT-3.5                              │
│  ├── AzureOpenAIProvider.cs ← Azure OpenAI Service                         │
│  └── ClaudeProvider.cs      ← Anthropic Claude (optional)                  │
│                                                                             │
│  AIPromptBuilder.cs                                                         │
│  ├── BuildChecklistGenerationPrompt(input)                                  │
│  ├── BuildQuestionSuggestionPrompt(input)                                   │
│  └── BuildQuestionImprovementPrompt(input)                                  │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                           EXTERNAL AI API                                    │
├─────────────────────────────────────────────────────────────────────────────┤
│  OpenAI API / Azure OpenAI / Claude API                                     │
│  - Model: GPT-4 or GPT-3.5-turbo (configurable)                            │
│  - Response: JSON structured checklist data                                 │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## File Structure

### New Files to Create

```
src/
├── GRC.Application/
│   └── Inspections/
│       ├── AI/
│       │   ├── AIChecklistAppService.cs           ← Main AI service
│       │   ├── IAIChecklistAppService.cs          ← Interface
│       │   ├── Providers/
│       │   │   ├── IAIProvider.cs                 ← Provider interface
│       │   │   ├── OpenAIProvider.cs              ← OpenAI implementation
│       │   │   └── AzureOpenAIProvider.cs         ← Azure implementation
│       │   └── AIPromptBuilder.cs                 ← Prompt engineering
│       │
├── GRC.Application.Shared/
│   └── Inspections/
│       └── AI/
│           └── Dtos/
│               ├── AIGenerateChecklistInput.cs    ← Input DTO
│               ├── AIGenerateChecklistOutput.cs   ← Output DTO
│               ├── AISuggestQuestionsInput.cs     ← Suggest input
│               ├── AISuggestQuestionsOutput.cs    ← Suggest output
│               ├── AIImproveQuestionInput.cs      ← Improve input
│               └── AIImproveQuestionOutput.cs     ← Improve output
│
├── GRC.Web.Mvc/
│   └── Areas/App/
│       ├── Controllers/
│       │   └── InspectionsController.cs           ← Add AI endpoints
│       ├── Views/Inspections/
│       │   ├── _AIGenerateChecklistModal.cshtml   ← AI modal view
│       │   └── ChecklistVisualBuilder.cshtml      ← Add AI buttons
│       └── wwwroot/view-resources/.../Inspections/
│           ├── _AIGenerateChecklistModal.js       ← Modal JS
│           └── ChecklistVisualBuilder.js          ← Add AI functions
│
└── GRC.Core/
    └── Configuration/
        └── AISettings.cs                          ← AI configuration
```

### Files to Modify

```
src/
├── GRC.Web.Mvc/
│   └── Areas/App/
│       ├── Views/Inspections/
│       │   └── ChecklistVisualBuilder.cshtml      ← Add AI buttons
│       └── wwwroot/view-resources/.../
│           ├── ChecklistVisualBuilder.js          ← Add AI integration
│           └── ChecklistVisualBuilder.css         ← AI button styles
│
├── GRC.Core/
│   └── Localization/GRC/
│       ├── GRC.xml                                ← English strings
│       └── GRC-ar.xml                             ← Arabic strings
│
└── appsettings.json                               ← AI API keys config
```

---

## Detailed Implementation

### 1. DTOs (Data Transfer Objects)

#### AIGenerateChecklistInput.cs
```csharp
namespace GRC.Inspections.AI.Dtos
{
    public class AIGenerateChecklistInput
    {
        /// <summary>
        /// User's description of the checklist they want
        /// e.g., "Fire safety inspection for a warehouse"
        /// </summary>
        [Required]
        [StringLength(2000)]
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
        public bool IncludeScoring { get; set; }

        /// <summary>
        /// Include media capture requirements
        /// </summary>
        public bool IncludeMediaCapture { get; set; }

        /// <summary>
        /// Approximate number of questions desired
        /// </summary>
        public int? TargetQuestionCount { get; set; }

        /// <summary>
        /// Specific areas/sections to focus on
        /// </summary>
        public List<string> FocusAreas { get; set; }
    }
}
```

#### AIGenerateChecklistOutput.cs
```csharp
namespace GRC.Inspections.AI.Dtos
{
    public class AIGenerateChecklistOutput
    {
        public string ChecklistName { get; set; }
        public string Description { get; set; }
        public List<AIGeneratedPage> Pages { get; set; } = new List<AIGeneratedPage>();

        /// <summary>
        /// Metadata about the generation
        /// </summary>
        public AIGenerationMetadata Metadata { get; set; }
    }

    public class AIGeneratedPage
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsTitlePage { get; set; }
        public List<AIGeneratedItem> Items { get; set; } = new List<AIGeneratedItem>();
    }

    public class AIGeneratedItem
    {
        /// <summary>
        /// "section" or "question"
        /// </summary>
        public string Type { get; set; }

        // Section properties
        public string Subtitle { get; set; }
        public bool IsRepeat { get; set; }
        public List<AIGeneratedQuestion> Questions { get; set; }

        // Direct question properties (when Type = "question")
        public string Question { get; set; }
        public string ResponseType { get; set; }
        public bool Required { get; set; }
        public List<AIGeneratedOption> Options { get; set; }
        public AIQuestionSettings Settings { get; set; }
    }

    public class AIGeneratedQuestion
    {
        public string Question { get; set; }
        public string ResponseType { get; set; }
        public bool Required { get; set; }
        public List<AIGeneratedOption> Options { get; set; }
        public AIQuestionSettings Settings { get; set; }

        /// <summary>
        /// AI explanation of why this question is important
        /// </summary>
        public string Rationale { get; set; }

        /// <summary>
        /// Compliance standard reference if applicable
        /// </summary>
        public string ComplianceReference { get; set; }
    }

    public class AIGeneratedOption
    {
        public string Text { get; set; }
        public string Color { get; set; }
        public int? Score { get; set; }
        public bool Flagged { get; set; }
    }

    public class AIQuestionSettings
    {
        // For number type
        public string Unit { get; set; }
        public decimal? Min { get; set; }
        public decimal? Max { get; set; }

        // For slider type
        public int? SliderMin { get; set; }
        public int? SliderMax { get; set; }
        public int? SliderStep { get; set; }

        // For instruction type
        public string InstructionText { get; set; }
    }

    public class AIGenerationMetadata
    {
        public int TotalPages { get; set; }
        public int TotalSections { get; set; }
        public int TotalQuestions { get; set; }
        public List<string> ComplianceStandards { get; set; }
        public string ModelUsed { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
```

#### AISuggestQuestionsInput.cs
```csharp
namespace GRC.Inspections.AI.Dtos
{
    public class AISuggestQuestionsInput
    {
        /// <summary>
        /// Section title/context
        /// </summary>
        [Required]
        public string SectionTitle { get; set; }

        /// <summary>
        /// Overall checklist context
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

    public class AISuggestQuestionsOutput
    {
        public List<AISuggestedQuestion> Suggestions { get; set; } = new List<AISuggestedQuestion>();
    }

    public class AISuggestedQuestion
    {
        public string Question { get; set; }
        public string ResponseType { get; set; }
        public bool Required { get; set; }
        public List<AIGeneratedOption> Options { get; set; }
        public string Rationale { get; set; }
        public string ComplianceReference { get; set; }
    }
}
```

---

### 2. AI Provider Interface & Implementation

#### IAIProvider.cs
```csharp
namespace GRC.Inspections.AI.Providers
{
    public interface IAIProvider
    {
        Task<string> GenerateCompletionAsync(string systemPrompt, string userPrompt, AIRequestOptions options = null);
        Task<T> GenerateStructuredCompletionAsync<T>(string systemPrompt, string userPrompt, AIRequestOptions options = null);
    }

    public class AIRequestOptions
    {
        public string Model { get; set; } = "gpt-4";
        public double Temperature { get; set; } = 0.7;
        public int MaxTokens { get; set; } = 4000;
        public bool JsonMode { get; set; } = true;
    }
}
```

#### OpenAIProvider.cs
```csharp
using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace GRC.Inspections.AI.Providers
{
    public class OpenAIProvider : IAIProvider
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _defaultModel;

        public OpenAIProvider(IConfiguration configuration, HttpClient httpClient)
        {
            _httpClient = httpClient;
            _apiKey = configuration["AI:OpenAI:ApiKey"];
            _defaultModel = configuration["AI:OpenAI:Model"] ?? "gpt-4";

            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<string> GenerateCompletionAsync(string systemPrompt, string userPrompt, AIRequestOptions options = null)
        {
            options ??= new AIRequestOptions();

            var requestBody = new
            {
                model = options.Model ?? _defaultModel,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                temperature = options.Temperature,
                max_tokens = options.MaxTokens,
                response_format = options.JsonMode ? new { type = "json_object" } : null
            };

            var response = await _httpClient.PostAsJsonAsync(
                "https://api.openai.com/v1/chat/completions",
                requestBody
            );

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OpenAIResponse>();
            return result.Choices[0].Message.Content;
        }

        public async Task<T> GenerateStructuredCompletionAsync<T>(string systemPrompt, string userPrompt, AIRequestOptions options = null)
        {
            var json = await GenerateCompletionAsync(systemPrompt, userPrompt, options);
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }

    internal class OpenAIResponse
    {
        public List<OpenAIChoice> Choices { get; set; }
    }

    internal class OpenAIChoice
    {
        public OpenAIMessage Message { get; set; }
    }

    internal class OpenAIMessage
    {
        public string Content { get; set; }
    }
}
```

---

### 3. AI Prompt Builder

#### AIPromptBuilder.cs
```csharp
namespace GRC.Inspections.AI
{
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
   - 'number' for measurements (include unit, min, max)
   - 'media' for photo/video documentation
   - 'signature' for sign-offs
   - 'location' for GPS coordinates
   - 'datetime' for date/time recording

3. Structure the checklist logically:
   - Start with a Title Page containing: site, inspectiondate, person
   - Group related questions into sections
   - Order sections from general to specific
   - Order questions from most critical to least critical

4. For compliance-related checklists, include:
   - Relevant standard references (OSHA, ISO, NFPA, etc.)
   - Required documentation checks
   - Mandatory photo evidence questions

5. Response format MUST be valid JSON matching this structure:
{
  ""checklistName"": ""string"",
  ""description"": ""string"",
  ""pages"": [
    {
      ""title"": ""string"",
      ""description"": ""string"",
      ""isTitlePage"": boolean,
      ""items"": [
        {
          ""type"": ""section"",
          ""subtitle"": ""string"",
          ""isRepeat"": boolean,
          ""questions"": [
            {
              ""question"": ""string"",
              ""responseType"": ""string"",
              ""required"": boolean,
              ""options"": [{""text"": ""string"", ""color"": ""#hex"", ""score"": number, ""flagged"": boolean}],
              ""settings"": {""unit"": ""string"", ""min"": number, ""max"": number},
              ""rationale"": ""string"",
              ""complianceReference"": ""string""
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
    ""complianceStandards"": [""string""]
  }
}";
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
                prompt.AppendLine("Include relevant compliance standards and regulations.");
            }

            if (input.IncludeScoring)
            {
                prompt.AppendLine("Add scoring to questions (1 for positive, 0 for negative, null for N/A).");
            }

            if (input.IncludeMediaCapture)
            {
                prompt.AppendLine("Include photo/media capture requirements where appropriate.");
            }

            if (input.TargetQuestionCount.HasValue)
            {
                prompt.AppendLine($"Target approximately {input.TargetQuestionCount} questions total.");
            }

            if (input.FocusAreas?.Any() == true)
            {
                prompt.AppendLine($"Focus on these areas: {string.Join(", ", input.FocusAreas)}");
            }

            prompt.AppendLine();
            prompt.AppendLine("Generate a complete, professional checklist in JSON format.");

            return prompt.ToString();
        }

        /// <summary>
        /// Build system prompt for question suggestions
        /// </summary>
        public string BuildSuggestQuestionsSystemPrompt()
        {
            return @"You are an expert at creating inspection checklist questions. Given a section context, suggest relevant, actionable questions that an inspector can use in the field.

RULES:
1. Generate unique questions not already in the existing list
2. Use appropriate response types
3. Make questions specific and measurable
4. Consider safety, compliance, and operational aspects

Response format:
{
  ""suggestions"": [
    {
      ""question"": ""string"",
      ""responseType"": ""string"",
      ""required"": boolean,
      ""options"": [{""text"": ""string"", ""color"": ""#hex"", ""score"": number, ""flagged"": boolean}],
      ""rationale"": ""Why this question is important"",
      ""complianceReference"": ""Relevant standard if applicable""
    }
  ]
}";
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

            if (input.ExistingQuestions?.Any() == true)
            {
                prompt.AppendLine("Existing questions (do not duplicate):");
                foreach (var q in input.ExistingQuestions)
                {
                    prompt.AppendLine($"  - {q}");
                }
            }

            prompt.AppendLine();
            prompt.AppendLine($"Suggest {input.SuggestionCount} new questions for this section.");

            return prompt.ToString();
        }

        private string GetLanguageName(string code)
        {
            return code switch
            {
                "ar" => "Arabic",
                "es" => "Spanish",
                "fr" => "French",
                "de" => "German",
                "zh" => "Chinese",
                _ => "English"
            };
        }
    }
}
```

---

### 4. AI Application Service

#### AIChecklistAppService.cs
```csharp
using Abp.Application.Services;
using Abp.Authorization;
using GRC.Authorization;
using GRC.Inspections.AI.Dtos;
using GRC.Inspections.AI.Providers;

namespace GRC.Inspections.AI
{
    [AbpAuthorize(AppPermissions.Pages_Inspections)]
    public class AIChecklistAppService : GRCAppServiceBase, IAIChecklistAppService
    {
        private readonly IAIProvider _aiProvider;
        private readonly AIPromptBuilder _promptBuilder;

        public AIChecklistAppService(
            IAIProvider aiProvider,
            AIPromptBuilder promptBuilder)
        {
            _aiProvider = aiProvider;
            _promptBuilder = promptBuilder;
        }

        /// <summary>
        /// Generate a complete checklist from a description
        /// </summary>
        public async Task<AIGenerateChecklistOutput> GenerateChecklistAsync(AIGenerateChecklistInput input)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(input.Description))
            {
                throw new UserFriendlyException(L("PleaseProvideDescription"));
            }

            // Build prompts
            var systemPrompt = _promptBuilder.BuildChecklistSystemPrompt();
            var userPrompt = _promptBuilder.BuildChecklistUserPrompt(input);

            // Call AI
            var result = await _aiProvider.GenerateStructuredCompletionAsync<AIGenerateChecklistOutput>(
                systemPrompt,
                userPrompt,
                new AIRequestOptions
                {
                    Temperature = 0.7,
                    MaxTokens = 4000,
                    JsonMode = true
                }
            );

            // Add metadata
            result.Metadata ??= new AIGenerationMetadata();
            result.Metadata.GeneratedAt = DateTime.UtcNow;
            result.Metadata.ModelUsed = "gpt-4";

            // Convert to Visual Builder JSON format
            return ConvertToVisualBuilderFormat(result);
        }

        /// <summary>
        /// Suggest questions for a section
        /// </summary>
        public async Task<AISuggestQuestionsOutput> SuggestQuestionsAsync(AISuggestQuestionsInput input)
        {
            var systemPrompt = _promptBuilder.BuildSuggestQuestionsSystemPrompt();
            var userPrompt = _promptBuilder.BuildSuggestQuestionsUserPrompt(input);

            var result = await _aiProvider.GenerateStructuredCompletionAsync<AISuggestQuestionsOutput>(
                systemPrompt,
                userPrompt,
                new AIRequestOptions
                {
                    Temperature = 0.8,
                    MaxTokens = 2000,
                    JsonMode = true
                }
            );

            return result;
        }

        /// <summary>
        /// Convert AI output to Visual Builder JSON format
        /// </summary>
        private AIGenerateChecklistOutput ConvertToVisualBuilderFormat(AIGenerateChecklistOutput aiOutput)
        {
            // Ensure the structure matches what ChecklistVisualBuilder.js expects
            foreach (var page in aiOutput.Pages)
            {
                if (page.IsTitlePage)
                {
                    // Convert title page fields
                    foreach (var item in page.Items)
                    {
                        if (item.Type == "section" && item.Questions != null)
                        {
                            foreach (var q in item.Questions)
                            {
                                q.IsTitleField = true;
                            }
                        }
                    }
                }

                // Ensure proper option colors
                foreach (var item in page.Items)
                {
                    if (item.Questions != null)
                    {
                        foreach (var q in item.Questions)
                        {
                            EnsureProperOptionColors(q);
                        }
                    }
                }
            }

            return aiOutput;
        }

        private void EnsureProperOptionColors(AIGeneratedQuestion question)
        {
            if (question.Options == null) return;

            // Standard colors for common response types
            var colorMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "yes", "#28a745" },
                { "no", "#dc3545" },
                { "n/a", "#6c757d" },
                { "na", "#6c757d" },
                { "safe", "#28a745" },
                { "unsafe", "#dc3545" },
                { "pass", "#28a745" },
                { "fail", "#dc3545" },
                { "compliant", "#28a745" },
                { "non-compliant", "#dc3545" },
                { "noncompliant", "#dc3545" }
            };

            foreach (var opt in question.Options)
            {
                if (string.IsNullOrEmpty(opt.Color) && colorMap.TryGetValue(opt.Text, out var color))
                {
                    opt.Color = color;
                }
                else if (string.IsNullOrEmpty(opt.Color))
                {
                    opt.Color = "#6c757d"; // Default gray
                }
            }
        }
    }
}
```

---

### 5. Controller Endpoints

#### InspectionsController.cs (Add these methods)
```csharp
// Add to InspectionsController.cs

private readonly IAIChecklistAppService _aiChecklistAppService;

// Add to constructor
public InspectionsController(
    // ... existing parameters ...
    IAIChecklistAppService aiChecklistAppService)
{
    // ... existing assignments ...
    _aiChecklistAppService = aiChecklistAppService;
}

/// <summary>
/// Show AI Generate Checklist Modal
/// </summary>
[HttpGet]
public PartialViewResult AIGenerateChecklistModal()
{
    var model = new AIGenerateChecklistViewModel
    {
        Industries = GetIndustryList(),
        Languages = GetLanguageList()
    };
    return PartialView("_AIGenerateChecklistModal", model);
}

/// <summary>
/// Generate checklist with AI
/// </summary>
[HttpPost]
public async Task<JsonResult> GenerateChecklistWithAI([FromBody] AIGenerateChecklistInput input)
{
    var result = await _aiChecklistAppService.GenerateChecklistAsync(input);
    return Json(new AjaxResponse(result));
}

/// <summary>
/// Suggest questions with AI
/// </summary>
[HttpPost]
public async Task<JsonResult> SuggestQuestionsWithAI([FromBody] AISuggestQuestionsInput input)
{
    var result = await _aiChecklistAppService.SuggestQuestionsAsync(input);
    return Json(new AjaxResponse(result));
}

private List<SelectListItem> GetIndustryList()
{
    return new List<SelectListItem>
    {
        new SelectListItem { Value = "", Text = L("SelectIndustry") },
        new SelectListItem { Value = "Manufacturing", Text = L("Manufacturing") },
        new SelectListItem { Value = "Construction", Text = L("Construction") },
        new SelectListItem { Value = "Healthcare", Text = L("Healthcare") },
        new SelectListItem { Value = "Oil & Gas", Text = L("OilAndGas") },
        new SelectListItem { Value = "Food & Beverage", Text = L("FoodAndBeverage") },
        new SelectListItem { Value = "Retail", Text = L("Retail") },
        new SelectListItem { Value = "Transportation", Text = L("Transportation") },
        new SelectListItem { Value = "Hospitality", Text = L("Hospitality") },
        new SelectListItem { Value = "Education", Text = L("Education") },
        new SelectListItem { Value = "Other", Text = L("Other") }
    };
}

private List<SelectListItem> GetLanguageList()
{
    return new List<SelectListItem>
    {
        new SelectListItem { Value = "en", Text = "English" },
        new SelectListItem { Value = "ar", Text = "العربية" }
    };
}
```

---

### 6. Frontend Implementation

#### _AIGenerateChecklistModal.cshtml
```html
@model GRC.Web.Areas.App.Models.Inspections.AIGenerateChecklistViewModel

<div class="modal-header">
    <h5 class="modal-title">
        <i class="fas fa-robot mr-2"></i>@L("GenerateWithAI")
    </h5>
    <button type="button" class="close" data-dismiss="modal">
        <span>&times;</span>
    </button>
</div>

<div class="modal-body">
    <form id="AIGenerateChecklistForm" role="form" novalidate>
        <!-- Description -->
        <div class="form-group">
            <label for="AIDescription" class="required">@L("DescribeYourChecklist")</label>
            <textarea id="AIDescription"
                      class="form-control"
                      rows="4"
                      maxlength="2000"
                      placeholder="@L("AIDescriptionPlaceholder")"
                      required></textarea>
            <small class="text-muted">@L("AIDescriptionHint")</small>
        </div>

        <div class="row">
            <!-- Industry -->
            <div class="col-md-6">
                <div class="form-group">
                    <label for="AIIndustry">@L("Industry")</label>
                    <select id="AIIndustry" class="form-control">
                        @foreach (var industry in Model.Industries)
                        {
                            <option value="@industry.Value">@industry.Text</option>
                        }
                    </select>
                </div>
            </div>

            <!-- Language -->
            <div class="col-md-6">
                <div class="form-group">
                    <label for="AILanguage">@L("Language")</label>
                    <select id="AILanguage" class="form-control">
                        @foreach (var lang in Model.Languages)
                        {
                            <option value="@lang.Value">@lang.Text</option>
                        }
                    </select>
                </div>
            </div>
        </div>

        <!-- Options -->
        <div class="ai-options">
            <h6>@L("Options")</h6>
            <div class="custom-control custom-checkbox">
                <input type="checkbox" class="custom-control-input" id="IncludeComplianceStandards">
                <label class="custom-control-label" for="IncludeComplianceStandards">
                    @L("IncludeComplianceStandards")
                </label>
            </div>
            <div class="custom-control custom-checkbox">
                <input type="checkbox" class="custom-control-input" id="IncludeScoring" checked>
                <label class="custom-control-label" for="IncludeScoring">
                    @L("AddScoringToQuestions")
                </label>
            </div>
            <div class="custom-control custom-checkbox">
                <input type="checkbox" class="custom-control-input" id="IncludeMediaCapture">
                <label class="custom-control-label" for="IncludeMediaCapture">
                    @L("IncludePhotoRequirements")
                </label>
            </div>
        </div>

        <!-- Question Count Slider -->
        <div class="form-group mt-3">
            <label>@L("ApproximateQuestions"): <span id="QuestionCountDisplay">20</span></label>
            <input type="range" class="custom-range" id="TargetQuestionCount" min="10" max="100" value="20" step="5">
        </div>

        <!-- AI Generation Preview -->
        <div id="AIGenerationPreview" class="ai-preview" style="display:none;">
            <div class="preview-header">
                <h6><i class="fas fa-eye mr-2"></i>@L("Preview")</h6>
            </div>
            <div class="preview-content">
                <!-- Will be populated by JavaScript -->
            </div>
        </div>
    </form>
</div>

<div class="modal-footer">
    <div class="ai-status" id="AIStatus" style="display:none;">
        <div class="spinner-border spinner-border-sm text-primary" role="status"></div>
        <span id="AIStatusText">@L("GeneratingChecklist")</span>
    </div>
    <button type="button" class="btn btn-secondary" data-dismiss="modal">@L("Cancel")</button>
    <button type="button" class="btn btn-primary" id="GenerateWithAIBtn">
        <i class="fas fa-magic mr-1"></i>@L("Generate")
    </button>
    <button type="button" class="btn btn-success" id="ApplyGeneratedBtn" style="display:none;">
        <i class="fas fa-check mr-1"></i>@L("ApplyToBuilder")
    </button>
</div>
```

#### _AIGenerateChecklistModal.js
```javascript
(function () {
    app.modals.AIGenerateChecklistModal = function () {
        var _modalManager;
        var _generatedChecklist = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            // Question count slider
            $('#TargetQuestionCount').on('input', function () {
                $('#QuestionCountDisplay').text($(this).val());
            });

            // Generate button
            $('#GenerateWithAIBtn').on('click', function () {
                generateChecklist();
            });

            // Apply button
            $('#ApplyGeneratedBtn').on('click', function () {
                applyGeneratedChecklist();
            });
        };

        function generateChecklist() {
            var description = $('#AIDescription').val();
            if (!description || description.trim().length < 10) {
                abp.message.warn(app.localize('PleaseProvideDescription'));
                return;
            }

            var input = {
                description: description,
                industry: $('#AIIndustry').val(),
                language: $('#AILanguage').val(),
                includeComplianceStandards: $('#IncludeComplianceStandards').is(':checked'),
                includeScoring: $('#IncludeScoring').is(':checked'),
                includeMediaCapture: $('#IncludeMediaCapture').is(':checked'),
                targetQuestionCount: parseInt($('#TargetQuestionCount').val())
            };

            // Show loading
            $('#AIStatus').show();
            $('#AIStatusText').text(app.localize('GeneratingChecklist') + '...');
            $('#GenerateWithAIBtn').prop('disabled', true);

            abp.ajax({
                url: abp.appPath + 'App/Inspections/GenerateChecklistWithAI',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(input)
            }).done(function (response) {
                _generatedChecklist = response.result;
                showPreview(_generatedChecklist);
                $('#GenerateWithAIBtn').text(app.localize('Regenerate')).prop('disabled', false);
                $('#ApplyGeneratedBtn').show();
            }).fail(function (error) {
                abp.message.error(app.localize('AIGenerationFailed'));
            }).always(function () {
                $('#AIStatus').hide();
                $('#GenerateWithAIBtn').prop('disabled', false);
            });
        }

        function showPreview(checklist) {
            var html = '<div class="generated-checklist-preview">';
            html += '<h5>' + escapeHtml(checklist.checklistName) + '</h5>';
            html += '<p class="text-muted">' + escapeHtml(checklist.description) + '</p>';
            html += '<div class="preview-stats">';
            html += '<span class="badge badge-primary">' + checklist.metadata.totalPages + ' ' + app.localize('Pages') + '</span> ';
            html += '<span class="badge badge-info">' + checklist.metadata.totalSections + ' ' + app.localize('Sections') + '</span> ';
            html += '<span class="badge badge-success">' + checklist.metadata.totalQuestions + ' ' + app.localize('Questions') + '</span>';
            html += '</div>';

            // Show pages summary
            html += '<div class="pages-summary mt-3">';
            checklist.pages.forEach(function (page, i) {
                html += '<div class="page-summary-item">';
                html += '<strong>' + (page.isTitlePage ? app.localize('TitlePage') : app.localize('Page') + ' ' + (i + 1)) + ':</strong> ';
                html += escapeHtml(page.title);
                var questionCount = 0;
                if (page.items) {
                    page.items.forEach(function (item) {
                        if (item.questions) questionCount += item.questions.length;
                    });
                }
                html += ' <small class="text-muted">(' + questionCount + ' ' + app.localize('Questions') + ')</small>';
                html += '</div>';
            });
            html += '</div>';

            html += '</div>';

            $('#AIGenerationPreview').show().find('.preview-content').html(html);
        }

        function applyGeneratedChecklist() {
            if (!_generatedChecklist) return;

            // Convert to Visual Builder format
            var checklistData = convertToVisualBuilderFormat(_generatedChecklist);

            // Close modal and trigger event
            _modalManager.close();

            // Trigger custom event with the generated data
            $(document).trigger('ai:checklist:generated', [checklistData, _generatedChecklist.checklistName, _generatedChecklist.description]);
        }

        function convertToVisualBuilderFormat(aiOutput) {
            // Convert AI output to the format expected by ChecklistVisualBuilder
            return {
                titles: aiOutput.pages.map(function (page) {
                    return {
                        title: page.title,
                        description: page.description,
                        isTitlePage: page.isTitlePage,
                        items: page.items.map(function (item) {
                            if (item.type === 'section') {
                                return {
                                    type: 'section',
                                    subtitle: item.subtitle,
                                    isRepeat: item.isRepeat || false,
                                    questions: (item.questions || []).map(convertQuestion)
                                };
                            } else {
                                return convertQuestion(item);
                            }
                        })
                    };
                })
            };
        }

        function convertQuestion(q) {
            return {
                question: q.question,
                responseType: q.responseType || 'yesnona',
                required: q.required || false,
                isTitleField: q.isTitleField || false,
                options: q.options || getDefaultOptions(q.responseType),
                settings: q.settings || {},
                rationale: q.rationale,
                complianceReference: q.complianceReference
            };
        }

        function getDefaultOptions(responseType) {
            switch (responseType) {
                case 'yesno':
                    return [
                        { text: app.localize('Yes'), color: '#28a745', score: 1, flagged: false },
                        { text: app.localize('No'), color: '#dc3545', score: 0, flagged: true }
                    ];
                case 'yesnona':
                    return [
                        { text: app.localize('Yes'), color: '#28a745', score: 1, flagged: false },
                        { text: app.localize('No'), color: '#dc3545', score: 0, flagged: true },
                        { text: app.localize('NA'), color: '#6c757d', score: null, flagged: false }
                    ];
                // ... more cases
                default:
                    return [];
            }
        }

        function escapeHtml(text) {
            if (!text) return '';
            var div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        }
    };
})();
```

#### ChecklistVisualBuilder.js (Add these functions)
```javascript
// Add to the main IIFE in ChecklistVisualBuilder.js

// =====================================================
// AI INTEGRATION
// =====================================================

var _aiGenerateModal;

// Initialize AI modal
function initAIModal() {
    _aiGenerateModal = new app.ModalManager({
        viewUrl: abp.appPath + 'App/Inspections/AIGenerateChecklistModal',
        scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_AIGenerateChecklistModal.js',
        modalClass: 'AIGenerateChecklistModal'
    });
}

// Open AI generate modal
function openAIGenerateModal() {
    _aiGenerateModal.open();
}

// Handle AI generated checklist
$(document).on('ai:checklist:generated', function (e, checklistData, name, description) {
    // Clear existing content
    $pagesContainer.empty();

    // Set name and description
    $('#ChecklistName').val(name);
    $('#Description').val(description);

    // Load the generated data
    checklistData.titles.forEach(function (page, pageIndex) {
        var isTitlePage = page.isTitlePage || false;
        var $page = createPageElement(page.title, pageIndex, isTitlePage);
        $pagesContainer.append($page);

        if (page.description) {
            $page.find('.page-description-input').val(page.description);
        }

        var $itemsContainer = $page.find('.page-items-container');

        if (page.items && page.items.length > 0) {
            page.items.forEach(function (item, itemIndex) {
                if (item.type === 'section' || item.subtitle !== undefined) {
                    renderSection($itemsContainer, item, itemIndex);
                } else {
                    var $question = renderQuestion(item, itemIndex);
                    $itemsContainer.append($question);
                }
            });
        }

        initSortable($itemsContainer[0], 'section');
    });

    initSortable($pagesContainer[0], 'page');
    updatePreview();
    updateDataFromDOM();

    abp.notify.success(app.localize('AIChecklistApplied'));
});

// AI Suggest Questions for Section
function suggestQuestionsForSection($section) {
    var sectionTitle = $section.find('.section-title-input').val();
    var checklistContext = $('#ChecklistName').val();

    // Get existing questions
    var existingQuestions = [];
    $section.find('.question-text-input').each(function () {
        var q = $(this).val();
        if (q) existingQuestions.push(q);
    });

    var input = {
        sectionTitle: sectionTitle,
        checklistContext: checklistContext,
        existingQuestions: existingQuestions,
        suggestionCount: 5
    };

    abp.ui.setBusy($section);

    abp.ajax({
        url: abp.appPath + 'App/Inspections/SuggestQuestionsWithAI',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(input)
    }).done(function (response) {
        showSuggestionPopup($section, response.result.suggestions);
    }).fail(function () {
        abp.message.error(app.localize('AISuggestionFailed'));
    }).always(function () {
        abp.ui.clearBusy($section);
    });
}

// Show suggestion popup
function showSuggestionPopup($section, suggestions) {
    var html = '<div class="ai-suggestions-popup">';
    html += '<h6><i class="fas fa-lightbulb mr-2"></i>' + app.localize('AISuggestions') + '</h6>';
    html += '<div class="suggestions-list">';

    suggestions.forEach(function (s, i) {
        html += '<div class="suggestion-item" data-index="' + i + '">';
        html += '<div class="suggestion-checkbox">';
        html += '<input type="checkbox" id="suggestion_' + i + '" checked>';
        html += '</div>';
        html += '<div class="suggestion-content">';
        html += '<label for="suggestion_' + i + '">' + escapeHtml(s.question) + '</label>';
        html += '<small class="text-muted d-block">' + s.responseType + '</small>';
        if (s.rationale) {
            html += '<small class="text-info d-block"><i class="fas fa-info-circle mr-1"></i>' + escapeHtml(s.rationale) + '</small>';
        }
        html += '</div>';
        html += '</div>';
    });

    html += '</div>';
    html += '<div class="suggestions-actions mt-3">';
    html += '<button class="btn btn-sm btn-secondary cancel-suggestions">' + app.localize('Cancel') + '</button>';
    html += '<button class="btn btn-sm btn-primary add-selected-suggestions">' + app.localize('AddSelected') + '</button>';
    html += '</div>';
    html += '</div>';

    // Create popup
    var $popup = $(html);
    $popup.data('suggestions', suggestions);
    $popup.data('section', $section);

    // Position near section
    $section.append($popup);

    // Bind events
    $popup.find('.cancel-suggestions').on('click', function () {
        $popup.remove();
    });

    $popup.find('.add-selected-suggestions').on('click', function () {
        var suggestionsData = $popup.data('suggestions');
        var $targetSection = $popup.data('section');
        var $questionsContainer = $targetSection.find('.section-questions');

        $popup.find('.suggestion-item').each(function () {
            var $item = $(this);
            var index = $item.data('index');
            var isChecked = $item.find('input[type="checkbox"]').is(':checked');

            if (isChecked) {
                var suggestion = suggestionsData[index];
                var $question = createQuestionElement(
                    suggestion.question,
                    suggestion.responseType,
                    suggestion.required,
                    suggestion.options,
                    suggestion.settings,
                    null
                );
                $questionsContainer.append($question);
            }
        });

        $popup.remove();
        updatePreview();
        updateDataFromDOM();
        abp.notify.success(app.localize('QuestionsAdded'));
    });
}

// Add to bindEvents()
function bindAIEvents() {
    // AI Generate button in top bar
    $('#aiGenerateBtn').on('click', function () {
        openAIGenerateModal();
    });

    // AI Suggest button in section header
    $(document).on('click', '.ai-suggest-btn', function () {
        var $section = $(this).closest('.checklist-section');
        suggestQuestionsForSection($section);
    });
}

// Add to init()
// initAIModal();
// bindAIEvents();
```

---

### 7. Configuration

#### appsettings.json
```json
{
  "AI": {
    "Provider": "OpenAI",
    "OpenAI": {
      "ApiKey": "sk-your-api-key-here",
      "Model": "gpt-4",
      "MaxTokens": 4000,
      "Temperature": 0.7
    },
    "AzureOpenAI": {
      "Endpoint": "https://your-resource.openai.azure.com/",
      "ApiKey": "your-azure-api-key",
      "DeploymentName": "gpt-4"
    }
  }
}
```

---

### 8. Localization Keys

#### GRC.xml (Add these keys)
```xml
<!-- AI Checklist Generation -->
<text name="GenerateWithAI">Generate with AI</text>
<text name="DescribeYourChecklist">Describe your checklist</text>
<text name="AIDescriptionPlaceholder">E.g., Fire safety inspection for a 3-story office building with server room, kitchen, and parking garage...</text>
<text name="AIDescriptionHint">The more detail you provide, the better the AI can generate relevant questions.</text>
<text name="IncludeComplianceStandards">Include compliance standards (OSHA, ISO, etc.)</text>
<text name="AddScoringToQuestions">Add scoring to questions</text>
<text name="IncludePhotoRequirements">Include photo/media capture requirements</text>
<text name="ApproximateQuestions">Approximate number of questions</text>
<text name="GeneratingChecklist">Generating checklist</text>
<text name="AIGenerationFailed">AI generation failed. Please try again.</text>
<text name="Regenerate">Regenerate</text>
<text name="ApplyToBuilder">Apply to Builder</text>
<text name="AIChecklistApplied">AI-generated checklist applied successfully!</text>
<text name="AISuggestions">AI Suggestions</text>
<text name="AISuggestionFailed">Failed to get AI suggestions. Please try again.</text>
<text name="AddSelected">Add Selected</text>
<text name="QuestionsAdded">Questions added successfully!</text>
<text name="PleaseProvideDescription">Please provide a description of at least 10 characters.</text>
<text name="SelectIndustry">Select Industry</text>
<text name="Manufacturing">Manufacturing</text>
<text name="Construction">Construction</text>
<text name="Healthcare">Healthcare</text>
<text name="OilAndGas">Oil & Gas</text>
<text name="FoodAndBeverage">Food & Beverage</text>
<text name="Retail">Retail</text>
<text name="Transportation">Transportation</text>
<text name="Hospitality">Hospitality</text>
<text name="Education">Education</text>
```

---

### 9. UI Changes to ChecklistVisualBuilder.cshtml

```html
<!-- Add AI button to top bar (after Bulk Edit button) -->
<button type="button" id="aiGenerateBtn" class="btn btn-sm btn-outline-warning mr-2" title="@L("GenerateWithAI")">
    <i class="fas fa-robot"></i> @L("AI")
</button>

<!-- Add AI suggest button to section template -->
<!-- Inside sectionTemplate, add to section-header -->
<button type="button" class="btn btn-link ai-suggest-btn" title="@L("AISuggestQuestions")">
    <i class="fas fa-lightbulb text-warning"></i>
</button>
```

---

### 10. CSS Additions

```css
/* AI Button Styles */
#aiGenerateBtn {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    border: none;
    color: white;
}

#aiGenerateBtn:hover {
    background: linear-gradient(135deg, #764ba2 0%, #667eea 100%);
    transform: scale(1.05);
}

/* AI Suggestions Popup */
.ai-suggestions-popup {
    position: absolute;
    top: 100%;
    left: 0;
    right: 0;
    background: white;
    border: 1px solid #e0e0e0;
    border-radius: 8px;
    box-shadow: 0 10px 40px rgba(0,0,0,0.15);
    padding: 15px;
    z-index: 1000;
    max-height: 400px;
    overflow-y: auto;
}

.suggestion-item {
    display: flex;
    gap: 10px;
    padding: 10px;
    border-bottom: 1px solid #f0f0f0;
    transition: background 0.2s;
}

.suggestion-item:hover {
    background: #f8f9fa;
}

.suggestion-item:last-child {
    border-bottom: none;
}

.ai-suggest-btn {
    opacity: 0.6;
    transition: opacity 0.2s;
}

.ai-suggest-btn:hover {
    opacity: 1;
}

/* AI Modal Styles */
.ai-options {
    background: #f8f9fa;
    padding: 15px;
    border-radius: 8px;
    margin-top: 15px;
}

.ai-preview {
    margin-top: 20px;
    border: 1px solid #e0e0e0;
    border-radius: 8px;
    overflow: hidden;
}

.ai-preview .preview-header {
    background: #f8f9fa;
    padding: 10px 15px;
    border-bottom: 1px solid #e0e0e0;
}

.ai-preview .preview-content {
    padding: 15px;
    max-height: 300px;
    overflow-y: auto;
}

.ai-status {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-right: auto;
}

.generated-checklist-preview .preview-stats {
    margin: 10px 0;
}

.page-summary-item {
    padding: 5px 0;
    border-bottom: 1px dashed #eee;
}
```

---

## User Flow Diagrams

### Flow 1: Generate Complete Checklist

```
┌─────────────────────────────────────────────────────────────────────┐
│ 1. User clicks [🤖 AI] button in top bar                            │
└─────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│ 2. AI Modal opens                                                    │
│    ┌───────────────────────────────────────────────────────────┐    │
│    │ Describe your checklist:                                   │    │
│    │ ┌─────────────────────────────────────────────────────┐   │    │
│    │ │ Fire safety inspection for warehouse with hazmat    │   │    │
│    │ │ storage, forklift operations, and loading dock      │   │    │
│    │ └─────────────────────────────────────────────────────┘   │    │
│    │ Industry: [Manufacturing ▼]  Language: [English ▼]        │    │
│    │ [✓] Include compliance  [✓] Scoring  [ ] Photos           │    │
│    │ Questions: [====●=====] 25                                 │    │
│    └───────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│ 3. User clicks [Generate] - API call to AI                          │
│    ┌───────────────────────────────────────────────────────────┐    │
│    │ ⟳ Generating checklist...                                  │    │
│    └───────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│ 4. Preview appears in modal                                          │
│    ┌───────────────────────────────────────────────────────────┐    │
│    │ PREVIEW                                                    │    │
│    │ ────────────────────────────────────────────              │    │
│    │ Warehouse Fire Safety Inspection                          │    │
│    │ Comprehensive fire safety audit for...                    │    │
│    │                                                           │    │
│    │ [4 Pages] [8 Sections] [25 Questions]                     │    │
│    │                                                           │    │
│    │ • Title Page: Inspection Details (3 questions)            │    │
│    │ • Page 1: General Fire Safety (6 questions)               │    │
│    │ • Page 2: Hazmat Storage Area (8 questions)               │    │
│    │ • Page 3: Equipment & Documentation (8 questions)         │    │
│    └───────────────────────────────────────────────────────────┘    │
│                                                                      │
│    [Cancel] [Regenerate] [✓ Apply to Builder]                       │
└─────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│ 5. User clicks [Apply to Builder]                                    │
│    - Modal closes                                                    │
│    - Visual Builder populated with AI-generated checklist            │
│    - User can edit, add, remove questions as needed                  │
└─────────────────────────────────────────────────────────────────────┘
```

### Flow 2: Suggest Questions for Section

```
┌─────────────────────────────────────────────────────────────────────┐
│ 1. User clicks [💡] on a section header                             │
│                                                                      │
│    ┌───────────────────────────────────────────────────────────┐    │
│    │ Section: Fire Extinguishers             [💡] [⋮]          │    │
│    │ ├─ Q1: Are extinguishers accessible?                       │    │
│    │ ├─ Q2: Check pressure gauge                                │    │
│    │ └─ + Add Question                                          │    │
│    └───────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│ 2. AI Suggestions popup appears                                      │
│                                                                      │
│    ┌───────────────────────────────────────────────────────────┐    │
│    │ 💡 AI Suggestions                                          │    │
│    │ ─────────────────────────────────────────────────────────  │    │
│    │ [✓] Is the extinguisher inspection tag current?            │    │
│    │     Response: Yes/No/N/A                                   │    │
│    │     ℹ️ NFPA 10 requires monthly inspections                │    │
│    │                                                            │    │
│    │ [✓] Is the safety pin and tamper seal intact?              │    │
│    │     Response: Yes/No/N/A                                   │    │
│    │     ℹ️ Critical for extinguisher readiness                 │    │
│    │                                                            │    │
│    │ [✓] Is the extinguisher mounted at correct height?         │    │
│    │     Response: Yes/No/N/A                                   │    │
│    │     ℹ️ OSHA requires 3.5-5 feet from floor                 │    │
│    │                                                            │    │
│    │ [ ] Check hose and nozzle condition                        │    │
│    │     Response: Pass/Fail                                    │    │
│    │                                                            │    │
│    │ [ ] Verify correct extinguisher type for hazards           │    │
│    │     Response: Compliant/Non-Compliant                      │    │
│    │                                                            │    │
│    │              [Cancel]  [Add Selected (3)]                  │    │
│    └───────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│ 3. User clicks [Add Selected] - Questions added to section          │
│                                                                      │
│    ┌───────────────────────────────────────────────────────────┐    │
│    │ Section: Fire Extinguishers             [💡] [⋮]          │    │
│    │ ├─ Q1: Are extinguishers accessible?                       │    │
│    │ ├─ Q2: Check pressure gauge                                │    │
│    │ ├─ Q3: Is the inspection tag current? ✨ NEW               │    │
│    │ ├─ Q4: Is the safety pin intact? ✨ NEW                    │    │
│    │ ├─ Q5: Mounted at correct height? ✨ NEW                   │    │
│    │ └─ + Add Question                                          │    │
│    └───────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Implementation Steps

| Step | Task | Files | Est. Time |
|------|------|-------|-----------|
| 1 | Create DTOs | `AI/Dtos/*.cs` | 30 min |
| 2 | Create AI Provider interface & OpenAI implementation | `AI/Providers/*.cs` | 45 min |
| 3 | Create Prompt Builder | `AI/AIPromptBuilder.cs` | 30 min |
| 4 | Create AI Application Service | `AI/AIChecklistAppService.cs` | 45 min |
| 5 | Add Controller endpoints | `InspectionsController.cs` | 20 min |
| 6 | Create AI Modal view | `_AIGenerateChecklistModal.cshtml` | 30 min |
| 7 | Create AI Modal JavaScript | `_AIGenerateChecklistModal.js` | 45 min |
| 8 | Update ChecklistVisualBuilder.js | Add AI integration | 45 min |
| 9 | Update ChecklistVisualBuilder.cshtml | Add AI buttons | 15 min |
| 10 | Add CSS styles | `ChecklistVisualBuilder.css` | 15 min |
| 11 | Add Localization | `GRC.xml`, `GRC-ar.xml` | 15 min |
| 12 | Add Configuration | `appsettings.json` | 5 min |
| 13 | Testing & Refinement | - | 60 min |

**Total Estimated Time: 6-7 hours**

---

## Testing Scenarios

1. **Generate Basic Checklist**
   - Input: "Safety inspection for office"
   - Expected: 2-3 pages, 15-20 questions, organized sections

2. **Generate Industry-Specific Checklist**
   - Input: "Food safety inspection for restaurant kitchen"
   - Industry: Food & Beverage
   - Expected: HACCP references, temperature checks, hygiene questions

3. **Generate with Compliance Standards**
   - Input: "Workplace safety audit"
   - Options: Include compliance
   - Expected: OSHA references, regulatory citations

4. **Suggest Questions**
   - Section: "Electrical Safety"
   - Expected: 5 relevant electrical safety questions

5. **Arabic Language Generation**
   - Language: Arabic
   - Expected: All text in Arabic, RTL compatible

---

## Security Considerations

1. **API Key Security**
   - Store API keys in Azure Key Vault or environment variables
   - Never expose keys in client-side code
   - Rate limit AI API calls per tenant

2. **Input Validation**
   - Sanitize user input before sending to AI
   - Limit description length (2000 chars max)
   - Validate response structure before applying

3. **Cost Control**
   - Track AI API usage per tenant
   - Set monthly limits if needed
   - Use GPT-3.5-turbo for suggestions, GPT-4 for full generation

---

## Future Enhancements

1. **AI Improve Question** - Improve existing question text
2. **AI Translate** - Translate checklist to other languages
3. **Template Learning** - Learn from user's past checklists
4. **Smart Suggestions** - Context-aware suggestions while typing
5. **Industry Templates** - Pre-trained prompts for specific industries
