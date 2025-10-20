using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.KPIManagement
{
    /// <summary>
    /// KPI Alert Rule configuration
    /// Defines when and how alerts should be triggered
    /// </summary>
    [Table("KPIAlertRules")]
    public class KPIAlertRule : FullAuditedEntity, IMayHaveTenant
    {
        public const int MaxRuleNameLength = 200;
        public const int MaxMessageTemplateLength = 500;

        public int? TenantId { get; set; }

        /// <summary>
        /// KPI this rule applies to
        /// </summary>
        public int KPIId { get; set; }

        [ForeignKey("KPIId")]
        public virtual KPI KPI { get; set; }

        /// <summary>
        /// Rule name
        /// </summary>
        [Required]
        [StringLength(MaxRuleNameLength)]
        public string RuleName { get; set; }

        /// <summary>
        /// Whether this rule is active
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Alert severity when triggered
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Severity { get; set; }

        /// <summary>
        /// Condition type: GreaterThan, LessThan, Equals, Between, PercentageChange, etc.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string ConditionType { get; set; }

        /// <summary>
        /// Primary threshold value
        /// </summary>
        public decimal? ThresholdValue { get; set; }

        /// <summary>
        /// Secondary threshold value (for Between conditions)
        /// </summary>
        public decimal? ThresholdValue2 { get; set; }

        /// <summary>
        /// Comparison operator: >, <, >=, <=, ==, !=
        /// </summary>
        [StringLength(10)]
        public string ComparisonOperator { get; set; }

        /// <summary>
        /// Message template (supports placeholders: {KPIName}, {Value}, {Threshold}, etc.)
        /// </summary>
        [StringLength(MaxMessageTemplateLength)]
        public string MessageTemplate { get; set; }

        /// <summary>
        /// Send email notification
        /// </summary>
        public bool SendEmail { get; set; }

        /// <summary>
        /// Send SMS notification
        /// </summary>
        public bool SendSMS { get; set; }

        /// <summary>
        /// Send push notification
        /// </summary>
        public bool SendPushNotification { get; set; }

        /// <summary>
        /// Email recipients (comma-separated)
        /// </summary>
        [StringLength(1000)]
        public string EmailRecipients { get; set; }

        /// <summary>
        /// SMS recipients (comma-separated phone numbers)
        /// </summary>
        [StringLength(500)]
        public string SMSRecipients { get; set; }

        /// <summary>
        /// Notify assigned user
        /// </summary>
        public bool NotifyAssignedUser { get; set; }

        /// <summary>
        /// Notify organization unit members
        /// </summary>
        public bool NotifyOrganizationUnit { get; set; }

        /// <summary>
        /// Cooldown period in minutes (prevent duplicate alerts)
        /// </summary>
        public int? CooldownMinutes { get; set; }

        /// <summary>
        /// Escalation rule: escalate if not acknowledged within X minutes
        /// </summary>
        public int? EscalationMinutes { get; set; }

        /// <summary>
        /// Escalation user
        /// </summary>
        public long? EscalationUserId { get; set; }

        [ForeignKey("EscalationUserId")]
        public virtual User EscalationUser { get; set; }

        /// <summary>
        /// Last time this rule was triggered
        /// </summary>
        public DateTime? LastTriggeredDate { get; set; }

        /// <summary>
        /// Number of times this rule has been triggered
        /// </summary>
        public int TriggerCount { get; set; }
    }

    /// <summary>
    /// Alert rule condition types
    /// </summary>
    public static class KPIAlertConditionType
    {
        public const string GreaterThan = "GreaterThan";
        public const string LessThan = "LessThan";
        public const string Equals = "Equals";
        public const string Between = "Between";
        public const string PercentageChange = "PercentageChange";
        public const string PercentageDecrease = "PercentageDecrease";
        public const string PercentageIncrease = "PercentageIncrease";
        public const string MissingData = "MissingData";
    }
}
