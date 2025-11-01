using System;
using System.Collections.Generic;

namespace GRC.Common
{
    /// <summary>
    /// Configuration for Activity History tracking per entity/module
    /// Defines which fields to track, how to format them, and where to lookup names
    /// Supports main entity + all related/linked tables + ApplicationComments
    /// </summary>
    public class ActivityHistoryConfig
    {
        /// <summary>
        /// Module ID from ChatModuleName enum (1-15)
        /// </summary>
        public int ModuleId { get; set; }

        /// <summary>
        /// Entity type name (e.g., "ProjectFile", "RiskHazard", "CorrectiveAction")
        /// </summary>
        public string EntityTypeName { get; set; }

        /// <summary>
        /// Entity type full name with namespace (e.g., "GRC.WorkManagement.ProjectFile")
        /// Used to query ABP audit tables
        /// </summary>
        public string EntityTypeFullName { get; set; }

        /// <summary>
        /// Whitelist of property names to show in Activity History Details
        /// Only these fields will appear in the change details
        /// </summary>
        public string[] RelevantFields { get; set; }

        /// <summary>
        /// Lookup configurations for ID fields that need name resolution
        /// Key: Property name (e.g., "DocumentCategoryId")
        /// Value: Lookup configuration
        /// </summary>
        public Dictionary<string, FieldLookupConfig> FieldLookups { get; set; }

        /// <summary>
        /// Status field mappings for enum/code values
        /// Key: Property name (e.g., "ResolutionStatus")
        /// Value: Dictionary of code to display name (e.g., "1" → "Pending")
        /// </summary>
        public Dictionary<string, Dictionary<string, string>> StatusMappings { get; set; }

        /// <summary>
        /// JSON field names that need special parsing
        /// Key: Property name (e.g., "ELVData", "DisruptionJson")
        /// Value: Parsing strategy/description
        /// </summary>
        public Dictionary<string, string> JsonFields { get; set; }

        /// <summary>
        /// Related tables configuration for the module
        /// Each module can have multiple related tables (workflows, reminders, actions, controls, etc.)
        /// Key: Descriptive name (e.g., "Workflows", "Reminders", "Controls", "Causes")
        /// Value: Related table configuration
        /// </summary>
        public Dictionary<string, RelatedTableConfig> RelatedTables { get; set; }

        public ActivityHistoryConfig()
        {
            FieldLookups = new Dictionary<string, FieldLookupConfig>();
            StatusMappings = new Dictionary<string, Dictionary<string, string>>();
            JsonFields = new Dictionary<string, string>();
            RelatedTables = new Dictionary<string, RelatedTableConfig>();
        }
    }

    /// <summary>
    /// Configuration for a related/linked table
    /// Examples: ProjectFileWorkflows, RiskControls, IncidentInvestigations
    /// </summary>
    public class RelatedTableConfig
    {
        /// <summary>
        /// Table name (e.g., "ProjectFileWorkflows", "RiskControls")
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// Foreign key column name linking to main entity (e.g., "ProjectFileId", "RiskHazardId")
        /// </summary>
        public string ForeignKeyName { get; set; }

        /// <summary>
        /// Activity type for this related table (e.g., "WorkflowAction", "ReminderCreated", "ControlAdded")
        /// </summary>
        public string ActivityType { get; set; }

        /// <summary>
        /// SQL query to fetch activities from this related table
        /// Parameters: {0} = entityId, {1} = ForeignKeyName
        /// Should return: Id, CreationTime, CreatorUserId, Description/Action, Status (optional)
        /// </summary>
        public string QueryTemplate { get; set; }

        /// <summary>
        /// Column mappings from query result to activity properties
        /// Key: Query result column name
        /// Value: Target property name (CreationTime, CreatorUserId, Description, etc.)
        /// </summary>
        public Dictionary<string, string> ColumnMappings { get; set; }

        /// <summary>
        /// Optional: Status code to display name mappings for this related table
        /// e.g., For Workflows: "1" → "Approved", "2" → "Rejected"
        /// </summary>
        public Dictionary<string, string> StatusMappings { get; set; }

        public RelatedTableConfig()
        {
            ColumnMappings = new Dictionary<string, string>();
            StatusMappings = new Dictionary<string, string>();
        }
    }

