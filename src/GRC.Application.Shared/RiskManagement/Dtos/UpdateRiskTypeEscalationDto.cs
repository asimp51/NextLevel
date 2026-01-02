using System;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class UpdateRiskTypeEscalationDto
    {
        [Required]
        public int RiskTypeId { get; set; }

        public string JsonQuestions { get; set; }
    }
}
