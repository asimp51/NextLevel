using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.UI;
using GRC.Authorization;
using GRC.Inspections.AI.Dtos;
using GRC.Inspections.AI.Providers;

namespace GRC.Inspections.AI
{
    /// <summary>
    /// Application service for AI-powered checklist generation
    /// </summary>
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
            if (string.IsNullOrWhiteSpace(input.Description) || input.Description.Length < 10)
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

            // Post-process and validate
            result = PostProcessGeneratedChecklist(result);

            // Add metadata
            result.Metadata ??= new AIGenerationMetadata();
            result.Metadata.GeneratedAt = DateTime.UtcNow;
            result.Metadata.ModelUsed = "Azure OpenAI";
            result.Metadata.TotalPages = result.Pages?.Count ?? 0;
            result.Metadata.TotalSections = CountSections(result);
            result.Metadata.TotalQuestions = CountQuestions(result);

            return result;
        }

        /// <summary>
        /// Suggest questions for a section
        /// </summary>
        public async Task<AISuggestQuestionsOutput> SuggestQuestionsAsync(AISuggestQuestionsInput input)
        {
            if (string.IsNullOrWhiteSpace(input.SectionTitle))
            {
                throw new UserFriendlyException(L("SectionTitleRequired"));
            }

            var systemPrompt = _promptBuilder.BuildSuggestQuestionsSystemPrompt();
            var userPrompt = _promptBuilder.BuildSuggestQuestionsUserPrompt(input);

            var result = await _aiProvider.GenerateStructuredCompletionAsync<AISuggestQuestionsOutput>(
                systemPrompt,
                userPrompt,
                new AIRequestOptions
                {
                    Temperature = 0.8, // Slightly higher for more variety
                    MaxTokens = 2000,
                    JsonMode = true
                }
            );

            // Post-process suggestions
            if (result?.Suggestions != null)
            {
                foreach (var suggestion in result.Suggestions)
                {
                    EnsureProperOptionColors(suggestion);
                }
            }

            return result ?? new AISuggestQuestionsOutput();
        }

        /// <summary>
        /// Post-process the generated checklist
        /// </summary>
        private AIGenerateChecklistOutput PostProcessGeneratedChecklist(AIGenerateChecklistOutput result)
        {
            if (result == null)
            {
                return new AIGenerateChecklistOutput
                {
                    ChecklistName = "Generated Checklist",
                    Description = "",
                    Pages = new List<AIGeneratedPage>()
                };
            }

            // Ensure pages exist
            result.Pages ??= new List<AIGeneratedPage>();

            foreach (var page in result.Pages)
            {
                page.Items ??= new List<AIGeneratedItem>();

                foreach (var item in page.Items)
                {
                    // Process sections
                    if (item.Type == "section" && item.Questions != null)
                    {
                        foreach (var question in item.Questions)
                        {
                            EnsureProperOptionColors(question);

                            // Mark title page fields
                            if (page.IsTitlePage && IsTitleFieldType(question.ResponseType))
                            {
                                question.IsTitleField = true;
                            }
                        }
                    }
                    // Process standalone questions
                    else if (item.Type != "section" && !string.IsNullOrEmpty(item.Question))
                    {
                        if (item.Options != null)
                        {
                            foreach (var opt in item.Options)
                            {
                                EnsureOptionColor(opt);
                            }
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Check if response type is a title field type
        /// </summary>
        private bool IsTitleFieldType(string responseType)
        {
            var titleFieldTypes = new[] { "site", "inspectiondate", "person", "inspectionlocation", "documentnumber", "asset", "company" };
            return titleFieldTypes.Contains(responseType?.ToLower());
        }

        /// <summary>
        /// Ensure proper option colors based on text
        /// </summary>
        private void EnsureProperOptionColors(AIGeneratedQuestion question)
        {
            if (question?.Options == null) return;

            foreach (var opt in question.Options)
            {
                EnsureOptionColor(opt);
            }
        }

        /// <summary>
        /// Ensure proper option colors based on text
        /// </summary>
        private void EnsureProperOptionColors(AISuggestedQuestion question)
        {
            if (question?.Options == null) return;

            foreach (var opt in question.Options)
            {
                EnsureOptionColor(opt);
            }
        }

        /// <summary>
        /// Ensure a single option has proper color
        /// </summary>
        private void EnsureOptionColor(AIGeneratedOption opt)
        {
            if (opt == null) return;

            // Skip if color is already set and valid
            if (!string.IsNullOrEmpty(opt.Color) && opt.Color.StartsWith("#"))
                return;

            // Standard colors for common response types
            var text = opt.Text?.ToLower() ?? "";

            if (text == "yes" || text == "pass" || text == "safe" || text == "compliant" || text == "good" || text == "ok")
            {
                opt.Color = "#28a745";
                opt.Score = opt.Score ?? 1;
                opt.Flagged = false;
            }
            else if (text == "no" || text == "fail" || text == "unsafe" || text == "non-compliant" || text == "noncompliant" || text == "bad")
            {
                opt.Color = "#dc3545";
                opt.Score = opt.Score ?? 0;
                opt.Flagged = true;
            }
            else if (text == "n/a" || text == "na" || text == "not applicable")
            {
                opt.Color = "#6c757d";
                opt.Score = null;
                opt.Flagged = false;
            }
            else
            {
                // Default gray for unknown options
                opt.Color = "#6c757d";
            }
        }

        /// <summary>
        /// Count total sections in the checklist
        /// </summary>
        private int CountSections(AIGenerateChecklistOutput result)
        {
            if (result?.Pages == null) return 0;

            int count = 0;
            foreach (var page in result.Pages)
            {
                if (page.Items != null)
                {
                    count += page.Items.Count(i => i.Type == "section");
                }
            }
            return count;
        }

        /// <summary>
        /// Count total questions in the checklist
        /// </summary>
        private int CountQuestions(AIGenerateChecklistOutput result)
        {
            if (result?.Pages == null) return 0;

            int count = 0;
            foreach (var page in result.Pages)
            {
                if (page.Items != null)
                {
                    foreach (var item in page.Items)
                    {
                        if (item.Type == "section" && item.Questions != null)
                        {
                            count += item.Questions.Count;
                        }
                        else if (!string.IsNullOrEmpty(item.Question))
                        {
                            count++;
                        }
                    }
                }
            }
            return count;
        }
    }
}