    /// <summary>
    /// Configuration for looking up names for ID fields
    /// </summary>
    public class FieldLookupConfig
    {
        /// <summary>
        /// Entity type to query (e.g., "GRC.DocumentControl.DocumentCategory")
        /// </summary>
        public string EntityType { get; set; }

        /// <summary>
        /// Property name to display (e.g., "Name", "DisplayName", "Title")
        /// For single property lookups
        /// </summary>
        public string DisplayProperty { get; set; }

        /// <summary>
        /// Composite name properties for User entities or complex lookups
        /// e.g., ["Name", "Surname"] for "John Doe"
        /// </summary>
        public string[] CompositeProperties { get; set; }

        /// <summary>
        /// Default value when lookup fails (e.g., "(Unknown Category)")
        /// </summary>
        public string DefaultValue { get; set; }
    }

    /// <summary>
    /// Pre-configured Activity History settings for all 15 modules
    /// Based on ChatModuleName enum (ModuleId 1-15)
    /// </summary>
    public static class ActivityHistoryConfigPresets
    {
        #region Module 1: ManagementReview (MRM)

        /// <summary>
        /// Configuration for Management Review Meetings (MRM)
        /// ModuleId = 1
        /// </summary>
        public static ActivityHistoryConfig ManagementReview => new ActivityHistoryConfig
        {
            ModuleId = 1,
            EntityTypeName = "ManagementReview",
            EntityTypeFullName = "GRC.MRM.ManagementReview",
            RelevantFields = new[]
            {
                // Meeting identification
                "AutoCode", "Objective", "MeetingLocation",

                // Meeting schedule
                "StartTime", "EndTime", "Duration",

                // Status tracking
                "Status", "StatusName", "Progress",
                "IsCompleted", "CompletedDate",
                "IsNotify", "NotificationDate", "IsCommunicated",

                // Classification
                "MeetingTypeId",

                // User tracking
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            },
            StatusMappings = new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "Status",
                    new Dictionary<string, string>
                    {
                        { "1", "Scheduled" },
                        { "2", "In Progress" },
                        { "3", "Completed" },
                        { "4", "Cancelled" }
                    }
                }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "Agendas",
                    new RelatedTableConfig
                    {
                        TableName = "ManagementReviewAgendas",
                        ForeignKeyName = "ManagementReviewId",
                        ActivityType = "AgendaAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Agenda item: ' + ISNULL(Title, 'Added') as Description
                            FROM ManagementReviewAgendas
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Participants",
                    new RelatedTableConfig
                    {
                        TableName = "ManagementReviewParticipants",
                        ForeignKeyName = "ManagementReviewId",
                        ActivityType = "ParticipantAdded",
                        QueryTemplate = @"
                            SELECT
                                mrp.Id,
                                mrp.CreationTime,
                                mrp.CreatorUserId,
                                'Participant added: ' + ISNULL(u.Name + ' ' + u.Surname, 'User') as Description
                            FROM ManagementReviewParticipants mrp
                            LEFT JOIN AbpUsers u ON mrp.UserId = u.Id
                            WHERE mrp.{1} = {0}
                            ORDER BY mrp.CreationTime DESC"
                    }
                },
                {
                    "Tasks",
                    new RelatedTableConfig
                    {
                        TableName = "AgendaTasks",
                        ForeignKeyName = "ManagementReviewId",
                        ActivityType = "TaskAssigned",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Task: ' + ISNULL(TaskTitle, 'Assigned') as Description
                            FROM AgendaTasks
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                }
            }
        };

        #endregion

        #region Module 2: Objective

        /// <summary>
        /// Configuration for Strategic Objectives
        /// ModuleId = 2
        /// NOTE: Needs entity discovery - placeholder configuration
        /// </summary>
        public static ActivityHistoryConfig Objective => new ActivityHistoryConfig
        {
            ModuleId = 2,
            EntityTypeName = "Objective",
            EntityTypeFullName = "GRC.Objectives.Objective",
            RelevantFields = new[]
            {
                "Title", "Description", "Status",
                "StartDate", "EndDate", "Progress",
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            }
        };

