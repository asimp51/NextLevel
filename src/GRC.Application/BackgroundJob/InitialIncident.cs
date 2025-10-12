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
using GRC.Inspection.InitialIncidentNotification;
using GRC.Inspection.Dtos;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.WorkManagement;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GRC.Inspection;

namespace GRC.BackgroundJob
{
    public class InitialIncident : PeriodicBackgroundWorkerBase, ITransientDependency
    {
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
        private readonly IRepository<Incident> _incidentRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IObjectMapper ObjectMapper;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        public InitialIncident(IObjectMapper objectMapper,IBackgroundJobManager backgroundJobManager,AbpTimer timer, IRepository<Todolist> todolistRepository, IRepository<ProjectFile> projectFileRepository, IRepository<TodoAssignee> todoAssigneeRepository, IRepository<User, long> lookup_userRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<Incident> incidentRepository)
            : base(timer)
        {
            _todolistRepository = todolistRepository;
            _incidentRepository = incidentRepository;           
            _todoAssigneeRepository = todoAssigneeRepository;
            BackgroundJobManager = backgroundJobManager;
            _lookup_userRepository = lookup_userRepository;
            ObjectMapper = objectMapper;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
          //  Timer.Period = 86400000; //5000 for 5 seconds (good for tests, but normally will be more)
            Timer.Period = 300000;           
        }

        [UnitOfWork]
        protected override async void DoWork()
        {
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                var today = DateTime.Now.Date;
                var tomorrow = today.AddDays(1);
                var now = DateTime.Now;

                var incidentData = _incidentRepository.GetAll().Where(x=>x.IsSubmit==false).ToList();
                // Collect unique userIds
                var creatorUserIds = incidentData.Select(d => d.CreatorUserId).Distinct().ToList();
                var users = _lookup_userRepository.GetAllList(u => creatorUserIds.Contains(u.Id))
                              .ToDictionary(u => u.Id, u => u);

                foreach (var incident in incidentData)
                {
                    //var daysSinceDue =  (int)(now.Date - audit.Date.Date).TotalDays;
                    var initialDuedate = (int)(now.Date - incident.ReportedDate.Value.Date).TotalDays;
                    bool shouldNotify  = (initialDuedate >= 7 && initialDuedate % 7 == 0) ||   // every 7 days overdue
                                         (initialDuedate >= 3 && initialDuedate % 3 == 0) ||   // every 3 days overdue
                                         (incident.ReportedDate.Value.Date == tomorrow);       // 1 day before due

                    if (!shouldNotify) continue;

                    if (users.TryGetValue((long)incident.CreatorUserId, out var user))
                    {
                        BackgroundJobManager.Enqueue<Inspection.InitialIncidentNotification.InitialIncidentNotificationJob, InitiatedIncidentNotificationJobArgs>(
                            new InitiatedIncidentNotificationJobArgs
                            {
                                TenantId = null,
                                Incident = ObjectMapper.Map<IncidentDto>(incident),
                                UserId = user.Id,
                                SenderId = incident.CreatorUserId,
                                NotificationType = 9,
                                IncidentType = incident.IncidentCategoryId == 1 ? "Accident" : incident.IncidentCategoryId == 2 ? "Near Miss" : "Observation"
                            });
                    }
                }

                CurrentUnitOfWork.SaveChanges();
            }
        }
    }
}

