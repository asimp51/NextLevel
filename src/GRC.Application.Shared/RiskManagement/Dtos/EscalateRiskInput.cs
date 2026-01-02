using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// Input DTO for escalating an enterprise risk
    /// </summary>
    public class EscalateRiskInput : EntityDto
    {
        /// <summary>
        /// Optional comments for why this risk is being escalated
        /// </summary>
        public string Comments { get; set; }
    }
}
