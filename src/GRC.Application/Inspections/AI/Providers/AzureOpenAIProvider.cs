using System;
using System.ClientModel;
using System.Text.Json;
using System.Threading.Tasks;
using Abp.UI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;

namespace GRC.Inspections.AI.Providers
{
    /// <summary>
    /// Azure OpenAI provider implementation (matches existing KPI implementation pattern)
    /// </summary>
    public class AzureOpenAIProvider : IAIProvider
    {
        private readonly IConfiguration _configuration;
        private readonly string _endpoint;
        private readonly string _apiKey;
        private readonly string _deploymentName;

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public AzureOpenAIProvider(IConfiguration configuration)
        {
            _configuration = configuration;
            _endpoint = configuration["AzureOpenAI:EndPoint"];
            _apiKey = configuration["AzureOpenAI:Key"];
            _deploymentName = configuration["AzureOpenAI:DeploymentName"] ?? "NextLevelAIDeployment";

            if (string.IsNullOrEmpty(_endpoint) || string.IsNullOrEmpty(_apiKey))
            {
                throw new UserFriendlyException("Azure OpenAI is not configured. Please add AzureOpenAI:EndPoint and AzureOpenAI:Key to appsettings.json");
            }
        }

        /// <summary>
        /// Creates a ChatClient using the direct OpenAI SDK pattern
        /// </summary>
        private ChatClient GetChatClient()
        {
            return new ChatClient(
                credential: new ApiKeyCredential(_apiKey),
                model: _deploymentName,
                options: new OpenAIClientOptions
                {
                    Endpoint = new Uri(_endpoint),
                    NetworkTimeout = TimeSpan.FromMinutes(25)
                });
        }

        public async Task<string> GenerateCompletionAsync(string systemPrompt, string userPrompt, AIRequestOptions options = null)
        {
            options = options ?? new AIRequestOptions();

            try
            {
                var chatClient = GetChatClient();

                // Build messages
                var messages = new ChatMessage[]
                {
                    new SystemChatMessage(systemPrompt),
                    new UserChatMessage(userPrompt)
                };

                // Call API
                ChatCompletion completion = await chatClient.CompleteChatAsync(messages);

                if (completion?.Content == null || completion.Content.Count == 0)
                {
                    throw new UserFriendlyException("No response received from Azure OpenAI");
                }

                return completion.Content[0].Text;
            }
            catch (Exception ex) when (!(ex is UserFriendlyException))
            {
                throw new UserFriendlyException($"Failed to generate AI response: {ex.Message}");
            }
        }

        public async Task<T> GenerateStructuredCompletionAsync<T>(string systemPrompt, string userPrompt, AIRequestOptions options = null)
        {
            var responseJson = await GenerateCompletionAsync(systemPrompt, userPrompt, options);

            try
            {
                // Try to extract JSON from the response if it's wrapped in markdown
                responseJson = ExtractJsonFromResponse(responseJson);

                return JsonSerializer.Deserialize<T>(responseJson, _jsonOptions);
            }
            catch (JsonException ex)
            {
                var preview = responseJson.Length > 500 ? responseJson.Substring(0, 500) + "..." : responseJson;
                throw new UserFriendlyException($"Failed to parse AI response as JSON: {ex.Message}. Response preview: {preview}");
            }
        }

        /// <summary>
        /// Extract JSON from markdown code blocks if present
        /// </summary>
        private string ExtractJsonFromResponse(string response)
        {
            if (string.IsNullOrEmpty(response))
                return response;

            var trimmed = response.Trim();

            // Handle ```json ... ``` format
            if (trimmed.StartsWith("```json"))
            {
                var endIndex = trimmed.LastIndexOf("```");
                if (endIndex > 7)
                {
                    return trimmed.Substring(7, endIndex - 7).Trim();
                }
            }
            // Handle ``` ... ``` format
            else if (trimmed.StartsWith("```"))
            {
                var firstNewline = trimmed.IndexOf('\n');
                var endIndex = trimmed.LastIndexOf("```");
                if (firstNewline > 0 && endIndex > firstNewline)
                {
                    return trimmed.Substring(firstNewline + 1, endIndex - firstNewline - 1).Trim();
                }
            }

            return trimmed;
        }
    }
}
