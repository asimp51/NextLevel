using System.Collections.Generic;
using Abp.Application.Services;
using OpenAI.Chat;

namespace GRC.RiskManagement
{
    /// <summary>
    /// Azure OpenAI Service Interface for Risk Management AI Features
    /// Provides streaming responses for real-time AI suggestions
    /// </summary>
    public interface IAzureOpenAIService : IApplicationService
    {
        /// <summary>
        /// Streams risk identification suggestions based on activity name
        /// </summary>
        /// <param name="activityName">The activity for which to identify risks</param>
        /// <returns>Enumerable collection of streaming chat completion updates</returns>
        IEnumerable<StreamingChatCompletionUpdate> GetRiskSuggestionsStreaming(string activityName);

        /// <summary>
        /// Streams control suggestions for a specific risk
        /// </summary>
        /// <param name="riskName">The name of the risk</param>
        /// <param name="riskDescription">Detailed description of the risk</param>
        /// <returns>Enumerable collection of streaming chat completion updates</returns>
        IEnumerable<StreamingChatCompletionUpdate> GetControlSuggestionsStreaming(string riskName, string riskDescription);

        /// <summary>
        /// Streams cause suggestions (threats) for a hazard and activity
        /// </summary>
        /// <param name="hazard">The hazard to analyze</param>
        /// <param name="activity">The activity context</param>
        /// <returns>Enumerable collection of streaming chat completion updates</returns>
        IEnumerable<StreamingChatCompletionUpdate> GetCauseSuggestionsStreaming(string hazard, string activity);

        /// <summary>
        /// Streams consequence suggestions for a hazard and activity
        /// </summary>
        /// <param name="hazard">The hazard to analyze</param>
        /// <param name="activity">The activity context</param>
        /// <returns>Enumerable collection of streaming chat completion updates</returns>
        IEnumerable<StreamingChatCompletionUpdate> GetConsequenceSuggestionsStreaming(string hazard, string activity);

        /// <summary>
        /// Streams worst case scenario analysis for a hazard and activity
        /// </summary>
        /// <param name="hazard">The hazard to analyze</param>
        /// <param name="activity">The activity context</param>
        /// <returns>Enumerable collection of streaming chat completion updates</returns>
        IEnumerable<StreamingChatCompletionUpdate> GetWorstCaseScenarioStreaming(string hazard, string activity);

        /// <summary>
        /// Streams contingency plan for a hazard and activity
        /// </summary>
        /// <param name="hazard">The hazard to plan for</param>
        /// <param name="activity">The activity context</param>
        /// <returns>Enumerable collection of streaming chat completion updates</returns>
        IEnumerable<StreamingChatCompletionUpdate> GetContingencyPlanStreaming(string hazard, string activity);

        /// <summary>
        /// Streams post-event mitigation suggestions for a hazard and activity
        /// </summary>
        /// <param name="hazard">The hazard to analyze</param>
        /// <param name="activity">The activity context</param>
        /// <param name="controls">Existing controls to exclude from suggestions</param>
        /// <returns>Enumerable collection of streaming chat completion updates</returns>
        IEnumerable<StreamingChatCompletionUpdate> GetPostEventMitigationStreaming(string hazard, string activity, string controls);

        /// <summary>
        /// Returns a configured ChatClient using the shared Azure OpenAI settings.
        /// Pass modelOverride to use a different deployment for a specific call.
        /// </summary>
        ChatClient GetChatClient(string modelOverride = null);
    }
}
