using Abp.Localization;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.Status
{
   

    public static class ModuleStatusNames
    {
        public enum Audit
        {
              New = 1,
             InPlanning = 2,
             PlannedNotified = 3,
             Cancelled = 4,
             InProgress = 5,
             Completed = 6,
             Reported = 7

        }

        public enum Finding
        {
             Open = 1,
             Close = 2
           


        }

        public enum CAR
        {
            WaitingForApproval = 1,
            ReviewedAndAssigned = 2,
            Reassigned = 3,
            Rejected = 10,

            Containment =4,
            ContainmentVerification =5,
            Investigation = 6,
            ApprovalOfProposedAction = 7,
            CorrectiveActionImplementation = 8,
            Verification = 9,

        }

        public enum ChatModuleName
        {
        ManagementReview = 1,
        Objective = 2,
        KeyResult = 3,
        Improvement = 4,
        Document = 5,
        Checklist = 6,
        Incident = 7,
        InternalAuditPlan = 8,


        }

    }

}
