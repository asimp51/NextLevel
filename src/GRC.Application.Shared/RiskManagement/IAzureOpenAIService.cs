using System.Collections.Generic;
using System.Threading.Tasks;

namespace GRC.RiskManagement
{
    /// <summary>
    /// Azure OpenAI Service for Risk Management
    /// Provides AI-powered suggestions for risk identification, causes, consequences, controls, and mitigations
    /// All responses are cached for 7 days to reduce API calls and costs
    /// </summary>
    public interface IAzureOpenAIService
    {
        /// <summary>
        /// Get AI-generated risk suggestions for a given activity
        /// </summary>
        /// <param name="activity">The activity or process to analyze</param>
        /// <returns>List of up to 8 risk suggestions</returns>
        Task<List<string>> GetRiskSuggestions(string activity);

        /// <summary>
        /// Get AI-generated cause suggestions for a hazard
        /// </summary>
        /// <param name="hazard">The hazard or risk description</param>
        /// <param name="activity">The activity context</param>
        /// <returns>List of up to 8 potential causes</returns>
        Task<List<string>> GetCauseSuggestions(string hazard, string activity);

        /// <summary>
        /// Get AI-generated consequence suggestions for a hazard
        /// </summary>
        /// <param name="hazard">The hazard or risk description</param>
        /// <param name="activity">The activity context</param>
        /// <returns>List of up to 8 potential consequences</returns>
        Task<List<string>> GetConsequenceSuggestions(string hazard, string activity);

        /// <summary>
        /// Get AI-generated control suggestions for a hazard
        /// </summary>
        /// <param name="hazard">The hazard or risk description</param>
        /// <param name="activity">The activity context</param>
        /// <returns>List of up to 8 control measures</returns>
        Task<List<string>> GetControlSuggestions(string hazard, string activity);

        /// <summary>
        /// Get AI-generated mitigation strategy suggestions
        /// </summary>
        /// <param name="hazard">The hazard or risk description</param>
        /// <param name="activity">The activity context</param>
        /// <returns>List of up to 8 mitigation strategies</returns>
        Task<List<string>> GetMitigationSuggestions(string hazard, string activity);

        /// <summary>
        /// Get AI-generated post-event mitigation suggestions
        /// </summary>
        /// <param name="hazard">The hazard or risk description</param>
        /// <param name="activity">The activity context</param>
        /// <returns>List of up to 8 post-event actions</returns>
        Task<List<string>> GetPostEventMitigationSuggestions(string hazard, string activity);

        /// <summary>
        /// Get AI-generated contingency plan for a hazard
        /// </summary>
        /// <param name="hazard">The hazard or risk description</param>
        /// <param name="activity">The activity context</param>
        /// <returns>Detailed contingency plan text</returns>
        Task<string> GetContingencyPlan(string hazard, string activity);
    }
}
