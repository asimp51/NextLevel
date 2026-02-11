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
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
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
    public class ObjectiveTargetDate : PeriodicBackgroundWorkerBase, ITransientDependency
    {
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IObjectMapper ObjectMapper;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<Objective> _objectiveRepository;
        public ObjectiveTargetDate(IRepository<Objective> objectiveRepository, IObjectMapper objectMapper,IBackgroundJobManager backgroundJobManager,AbpTimer timer, IRepository<Todolist> todolistRepository, IRepository<ProjectFile> projectFileRepository, IRepository<TodoAssignee> todoAssigneeRepository, IRepository<User, long> lookup_userRepository)
            : base(timer)
        {
            _todolistRepository = todolistRepository;
            _projectFileRepository = projectFileRepository;
            _todoAssigneeRepository = todoAssigneeRepository;
            BackgroundJobManager = backgroundJobManager;
            _lookup_userRepository = lookup_userRepository;
            ObjectMapper = objectMapper;
            _objectiveRepository = objectiveRepository;
            Timer.Period = 86400000; //5000 for 5 seconds (good for tests, but normally will be more)
           // Timer.Period = 360000;
           
        }

        [UnitOfWork]
        protected override async void DoWork()
        {
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                var today = DateTime.Now.Date;
                var sevendays = today.AddDays(7);
                var now = DateTime.Now;

                var objectives = _objectiveRepository.GetAll()
                    .Where(u => u.ToDate.Value <= sevendays && u.Progress < 100  && u.ParentId == null).ToList();

                // Collect unique userIds
                var creatorUserIds = objectives.Select(d => d.CreatorUserId).Distinct().ToList();
                var users = _lookup_userRepository.GetAllList(u => creatorUserIds.Contains(u.Id))
                              .ToDictionary(u => u.Id, u => u);

                foreach (var obj in objectives)
                {
                    var daysSinceDue =  (int)(now.Date - obj.ToDate.Value).TotalDays;
                    
                    bool shouldNotify = (daysSinceDue >= 7 && daysSinceDue % 7 == 0) ||   // every 7 days overdue
                                        (obj.ToDate.Value == sevendays);                    // 1 day before due

                    if (!shouldNotify) continue;

                    if (users.TryGetValue((long)obj.CreatorUserId, out var user))
                    {
                        BackgroundJobManager.Enqueue<ObjectiveTargetDueDateNotificationJob, ObjectivetTargetDueDateNotificationJobArgs>(
                            new ObjectivetTargetDueDateNotificationJobArgs
                            {
                                TenantId = null,
                                Objectives = ObjectMapper.Map<GetObjectiveViewDto>(obj),
                                UserId = user.Id,
                                SenderId = obj.CreatorUserId,
                                NotificationType = 11,
                            });
                    }
                }

                CurrentUnitOfWork.SaveChanges();
            }
        }
    }
}