        #endregion

        #region Module 3: KeyResult

        /// <summary>
        /// Configuration for Key Results (OKR)
        /// ModuleId = 3
        /// NOTE: Needs entity discovery - placeholder configuration
        /// </summary>
        public static ActivityHistoryConfig KeyResult => new ActivityHistoryConfig
        {
            ModuleId = 3,
            EntityTypeName = "KeyResult",
            EntityTypeFullName = "GRC.Objectives.KeyResult",
            RelevantFields = new[]
            {
                "Title", "Description", "TargetValue", "CurrentValue", "Progress",
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            }
        };

        #endregion

        #region Module 4: Project

        /// <summary>
        /// Configuration for Projects/Spaces
        /// ModuleId = 4
        /// NOTE: Needs entity discovery - placeholder configuration
        /// </summary>
        public static ActivityHistoryConfig Project => new ActivityHistoryConfig
        {
            ModuleId = 4,
            EntityTypeName = "Project",
            EntityTypeFullName = "GRC.WorkManagement.Project",
            RelevantFields = new[]
            {
                "ProjectName", "Description", "Status", "Progress",
                "StartDate", "EndDate",
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            }
        };

        #endregion

        #region Module 5: Checklist

        /// <summary>
        /// Configuration for Checklists
        /// ModuleId = 5
        /// </summary>
        public static ActivityHistoryConfig Checklist => new ActivityHistoryConfig
        {
            ModuleId = 5,
            EntityTypeName = "ChecklistMaster",
            EntityTypeFullName = "GRC.InternalAudit.ChecklistMaster",
            RelevantFields = new[]
            {
                "ChecklistName", "Description", "Version",
                "IsActive", "IsPublished",
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "SubClauses",
                    new RelatedTableConfig
                    {
                        TableName = "ChecklistSubClauses",
                        ForeignKeyName = "ChecklistMasterId",
                        ActivityType = "SubClauseAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Sub-clause: ' + ISNULL(SubClauseName, 'Added') as Description
                            FROM ChecklistSubClauses
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Questions",
                    new RelatedTableConfig
                    {
                        TableName = "ChecklistQuestions",
                        ForeignKeyName = "ChecklistMasterId",
                        ActivityType = "QuestionAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Question: ' + LEFT(ISNULL(QuestionText, 'Added'), 50) as Description
                            FROM ChecklistQuestions
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                }
            }
        };

        #endregion

        #region Module 6: Document (ProjectFile) - COMPLETE

        /// <summary>
        /// Configuration for Document Management (ProjectFile)
        /// ModuleId = 6
        /// Includes: ProjectFile + ProjectFileWorkflows + ApplicationComments + ApplicationReminders
        /// </summary>
        public static ActivityHistoryConfig DocumentManagement => new ActivityHistoryConfig
        {
            ModuleId = 6,
            EntityTypeName = "ProjectFile",
            EntityTypeFullName = "GRC.WorkManagement.ProjectFile",
            RelevantFields = new[]
            {
                // Document identification
                "DocumentName", "DocumentNo", "Title", "Description", "Notes",

                // Document metadata
                "Version", "DueDate", "EffectiveDate", "ExpiryDate",

                // Status and workflow
                "ResolutionStatus", "FlowType", "WorkflowType",

                // Document classification
                "DocumentCategoryId", "DocumentTypeId",

                // User tracking
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime",

                // Department/Location
                "DepartmentId", "LocationId"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "DocumentCategoryId",
                    new FieldLookupConfig
                    {
                        EntityType = "GRC.DocumentControl.DocumentCategory",
                        DisplayProperty = "Name",
                        DefaultValue = "(Unknown Category)"
                    }
                },
                {
                    "DocumentTypeId",
                    new FieldLookupConfig
                    {
                        EntityType = "GRC.DocumentControl.DocumentType",
                        DisplayProperty = "Name",
                        DefaultValue = "(Unknown Type)"
                    }
                },
                {
                    "DepartmentId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Organizations.OrganizationUnit",
                        DisplayProperty = "DisplayName",
                        DefaultValue = "(Unknown Department)"
                    }
                }
            },
            StatusMappings = new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "FlowType",
                    new Dictionary<string, string>
                    {
                        { "1", "Parallel" },
                        { "2", "Serial" },
                        { "3", "Custom" }
                    }
                },
                {
                    "ResolutionStatus",
                    new Dictionary<string, string>
                    {
                        { "1", "Pending" },
                        { "2", "Approved" },
                        { "3", "Rejected" },
                        { "4", "Draft" },
                        { "5", "Obsolete" }
                    }
                }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "Workflows",
                    new RelatedTableConfig
                    {
                        TableName = "ProjectFileWorkflows",
                        ForeignKeyName = "ProjectFileId",
                        ActivityType = "WorkflowAction",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                CASE
                                    WHEN WorkflowStatus = 1 THEN 'Approved'
                                    WHEN WorkflowStatus = 2 THEN 'Rejected'
                                    ELSE 'Pending'
                                END as Action,
                                WorkflowStatus as Status
                            FROM ProjectFileWorkflows
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC",
                        StatusMappings = new Dictionary<string, string>
                        {
                            { "1", "Approved" },
                            { "2", "Rejected" },
                            { "0", "Pending" }
                        }
                    }
                }
            }
        };

        #endregion

        #region Module 7: Incident

        /// <summary>
        /// Configuration for Incident Management
        /// ModuleId = 7
        /// NOTE: Needs entity discovery - placeholder configuration
        /// </summary>
        public static ActivityHistoryConfig IncidentManagement => new ActivityHistoryConfig
        {
            ModuleId = 7,
            EntityTypeName = "Incident",
            EntityTypeFullName = "GRC.IncidentManagement.Incident",
            RelevantFields = new[]
            {
                "IncidentNo", "IncidentTitle", "Description",
                "IncidentDate", "Severity", "Priority",
                "Status", "InvestigationStatus",
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            }
        };

        #endregion

        #region Module 8: InternalAuditPlan

        /// <summary>
        /// Configuration for Internal Audit Plans
        /// ModuleId = 8
        /// </summary>
        public static ActivityHistoryConfig InternalAuditPlan => new ActivityHistoryConfig
        {
            ModuleId = 8,
            EntityTypeName = "InternalAuditPlan",
            EntityTypeFullName = "GRC.InternalAudit.InternalAuditPlan",
            RelevantFields = new[]
            {
                "AuditTitle", "AuditCode", "AuditObjective",
                "AuditStartDate", "AuditEndDate",
                "AuditStatus", "Progress",
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "Activities",
                    new RelatedTableConfig
                    {
                        TableName = "InternalAuditActivities",
                        ForeignKeyName = "InternalAuditPlanId",
                        ActivityType = "AuditActivityAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Audit activity: ' + ISNULL(ActivityName, 'Added') as Description
                            FROM InternalAuditActivities
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Auditors",
                    new RelatedTableConfig
                    {
                        TableName = "InternalAuditPlanAuditors",
                        ForeignKeyName = "InternalAuditPlanId",
                        ActivityType = "AuditorAssigned",
                        QueryTemplate = @"
                            SELECT
                                iapa.Id,
                                iapa.CreationTime,
                                iapa.CreatorUserId,
                                'Auditor assigned: ' + ISNULL(u.Name + ' ' + u.Surname, 'User') as Description
                            FROM InternalAuditPlanAuditors iapa
                            LEFT JOIN AbpUsers u ON iapa.UserId = u.Id
                            WHERE iapa.{1} = {0}
                            ORDER BY iapa.CreationTime DESC"
                    }
                },
                {
                    "Findings",
                    new RelatedTableConfig
                    {
                        TableName = "AuditFindings",
                        ForeignKeyName = "InternalAuditPlanId",
                        ActivityType = "FindingAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Finding: ' + LEFT(ISNULL(FindingDescription, 'Added'), 50) as Description
                            FROM AuditFindings
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                }
            }
        };

        #endregion

        #region Module 9: Risk (RiskHazard) - COMPLETE

        /// <summary>
        /// Configuration for Risk Management (RiskHazard)
        /// ModuleId = 9
        /// Includes: RiskHazard + RiskActivity (parent) + Risk (grandparent) + all related tables
        /// </summary>
        public static ActivityHistoryConfig RiskManagement => new ActivityHistoryConfig
        {
            ModuleId = 9,
            EntityTypeName = "RiskHazard",
            EntityTypeFullName = "GRC.RiskManagement.RiskHazard",
            RelevantFields = new[]
            {
                // Risk identification
                "Description", "Code", "AutoCode",

                // Risk assessment
                "BaseRiskRatingName", "CurrentRiskRatingName", "ResidualRiskRatingName",
                "BaseMatrixScore", "CurrentMatrixScore", "ResidualMatrixScore",
                "BaseMatrixLikelihood", "CurrentMatrixLikelihood", "ResidualMatrixLikelihood",
                "BaseMatrixConsequences", "CurrentMatrixConsequences", "ResidualMatrixConsequences",

                // Risk status
                "IsBaseRiskAcceptable", "NoOfControls", "Progress",
                "DueDate", "NextRiskDate",

                // Special data
                "ELVData",  // JSON field - Expected Loss Value data

                // User tracking
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            },
            StatusMappings = new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "IsBaseRiskAcceptable",
                    new Dictionary<string, string>
                    {
                        { "0", "Not Acceptable" },
                        { "1", "Acceptable" }
                    }
                }
            },
            JsonFields = new Dictionary<string, string>
            {
                { "ELVData", "Expected Loss Value calculations" }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "Controls",
                    new RelatedTableConfig
                    {
                        TableName = "RiskControls",
                        ForeignKeyName = "RiskHazardId",
                        ActivityType = "ControlAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Control: ' + ISNULL(ControlName, ControlDescription) as Description
                            FROM RiskControls
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Causes",
                    new RelatedTableConfig
                    {
                        TableName = "RiskCauses",
                        ForeignKeyName = "RiskHazardId",
                        ActivityType = "CauseIdentified",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Cause: ' + ISNULL(CauseName, CauseDescription) as Description
                            FROM RiskCauses
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Consequences",
                    new RelatedTableConfig
                    {
                        TableName = "RiskConsequences",
                        ForeignKeyName = "RiskHazardId",
                        ActivityType = "ConsequenceIdentified",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Consequence: ' + ISNULL(ConsequenceName, ConsequenceDescription) as Description
                            FROM RiskConsequences
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Mitigation",
                    new RelatedTableConfig
                    {
                        TableName = "RiskMitigation",
                        ForeignKeyName = "RiskHazardId",
                        ActivityType = "MitigationAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Mitigation: ' + ISNULL(MitigationAction, 'Action added') as Description
                            FROM RiskMitigation
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "PostMitigation",
                    new RelatedTableConfig
                    {
                        TableName = "RiskPostMitigation",
                        ForeignKeyName = "RiskHazardId",
                        ActivityType = "PostMitigationAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Post-mitigation: ' + ISNULL(PostMitigationAction, 'Action added') as Description
                            FROM RiskPostMitigation
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Responsibilities",
                    new RelatedTableConfig
                    {
                        TableName = "RiskHazardResponsibilties",
                        ForeignKeyName = "RiskHazardId",
                        ActivityType = "ResponsibilityAssigned",
                        QueryTemplate = @"
                            SELECT
                                rhr.Id,
                                rhr.CreationTime,
                                rhr.CreatorUserId,
                                'Responsibility assigned: ' + ISNULL(u.Name + ' ' + u.Surname, 'User') as Description
                            FROM RiskHazardResponsibilties rhr
                            LEFT JOIN AbpUsers u ON rhr.UserId = u.Id
                            WHERE rhr.{1} = {0}
                            ORDER BY rhr.CreationTime DESC"
                    }
                }
            }
        };

        #endregion

        #region Module 10: Task (Todolist) - COMPLETE

        /// <summary>
        /// Configuration for Tasks (Todolist)
        /// ModuleId = 10
        /// </summary>
        public static ActivityHistoryConfig TaskManagement => new ActivityHistoryConfig
        {
            ModuleId = 10,
            EntityTypeName = "Todolist",
            EntityTypeFullName = "GRC.MRM.Todolist",
            RelevantFields = new[]
            {
                // Task identification
                "Title", "Description", "AutoCode",

                // Task status
                "Status", "Priority", "Progress", "IsCompleted",

                // Task schedule
                "Startdate", "Completiondate", "DueDate", "Duration",

                // Task assignment
                "AssignedTo",

                // Module linkage (tasks can link to other modules)
                "ModuleId", "MasterRecordId",

                // User tracking
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "AssignedTo",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unassigned)"
                    }
                }
            },
            StatusMappings = new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "Status",
                    new Dictionary<string, string>
                    {
                        { "1", "Open" },
                        { "2", "In Progress" },
                        { "3", "Completed" },
                        { "4", "Cancelled" }
                    }
                },
                {
                    "Priority",
                    new Dictionary<string, string>
                    {
                        { "1", "Low" },
                        { "2", "Medium" },
                        { "3", "High" },
                        { "4", "Critical" }
                    }
                }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "Assignees",
                    new RelatedTableConfig
                    {
                        TableName = "TodoAssignees",
                        ForeignKeyName = "TodolistId",
                        ActivityType = "AssigneeAdded",
                        QueryTemplate = @"
                            SELECT
                                ta.Id,
                                ta.CreationTime,
                                ta.CreatorUserId,
                                'Assignee: ' + ISNULL(u.Name + ' ' + u.Surname, 'User') as Description
                            FROM TodoAssignees ta
                            LEFT JOIN AbpUsers u ON ta.UserId = u.Id
                            WHERE ta.{1} = {0}
                            ORDER BY ta.CreationTime DESC"
                    }
                },
                {
                    "Dependencies",
                    new RelatedTableConfig
                    {
                        TableName = "TaskDependencies",
                        ForeignKeyName = "TodolistId",
                        ActivityType = "DependencyAdded",
                        QueryTemplate = @"
                            SELECT
                                td.Id,
                                td.CreationTime,
                                td.CreatorUserId,
                                'Dependency: Task #' + CAST(td.DependentTaskId AS VARCHAR) as Description
                            FROM TaskDependencies td
                            WHERE td.{1} = {0}
                            ORDER BY td.CreationTime DESC"
                    }
                }
            }
        };

        #endregion

        #region Module 11: ParentRisk

        /// <summary>
        /// Configuration for Parent Risk (ERM)
        /// ModuleId = 11
        /// Links: Risk → RiskActivity → RiskHazard
        /// </summary>
        public static ActivityHistoryConfig ParentRisk => new ActivityHistoryConfig
        {
            ModuleId = 11,
            EntityTypeName = "Risk",
            EntityTypeFullName = "GRC.RiskManagement.Risk",
            RelevantFields = new[]
            {
                "RiskName", "RiskDescription", "RiskCategory",
                "RiskLevel", "RiskStatus",
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "Activities",
                    new RelatedTableConfig
                    {
                        TableName = "RiskActivities",
                        ForeignKeyName = "RiskId",
                        ActivityType = "ActivityAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Activity: ' + ISNULL(Activity, 'Added') as Description
                            FROM RiskActivities
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                }
            }
        };

        #endregion

        #region Module 12: CorrectiveAction

        /// <summary>
        /// Configuration for Corrective Action Requests (CAR)
        /// ModuleId = 12
        /// NOTE: Needs entity discovery - placeholder configuration
        /// </summary>
        public static ActivityHistoryConfig CorrectiveActions => new ActivityHistoryConfig
        {
            ModuleId = 12,
            EntityTypeName = "CorrectiveAction",
            EntityTypeFullName = "GRC.CorrectiveActions.CorrectiveAction",
            RelevantFields = new[]
            {
                "CARNo", "Title", "Description",
                "Severity", "Priority", "TargetDate",
                "Status", "WorkflowStatus",
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            }
        };

        #endregion

        #region Module 13: MOC - COMPLETE

        /// <summary>
        /// Configuration for Management of Change (MOC)
        /// ModuleId = 13
        /// </summary>
        public static ActivityHistoryConfig ManagementOfChange => new ActivityHistoryConfig
        {
            ModuleId = 13,
            EntityTypeName = "ManagementOfChange",
            EntityTypeFullName = "GRC.MOC.ManagementOfChange",
            RelevantFields = new[]
            {
                // MOC identification
                "AutoCode", "Description", "Reason", "Benefit",

                // MOC classification
                "ChangeSource", "ChangePriority", "ChangeDuration",

                // MOC assessment
                "ImpactAssessment", "AffectedStakeholders",

                // Implementation
                "ImplementationDate", "ImplementationStatus", "ImplementationNotes",
                "ImplementationClosingDate",

                // Approval
                "IsApproved", "AprrovalDate",

                // Post evaluation
                "PostEvaluationMethod", "PostEvaluationResult",

                // Module linkage (MOC can link to other modules)
                "ModuleId", "ModuleName", "RecordId",

                // User tracking
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            },
            StatusMappings = new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "ImplementationStatus",
                    new Dictionary<string, string>
                    {
                        { "1", "Planned" },
                        { "2", "In Progress" },
                        { "3", "Completed" }
                    }
                },
                {
                    "IsApproved",
                    new Dictionary<string, string>
                    {
                        { "0", "Pending" },
                        { "1", "Approved" },
                        { "2", "Rejected" }
                    }
                }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "RiskIdentifications",
                    new RelatedTableConfig
                    {
                        TableName = "RiskIdentifications",
                        ForeignKeyName = "ManagementOfChangeId",
                        ActivityType = "RiskIdentified",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Risk identified: ' + ISNULL(RiskDescription, 'Added') as Description
                            FROM RiskIdentifications
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                }
            }
        };

        #endregion

        #region Module 14: FormBuilder - COMPLETE

        /// <summary>
        /// Configuration for Form Builder (Dynamic Forms)
        /// ModuleId = 14
        /// </summary>
        public static ActivityHistoryConfig FormBuilder => new ActivityHistoryConfig
        {
            ModuleId = 14,
            EntityTypeName = "FormBuilder",
            EntityTypeFullName = "GRC.DocumentControl.FormBuilder",
            RelevantFields = new[]
            {
                // Form identification
                "AutoCode", "FormName", "FormDescription",

                // Form structure
                "JsonData",  // JSON field - Dynamic form structure

                // Form status
                "IsApproved", "Type", "Favorite",

                // Classification
                "RecordGroupTypeId", "OrganizationUnitId",

                // User tracking
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "OrganizationUnitId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Organizations.OrganizationUnit",
                        DisplayProperty = "DisplayName",
                        DefaultValue = "(Unknown Department)"
                    }
                }
            },
            JsonFields = new Dictionary<string, string>
            {
                { "JsonData", "Dynamic form field structure" }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "Entries",
                    new RelatedTableConfig
                    {
                        TableName = "FormEntries",
                        ForeignKeyName = "FormBuilderId",
                        ActivityType = "FormSubmitted",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Form submitted: Entry #' + CAST(Id AS VARCHAR) as Description
                            FROM FormEntries
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Files",
                    new RelatedTableConfig
                    {
                        TableName = "FormFiles",
                        ForeignKeyName = "FormBuilderId",
                        ActivityType = "FileAttached",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'File attached: ' + ISNULL(FileName, 'File') as Description
                            FROM FormFiles
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                }
            }
        };

        #endregion

        #region Module 15: BCPlan - COMPLETE

        /// <summary>
        /// Configuration for Business Continuity Plan (BCM)
        /// ModuleId = 15
        /// </summary>
        public static ActivityHistoryConfig BCPlan => new ActivityHistoryConfig
        {
            ModuleId = 15,
            EntityTypeName = "BCPlan",
            EntityTypeFullName = "GRC.BCM.BCPlan",
            RelevantFields = new[]
            {
                // Plan identification
                "Title", "Description", "Scope", "Objective",

                // Plan structure
                "Responsibilities", "Criteria",

                // JSON data
                "DisruptionJson",  // JSON field - Disruption scenarios
                "CommunicationJson",  // JSON field - Communication plan

                // Recovery
                "LinkedProcess", "RecoveryStrategies", "RecoveryStrategyDetail",

                // Team
                "Teams", "TblTeamId",

                // Classification
                "BCRevoveryStrategyId", "BIProcessId",

                // User tracking
                "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
            },
            FieldLookups = new Dictionary<string, FieldLookupConfig>
            {
                {
                    "CreatorUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                },
                {
                    "LastModifierUserId",
                    new FieldLookupConfig
                    {
                        EntityType = "Abp.Authorization.Users.User",
                        CompositeProperties = new[] { "Name", "Surname" },
                        DefaultValue = "(Unknown User)"
                    }
                }
            },
            JsonFields = new Dictionary<string, string>
            {
                { "DisruptionJson", "Disruption scenarios and impact data" },
                { "CommunicationJson", "Communication plan structure" }
            },
            RelatedTables = new Dictionary<string, RelatedTableConfig>
            {
                {
                    "Exercises",
                    new RelatedTableConfig
                    {
                        TableName = "BCExercises",
                        ForeignKeyName = "BCPlanId",
                        ActivityType = "ExerciseCompleted",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Exercise: ' + ISNULL(ExerciseTitle, 'Completed') as Description
                            FROM BCExercises
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Dependencies",
                    new RelatedTableConfig
                    {
                        TableName = "BCDependencies",
                        ForeignKeyName = "BCPlanId",
                        ActivityType = "DependencyAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Dependency: ' + ISNULL(DependencyName, 'Added') as Description
                            FROM BCDependencies
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                },
                {
                    "Resources",
                    new RelatedTableConfig
                    {
                        TableName = "BCResources",
                        ForeignKeyName = "BCPlanId",
                        ActivityType = "ResourceAdded",
                        QueryTemplate = @"
                            SELECT
                                Id,
                                CreationTime,
                                CreatorUserId,
                                'Resource: ' + ISNULL(ResourceName, 'Added') as Description
                            FROM BCResources
                            WHERE {1} = {0}
                            ORDER BY CreationTime DESC"
                    }
                }
            }
        };

        #endregion

        #region Helper Methods

        /// <summary>
        /// Get configuration by Module ID
        /// </summary>
        public static ActivityHistoryConfig GetByModuleId(int moduleId)
        {
            return moduleId switch
            {
                1 => ManagementReview,
                2 => Objective,
                3 => KeyResult,
                4 => Project,
                5 => Checklist,
                6 => DocumentManagement,
                7 => IncidentManagement,
                8 => InternalAuditPlan,
                9 => RiskManagement,
                10 => TaskManagement,
                11 => ParentRisk,
                12 => CorrectiveActions,
                13 => ManagementOfChange,
                14 => FormBuilder,
                15 => BCPlan,
                _ => throw new ArgumentException($"Unknown module ID: {moduleId}")
            };
        }

        /// <summary>
        /// Get configuration by entity type name
        /// </summary>
        public static ActivityHistoryConfig GetByEntityTypeName(string entityTypeName)
        {
            return entityTypeName switch
            {
                "ManagementReview" => ManagementReview,
                "Objective" => Objective,
                "KeyResult" => KeyResult,
                "Project" => Project,
                "ChecklistMaster" => Checklist,
                "ProjectFile" => DocumentManagement,
                "Incident" => IncidentManagement,
                "InternalAuditPlan" => InternalAuditPlan,
                "RiskHazard" => RiskManagement,
                "Todolist" => TaskManagement,
                "Risk" => ParentRisk,
                "CorrectiveAction" => CorrectiveActions,
                "ManagementOfChange" => ManagementOfChange,
                "FormBuilder" => FormBuilder,
                "BCPlan" => BCPlan,
                _ => throw new ArgumentException($"Unknown entity type: {entityTypeName}")
            };
        }

        /// <summary>
        /// Get all configured modules
        /// </summary>
        public static List<ActivityHistoryConfig> GetAllConfigurations()
        {
            return new List<ActivityHistoryConfig>
            {
                ManagementReview,      // 1
                Objective,             // 2
                KeyResult,             // 3
                Project,               // 4
                Checklist,             // 5
                DocumentManagement,    // 6
                IncidentManagement,    // 7
                InternalAuditPlan,     // 8
                RiskManagement,        // 9
                TaskManagement,        // 10
                ParentRisk,            // 11
                CorrectiveActions,     // 12
                ManagementOfChange,    // 13
                FormBuilder,           // 14
                BCPlan                 // 15
            };
        }

        #endregion
    }
}
