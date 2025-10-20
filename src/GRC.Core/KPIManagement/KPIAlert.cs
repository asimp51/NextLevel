using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.KPIManagement
{
    /// <summary>
    /// KPI Alert entity for tracking threshold breaches and notifications
    /// PRIORITY 3.4: Alert/Notification System
    /// </summary>
    [Table("KPIAlerts")]
    public class KPIAlert : FullAuditedEntity, IMayHaveTenant
    {
        public const int MaxMessageLength = 500;
        public const int MaxResolutionNotesLength = 1000;

        public int? TenantId { get; set; }

        /// <summary>
        /// KPI that triggered the alert
        /// </summary>
        public int KPIId { get; set; }

        [ForeignKey("KPIId")]
        public virtual KPI KPI { get; set; }

        /// <summary>
        /// Alert severity: Info, Warning, Critical
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Severity { get; set; }

        /// <summary>
        /// Alert type: ThresholdBreach, MissingData, CalculationError, etc.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string AlertType { get; set; }

        /// <summary>
        /// Alert message
        /// </summary>
        [Required]
        [StringLength(MaxMessageLength)]
        public string Message { get; set; }

        /// <summary>
        /// KPI value that triggered the alert
        /// </summary>
        public decimal? TriggeredValue { get; set; }

        /// <summary>
        /// Threshold value that was breached
        /// </summary>
        public decimal? ThresholdValue { get; set; }

        /// <summary>
        /// Date when alert was triggered
        /// </summary>
        public DateTime TriggeredDate { get; set; }

        /// <summary>
        /// Alert status: Active, Acknowledged, Resolved, Dismissed
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        /// <summary>
        /// User who acknowledged the alert
        /// </summary>
        public long? AcknowledgedByUserId { get; set; }

        [ForeignKey("AcknowledgedByUserId")]
        public virtual User AcknowledgedByUser { get; set; }

        /// <summary>
        /// Date when alert was acknowledged
        /// </summary>
        public DateTime? AcknowledgedDate { get; set; }

        /// <summary>
        /// User who resolved the alert
        /// </summary>
        public long? ResolvedByUserId { get; set; }

        [ForeignKey("ResolvedByUserId")]
        public virtual User ResolvedByUser { get; set; }

        /// <summary>
        /// Date when alert was resolved
        /// </summary>
        public DateTime? ResolvedDate { get; set; }

        /// <summary>
        /// Resolution notes
        /// </summary>
        [StringLength(MaxResolutionNotesLength)]
        public string ResolutionNotes { get; set; }

        /// <summary>
        /// Whether notification was sent
        /// </summary>
        public bool NotificationSent { get; set; }

        /// <summary>
        /// Number of notification attempts
        /// </summary>
        public int NotificationAttempts { get; set; }

        /// <summary>
        /// Last notification attempt date
        /// </summary>
        public DateTime? LastNotificationDate { get; set; }

        /// <summary>
        /// Email notification sent
        /// </summary>
        public bool EmailSent { get; set; }

        /// <summary>
        /// SMS notification sent
        /// </summary>
        public bool SMSSent { get; set; }

        /// <summary>
        /// Push notification sent
        /// </summary>
        public bool PushNotificationSent { get; set; }
    }

    /// <summary>
    /// Alert severity levels
    /// </summary>
    public static class KPIAlertSeverity
    {
        public const string Info = "Info";
        public const string Warning = "Warning";
        public const string Critical = "Critical";
    }

    /// <summary>
    /// Alert types
    /// </summary>
    public static class KPIAlertType
    {
        public const string ThresholdBreach = "ThresholdBreach";
        public const string MissingData = "MissingData";
        public const string CalculationError = "CalculationError";
        public const string CircularDependency = "CircularDependency";
        public const string DataQualityIssue = "DataQualityIssue";
    }

    /// <summary>
    /// Alert status
    /// </summary>
    public static class KPIAlertStatus
    {
        public const string Active = "Active";
        public const string Acknowledged = "Acknowledged";
        public const string Resolved = "Resolved";
        public const string Dismissed = "Dismissed";
    }
}
