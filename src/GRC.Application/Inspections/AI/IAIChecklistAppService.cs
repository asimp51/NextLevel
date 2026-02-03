using System.Threading.Tasks;
using Abp.Application.Services;
using GRC.Inspections.AI.Dtos;

namespace GRC.Inspections.AI
{
    /// <summary>
    /// Application service interface for AI checklist generation
    /// </summary>
    public interface IAIChecklistAppService : IApplicationService
    {
        /// <summary>
        /// Generate a complete checklist from a description using AI
        /// </summary>
        /// <param name="input">Generation parameters</param>
        /// <returns>Generated checklist structure</returns>
        Task<AIGenerateChecklistOutput> GenerateChecklistAsync(AIGenerateChecklistInput input);

        /// <summary>
        /// Suggest questions for an existing section using AI
        /// </summary>
        /// <param name="input">Section context and parameters</param>
        /// <returns>List of suggested questions</returns>
        Task<AISuggestQuestionsOutput> SuggestQuestionsAsync(AISuggestQuestionsInput input);
    }
}
