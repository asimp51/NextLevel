using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateMultipleAuditsInput
    {
        [Required]
        public int SourceAuditId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one tentative date is required")]
        public List<string> TentativeDates { get; set; }
    }
}
