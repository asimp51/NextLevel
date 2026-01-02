using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class UpdateEnterpriseRiskGatewayInput : EntityDto
    {
        /// <summary>
        /// Layer 1 assessment questions (JSON)
        /// Stores answers to 3 initial screening questions
        /// </summary>
        public string ERJsonQuestionLevel1 { get; set; }

        /// <summary>
        /// Layer 2 assessment triggers (JSON)
        /// Stores selected escalation triggers grouped by category
        /// </summary>
        public string ERJsonQuestionLevel2 { get; set; }

        /// <summary>
        /// Combined JSON data (Layer 1 + Layer 2)
        /// Includes metadata like timestamp and escalation flag
        /// </summary>
        public string ERJsonQuestion { get; set; }

        /// <summary>
        /// Escalation flag
        /// True if risk qualifies for enterprise escalation
        /// </summary>
        public bool IsEREsclate { get; set; }
    }
}
