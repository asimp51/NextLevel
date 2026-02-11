
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;

namespace GRC.MRM.Dtos
{
    public class TodolistDto : AuditedEntityDto
    {
        public string Title { get; set; }
        public string Quiz { get; set; }

        public string AutoCode { get; set; }
        public int? TenantId { get; set; }
        public bool IsValidJson { get; set; }

        public virtual DateTime? Completiondate { get; set; }
        public int? ParentId { get; set; }
        public string Description { get; set; }
        public List<TodolistDto> Children { get; set; }

        public DateTime? DueDate { get; set; }

        public int? ModuleId { get; set; }
        public int? MasterRecordId { get; set; }
        public virtual int? Priority { get; set; }

        public string PriorityName { get; set; }

        public int? Progress { get; set; }
        public int? Status { get; set; }

        public bool IsCompleted { get; set; }

        public string AssigneeName { get; set; }

        public long? AssignedTo { get; set; }

        public virtual string FilePath { get; set; }
        public virtual string StatusName { get; set; }
        public int SubTaskCount { get; set; }
        public virtual int? Weightage { get; set; }
        public virtual decimal? WeightagePercentage { get; set; }
        public int FileAttachedCount { get; set; }
        public int CommentCount { get; set; }
        public string UserName { get; set; }
        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }
        public virtual string CreatedOn { get; set; }

        public virtual int? FileSize { get; set; }
        public virtual int? RId { get; set; }

        public virtual string Color { get; set; }

        public UserEditDto AssignedToFk { get; set; }
        public List<UserListDto> Assignees { get; set; }

        public List<UserEditDto> TodoAssignees { get; set; }

        public virtual bool IsArchieve { get; set; }


        public virtual bool Favorite { get; set; }

        public List<ChartDataDev> StatusCounts { get; set; }
        public virtual string Company { get; set; }
        public virtual string RICompany { get; set; }
        public virtual string RIDepartment { get; set; }

        public virtual string Department { get; set; }
        public virtual string StautusTypeName { get; set; }
        public virtual string PriorityTypeName { get; set; }
        public virtual string AsigneeToName { get; set; }
        public virtual string AssignedByTypeName { get; set; }

