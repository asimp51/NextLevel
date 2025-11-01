using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Auditing;
using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.EntityHistory;
using Abp.Organizations;
using GRC.Authorization.Users;
using GRC.WorkManagement.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GRC.Common
{
    /// <summary>
    /// Generic Activity History Service for all GRC modules
    /// Provides unified activity tracking across 15 modules
    /// Supports: Entity Changes (ABP), Related Tables, Comments, Reminders
    /// </summary>
    public class ActivityHistoryService : ApplicationService, IActivityHistoryService
    {
        private readonly IRepository<EntityChange, long> _entityChangeRepository;
        private readonly IRepository<EntityPropertyChange, long> _entityPropertyChangeRepository;
        private readonly IRepository<EntityChangeSet, long> _entityChangeSetRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;

        public ActivityHistoryService(
            IRepository<EntityChange, long> entityChangeRepository,
            IRepository<EntityPropertyChange, long> entityPropertyChangeRepository,
            IRepository<EntityChangeSet, long> entityChangeSetRepository,
            IRepository<User, long> userRepository,
            IRepository<OrganizationUnit, long> organizationUnitRepository)
        {
            _entityChangeRepository = entityChangeRepository;
            _entityPropertyChangeRepository = entityPropertyChangeRepository;
            _entityChangeSetRepository = entityChangeSetRepository;
            _userRepository = userRepository;
            _organizationUnitRepository = organizationUnitRepository;
        }

        #region Public Methods

        /// <summary>
        /// Get activity history for a specific record by Module ID
        /// </summary>
        /// <param name="moduleId">Module ID from ChatModuleName enum (1-15)</param>
        /// <param name="recordId">Record ID in that module</param>
        /// <returns>List of activity history items</returns>
        public virtual async Task<List<ActivityHistoryDto>> GetActivityHistoryByModuleId(int moduleId, int recordId)
        {
            var config = ActivityHistoryConfigPresets.GetByModuleId(moduleId);
            return await GetActivityHistoryInternal(config, recordId);
        }

        /// <summary>
        /// Get activity history for a specific record by Entity Type Name
        /// </summary>
        /// <param name="entityTypeName">Entity type name (e.g., "ProjectFile", "RiskHazard")</param>
        /// <param name="recordId">Record ID</param>
        /// <returns>List of activity history items</returns>
        public virtual async Task<List<ActivityHistoryDto>> GetActivityHistoryByEntityType(string entityTypeName, int recordId)
        {
            var config = ActivityHistoryConfigPresets.GetByEntityTypeName(entityTypeName);
            return await GetActivityHistoryInternal(config, recordId);
        }

        #endregion

        #region Core Implementation

        /// <summary>
        /// Internal method to get activity history using configuration
        /// </summary>
        private async Task<List<ActivityHistoryDto>> GetActivityHistoryInternal(ActivityHistoryConfig config, int recordId)
        {
            var activities = new List<ActivityHistoryDto>();

            // 1. Get entity changes from ABP audit system
            var entityChanges = await GetEntityChangesAsync(config, recordId);
            activities.AddRange(entityChanges);

            // 2. Get related table activities (workflows, controls, etc.)
            var relatedActivities = await GetRelatedTableActivitiesAsync(config, recordId);
            activities.AddRange(relatedActivities);

            // 3. Get comments from ApplicationComments table
            var comments = await GetCommentsAsync(config.ModuleId, recordId);
            activities.AddRange(comments);

            // 4. Sort by activity date descending
            return activities.OrderByDescending(a => a.ActivityDate).ToList();
        }

        #endregion

        #region 1. Entity Changes (ABP Audit System)

        /// <summary>
        /// Get entity changes from ABP audit tables
        /// </summary>
        private async Task<List<ActivityHistoryDto>> GetEntityChangesAsync(ActivityHistoryConfig config, int recordId)
        {
            var activities = new List<ActivityHistoryDto>();

            // Query entity changes for this entity
            var entityChanges = await (
                from ec in _entityChangeRepository.GetAll()
                join ecs in _entityChangeSetRepository.GetAll() on ec.EntityChangeSetId equals ecs.Id
                where ec.EntityTypeFullName == config.EntityTypeFullName
                      && ec.EntityId == recordId.ToString()
                select new
                {
                    EntityChange = ec,
                    ChangeSet = ecs
                }
            ).ToListAsync();

            foreach (var item in entityChanges)
            {
                var entityChange = item.EntityChange;
                var changeSet = item.ChangeSet;

                // Determine activity type based on change type
                // ChangeType: 0=Created, 1=Updated, 2=Deleted
                string activityType;
                var changeType = (byte)entityChange.ChangeType;
                switch (changeType)
                {
                    case 0:
                        activityType = "Created";
                        break;
                    case 1:
                        activityType = "Updated";
                        break;
                    case 2:
                        activityType = "Deleted";
                        break;
                    default:
                        activityType = "Changed";
                        break;
                }

                // Get user who made the change
                var user = changeSet.UserId.HasValue
                    ? await _userRepository.FirstOrDefaultAsync(changeSet.UserId.Value)
                    : null;

                var userName = user != null
                    ? string.Format("{0} {1}", user.Name, user.Surname).Trim()
                    : "System";

                // Get property changes for updates
                string details = null;
                if (changeType == 1) // 1 = Updated
                {
                    details = await GetPropertyChangesDetailsAsync(entityChange.Id, config);
                }

                activities.Add(new ActivityHistoryDto
                {
                    ActivityType = activityType,
                    UserName = userName,
                    ActivityDate = changeSet.CreationTime,
                    UserId = changeSet.UserId,
                    Icon = GetIconForActivityType(activityType),
                    ColorClass = GetColorClassForActivityType(activityType),
                    Description = activityType,
                    Details = details
                });
            }

            return activities;
        }

        /// <summary>
        /// Get formatted property changes for an entity change
        /// </summary>
        private async Task<string> GetPropertyChangesDetailsAsync(long entityChangeId, ActivityHistoryConfig config)
        {
            // Get property changes
            var propertyChanges = await _entityPropertyChangeRepository.GetAll()
                .Where(pc => pc.EntityChangeId == entityChangeId)
                .ToListAsync();

            if (!propertyChanges.Any())
                return null;

            // Filter by whitelist
            var relevantChanges = propertyChanges
                .Where(pc => config.RelevantFields.Contains(pc.PropertyName))
                .ToList();

            if (!relevantChanges.Any())
                return null;

            // Format property changes with async lookups
            var formattedChanges = new List<string>();
            foreach (var pc in relevantChanges)
            {
                var propertyDisplayName = FormatPropertyName(pc.PropertyName);
                var originalValue = await FormatPropertyValueAsync(pc.PropertyName, pc.OriginalValue, config);
                var newValue = await FormatPropertyValueAsync(pc.PropertyName, pc.NewValue, config);
                formattedChanges.Add($"{propertyDisplayName}: {originalValue} → {newValue}");
            }

            return formattedChanges.Any()
                ? string.Join(", ", formattedChanges)
                : null;
        }

        #endregion

        #region 2. Related Table Activities

        /// <summary>
        /// Get activities from related tables (workflows, controls, etc.)
        /// </summary>
        private async Task<List<ActivityHistoryDto>> GetRelatedTableActivitiesAsync(ActivityHistoryConfig config, int recordId)
        {
            var activities = new List<ActivityHistoryDto>();

            if (config.RelatedTables == null || !config.RelatedTables.Any())
                return activities;

            foreach (var relatedTable in config.RelatedTables.Values)
            {
                try
                {
                    // Execute SQL query for this related table
                    var query = relatedTable.QueryTemplate
                        .Replace("{0}", recordId.ToString())
                        .Replace("{1}", relatedTable.ForeignKeyName);

                    // Note: This requires raw SQL execution which should be done via repository
                    // For now, this is a placeholder - implementation depends on your data access pattern
                    // You may need to inject specific repositories for each related table

                    // TODO: Implement based on your specific data access pattern
                    // Option 1: Use Dapper for raw SQL
                    // Option 2: Inject specific repositories
                    // Option 3: Use EF Core FromSqlRaw
                }
                catch (Exception ex)
                {
                    Logger.Error($"Error querying related table {relatedTable.TableName}", ex);
                }
            }

            return activities;
        }

        #endregion

        #region 3. Comments (ApplicationComments)

        /// <summary>
        /// Get comments from ApplicationComments table
        /// </summary>
        private async Task<List<ActivityHistoryDto>> GetCommentsAsync(int moduleId, int recordId)
        {
            var activities = new List<ActivityHistoryDto>();

            // Note: ApplicationComments should be injected as repository
            // This is a placeholder showing the query pattern

            // TODO: Inject IRepository<ApplicationComment> and query:
            // var comments = await _applicationCommentRepository.GetAll()
            //     .Where(c => c.ModuleId == moduleId && c.RecordId == recordId)
            //     .Include(c => c.CreatorUser)
            //     .OrderByDescending(c => c.CreationTime)
            //     .ToListAsync();

            // foreach (var comment in comments)
            // {
            //     activities.Add(new ActivityHistoryDto
            //     {
            //         ActivityType = "CommentAdded",
            //         UserName = $"{comment.CreatorUser.Name} {comment.CreatorUser.Surname}",
            //         CreationTime = comment.CreationTime,
            //         Details = comment.Comment
            //     });
            // }

            return activities;
        }

        #endregion

        #region Property Formatting

        /// <summary>
        /// Format property name for display (e.g., "DocumentCategoryId" → "Document Category")
        /// </summary>
        private string FormatPropertyName(string propertyName)
        {
            // Remove "Id" suffix for lookup fields
            if (propertyName.EndsWith("Id"))
            {
                propertyName = propertyName.Substring(0, propertyName.Length - 2);
            }

            // Add spaces before capital letters (PascalCase → Pascal Case)
            return Regex.Replace(propertyName, "([A-Z])", " $1").Trim();
        }

        /// <summary>
        /// Format property values for display in Activity History Details
        /// Converts IDs to names, formats status codes, handles async lookups
        /// </summary>
        private async Task<string> FormatPropertyValueAsync(string propertyName, string value, ActivityHistoryConfig config)
        {
            if (string.IsNullOrEmpty(value))
                return "(Empty)";

            // 1. Check for status mappings
            if (config.StatusMappings != null && config.StatusMappings.ContainsKey(propertyName))
            {
                var statusMap = config.StatusMappings[propertyName];
                if (statusMap.ContainsKey(value))
                {
                    return statusMap[value];
                }
            }

            // 2. Check for JSON fields
            if (config.JsonFields != null && config.JsonFields.ContainsKey(propertyName))
            {
                return FormatJsonField(propertyName, value, config);
            }

            // 3. Check for field lookups
            if (config.FieldLookups != null && config.FieldLookups.ContainsKey(propertyName))
            {
                return await LookupFieldValueAsync(propertyName, value, config);
            }

            // 4. Format dates
            if (propertyName.Contains("Date") || propertyName.Contains("Time"))
            {
                if (DateTime.TryParse(value, out var dateValue))
                {
                    return dateValue.ToString("MMM dd, yyyy HH:mm");
                }
            }

            // 5. Return original value
            return value;
        }

        #endregion

        #region Field Lookups

        /// <summary>
        /// Lookup field value by ID (e.g., DocumentCategoryId → Category Name)
        /// </summary>
        private async Task<string> LookupFieldValueAsync(string propertyName, string value, ActivityHistoryConfig config)
        {
            var lookupConfig = config.FieldLookups[propertyName];

            // Parse ID value
            if (!long.TryParse(value, out var id))
                return "(Invalid ID)";

            // Handle different entity types
            try
            {
                // User lookups (most common)
                if (lookupConfig.EntityType == "Abp.Authorization.Users.User")
                {
                    var user = await _userRepository.FirstOrDefaultAsync(id);
                    if (user == null)
                        return lookupConfig.DefaultValue ?? "(Unknown User)";

                    if (lookupConfig.CompositeProperties != null && lookupConfig.CompositeProperties.Length > 0)
                    {
                        // Composite: Name + Surname
                        return $"{user.Name} {user.Surname}".Trim();
                    }
                    return user.UserName;
                }

                // OrganizationUnit lookups
                if (lookupConfig.EntityType == "Abp.Organizations.OrganizationUnit")
                {
                    var orgUnit = await _organizationUnitRepository.FirstOrDefaultAsync(id);
                    return orgUnit?.DisplayName ?? (lookupConfig.DefaultValue ?? "(Unknown Department)");
                }

                // For other entity types, you would need to inject their repositories
                // This is a limitation of a generic service - it cannot know all entity types at compile time
                // Options:
                // 1. Use reflection (slower)
                // 2. Inject all possible repositories (not scalable)
                // 3. Use a factory pattern
                // 4. Keep simple lookups in generic service, complex ones in module-specific services

                return lookupConfig.DefaultValue ?? $"ID: {id}";
            }
            catch (Exception ex)
            {
                Logger.Error($"Error looking up {propertyName} with ID {id}", ex);
                return lookupConfig.DefaultValue ?? "(Lookup Failed)";
            }
        }

        #endregion

        #region JSON Field Formatting

        /// <summary>
        /// Format JSON field values for display
        /// </summary>
        private string FormatJsonField(string fieldName, string jsonValue, ActivityHistoryConfig config)
        {
            if (string.IsNullOrEmpty(jsonValue))
                return "(Empty)";

            try
            {
                // Try to parse JSON
                var parsed = JsonDocument.Parse(jsonValue);

                // Field-specific logic
                switch (fieldName)
                {
                    case "ELVData":
                        return ExtractELVSummary(parsed);

                    case "DisruptionJson":
                        return $"Disruption Scenarios: {CountArrayItems(parsed)}";

                    case "CommunicationJson":
                        return $"Communication Plan: {CountArrayItems(parsed)}";

                    case "JsonData":
                        return ExtractFormSummary(parsed);

                    case "ConfigJson":
                        return ExtractConfigSummary(parsed);

                    default:
                        // Generic: show structure summary
                        return $"JSON Data ({jsonValue.Length} chars)";
                }
            }
            catch
            {
                // Not valid JSON or parsing failed
                return jsonValue.Length > 100
                    ? jsonValue.Substring(0, 100) + "..."
                    : jsonValue;
            }
        }

        private string ExtractELVSummary(JsonDocument json)
        {
            try
            {
                var root = json.RootElement;
                // Try to extract CELV, IELV, RELV values
                // This depends on the actual structure of ELVData
                return "ELV Data (parsed)";
            }
            catch
            {
                return "ELV Data (available)";
            }
        }

        private int CountArrayItems(JsonDocument json)
        {
            try
            {
                var root = json.RootElement;
                if (root.ValueKind == JsonValueKind.Array)
                {
                    return root.GetArrayLength();
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private string ExtractFormSummary(JsonDocument json)
        {
            try
            {
                var root = json.RootElement;
                // Try to count fields/sections
                // This depends on form builder JSON structure
                return "Form Structure (parsed)";
            }
            catch
            {
                return "Form Structure (available)";
            }
        }

        private string ExtractConfigSummary(JsonDocument json)
        {
            try
            {
                var root = json.RootElement;
                // Try to extract chart/KPI counts
                return "Report Config (parsed)";
            }
            catch
            {
                return "Report Config (available)";
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Get FontAwesome icon for activity type
        /// </summary>
        private string GetIconForActivityType(string activityType)
        {
            switch (activityType)
            {
                case "Created":
                    return "fa-file-upload";
                case "Updated":
                    return "fa-edit";
                case "Deleted":
                    return "fa-trash";
                case "WorkflowAction":
                    return "fa-check-circle";
                case "CommentAdded":
                    return "fa-comment";
                case "ReminderCreated":
                    return "fa-bell";
                case "ControlAdded":
                    return "fa-shield-alt";
                case "CauseIdentified":
                    return "fa-exclamation-triangle";
                case "ConsequenceIdentified":
                    return "fa-exclamation-circle";
                case "MitigationAdded":
                    return "fa-tools";
                case "FindingAdded":
                    return "fa-search";
                case "AuditorAssigned":
                    return "fa-user-check";
                case "TaskAssigned":
                    return "fa-tasks";
                case "AgendaAdded":
                    return "fa-list";
                case "ParticipantAdded":
                    return "fa-user-plus";
                case "FormSubmitted":
                    return "fa-file-alt";
                case "ExerciseCompleted":
                    return "fa-check-square";
                default:
                    return "fa-sync";
            }
        }

        /// <summary>
        /// Get Bootstrap color class for activity type
        /// </summary>
        private string GetColorClassForActivityType(string activityType)
        {
            switch (activityType)
            {
                case "Created":
                    return "success";
                case "Updated":
                    return "info";
                case "Deleted":
                    return "danger";
                case "WorkflowAction":
                    return "primary";
                case "CommentAdded":
                    return "secondary";
                case "ReminderCreated":
                    return "warning";
                default:
                    return "info";
            }
        }

        #endregion
    }

    /// <summary>
    /// Interface for Activity History Service
    /// </summary>
    public interface IActivityHistoryService
    {
        Task<List<ActivityHistoryDto>> GetActivityHistoryByModuleId(int moduleId, int recordId);
        Task<List<ActivityHistoryDto>> GetActivityHistoryByEntityType(string entityTypeName, int recordId);
    }
}
