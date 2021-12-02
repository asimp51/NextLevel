using Abp.Localization;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.Status
{
   

    public static class ModuleStatusNames
    {
        public static class Audit
        {
            public const string New = "New";
            public const string InPlanning = "In Planning";
            public const string PlannedNotified = "Planned Notified";
            public const string Cancelled = "Cancelled";
            public const string InProgress = "In Progress";
            public const string Completed = "Completed";
            public const string Reported = "Reported";


        }

        public static class Finding
        {
            public const string Open = "Open";
            public const string Close = "Close";
           


        }

        public static class CAR
        {
            public const string WaitingForApproval = "Waiting For Approval";
            public const string ReviewedAndAssigned = "Reviewed And Assigned";
            public const string Reassigned = "Reassigned";
            public const string Rejected = "Rejected";

            public const string Containment = "Containment";
            public const string ContainmentVerification = "Containment Verification";
            public const string Investigation = "Investigation";
            public const string ApprovalOfProposedAction = "Approval Of Proposed Action";
            public const string CorrectiveActionImplementation = "Corrective Action(s) Implementation";
            public const string Verification = "Verification";

        }

        public static class ChatModuleName
        {
        public const string ManagementReview = "Management Review";
        public const string Objective = "Objective";
        public const string KeyResult = "KeyResult";
        public const string Improvement = "Improvement";
        public const string Document = "Document";
        public const string Checklist = "Checklist";


    }

}

}
