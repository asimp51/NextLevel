using System.Linq;
using GRC.RiskManagement;
using GRC.MRM;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    /// <summary>
    /// Helper class for calculating RiskHazard status based on business rules
    /// </summary>
    public static class RiskHazardStatusHelper
    {
        // Risk Treatment Options (IsBaseRiskAcceptable field values)
        public const int RiskTreatment_Mitigate = 1;
        public const int RiskTreatment_Transfer = 2;
        public const int RiskTreatment_Avoid = 3;
        public const int RiskTreatment_Accept = 4;

        /// <summary>
        /// Calculate the current status of a risk based on business rules
        /// Status Precedence (highest to lowest):
        /// 1. Escalated (Enterprise Risk) - Highest priority
        /// 2. Escalated (for review)
        /// 3. Active Monitoring (if KPI/KRI linked)
        /// 4. Avoided (risk treatment)
        /// 5. Transferred (risk treatment)
        /// 6. Mitigated
        /// 7. In Mitigation
        /// 8. Under Assessment
        /// 9. New - Default
        /// </summary>
        /// <param name="risk">The RiskHazard entity</param>
        /// <param name="hasOpenTasks">Whether the risk has open mitigation tasks</param>
        /// <param name="hasCompletedTasks">Whether the risk has completed tasks</param>
        /// <param name="hasTasks">Whether the risk has any tasks</param>
        /// <param name="hasKpiKriLinked">Whether a KPI/KRI is linked to the risk</param>
        /// <returns>Status code (1-9)</returns>
        public static int CalculateStatus(
            RiskHazard risk,
            bool hasOpenTasks,
            bool hasCompletedTasks,
            bool hasTasks,
            bool hasKpiKriLinked)
        {
            // PRIORITY 1: Escalated (Enterprise Risk) - Takes precedence over everything
            // When risk is escalated AND approved as Enterprise Risk (ApprovalStatus = 2)
            if (risk.IsEREsclate && risk.ApprovalStatus == 2)
            {
                return RiskHazardStatusConsts.EscalatedEnterpriseRisk;
            }

            // PRIORITY 2: Escalated (for review) - Takes precedence until approved/rejected
            // When risk is escalated but not yet approved (ApprovalStatus = null or 1 = pending)
            if (risk.IsEREsclate && (risk.ApprovalStatus == null || risk.ApprovalStatus == 1))
            {
                return RiskHazardStatusConsts.EscalatedForReview;
            }

            // PRIORITY 3: Active Monitoring (if KPI/KRI linked after de-escalation or during monitoring)
            // This status applies when risk is being monitored through KPI/KRI
            if (hasKpiKriLinked)
            {
                return RiskHazardStatusConsts.ActiveMonitoring;
            }

            // PRIORITY 4: Avoided - Risk treatment decision (IsBaseRiskAcceptable = 3)
            if (risk.IsBaseRiskAcceptable == RiskTreatment_Avoid)
            {
                return RiskHazardStatusConsts.Avoided;
            }

            // PRIORITY 5: Transferred - Risk treatment decision (IsBaseRiskAcceptable = 2)
            if (risk.IsBaseRiskAcceptable == RiskTreatment_Transfer)
            {
                return RiskHazardStatusConsts.Transferred;
            }

            // PRIORITY 6: Mitigated - All tasks completed OR no tasks after residual assessment
            // 1) When all open tasks are closed
            // 2) In case of no tasks, after the residual risk assessment
            // 3) If risk was de-escalated and has closed tasks
            if (!hasOpenTasks && (hasCompletedTasks || (!hasTasks && risk.ResidualMatrixScore.HasValue)))
            {
                return RiskHazardStatusConsts.Mitigated;
            }

            // PRIORITY 7: In Mitigation - Has open tasks
            // 1) The status becomes 'In Mitigation' as soon as the first task is formally assigned
            // 2) If risk was de-escalated and has open tasks
            if (hasOpenTasks)
            {
                return RiskHazardStatusConsts.InMitigation;
            }

            // PRIORITY 8: Under Assessment - Data is being entered
            // Starts from the moment any data is entered and remains in this status
            // till it changes to either 'In Mitigation' or 'Mitigated'
            if (HasAnyAssessmentData(risk))
            {
                return RiskHazardStatusConsts.UnderAssessment;
            }

            // PRIORITY 9: New - Default status when risk is just created
            // When a risk is entered but no action has been taken on it yet
            return RiskHazardStatusConsts.New;
        }

        /// <summary>
        /// Check if risk has any assessment data entered
        /// </summary>
        private static bool HasAnyAssessmentData(RiskHazard risk)
        {
            return !string.IsNullOrEmpty(risk.Description) ||
                   risk.BaseMatrixScore.HasValue ||
                   risk.CurrentMatrixScore.HasValue ||
                   risk.ResidualMatrixScore.HasValue ||
                   risk.RiskTypeId.HasValue ||
                   risk.RiskImpactId.HasValue ||
                   risk.RiskActivityId.HasValue ||
                   risk.RiskOwner.HasValue;
        }

        /// <summary>
        /// Determine status after de-escalation from Enterprise Risk
        /// Returns to previous logical status based on risk state
        /// </summary>
        /// <param name="risk">The RiskHazard entity</param>
        /// <param name="hasOpenTasks">Whether the risk has open mitigation tasks</param>
        /// <param name="hasCompletedTasks">Whether the risk has completed tasks</param>
        /// <param name="hasTasks">Whether the risk has any tasks</param>
        /// <param name="hasKpiKriLinked">Whether a KPI/KRI is linked to the risk</param>
        /// <returns>Status code to return to after de-escalation</returns>
        public static int GetStatusAfterDeEscalation(
            RiskHazard risk,
            bool hasOpenTasks,
            bool hasCompletedTasks,
            bool hasTasks,
            bool hasKpiKriLinked)
        {
            // After de-escalation, check if KPI/KRI linked first
            if (hasKpiKriLinked)
            {
                return RiskHazardStatusConsts.ActiveMonitoring;
            }

            // If has open tasks, return to In Mitigation
            if (hasOpenTasks)
            {
                return RiskHazardStatusConsts.InMitigation;
            }

            // If has closed tasks, return to Mitigated
            if (hasCompletedTasks)
            {
                return RiskHazardStatusConsts.Mitigated;
            }

            // Otherwise return to Under Assessment
            return RiskHazardStatusConsts.UnderAssessment;
        }

        /// <summary>
        /// Get status display information (name, icon, badge class)
        /// </summary>
        public static (string Name, string Icon, string BadgeClass) GetStatusDisplay(int? status)
        {
            return (
                RiskHazardStatusConsts.GetStatusName(status),
                RiskHazardStatusConsts.GetStatusIcon(status),
                RiskHazardStatusConsts.GetStatusBadgeClass(status)
            );
        }

        /// <summary>
        /// Get status transitions available from current status
        /// </summary>
        public static List<int> GetAvailableStatusTransitions(int currentStatus, bool isAdmin)
        {
            var transitions = new List<int>();

            switch (currentStatus)
            {
                case RiskHazardStatusConsts.New:
                    transitions.Add(RiskHazardStatusConsts.UnderAssessment);
                    break;

                case RiskHazardStatusConsts.UnderAssessment:
                    transitions.Add(RiskHazardStatusConsts.InMitigation);
                    transitions.Add(RiskHazardStatusConsts.Mitigated);
                    transitions.Add(RiskHazardStatusConsts.Avoided);
                    transitions.Add(RiskHazardStatusConsts.Transferred);
                    transitions.Add(RiskHazardStatusConsts.EscalatedForReview);
                    break;

                case RiskHazardStatusConsts.InMitigation:
                    transitions.Add(RiskHazardStatusConsts.Mitigated);
                    transitions.Add(RiskHazardStatusConsts.EscalatedForReview);
                    transitions.Add(RiskHazardStatusConsts.ActiveMonitoring);
                    break;

                case RiskHazardStatusConsts.Mitigated:
                    transitions.Add(RiskHazardStatusConsts.ActiveMonitoring);
                    transitions.Add(RiskHazardStatusConsts.EscalatedForReview);
                    break;

                case RiskHazardStatusConsts.EscalatedForReview:
                    // Only admin/approver can change
                    if (isAdmin)
                    {
                        transitions.Add(RiskHazardStatusConsts.EscalatedEnterpriseRisk);
                        transitions.Add(RiskHazardStatusConsts.InMitigation); // Rejected
                    }
                    break;

                case RiskHazardStatusConsts.EscalatedEnterpriseRisk:
                    // Only admin can de-escalate
                    if (isAdmin)
                    {
                        transitions.Add(RiskHazardStatusConsts.ActiveMonitoring);
                        transitions.Add(RiskHazardStatusConsts.InMitigation);
                        transitions.Add(RiskHazardStatusConsts.Mitigated);
                    }
                    break;

                case RiskHazardStatusConsts.ActiveMonitoring:
                    transitions.Add(RiskHazardStatusConsts.EscalatedForReview);
                    transitions.Add(RiskHazardStatusConsts.InMitigation);
                    break;

                case RiskHazardStatusConsts.Avoided:
                case RiskHazardStatusConsts.Transferred:
                    // These are terminal states unless admin reverts
                    if (isAdmin)
                    {
                        transitions.Add(RiskHazardStatusConsts.UnderAssessment);
                    }
                    break;
            }

            return transitions;
        }

        /// <summary>
        /// Check if status change is automatic (based on data) or manual (requires user action)
        /// </summary>
        public static bool IsAutomaticTransition(int fromStatus, int toStatus)
        {
            // Automatic transitions based on data changes
            var automaticTransitions = new Dictionary<int, List<int>>
            {
                { RiskHazardStatusConsts.New, new List<int> { RiskHazardStatusConsts.UnderAssessment } },
                { RiskHazardStatusConsts.UnderAssessment, new List<int> { RiskHazardStatusConsts.InMitigation, RiskHazardStatusConsts.Mitigated } },
                { RiskHazardStatusConsts.InMitigation, new List<int> { RiskHazardStatusConsts.Mitigated, RiskHazardStatusConsts.ActiveMonitoring } },
                { RiskHazardStatusConsts.Mitigated, new List<int> { RiskHazardStatusConsts.ActiveMonitoring } }
            };

            return automaticTransitions.ContainsKey(fromStatus) &&
                   automaticTransitions[fromStatus].Contains(toStatus);
        }
    }
}
