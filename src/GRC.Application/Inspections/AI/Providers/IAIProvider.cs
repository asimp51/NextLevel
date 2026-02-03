using System.Threading.Tasks;

namespace GRC.Inspections.AI.Providers
{
    /// <summary>
    /// Interface for AI providers (OpenAI, Azure OpenAI, Claude, etc.)
    /// </summary>
    public interface IAIProvider
    {
        /// <summary>
        /// Generate a text completion from the AI model
        /// </summary>
        /// <param name="systemPrompt">System instructions for the AI</param>
        /// <param name="userPrompt">User's request</param>
        /// <param name="options">Request options (model, temperature, etc.)</param>
        /// <returns>Generated text response</returns>
        Task<string> GenerateCompletionAsync(string systemPrompt, string userPrompt, AIRequestOptions options = null);

        /// <summary>
        /// Generate a structured completion and deserialize to type T
        /// </summary>
        /// <typeparam name="T">Type to deserialize response to</typeparam>
        /// <param name="systemPrompt">System instructions for the AI</param>
        /// <param name="userPrompt">User's request</param>
        /// <param name="options">Request options</param>
        /// <returns>Deserialized response object</returns>
        Task<T> GenerateStructuredCompletionAsync<T>(string systemPrompt, string userPrompt, AIRequestOptions options = null);
    }

    /// <summary>
    /// Options for AI API requests
    /// </summary>
    public class AIRequestOptions
    {
        /// <summary>
        /// Model to use (e.g., "gpt-4", "gpt-3.5-turbo")
        /// </summary>
        public string Model { get; set; } = "gpt-4";

        /// <summary>
        /// Temperature for response randomness (0.0 - 2.0)
        /// </summary>
        public double Temperature { get; set; } = 0.7;

        /// <summary>
        /// Maximum tokens in response
        /// </summary>
        public int MaxTokens { get; set; } = 4000;

        /// <summary>
        /// Whether to request JSON mode response
        /// </summary>
        public bool JsonMode { get; set; } = true;
    }
}
