using System;
using System.Collections.Generic;
using Abp.Dependency;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace GRC.RiskManagement
{
    /// <summary>
    /// Azure OpenAI Service implementation for Risk Management AI Features
    /// Provides streaming responses for real-time AI suggestions
    /// Uses Azure OpenAI with streaming support - NO caching for real-time responses
    /// </summary>
    public class AzureOpenAIService : GRCAppServiceBase, IAzureOpenAIService, ITransientDependency
    {
        private readonly IConfiguration _appConfiguration;

        public AzureOpenAIService(IConfiguration appConfiguration)
        {
            _appConfiguration = appConfiguration;
        }

        /// <summary>
        /// Creates ChatClient for streaming operations
        /// </summary>
        public ChatClient GetChatClient(string modelOverride = null)
        {
            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];

            if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(key))
            {
                throw new Exception(L("AIServiceNotConfigured"));
            }

            var deployment = modelOverride ?? _appConfiguration["AzureOpenAI:DeploymentName"] ?? "NextLevelAIDeployment";

            try
            {
                return new ChatClient(
                    credential: new ApiKeyCredential(key),
                    model: deployment,
                    options: new OpenAIClientOptions
                    {
                        Endpoint = new Uri(endpoint),
                        NetworkTimeout = TimeSpan.FromMinutes(25)
                    });
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to create OpenAI ChatClient", ex);
                throw;
            }
        }

        /// <summary>
        /// Streams risk identification suggestions based on activity name
        /// Uses AI_System_RiskManagementExpert with few-shot learning
        /// </summary>
        public IEnumerable<StreamingChatCompletionUpdate> GetRiskSuggestionsStreaming(string activityName)
        {
            var chatClient = GetChatClient();

            return chatClient.CompleteChatStreaming(
                new SystemChatMessage(L("AI_System_RiskManagementExpert")),
                new UserChatMessage(L("AI_Example_User_RiskIdentification")),
                new AssistantChatMessage(L("AI_Example_Assistant_RiskIdentification")),
                new UserChatMessage(string.Format(L("AI_Query_IdentifyRisks"), activityName))
            );
        }

        /// <summary>
        /// Streams control suggestions for a specific risk
        /// Uses AI_System_ControlsExpert with control formatting instructions
        /// </summary>
        public IEnumerable<StreamingChatCompletionUpdate> GetControlSuggestionsStreaming(string riskName, string riskDescription)
        {
            var chatClient = GetChatClient();

            return chatClient.CompleteChatStreaming(
                new SystemChatMessage(L("AI_System_ControlsExpert")),
                new UserChatMessage(L("AI_Instruction_ControlFormat")),
                new UserChatMessage(string.Format(L("AI_Query_IdentifyControls"), riskDescription, riskName))
            );
        }

        /// <summary>
        /// Streams cause suggestions (threats) for a hazard and activity
        /// Returns top 6 causes in numbered list format
        /// </summary>
        public IEnumerable<StreamingChatCompletionUpdate> GetCauseSuggestionsStreaming(string hazard, string activity)
        {
            var chatClient = GetChatClient();

            return chatClient.CompleteChatStreaming(
                new UserChatMessage(string.Format(L("AI_Query_IdentifyCauses"), hazard, activity))
            );
        }

        /// <summary>
        /// Streams consequence suggestions for a hazard and activity
        /// Returns top 6 consequences in numbered list format
        /// </summary>
        public IEnumerable<StreamingChatCompletionUpdate> GetConsequenceSuggestionsStreaming(string hazard, string activity)
        {
            var chatClient = GetChatClient();

            return chatClient.CompleteChatStreaming(
                new UserChatMessage(string.Format(L("AI_Query_IdentifyConsequences"), hazard, activity))
            );
        }

        /// <summary>
        /// Streams worst case scenario analysis for a hazard and activity
        /// Uses AI_System_RiskExpert for severity assessment
        /// Returns 2-3 lines describing most severe outcome
        /// </summary>
        public IEnumerable<StreamingChatCompletionUpdate> GetWorstCaseScenarioStreaming(string hazard, string activity)
        {
            var chatClient = GetChatClient();

            return chatClient.CompleteChatStreaming(
                new SystemChatMessage(L("AI_System_RiskExpert")),
                new UserChatMessage(string.Format(L("AI_Query_IdentifyWorstCaseScenario"), hazard, activity))
            );
        }

        /// <summary>
        /// Streams contingency plan for a hazard and activity
        /// Uses AI_System_ContingencyPlanExpert for structured planning
        /// Returns detailed plan with clear headings (max 400 words)
        /// </summary>
        public IEnumerable<StreamingChatCompletionUpdate> GetContingencyPlanStreaming(string hazard, string activity)
        {
            var chatClient = GetChatClient();

            return chatClient.CompleteChatStreaming(
                new SystemChatMessage(L("AI_System_ContingencyPlanExpert")),
                new UserChatMessage(string.Format(L("AI_Query_CreateContingencyPlan"), hazard, activity))
            );
        }

        /// <summary>
        /// Streams post-event mitigation suggestions for a hazard and activity
        /// Excludes existing controls from suggestions
        /// Returns top 6 mitigation measures in numbered list format
        /// </summary>
        public IEnumerable<StreamingChatCompletionUpdate> GetPostEventMitigationStreaming(string hazard, string activity, string controls)
        {
            var chatClient = GetChatClient();

            return chatClient.CompleteChatStreaming(
                new UserChatMessage(string.Format(L("AI_Query_IdentifyPostEventMitigations"), hazard, activity, controls))
            );
        }
    }
}
