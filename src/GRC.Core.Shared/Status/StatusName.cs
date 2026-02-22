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

        public enum ProjectType
        {
            Space = 1,
            Project = 2,
            Folder = 3,
            Task = 4,
            SubPhase = 5,
          

        }

        public enum Finding
        {
             Open = 1,
             Close = 2
           


        }
        public enum ObjectiveType
        {
            Strategy ,
            Perspective,
            StrategicObjective,
            Project,
            Objective,
            KeyResult,
            Initiative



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
            ProposedCorrectiveAction = 7,

            ApprovalOfProposedAction = 8,
            CorrectiveActionImplementation = 9,
            Verification = 11,
            Closed = 12,

        }

        public enum Inspection
        {
            Scheduled = 1,
            InProgress = 2,
            OnHold = 3,
            Completed = 4,
            Passed = 5,
            Failed = 6,
            ReInspection = 7,
            Cancelled = 8
        }

        public enum ChatModuleName
        {
        ManagementReview = 1,
        Objective = 2,
        KeyResult = 3,
        Project = 4,
        Checklist = 5,
        Document = 6,
        Incident = 7,
        InternalAuditPlan = 8,
        Risk=9,
        ParentRisk = 11,
        Task = 10,
        CorrectiveAction = 12,
        MOC = 13,
        FormBuilder = 14,
            BCPlan = 15,
            SalesVisit = 16,



        }

    }

}
