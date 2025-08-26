//using Abp.BackgroundJobs;
//using Abp.Dependency;
//using Abp.Domain.Repositories;
//using Abp.Domain.Uow;
//using Abp.ObjectMapping;
//using Abp.Runtime.Session;
//using Abp.Threading.BackgroundWorkers;
//using Abp.Threading.Timers;
//using Abp.Timing;
//using GRC.Authorization.Users;
//using GRC.Authorization.Users.Dto;
//using GRC.Authorization.Users.Importing;
//using GRC.InternalAudit;
//using GRC.InternalAudit.Dtos;
//using GRC.MRM;
//using GRC.MRM.Dtos;
//using GRC.WorkManagement;
//using Microsoft.EntityFrameworkCore;
//using NPOI.SS.Formula.Functions;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GRC.BackgroundJob
//{
//    public class AuditDueDate : PeriodicBackgroundWorkerBase, ITransientDependency
//    {
//        private readonly IRepository<Todolist> _todolistRepository;
//        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
//        private readonly IRepository<ProjectFile> _projectFileRepository;
//        protected readonly IBackgroundJobManager BackgroundJobManager;
//        private readonly IObjectMapper ObjectMapper;
//        private readonly IRepository<User, long> _lookup_userRepository;
//        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
//        public AuditDueDate(IObjectMapper objectMapper,IBackgroundJobManager backgroundJobManager,AbpTimer timer, IRepository<Todolist> todolistRepository, IRepository<ProjectFile> projectFileRepository, IRepository<TodoAssignee> todoAssigneeRepository, IRepository<User, long> lookup_userRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository)
//            : base(timer)
//        {
//            _todolistRepository = todolistRepository;
//            _projectFileRepository = projectFileRepository;
//            _todoAssigneeRepository = todoAssigneeRepository;
//            BackgroundJobManager = backgroundJobManager;
//            _lookup_userRepository = lookup_userRepository;
//            ObjectMapper = objectMapper;
//            _internalAuditScheduleRepository = internalAuditScheduleRepository;
//           // Timer.Period = 86400000; //5000 for 5 seconds (good for tests, but normally will be more)
//            Timer.Period = 360000;
           
//        }

//        [UnitOfWork]
//        protected override async void DoWork()
//        {
//            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
//            {
//                var today = DateTime.Now.Date;
//                var tomorrow = today.AddDays(1);
//                var now = DateTime.Now;

//                var dueAudits = _internalAuditScheduleRepository.GetAll()
//                    .Where(u => u.Date.Date <= tomorrow && u.Status != 6) // include overdue + tomorrow
//                    .Include(u => u.InternalAuditPlans)
//                    .ToList();

//                // Collect unique userIds
//                var creatorUserIds = dueAudits.Select(d => d.CreatorUserId).Distinct().ToList();
//                var users = _lookup_userRepository.GetAllList(u => creatorUserIds.Contains(u.Id))
//                              .ToDictionary(u => u.Id, u => u);

//                foreach (var audit in dueAudits)
//                {
//                    var daysSinceDue =  (int)(now.Date - audit.Date.Date).TotalDays;
                    
//                    bool shouldNotify = (daysSinceDue >= 7 && daysSinceDue % 7 == 0) ||   // every 7 days overdue
//                                        (daysSinceDue >= 3 && daysSinceDue % 3 == 0) ||   // every 3 days overdue
//                                        (audit.Date.Date == tomorrow);                    // 1 day before due

//                    if (!shouldNotify) continue;

//                    if (users.TryGetValue((long)audit.CreatorUserId, out var user))
//                    {
//                        BackgroundJobManager.Enqueue<OverDueAuditNotificationJob, OverDueAuditNotificationJobArgs>(
//                            new OverDueAuditNotificationJobArgs
//                            {
//                                TenantId = null,
//                                InternalAuditSchedule = ObjectMapper.Map<InternalAuditScheduleDto>(audit),
//                                UserId = user.Id,
//                                SenderId = audit.CreatorUserId,
//                                NotificationType = 5,
//                                Tommorow = audit.Date.Date == tomorrow ? "Yes" : "No"
//                            });
//                    }
//                }

//                //var duedateAudit = _internalAuditScheduleRepository.GetAll().Where(u => u.Date.Date < DateTime.Now.Date && u.Status != 6).Include(u=>u.InternalAuditPlans);
//                //var tomorrow = DateTime.Now.AddDays(1).Date;
//                //var tomorrow1 = DateTime.Now.AddDays(-1).Date;
//                //foreach (var status in duedateAudit)
//                //{
//                //    var now = DateTime.Now;
//                //    var daysSinceDue = (int)(now.Date - status.Date.Date).TotalDays;
//                //   // const int maxNotifications = 4; // Stop after 4 notifications
//                //    if (daysSinceDue >= 7 && (daysSinceDue % 7 == 0))
//                //    {
//                //        foreach (var user in _lookup_userRepository.GetAllList(u => u.Id == status.CreatorUserId))
//                //        {
//                //            BackgroundJobManager.Enqueue<OverDueAuditNotificationJob, OverDueAuditNotificationJobArgs>(
//                //                new OverDueAuditNotificationJobArgs
//                //                {
//                //                    TenantId = null,
//                //                    InternalAuditSchedule = ObjectMapper.Map<InternalAuditScheduleDto>(status),
//                //                    UserId = user.Id,
//                //                    SenderId = status.CreatorUserId,
//                //                    NotificationType = 5,
//                //                    Tommorow = "No",
//                //                });
//                //        }
//                //    }
//                //    if (daysSinceDue >= 3 && (daysSinceDue % 3 == 0))
//                //    {
//                //        foreach (var user in _lookup_userRepository.GetAllList(u => u.Id == status.CreatorUserId))
//                //        {
//                //            BackgroundJobManager.Enqueue<OverDueAuditNotificationJob, OverDueAuditNotificationJobArgs>(
//                //                new OverDueAuditNotificationJobArgs
//                //                {
//                //                    TenantId = null,
//                //                    InternalAuditSchedule = ObjectMapper.Map<InternalAuditScheduleDto>(status),
//                //                    UserId = user.Id,
//                //                    SenderId = status.CreatorUserId,
//                //                    NotificationType = 5,
//                //                    Tommorow = "No",
//                //                });
//                //        }
//                //    }
//                //    var isDueTomorrow =  status.Date.Date == tomorrow;
//                //    if (isDueTomorrow)
//                //    {
//                //        foreach (var user in _lookup_userRepository.GetAllList(u => u.Id == status.CreatorUserId))
//                //        {
//                //            BackgroundJobManager.Enqueue<OverDueAuditNotificationJob, OverDueAuditNotificationJobArgs>(
//                //                new OverDueAuditNotificationJobArgs
//                //                {
//                //                    TenantId = null,
//                //                    InternalAuditSchedule = ObjectMapper.Map<InternalAuditScheduleDto>(status),
//                //                    UserId = user.Id,
//                //                    SenderId = status.CreatorUserId,
//                //                    NotificationType = 5,
//                //                    Tommorow = "No",
//                //                });
//                //        }
//                //    }

//                //}

//                var DocStatus = _projectFileRepository.GetAllList(u => u.RetentionDate < DateTime.Now);

//                foreach (var status in DocStatus)
//                {
//                    status.ResolutionStatus = 5;

//                    Logger.Info(status + " task status is Obselete.");

//                }
//                CurrentUnitOfWork.SaveChanges();
//            }
//        }
//    }
//}

