using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Auditing;
using Abp.Authorization;
using Abp.Configuration.Startup;
using Abp.Domain.Repositories;
using Abp.EntityHistory;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using GRC.Auditing.Dto;
using GRC.Auditing.Exporting;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Dto;
using GRC.EntityHistory;
using EntityHistoryHelper = GRC.EntityHistory.EntityHistoryHelper;
using Abp.Collections.Extensions;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;
using System;
using System.Diagnostics;

namespace GRC.Auditing
{
    [DisableAuditing]
    [AbpAuthorize(AppPermissions.Pages_Administration_AuditLogs)]
    public class AuditLogAppService : GRCAppServiceBase, IAuditLogAppService
    {
        private readonly IRepository<AuditLog, long> _auditLogRepository;
        private readonly IRepository<EntityChange, long> _entityChangeRepository;
        private readonly IRepository<EntityChangeSet, long> _entityChangeSetRepository;
        private readonly IRepository<EntityPropertyChange, long> _entityPropertyChangeRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IAuditLogListExcelExporter _auditLogListExcelExporter;
        private readonly INamespaceStripper _namespaceStripper;
        private readonly IAbpStartupConfiguration _abpStartupConfiguration;
        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public AuditLogAppService(
            IRepository<AuditLog, long> auditLogRepository,
            IRepository<User, long> userRepository,
            IAuditLogListExcelExporter auditLogListExcelExporter,
            INamespaceStripper namespaceStripper,
            IRepository<EntityChange, long> entityChangeRepository,
            IRepository<EntityChangeSet, long> entityChangeSetRepository,
            IRepository<EntityPropertyChange, long> entityPropertyChangeRepository,
            IAbpStartupConfiguration abpStartupConfiguration,
            IStoreProcedureRepository storeProcedureRepository)
        {
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
            _auditLogListExcelExporter = auditLogListExcelExporter;
            _namespaceStripper = namespaceStripper;
            _entityChangeRepository = entityChangeRepository;
            _entityChangeSetRepository = entityChangeSetRepository;
            _entityPropertyChangeRepository = entityPropertyChangeRepository;
            _abpStartupConfiguration = abpStartupConfiguration;
            _storeProcedureRepository = storeProcedureRepository;
        }

        #region audit logs

        public async Task<PagedResultDto<AuditLogListDto>> GetAuditLogs(GetAuditLogsInput input)
        {
            // Set default max page size to prevent excessive data retrieval
            input.MaxResultCount = Math.Min(input.MaxResultCount, 1000);

            var stopwatch = Stopwatch.StartNew();

            // Use separate count query for better performance
            var countQuery = CreateAuditLogAndUsersQuery(input, false);
            var resultCount = await countQuery.CountAsync();

            Logger.Info($"Audit log count query took: {stopwatch.ElapsedMilliseconds}ms for {resultCount} records");

            if (resultCount == 0)
            {
                return new PagedResultDto<AuditLogListDto>(0, new List<AuditLogListDto>());
            }

            // Apply pagination before joining for better performance
            var query = CreateAuditLogAndUsersQuery(input, true);

            stopwatch.Restart();
            var results = await query.ToListAsync();
            Logger.Info($"Audit log data query took: {stopwatch.ElapsedMilliseconds}ms for {results.Count} records");

            var auditLogListDtos = ConvertToAuditLogListDtos(results);

            return new PagedResultDto<AuditLogListDto>(resultCount, auditLogListDtos);
        }

        public async Task<FileDto> GetAuditLogsToExcel(GetAuditLogsInput input)
        {
            // Limit export size for performance
            input.MaxResultCount = 10000;

            var query = CreateAuditLogAndUsersQuery(input, true)
                .AsNoTracking()
                .OrderByDescending(al => al.AuditLog.ExecutionTime);

            var auditLogs = await query.ToListAsync();
            var auditLogListDtos = ConvertToAuditLogListDtos(auditLogs);

            return _auditLogListExcelExporter.ExportToFile(auditLogListDtos);
        }

