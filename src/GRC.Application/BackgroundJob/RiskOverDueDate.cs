using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.ObjectMapping;
using Abp.Runtime.Session;
using Abp.Threading.BackgroundWorkers;
using Abp.Threading.Timers;
using Abp.Timing;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.WorkManagement;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC.BackgroundJob
{
    public class RiskOverDueDate : PeriodicBackgroundWorkerBase, ITransientDependency
    {
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IObjectMapper ObjectMapper;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<Risk> _riskRepository;
        public RiskOverDueDate(IObjectMapper objectMapper, IBackgroundJobManager backgroundJobManager, AbpTimer timer, IRepository<Todolist> todolistRepository, IRepository<ProjectFile> projectFileRepository, IRepository<TodoAssignee> todoAssigneeRepository, IRepository<User, long> lookup_userRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<Risk> riskRepository)
            : base(timer)
        {
            _todolistRepository = todolistRepository;
            _projectFileRepository = projectFileRepository;
            _todoAssigneeRepository = todoAssigneeRepository;
            BackgroundJobManager = backgroundJobManager;
            _lookup_userRepository = lookup_userRepository;
            ObjectMapper = objectMapper;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _riskRepository = riskRepository;
            Timer.Period = 86400000; //5000 for 5 seconds (good for tests, but normally will be more)
          //  Timer.Period = 300000;

        }

        [UnitOfWork]
        protected override async void DoWork()
        {

            
            using (var uow = UnitOfWorkManager.Begin())
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                var today = DateTime.Now.Date;
                var dueUntilTomorrow = today.AddDays(8);

                // Preload due risks
                var dueRisks =  _riskRepository.GetAll()
                    .Where(r => r.NextRiskDate <= dueUntilTomorrow)
                    .Include(r => r.RiskActivities)
                    .ToList();

                // Collect all RiskTeam user IDs
                var allRiskTeamIds = dueRisks
                    .Where(r => !string.IsNullOrEmpty(r.RiskTeam))
                    .SelectMany(r => r.RiskTeam.Split(',')
                        .Where(id => !string.IsNullOrWhiteSpace(id))
                        .Select(id => Convert.ToInt64(id)))
                    .Distinct()
                    .ToList();

                // Preload all users once
                var allRiskTeamMembers = await _lookup_userRepository.GetAll()
                    .Where(u => allRiskTeamIds.Contains(u.Id))
                    .ToListAsync();

                // Days to check (7, 3, 1)
                var reminderDays = new[] { 7, 3, 1 };

                foreach (var days in reminderDays)
                {
                    var targetDate = today.AddDays(days).Date;

                    var risks = dueRisks
                        .Where(r => r.NextRiskDate.HasValue &&
                                    r.NextRiskDate.Value.Date == targetDate)
                        .ToList();
                    
                    foreach (var risk in risks)
                    {
                        var teamIds = risk.RiskTeam.Split(',')
                            .Where(id => !string.IsNullOrWhiteSpace(id))
                            .Select(id => Convert.ToInt64(id))
                            .ToList();

                        if (!teamIds.Any())
                            continue;

                        var riskTeamMembers = allRiskTeamMembers
                            .Where(u => teamIds.Contains(u.Id))
                            .ToList();

                        foreach (var member in riskTeamMembers)
                        {
                            await BackgroundJobManager.EnqueueAsync<OverDueRiskNotificationJob, OverDueRiskNotificationJobArgs>(
                                new OverDueRiskNotificationJobArgs
                                {
                                    TenantId = null,
                                    Risk = ObjectMapper.Map<RiskDto>(risk),
                                    UserId = member.Id,
                                    SenderId = risk.CreatorUserId,
                                    NotificationType = 7,
                                    RiskType = risk.RiskType == 1 ? "Project Risk" :
                                               risk.RiskType == 2 ? "Departmental Risk" :
                                               risk.RiskType == 3 ? "Enterprise Risk" : " ",
                                    DaysBeforeDue = days
                                });
                        }
                    }
                }

                // Update documents that are obsolete
                var obsoleteDocs = await _projectFileRepository
                    .GetAllListAsync(p => p.RetentionDate < DateTime.Now);

                foreach (var doc in obsoleteDocs)
                {
                    doc.ResolutionStatus = 5;
                    Logger.Info($"Document {doc.Id} marked as Obsolete.");
                }

                await uow.CompleteAsync();
            }
        }

    }
}



