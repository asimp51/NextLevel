namespace GRC.RiskManagement
{
    /// <summary>
    /// Risk Hazard Status Constants
    /// Uses the IsLegelConcern field in database for storing status values
    /// </summary>
    public static class RiskHazardStatusConsts
    {
        /// <summary>
        /// When a risk is entered but no action has been taken on it yet
        /// </summary>
        public const int New = 1;

        /// <summary>
        /// Starts from the moment any data is entered and remains in this status
        /// till it changes to either 'In Mitigation' or 'Mitigated'
        /// </summary>
        public const int UnderAssessment = 2;

        /// <summary>
        /// 1) The status becomes 'In Mitigation' as soon as the first task is formally assigned to someone
        /// 2) If a risk has open tasks and was previously escalated and now de-escalated/unlinked/rejected
        ///    from the Enterprise risk, it will get back into the 'In Mitigation' Status
        /// </summary>
        public const int InMitigation = 3;

        /// <summary>
        /// 1) When all open tasks are closed
        /// 2) In case of no tasks, after the residual risk assessment the status will change to 'Mitigated'
        /// 3) If a risk has closed tasks and was previously escalated and now de-escalated/unlinked/rejected
        ///    from the Enterprise risk, it will get back into the 'Mitigated' Status
        /// </summary>
        public const int Mitigated = 4;

        /// <summary>
        /// When the 'avoid' button is clicked from the risk treatment in the current risk assessment
        /// </summary>
        public const int Avoided = 5;

        /// <summary>
        /// When the 'transfer' button is clicked from the risk treatment in the current risk assessment
        /// </summary>
        public const int Transferred = 6;

        /// <summary>
        /// When a risk is escalated for ERM assessment by someone
        /// Note: This status takes precedence over other statuses until it is either
        /// accepted/approved OR de-escalated/unlinked/rejected from the Enterprise risk
        /// </summary>
        public const int EscalatedForReview = 7;

        /// <summary>
        /// When an escalated risk is accepted/approved as an Enterprise Risk
        /// Note: This status takes precedence over other statuses until the risk is
        /// de-escalated/unlinked/rejected from the Enterprise risk
        /// </summary>
        public const int EscalatedEnterpriseRisk = 8;

        /// <summary>
        /// 1) When a KPI/KRI is linked to the risk, its status changes to 'Active Monitoring'
        /// 2) If a risk that was previously escalated and now de-escalated/unlinked/rejected
        ///    from the Enterprise risk will get back into the 'Active Monitoring' Status if it has a linked KPI/KRI
        /// </summary>
        public const int ActiveMonitoring = 9;

        /// <summary>
        /// Get display name for status
        /// </summary>
        public static string GetStatusName(int? status)
        {
            if (status == New) return "New";
            if (status == UnderAssessment) return "Under Assessment";
            if (status == InMitigation) return "In Mitigation";
            if (status == Mitigated) return "Mitigated";
            if (status == Avoided) return "Avoided";
            if (status == Transferred) return "Transferred";
            if (status == EscalatedForReview) return "Escalated (for review)";
            if (status == EscalatedEnterpriseRisk) return "Escalated (Enterprise Risk)";
            if (status == ActiveMonitoring) return "Active Monitoring";
            return "Unknown";
        }

        /// <summary>
        /// Get CSS badge class for status
        /// </summary>
        public static string GetStatusBadgeClass(int? status)
        {
            if (status == New) return "badge-secondary";
            if (status == UnderAssessment) return "badge-info";
            if (status == InMitigation) return "badge-warning";
            if (status == Mitigated) return "badge-success";
            if (status == Avoided) return "badge-dark";
            if (status == Transferred) return "badge-primary";
            if (status == EscalatedForReview) return "badge-danger";
            if (status == EscalatedEnterpriseRisk) return "badge-danger";
            if (status == ActiveMonitoring) return "badge-info";
            return "badge-secondary";
        }

        /// <summary>
        /// Get icon/emoji for status
        /// </summary>
        public static string GetStatusIcon(int? status)
        {
            if (status == New) return "🆕";
            if (status == UnderAssessment) return "📋";
            if (status == InMitigation) return "⚙️";
            if (status == Mitigated) return "✅";
            if (status == Avoided) return "🚫";
            if (status == Transferred) return "↗️";
            if (status == EscalatedForReview) return "⬆️";
            if (status == EscalatedEnterpriseRisk) return "🔺";
            if (status == ActiveMonitoring) return "📊";
            return "❓";
        }

        /// <summary>
        /// Check if status is escalated (either for review or as enterprise risk)
        /// </summary>
        public static bool IsEscalated(int? status)
        {
            return status == EscalatedForReview || status == EscalatedEnterpriseRisk;
        }

        /// <summary>
        /// Check if status indicates active work (mitigation in progress)
        /// </summary>
        public static bool IsActiveWork(int? status)
        {
            return status == InMitigation || status == UnderAssessment;
        }

        /// <summary>
        /// Check if status indicates completion
        /// </summary>
        public static bool IsCompleted(int? status)
        {
            return status == Mitigated || status == Avoided || status == Transferred || status == ActiveMonitoring;
        }
    }
}