        private List<AuditLogListDto> ConvertToAuditLogListDtos(List<AuditLogAndUser> results)
        {
            return results.Select(
                result =>
                {
                    var auditLogListDto = ObjectMapper.Map<AuditLogListDto>(result.AuditLog);
                    auditLogListDto.UserName = result.User?.UserName;
                    auditLogListDto.ServiceName = _namespaceStripper.StripNameSpace(auditLogListDto.ServiceName);
                    return auditLogListDto;
                }).ToList();
        }

        private IQueryable<AuditLogAndUser> CreateAuditLogAndUsersQuery(GetAuditLogsInput input, bool includeOrderingAndPaging = true)
        {
            // Start with indexed date filter first for better performance
            var auditLogQuery = _auditLogRepository.GetAll()
                .Where(al => al.ExecutionTime >= input.StartDate && al.ExecutionTime <= input.EndDate)
                .AsQueryable();

            // Apply filters on AuditLog first (more efficient)
            if (!string.IsNullOrWhiteSpace(input.ServiceName))
            {
                auditLogQuery = auditLogQuery.Where(al => al.ServiceName.Contains(input.ServiceName));
            }

            if (!string.IsNullOrWhiteSpace(input.MethodName))
            {
                auditLogQuery = auditLogQuery.Where(al => al.MethodName.Contains(input.MethodName));
            }

            if (!string.IsNullOrWhiteSpace(input.BrowserInfo))
            {
                auditLogQuery = auditLogQuery.Where(al => al.BrowserInfo.Contains(input.BrowserInfo));
            }

            if (input.MinExecutionDuration.HasValue && input.MinExecutionDuration > 0)
            {
                auditLogQuery = auditLogQuery.Where(al => al.ExecutionDuration >= input.MinExecutionDuration.Value);
            }

            if (input.MaxExecutionDuration.HasValue && input.MaxExecutionDuration < int.MaxValue)
            {
                auditLogQuery = auditLogQuery.Where(al => al.ExecutionDuration <= input.MaxExecutionDuration.Value);
            }

            if (input.HasException == true)
            {
                auditLogQuery = auditLogQuery.Where(al => !string.IsNullOrEmpty(al.Exception));
            }
            else if (input.HasException == false)
            {
                auditLogQuery = auditLogQuery.Where(al => string.IsNullOrEmpty(al.Exception));
            }

            // Apply pagination at the audit log level before join for better performance
            if (includeOrderingAndPaging)
            {
                auditLogQuery = auditLogQuery.OrderBy(input.Sorting);

                // Get only the IDs we need first
                var pagedAuditLogIds = auditLogQuery
                    .Select(al => al.Id)
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                // Then get full data with join
                var query = from auditLog in _auditLogRepository.GetAll()
                            where pagedAuditLogIds.Contains(auditLog.Id)
                            join user in _userRepository.GetAll() on auditLog.UserId equals user.Id into userJoin
                            from joinedUser in userJoin.DefaultIfEmpty()
                            select new AuditLogAndUser { AuditLog = auditLog, User = joinedUser };

                // Apply user name filter after join if needed
                if (!string.IsNullOrWhiteSpace(input.UserName))
                {
                    query = query.Where(item => item.User != null && item.User.UserName.Contains(input.UserName));
                }

                return query.OrderBy(input.Sorting);
            }
            else
            {
                // For count query, we need to join to apply user name filter
                var query = from auditLog in auditLogQuery
                            join user in _userRepository.GetAll() on auditLog.UserId equals user.Id into userJoin
                            from joinedUser in userJoin.DefaultIfEmpty()
                            select new AuditLogAndUser { AuditLog = auditLog, User = joinedUser };

                if (!string.IsNullOrWhiteSpace(input.UserName))
                {
                    query = query.Where(item => item.User != null && item.User.UserName.Contains(input.UserName));
                }

                return query;
            }
        }

