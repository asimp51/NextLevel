using Abp.Dependency;
using Abp.Localization;
using Abp.Runtime.Caching;
using Abp.Timing;
using Abp.UI;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GRC.RiskManagement
{
    /// <summary>
    /// Azure OpenAI Service implementation for Risk Management
    /// Provides AI-powered suggestions with caching and error handling
    /// Cache duration: 7 days (reduces API costs and improves performance)
    /// </summary>
    public class AzureOpenAIService : GRCAppServiceBase, IAzureOpenAIService, ITransientDependency
    {
        private readonly ICacheManager _cacheManager;
        private readonly IConfiguration _configuration;

        // Cache configuration
        private const string AICachePrefix = "AI:RiskSuggestions";
        private static readonly TimeSpan AICacheDuration = TimeSpan.FromDays(7);

        // Azure OpenAI configuration keys
        private const string AzureOpenAIEndpointKey = "AzureOpenAI:Endpoint";
        private const string AzureOpenAIKeyKey = "AzureOpenAI:ApiKey";
        private const string AzureOpenAIDeploymentKey = "AzureOpenAI:DeploymentName";

        public AzureOpenAIService(
            ICacheManager cacheManager,
            IConfiguration configuration)
        {
            _cacheManager = cacheManager;
            _configuration = configuration;
        }

        #region Public AI Methods

        /// <summary>
        /// Get AI-generated risk suggestions for an activity
        /// </summary>
        public async Task<List<string>> GetRiskSuggestions(string activity)
        {
            ValidateInput(activity, "Activity");

            var cacheKey = $"{AICachePrefix}:Risks:{activity}";
            var cache = _cacheManager.GetCache(AICachePrefix);

            var cachedValue = await cache.GetOrDefaultAsync(cacheKey);
            if (cachedValue != null)
            {
                return (List<string>)cachedValue;
            }

            var userPrompt = string.Format(L("AIUserPrompt_IdentifyRisks"), activity);
            var result = await GenerateAISuggestions(userPrompt);

            await cache.SetAsync(
    cacheKey,
    result,
        absoluteExpireTime: AICacheDuration
);

            return result;


        }

        public async Task<List<string>> GetCauseSuggestions(string hazard, string activity)
        {
            ValidateInput(hazard, "Hazard");
            ValidateInput(activity, "Activity");

            var cacheKey = $"{AICachePrefix}:Causes:{hazard}:{activity}";
            var cache = _cacheManager.GetCache(AICachePrefix);

            var cachedValue = await cache.GetOrDefaultAsync(cacheKey);
            if (cachedValue != null)
            {
                return (List<string>)cachedValue;
            }

            var userPrompt = string.Format(L("AIUserPrompt_IdentifyCauses"), hazard, activity);
            var result = await GenerateAISuggestions(userPrompt);

            await cache.SetAsync(cacheKey, result, absoluteExpireTime: AICacheDuration);
            return result;
        }

        public async Task<List<string>> GetConsequenceSuggestions(string hazard, string activity)
        {
            ValidateInput(hazard, "Hazard");
            ValidateInput(activity, "Activity");

            var cacheKey = $"{AICachePrefix}:Consequences:{hazard}:{activity}";
            var cache = _cacheManager.GetCache(AICachePrefix);

            var cachedValue = await cache.GetOrDefaultAsync(cacheKey);
            if (cachedValue != null)
            {
                return (List<string>)cachedValue;
            }

            var userPrompt = string.Format(L("AIUserPrompt_IdentifyConsequences"), hazard, activity);
            var result = await GenerateAISuggestions(userPrompt);

            await cache.SetAsync(cacheKey, result, absoluteExpireTime: AICacheDuration);
            return result;
        }

        public async Task<List<string>> GetControlSuggestions(string hazard, string activity)
        {
            ValidateInput(hazard, "Hazard");
            ValidateInput(activity, "Activity");

            var cacheKey = $"{AICachePrefix}:Controls:{hazard}:{activity}";
            var cache = _cacheManager.GetCache(AICachePrefix);

            var cachedValue = await cache.GetOrDefaultAsync(cacheKey);
            if (cachedValue != null)
            {
                return (List<string>)cachedValue;
            }

            var userPrompt = string.Format(L("AIUserPrompt_SuggestControls"), hazard, activity);
            var result = await GenerateAISuggestions(userPrompt);

            await cache.SetAsync(cacheKey, result, absoluteExpireTime: AICacheDuration);
            return result;
        }

        public async Task<List<string>> GetMitigationSuggestions(string hazard, string activity)
        {
            ValidateInput(hazard, "Hazard");
            ValidateInput(activity, "Activity");

            var cacheKey = $"{AICachePrefix}:Mitigations:{hazard}:{activity}";
            var cache = _cacheManager.GetCache(AICachePrefix);

            var cachedValue = await cache.GetOrDefaultAsync(cacheKey);
            if (cachedValue != null)
            {
                return (List<string>)cachedValue;
            }

            var userPrompt = string.Format(L("AIUserPrompt_SuggestMitigations"), hazard, activity);
            var result = await GenerateAISuggestions(userPrompt);

            await cache.SetAsync(cacheKey, result, absoluteExpireTime: AICacheDuration);
            return result;
        }

        public async Task<List<string>> GetPostEventMitigationSuggestions(string hazard, string activity)
        {
            ValidateInput(hazard, "Hazard");
            ValidateInput(activity, "Activity");

            var cacheKey = $"{AICachePrefix}:PostEvent:{hazard}:{activity}";
            var cache = _cacheManager.GetCache(AICachePrefix);

            var cachedValue = await cache.GetOrDefaultAsync(cacheKey);
            if (cachedValue != null)
            {
                return (List<string>)cachedValue;
            }

            var userPrompt = string.Format(L("AIUserPrompt_PostEventMitigation"), hazard, activity);
            var result = await GenerateAISuggestions(userPrompt);

            await cache.SetAsync(cacheKey, result, absoluteExpireTime: AICacheDuration);
            return result;
        }

        public async Task<string> GetContingencyPlan(string hazard, string activity)
        {
            ValidateInput(hazard, "Hazard");
            ValidateInput(activity, "Activity");

            var cacheKey = $"{AICachePrefix}:ContingencyPlan:{hazard}:{activity}";
            var cache = _cacheManager.GetCache(AICachePrefix);

            var cachedValue = await cache.GetOrDefaultAsync(cacheKey);
            if (cachedValue != null)
            {
                return (string)cachedValue;
            }

            var userPrompt = string.Format(L("AIUserPrompt_ContingencyPlan"), hazard, activity);
            var result = await GenerateAIText(userPrompt);

            await cache.SetAsync(cacheKey, result, absoluteExpireTime: AICacheDuration);
            return result;
        }

        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Generate AI suggestions and parse them into a list
        /// </summary>
        private async Task<List<string>> GenerateAISuggestions(string userPrompt)
        {
            try
            {
                var responseText = await GenerateAIText(userPrompt);

                // Parse numbered list from AI response
                return ParseNumberedList(responseText);
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to generate AI suggestions", ex);
                throw new UserFriendlyException(L("AIServiceUnavailable"));
            }
        }

        /// <summary>
        /// Generate AI text response
        /// </summary>
        private async Task<string> GenerateAIText(string userPrompt)
        {
            try
            {
                var endpoint = _configuration[AzureOpenAIEndpointKey];
                var apiKey = _configuration[AzureOpenAIKeyKey];
                var deploymentName = _configuration[AzureOpenAIDeploymentKey];

                if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(deploymentName))
                {
                    throw new UserFriendlyException(L("AIServiceUnavailable"));
                }

                var client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));

                var chatCompletionsOptions = new ChatCompletionsOptions()
                {
                    DeploymentName = deploymentName,
                    Messages =
                    {
                        new ChatRequestSystemMessage(L("AISystemPrompt_RiskManagement")),
                        new ChatRequestUserMessage(userPrompt)
                    },
                    MaxTokens = 1000,
                    Temperature = 0.7f,
                    NucleusSamplingFactor = 0.95f,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0
                };

                Response<ChatCompletions> response = await client.GetChatCompletionsAsync(chatCompletionsOptions);

                if (response?.Value?.Choices?.Count > 0)
                {
                    return response.Value.Choices[0].Message.Content;
                }

                throw new UserFriendlyException(L("AIRequestFailed"));
            }
            catch (RequestFailedException ex)
            {
                Logger.Error($"Azure OpenAI API request failed: {ex.Message}", ex);
                throw new UserFriendlyException(L("AIServiceUnavailable"));
            }
            catch (Exception ex)
            {
                Logger.Error($"Unexpected error calling Azure OpenAI: {ex.Message}", ex);
                throw new UserFriendlyException(L("AIServiceUnavailable"));
            }
        }

        /// <summary>
        /// Parse numbered list from AI response
        /// Handles formats: "1. Item", "1) Item", "1 - Item"
        /// </summary>
        private List<string> ParseNumberedList(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            var items = new List<string>();

            // Regex pattern to match numbered lists
            // Matches: "1. ", "1) ", "1 - ", "1: ", etc.
            var pattern = @"^\s*\d+[\.\)\-:]\s*(.+)$";

            var lines = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var match = Regex.Match(line.Trim(), pattern);
                if (match.Success)
                {
                    var item = match.Groups[1].Value.Trim();
                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        items.Add(item);
                    }
                }
            }

            // If no numbered items found, try splitting by newlines
            if (!items.Any())
            {
                items = lines
                    .Select(l => l.Trim())
                    .Where(l => !string.IsNullOrWhiteSpace(l))
                    .ToList();
            }

            // Limit to 8 items as specified in prompts
            return items.Take(8).ToList();
        }

        /// <summary>
        /// Validate user input for security and correctness
        /// </summary>
        private void ValidateInput(string input, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new UserFriendlyException(L("FieldRequired", fieldName));

            if (input.Length > 500)
                throw new UserFriendlyException(L("ValueTooLarge", fieldName, "500"));

            // Basic input sanitization - prevent potential injection attacks
            if (input.Contains("<") || input.Contains(">") || input.Contains("script"))
                throw new UserFriendlyException(L("InvalidInput", fieldName));
        }

        #endregion
    }
}