        public virtual string DateRange { get; set; }
        public virtual string AssignedByName { get; set; }
        public  DateTime? StartDate { get; set; }
        public virtual string AssignedOn { get; set; }



    }
    public class ChartDataDev 
    {
        public string StatusName { get; set; }
        public int Count { get; set; }
    }
    public class ReportFilterInformationDto
    {
        public virtual string RICompany { get; set; }

        public virtual string RIDepartment { get; set; }

        public virtual string StautusTypeName { get; set; }
        public virtual string PriorityTypeName { get; set; }
        public virtual string AsigneeToName { get; set; }
        public virtual string AssignedByTypeName { get; set; }

        public virtual string DateRange { get; set; }
        public virtual string AssignedByName { get; set; }
    }
    public class MyTodolistDto 
    {
        


        public string Description { get; set; }

        public DateTime? DueDate { get; set; }


        public string PriorityName { get; set; }

        
    }
    public class DashboardTodolistDto 
    {
        public string Title { get; set; }

        public string Description { get; set; }

        [Display(Name = "Due Date")]
        public DateTime? DueDate { get; set; }
        [Display(Name = "Completion Date")]
        public DateTime? Completiondate { get; set; }
        [Display(Name = "Creation Date")]
        public DateTime? CreationDate { get; set; }

        public string Priority { get; set; }
        public string Department { get; set; }


        public int? Progress { get; set; }
        public string Status { get; set; }


        [Display(Name = "Assigned To")]
        public string AssignedTo { get; set; }
        [Display(Name = "Assigned By")]
        public string AssignedBy { get; set; }



    }

    public class DashboardMeetingDto
    {
        public string Objective { get; set; }

        [Display(Name = "Meeting Type")]
        public string MeetingType { get; set; }

        [Display(Name = "Completion Date")]
        public DateTime? CompletionDate { get; set; }
        [Display(Name = "Meeting DateTime")]
        public DateTime? MeetingDateTime { get; set; }
        [Display(Name = "Last Notification DateTime")]
        public DateTime? LastNotificationTime { get; set; }

        public string Initiator { get; set; }
        public string Department { get; set; }


        public string Attendees { get; set; }
        public string Status { get; set; }


        [Display(Name = "Assigned To")]
        public string Participants { get; set; }
        [Display(Name = "Linked Task")]
        public string LinkedTask { get; set; }



    }
    //public class DashboardRiskDto
    //{
    //    public string Title { get; set; }
    //    public string Department { get; set; }

    //   public string Activity { get; set; }
    //    public string Risk { get; set; }

    //    public string CurrentRiskRatingName { get; set; }

    //    public string CurrentRiskRatingColor { get; set; }
    //    public string CurrentMatrixScore { get; set; }

    //    public string BaseRiskRatingName { get; set; }

    //    public string BaseRiskRatingColor { get; set; }
    //    public string BaseMatrixScore { get; set; }

    //    public string ResidualRiskRatingName { get; set; }

    //    public string ResidualRiskRatingColor { get; set; }
    //    public string ResidualMatrixScore { get; set; }


    //    public string ContigencyPlan { get; set; }

    //    public string RiskImpact { get; set; }
    //    public string RiskType { get; set; }


    //    public string RiskOwner { get; set; }

    //    public string ExistingControl { get; set; }
    //    public string ExistingControlLimit { get; set; }

    //    public string MitigationControl { get; set; }

    //    public string MiigationControlLimit { get; set; }
    //    public string ExistingControlLimit { get; set; }

    //    public string Cause { get; set; }
    //    public string Consequence { get; set; }
    //    public string PostMitigation { get; set; }


    //    [Display(Name = "Next Review Date")]
    //    public DateTime? NextReviewDate { get; set; }




    //}

    public class DashboardDocumentDto
    {
        [Display(Name = "Document Name")]
        public string DocumentName { get; set; }

        [Display(Name = "Document No")]
        public string DocumentNo { get; set; }

        [Display(Name = "Approval Date / Rejection Date")]
        public DateTime? ApprovalDate { get; set; }

        [Display(Name = "Resolution")]
        public string Resolution { get; set; }

        [Display(Name = "Id")]
        public int Id { get; set; }

        [Display(Name = "ParentId")]
        public int ParentId { get; set; }

        [Display(Name = "Creation Date")]
        public DateTime? CreationDate { get; set; }

        [Display(Name = "Resolution Status")]
        public string ResolutionStatus { get; set; }
        public string Department { get; set; }


        [Display(Name = "Document Type")]
        public string DocumentType { get; set; }

        [Display(Name = "User Decision")]
        public string UserDecision { get; set; }

        [Display(Name = "Decision Maker")]
        public string DecisionMaker { get; set; }

        [Display(Name = "Author")]
        public string Author { get; set; }
        [Display(Name = "Document Category")]
        public string DocumentCategory { get; set; }



    }


    public class DashboardStrategyDto
    {
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Progress")]
        public int? Progress { get; set; }

        [Display(Name = "FromDate")]
        public DateTime? FromDate { get; set; }

        [Display(Name = "ToDate")]
        public DateTime? ToDate { get; set; }
        

        [Display(Name = "Responsibility")]
        public string Responsibility { get; set; }

        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "ParentId")]
        public int? ParentId { get; set; }

      

        [Display(Name = "LevelName")]
        public string LevelName { get; set; }
        public string Department { get; set; }


        [Display(Name = "Type")]
        public string Type { get; set; }

        [Display(Name = "Category")]
        public string Category { get; set; }

        [Display(Name = "Hierarchy")]
        public string Hierarchy { get; set; }

        public List<DashboardStrategyDto> SubStrategy { get; set; } = new List<DashboardStrategyDto>();

        // Key Result specific properties
        [Display(Name = "StartValue")]
        public string StartValue { get; set; }

        [Display(Name = "TargetValue")]
        public string TargetValue { get; set; }

        [Display(Name = "ResultType")]
        public int? ResultType { get; set; }

        [Display(Name = "ResultTypeName")]
        public string ResultTypeName { get; set; }
        public string Metric { get; set; }


    }


    public class DashboardRiskDto
    {
        [Display(Name = "Title")]
        public string Title { get; set; }

        [Display(Name = "Department")]
        public string Department { get; set; }

        [Display(Name = "Activity")]
        public string Activity { get; set; }

        [Display(Name = "NextRiskDate")]
        public DateTime? NextRiskDate { get; set; }

        public string CurrentRiskRatingName { get; set; }

        public string CurrentRiskRatingColor { get; set; }
        public string CurrentMatrixScore { get; set; }

        [Display(Name = "BaseRiskRatingName")]
        public string BaseRiskRatingName { get; set; }

        [Display(Name = "BaseRiskRatingColor")]
        public string BaseRiskRatingColor { get; set; }

        [Display(Name = "BaseMatrixScore")]
        public string BaseMatrixScore { get; set; }

        [Display(Name = "ResidualRiskRatingName")]
        public string ResidualRiskRatingName { get; set; }

        [Display(Name = "ResidualRiskRatingColor")]
        public string ResidualRiskRatingColor { get; set; }

        [Display(Name = "ResidualMatrixScore")]
        public string ResidualMatrixScore { get; set; }

        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "ParentId")]
        public int? ParentId { get; set; }

        public string Cause { get; set; }
        public string Consequence { get; set; }
        public string PostMitigation { get; set; }

        [Display(Name = "RiskImpact")]
        public string RiskImpact { get; set; }
        public string RiskType { get; set; }


        [Display(Name = "Risk")]
        public string Risk { get; set; }

        [Display(Name = "RiskOwner")]
        public string RiskOwner { get; set; }

        [Display(Name = "ExistingControl")]
        public string ExistingControl { get; set; }

        [Display(Name = "MitigationControl")]
        public string MitigationControl { get; set; }

        


        

    }


    public class DashboardAuditDto
    {
        [Display(Name = "Title")]
        public string Title { get; set; }

        [Display(Name = "Department")]
        public string Department { get; set; }

        [Display(Name = "Activity")]
        public string Activity { get; set; }

        [Display(Name = "NextRiskDate")]
        public DateTime? NextRiskDate { get; set; }


        [Display(Name = "BaseRiskRatingName")]
        public string BaseRiskRatingName { get; set; }

        [Display(Name = "BaseRiskRatingColor")]
        public string BaseRiskRatingColor { get; set; }

        [Display(Name = "BaseMatrixScore")]
        public string BaseMatrixScore { get; set; }

        [Display(Name = "ResidualRiskRatingName")]
        public string ResidualRiskRatingName { get; set; }

        [Display(Name = "ResidualRiskRatingColor")]
        public string ResidualRiskRatingColor { get; set; }

        [Display(Name = "ResidualMatrixScore")]
        public string ResidualMatrixScore { get; set; }

        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "ParentId")]
        public int? ParentId { get; set; }



        [Display(Name = "RiskImpact")]
        public string RiskImpact { get; set; }
        public string RiskType { get; set; }


        [Display(Name = "Risk")]
        public string Risk { get; set; }

        [Display(Name = "RiskOwner")]
        public string RiskOwner { get; set; }

        [Display(Name = "ExistingControl")]
        public string ExistingControl { get; set; }

        [Display(Name = "MitigationControl")]
        public string MitigationControl { get; set; }






    }


    public class DashboardCorrectiveActionDto
    {
        [Display(Name = "Corrective Action ID")]
        public int Id { get; set; }

        [Display(Name = "AutoCode")]
        public string AutoCode { get; set; }

        [Display(Name = "Category")]
        public string Category { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Department")]
        public string Department { get; set; }

        [Display(Name = "Source")]
        public string Source { get; set; }

        [Display(Name = "Containment/Correction Assigned to")]
        public string ContainmentCorrectionAssignedTo { get; set; }

        [Display(Name = "Investigation Assigned to")]
        public string InvestigationAssignedTo { get; set; }

        [Display(Name = "CA Implementation Assigned to")]
        public string CAImplementationAssignedTo { get; set; }

        [Display(Name = "Review/Verification Assigned to")]
        public string ReviewVerificationAssignedTo { get; set; }

        [Display(Name = "Created On")]
        public DateTime CreationTime { get; set; }

        [Display(Name = "Reported By")]
        public string ReportedBy { get; set; }

        [Display(Name = "Root Cause Method")]
        public string RootCauseMethod { get; set; }

       
    }

    public class DashboardIncidentDto
    {
        [Display(Name = "Incident ID")]
        public int Id { get; set; }

        [Display(Name = "AutoCode")]
        public string AutoCode { get; set; }

        [Display(Name = "Incident Category")]
        public string IncidentCategory { get; set; }

        [Display(Name = "Incident Sub Category")]
        public string IncidentSubCategory { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Department")]
        public string Department { get; set; }

        [Display(Name = "Site")]
        public string Site { get; set; }

        [Display(Name = "Shift")]
        public string Shift { get; set; }

        [Display(Name = "Classification")]
        public string Classification { get; set; }

        [Display(Name = "Incident Date")]
        public DateTime IncidentDate { get; set; }

        [Display(Name = "Reported Date")]
        public DateTime ReportedDate { get; set; }

        [Display(Name = "Reported By")]
        public string ReportedBy { get; set; }

        [Display(Name = "Location")]
        public string Location { get; set; }

        [Display(Name = "Harm(s)")]
        public string Harms { get; set; }

        [Display(Name = "Weather/Env Conditions")]
        public string WeatherEnvConditions { get; set; }

        [Display(Name = "Unsafe workplace condition(s)")]
        public string UnsafeWorkplaceConditions { get; set; }

        [Display(Name = "Unsafe practice(s) by people")]
        public string UnsafePracticesByPeople { get; set; }

        [Display(Name = "Incident prevention")]
        public string IncidentPrevention { get; set; }

        [Display(Name = "Total Lost Workdays (LWD)")]
        public decimal? TotalLostWorkdays { get; set; }

        [Display(Name = "Total Tasks")]
        public int TotalTasks { get; set; }

        [Display(Name = "Task Assigned to")]
        public string TaskAssignedTo { get; set; }

        [Display(Name = "Task Priority")]
        public string TaskPriority { get; set; }

        [Display(Name = "Tasks Status")]
        public string TasksStatus { get; set; }


    }

    public class DashboardKPIDto
    {
        [Display(Name = "KPI ID")]
        public int Id { get; set; }

        [Display(Name = "KPI Name")]
        public string KPIName { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Category")]
        public string Category { get; set; }

        [Display(Name = "Department")]
        public string Department { get; set; }

        [Display(Name = "Frequency")]
        public string Frequency { get; set; }

        [Display(Name = "Metric")]
        public string Metric { get; set; }

        [Display(Name = "Assigned To")]
        public string AssignedTo { get; set; }

        [Display(Name = "Actual Value")]
        public decimal? ActualValue { get; set; }

        [Display(Name = "Target Value")]
        public decimal? TargetValue { get; set; }

        [Display(Name = "Start Value")]
        public decimal? StartValue { get; set; }

        [Display(Name = "Percentage")]
        public decimal? Percentage { get; set; }

        [Display(Name = "RAG Status")]
        public string RAGStatus { get; set; }

        [Display(Name = "Direction")]
        public string Direction { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Last Updated")]
        public DateTime? LastUpdated { get; set; }

        [Display(Name = "Creation Date")]
        public DateTime? CreationDate { get; set; }
    }
}