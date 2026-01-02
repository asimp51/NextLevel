using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// Input DTO for getting all enterprise risks (escalated risks from RiskHazards)
    /// </summary>
    public class GetAllEnterpriseRisksInput : PagedAndSortedResultRequestDto
    {
        /// <summary>
        /// General search filter (searches across RiskType, Owner, Description)
        /// </summary>
        public string Filter { get; set; }

        /// <summary>
        /// Filter by escalation status
        /// Values: "Escalated", "Approved", "Rejected", "De-escalated"
        /// </summary>
        public string StatusFilter { get; set; }

        /// <summary>
        /// Filter by Risk Type
        /// </summary>
        public string RiskTypeFilter { get; set; }

        /// <summary>
        /// TODO: Filter by Organization Unit ID (provision for current user's department/organization)
        /// Currently not activated - shows all escalated risks
        /// </summary>
        public int? OrganizationUnitIdFilter { get; set; }
    }
}