        #endregion

        #region entity changes 
        public List<NameValueDto> GetEntityHistoryObjectTypes()
        {
            var entityHistoryObjectTypes = new List<NameValueDto>();
            var enabledEntities = (_abpStartupConfiguration.GetCustomConfig()
                .FirstOrDefault(x => x.Key == EntityHistoryHelper.EntityHistoryConfigurationName)
                .Value as EntityHistoryUiSetting)?.EnabledEntities ?? new List<string>();

            if (AbpSession.TenantId == null)
            {
                enabledEntities = EntityHistoryHelper.HostSideTrackedTypes.Select(t => t.FullName).Intersect(enabledEntities).ToList();
            }
            else
            {
                enabledEntities = EntityHistoryHelper.TenantSideTrackedTypes.Select(t => t.FullName).Intersect(enabledEntities).ToList();
            }

            foreach (var enabledEntity in enabledEntities)
            {
                entityHistoryObjectTypes.Add(new NameValueDto(L(enabledEntity), enabledEntity));
            }

            return entityHistoryObjectTypes;
        }

        public async Task<PagedResultDto<EntityChangeListDto>> GetEntityChanges(GetEntityChangeInput input)
        {
            input.MaxResultCount = Math.Min(input.MaxResultCount, 1000);

            var stopwatch = Stopwatch.StartNew();

            // Use optimized count query
            var countQuery = CreateEntityChangesAndUsersQuery(input, false);
            var resultCount = await countQuery.CountAsync();

            Logger.Info($"Entity changes count query took: {stopwatch.ElapsedMilliseconds}ms for {resultCount} records");

            if (resultCount == 0)
            {
                return new PagedResultDto<EntityChangeListDto>(0, new List<EntityChangeListDto>());
            }

            var query = CreateEntityChangesAndUsersQuery(input, true);

            stopwatch.Restart();
            var results = await query.ToListAsync();
            Logger.Info($"Entity changes data query took: {stopwatch.ElapsedMilliseconds}ms for {results.Count} records");

            var entityChangeListDtos = ConvertToEntityChangeListDtos(results);

            return new PagedResultDto<EntityChangeListDto>(resultCount, entityChangeListDtos);
        }

        public async Task<PagedResultDto<EntityChangeListDto>> GetEntityTypeChanges(GetEntityTypeChangeInput input)
        {
            input.MaxResultCount = Math.Min(input.MaxResultCount, 1000);

            // Fix for: https://github.com/aspnetzero/aspnet-zero-core/issues/2101
            var entityId = "\"" + input.EntityId + "\"";

            // Optimize by filtering early and using exists
            var query = from entityChange in _entityChangeRepository.GetAll()
                        where entityChange.EntityTypeFullName == input.EntityTypeFullName &&
                              (entityChange.EntityId == input.EntityId || entityChange.EntityId == entityId)
                        join entityChangeSet in _entityChangeSetRepository.GetAll()
                            on entityChange.EntityChangeSetId equals entityChangeSet.Id
                        join user in _userRepository.GetAll()
                            on entityChangeSet.UserId equals user.Id
                        select new EntityChangeAndUser
                        {
                            EntityChange = entityChange,
                            User = user
                        };

            var resultCount = await query.CountAsync();

            if (resultCount == 0)
            {
                return new PagedResultDto<EntityChangeListDto>(0, new List<EntityChangeListDto>());
            }

            var results = await query
                .OrderBy(input.Sorting)
                .PageBy(input)
                .ToListAsync();

            var entityChangeListDtos = ConvertToEntityChangeListDtos(results);

            return new PagedResultDto<EntityChangeListDto>(resultCount, entityChangeListDtos);
        }

