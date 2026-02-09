
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;
using GRC.Inspection.Dtos;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditScheduleDto : EntityDto
    {
		public int AuditTypeId { get; set; }
        public long? TenantId { get; set; }
        public long? UserId { get; set; }


        public string AuditType { get; set; }
		public bool? isAuditor { get; set; }

		public int? Status { get; set; }

		public string AuditLocation { get; set; }

		public string AuditPurpose { get; set; }

		public int? CustomerId { get; set; }
		public string CustomerName { get; set; }
        public string AuditCriteria { get; set; }
        public string OrganizationUnit { get; set; }
        public List<UserListDto> Auditor { get; set; }
        public List<UserListDto> AuditTeam { get; set; }

        public DateTime Date { get; set; }

		public string TentativeDate { get; set; }

		public string OrganizationName { get; set; }

		public int? SupplierId { get; set; }
		public string SupplierName { get; set; }

		public virtual int? Procedure { get; set; }
		public virtual int? Control { get; set; }
		public virtual int? Metrics { get; set; }
		public virtual int? Improvement { get; set; }

		public virtual bool? IsCancel { get; set; }
		public virtual bool? IsFinish { get; set; }
		public virtual string Signature { get; set; }

		public virtual string CancelReason { get; set; }

		public virtual string AuditSummary { get; set; }

		public virtual string Confidentiality { get; set; }
		public virtual string Observation { get; set; }

		public virtual string Objective { get; set; }
		public virtual string AutoCode { get; set; }
		public virtual bool IsArchive { get; set; }
        public InternalAuditPlanDto InternalAuditPlan { get; set; }

    }
    public class AuditReportTypeDataViewModel
    {
        public List<AuditReportDto> AuditReports { get; set; }
      
        public List<MainClauseData> MainClauseDataList { get; set; } // Consolidated data
        public List<string> MainClause { get; set; }
        public List<double?> MainClausePer { get; set; }
        public int TotalFindings { get; set; }
		public List<AuditReportViewModel> InternalAuditSchedules { get; set; } // Add this property
        public List<GetAuditFindingForViewDto> AuditFinding { get; set; }
        public List<NonConfirmatyDto> NonConfirmaty { get; set; }



    }
    public class MainClauseData
    {
        public  string MainClause { get; set; }
        public  int? MainClausePer { get; set; }
    }
    public class NonConfirmatyDto
    {
        public string Confirmaty { get; set; }
        public int MajorOrMinorNonConfirmaty { get; set; }
    }

    public class AuditReportViewModel
    {


        
        public int Type { get; set; }
        public bool IsReport { get; set; }
        public InternalAuditScheduleDto InternalAuditSchedule { get; set; }

        public string AuditCriteria { get; set; }
        public string TenantName { get; set; }
        public string MR { get; set; }


        public string OrganizationUnit { get; set; }
        public Task<List<string>> AuditCriterias { get; set; }

        public Task<List<string>> OrganizationUnits { get; set; }

        public InternalAuditPlanDto InternalAuditPlan { get; set; }
        public List<UserListDto> Auditor { get; set; }
        public List<UserListDto> AuditTeam { get; set; }
        public Task<dynamic> ComplianceMeter { get; set; }

        public InternalAuditPlanAuditorDto InternalAuditPlanAuditor { get; set; }
        public InternalAuditPlanAuditTeamDto InternalAuditPlanAuditTeam { get; set; }
        public int FindingCount1 { get; set; }
        public int FindingCount2 { get; set; }
        public int FindingCount3 { get; set; }
        public int FindingCount4 { get; set; }
        public IEnumerable<dynamic> Findings { get; set; }




    }

    public class IncidentReportViewModel
    {
        public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();

        public IncidentDto Incident { get; set; }

        public string UserName { get; set; }

        public bool IsReviewer { get; set; }
        public string IncidentCategoryCategoryName { get; set; }

        public string IncidentSubCategoryName { get; set; }

        public string UserName2 { get; set; }

        public string UserName3 { get; set; }

        public string IncidentAnalysisName { get; set; }

        public string IncidentTreatmentName { get; set; }

        public string UserName4 { get; set; }
        public int TaskCount { get; set; }


        public string OrganizationUnitDisplayName { get; set; }

        public string IncidentUnsafeConditionName { get; set; }

        public string IncidentUnsafePeopleName { get; set; }

        public string IncidentPreventionName { get; set; }

    }

    public class PercentageDto
    {
        public int? Compliant { get; set; }
        public string Question { get; set; }
        public int? QuestionId { get; set; }
        public string QuestionGuid { get; set; }

        public string Description { get; set; }
        public long? CreatorUserId { get; set; }
        public int AuditfindingId { get; set; }

        /// <summary>
        /// Files attached to the question (from JSON-based checklists)
        /// </summary>
        public List<QuestionFileReportDto> Files { get; set; }

    }

    /// <summary>
    /// Simplified file DTO for audit report display
    /// </summary>
    public class QuestionFileReportDto
    {
        public string FileGuid { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string ContentType { get; set; }
        public bool IsImage { get; set; }
    }
    public class SubClasueDto
    {
        public int? SId { get; set; }

        public string Description { get; set; }
        public List<PercentageDto> Question { get; set; }
        public int CPercentage { get; set; }
        public int NPercentage { get; set; }

    }
    public class AuditReportDto
    {
        public List<SubClasueDto> SubClasue { get; set; }
        public string MasterTitle { get; set; }
        public int? Id { get; set; }


    }
    public class IncidentGeneralInfoReport
    {
        public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();

        
        public string IncidentCategoryCategoryName { get; set; }

        public string IncidentSubCategoryName { get; set; }

        public DateTime IncidentDate { get; set; }
        public DateTime ReportedDate { get; set; }

        public string SiteOrProject { get; set; }
        public string Shift { get; set; }

        public string Location { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

    }
}