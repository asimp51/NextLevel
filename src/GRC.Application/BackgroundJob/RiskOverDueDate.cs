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
        public RiskOverDueDate(IObjectMapper objectMapper,IBackgroundJobManager backgroundJobManager,AbpTimer timer, IRepository<Todolist> todolistRepository, IRepository<ProjectFile> projectFileRepository, IRepository<TodoAssignee> todoAssigneeRepository, IRepository<User, long> lookup_userRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<Risk> riskRepository)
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
           // Timer.Period = 300000;
           
        }

        [UnitOfWork]
        protected override async void DoWork()
        {
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                var duedateAudit = _internalAuditScheduleRepository.GetAll().Where(u => u.Date < DateTime.Now && u.Status != 6).Include(u=>u.InternalAuditPlans);
                var sevenDays = DateTime.Now.AddDays(-7).Date;
                var threeDays = DateTime.Now.AddDays(-3).Date;
                var oneDays = DateTime.Now.AddDays(-1).Date;
                var isDueSevenDays = duedateAudit.Where(u => u.Date.Date == sevenDays).ToList();
                var isDueThreeDays = duedateAudit.Where(u => u.Date.Date == threeDays).ToList();
                var isDueOneDays = duedateAudit.Where(u => u.Date.Date == oneDays).ToList();
                foreach (var status in isDueSevenDays)
                {
                        foreach (var user in _lookup_userRepository.GetAllList(u => u.Id == status.CreatorUserId))
                        {
                            BackgroundJobManager.Enqueue<OverDueRiskNotificationJob, OverDueRiskNotificationJobArgs>(
                                new OverDueRiskNotificationJobArgs
                                {
                                    TenantId = null,
                                    InternalAuditSchedule = ObjectMapper.Map<InternalAuditScheduleDto>(status),
                                    UserId = user.Id,
                                    SenderId = status.CreatorUserId,
                                    NotificationType = 5,
                                    Tommorow = "No",
                                });
                        }
                }
                foreach (var status in isDueThreeDays)
                {
                    foreach (var user in _lookup_userRepository.GetAllList(u => u.Id == status.CreatorUserId))
                    {
                        BackgroundJobManager.Enqueue<OverDueRiskNotificationJob, OverDueRiskNotificationJobArgs>(
                            new OverDueRiskNotificationJobArgs
                            {
                                TenantId = null,
                                InternalAuditSchedule = ObjectMapper.Map<InternalAuditScheduleDto>(status),
                                UserId = user.Id,
                                SenderId = status.CreatorUserId,
                                NotificationType = 5,
                                Tommorow = "No",
                            });
                    }
                }
                foreach (var status in isDueOneDays)
                {
                    foreach (var user in _lookup_userRepository.GetAllList(u => u.Id == status.CreatorUserId))
                    {
                        BackgroundJobManager.Enqueue<OverDueRiskNotificationJob, OverDueRiskNotificationJobArgs>(
                            new OverDueRiskNotificationJobArgs
                            {
                                TenantId = null,
                                InternalAuditSchedule = ObjectMapper.Map<InternalAuditScheduleDto>(status),
                                UserId = user.Id,
                                SenderId = status.CreatorUserId,
                                NotificationType = 5,
                                Tommorow = "No",
                            });
                    }
                }


                var DocStatus = _projectFileRepository.GetAllList(u => u.RetentionDate < DateTime.Now);

                foreach (var status in DocStatus)
                {
                    status.ResolutionStatus = 5;

                    Logger.Info(status + " task status is Obselete.");

                }
                CurrentUnitOfWork.SaveChanges();
            }
        }
    }
}