        public async Task<FileDto> GetEntityChangesToExcel(GetEntityChangeInput input)
        {
            // Limit export size
            input.MaxResultCount = 10000;

            var entityChanges = await CreateEntityChangesAndUsersQuery(input, true)
                .AsNoTracking()
                .OrderByDescending(ec => ec.EntityChange.EntityChangeSetId)
                .ThenByDescending(ec => ec.EntityChange.ChangeTime)
                .ToListAsync();

            var entityChangeListDtos = ConvertToEntityChangeListDtos(entityChanges);

            return _auditLogListExcelExporter.ExportToFile(entityChangeListDtos);
        }

        public async Task<List<EntityPropertyChangeDto>> GetEntityPropertyChanges(long entityChangeId)
        {
            // Use query directly instead of GetAllListAsync for large datasets
            var entityPropertyChanges = await _entityPropertyChangeRepository.GetAll()
                .Where(epc => epc.EntityChangeId == entityChangeId)
                .ToListAsync();

            return ObjectMapper.Map<List<EntityPropertyChangeDto>>(entityPropertyChanges);
        }

        public async Task<object> GetAllEntityTypeChanges(string EntityId, string EntityTypeFullName)
        {
            // Use stored procedure for better performance with large datasets
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new  SqlParameter("@EntityId", EntityId),
                new  SqlParameter("@EntityName", EntityTypeFullName)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("GetObjectiveAuditLog", parameters);
            return data.ToList();
        }

        private List<EntityChangeListDto> ConvertToEntityChangeListDtos(List<EntityChangeAndUser> results)
        {
            return results.Select(
                result =>
                {
                    var entityChangeListDto = ObjectMapper.Map<EntityChangeListDto>(result.EntityChange);
                    entityChangeListDto.UserName = result.User?.UserName;
                    return entityChangeListDto;
                }).ToList();
        }

        private IQueryable<EntityChangeAndUser> CreateEntityChangesAndUsersQuery(GetEntityChangeInput input, bool includeOrderingAndPaging = true)
        {
            // Start with indexed date filter first
            var entityChangeQuery = _entityChangeRepository.GetAll()
                .Where(ec => ec.ChangeTime >= input.StartDate && ec.ChangeTime <= input.EndDate)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(input.EntityTypeFullName))
            {
                entityChangeQuery = entityChangeQuery.Where(ec => ec.EntityTypeFullName.Contains(input.EntityTypeFullName));
            }

            if (includeOrderingAndPaging)
            {
                // Get paginated IDs first
                var pagedEntityChangeIds = entityChangeQuery
                    .OrderBy(input.Sorting)
                    .Select(ec => ec.Id)
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                // Then join
                var query = from entityChange in _entityChangeRepository.GetAll()
                            where pagedEntityChangeIds.Contains(entityChange.Id)
                            join entityChangeSet in _entityChangeSetRepository.GetAll()
                                on entityChange.EntityChangeSetId equals entityChangeSet.Id
                            join user in _userRepository.GetAll()
                                on entityChangeSet.UserId equals user.Id
                            select new EntityChangeAndUser
                            {
                                EntityChange = entityChange,
                                User = user
                            };

                // Apply user name filter
                if (!string.IsNullOrWhiteSpace(input.UserName))
                {
                    query = query.Where(item => item.User.UserName.Contains(input.UserName));
                }

                return query.OrderBy(input.Sorting);
            }
            else
            {
                // For count query
                var query = from entityChange in entityChangeQuery
                            join entityChangeSet in _entityChangeSetRepository.GetAll()
                                on entityChange.EntityChangeSetId equals entityChangeSet.Id
                            join user in _userRepository.GetAll()
                                on entityChangeSet.UserId equals user.Id
                            select new EntityChangeAndUser
                            {
                                EntityChange = entityChange,
                                User = user
                            };

                if (!string.IsNullOrWhiteSpace(input.UserName))
                {
                    query = query.Where(item => item.User.UserName.Contains(input.UserName));
                }

                return query;
            }
        }
        #endregion
    }
}