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

namespace GRC.BackgroundJob
{
    public class OverdueTaskStatus : PeriodicBackgroundWorkerBase, ITransientDependency
    {
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IObjectMapper ObjectMapper;
        private readonly IRepository<User, long> _lookup_userRepository;
        public OverdueTaskStatus(IObjectMapper objectMapper,IBackgroundJobManager backgroundJobManager,AbpTimer timer, IRepository<Todolist> todolistRepository, IRepository<ProjectFile> projectFileRepository, IRepository<TodoAssignee> todoAssigneeRepository, IRepository<User, long> lookup_userRepository)
            : base(timer)
        {
            _todolistRepository = todolistRepository;
            _projectFileRepository = projectFileRepository;
            _todoAssigneeRepository = todoAssigneeRepository;
            BackgroundJobManager = backgroundJobManager;
            _lookup_userRepository = lookup_userRepository;
            ObjectMapper = objectMapper;
            Timer.Period = 86400000; //5000 for 5 seconds (good for tests, but normally will be more)
        //    Timer.Period = 300000;
           
        }

        [UnitOfWork]
        protected override async void DoWork()
        {
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                // Get tasks that are either:
                // 1. Due tomorrow (for advance notification)
                // 2. Overdue but not yet notified (Status != 4 and Status != 5)
                //var TaskStatus = _todolistRepository.GetAll()
                //    .Where(u => (u.DueDate < DateTime.Now && u.Status != 4 && u.Status != 5) ||
                //                (u.DueDate.HasValue && u.DueDate.Value.Date == DateTime.Now.AddDays(1).Date
                //                && u.Status != 4))
                //    .Include(u => u.TodoAssignees);

                var TaskStatus =  _todolistRepository.GetAllIncluding(u => u.TodoAssignees)
               .Where(u => (u.DueDate < DateTime.Now && u.Status != 4 && u.Status != 5) ||
                      (u.DueDate.HasValue && u.DueDate.Value.Date == DateTime.Now.AddDays(1).Date && u.Status != 4))
               .ToList();

                foreach (var status in TaskStatus)
                {
                    var isDueTomorrow = status.DueDate.HasValue &&
                                      status.DueDate.Value.Date == DateTime.Now.AddDays(1).Date;

                    if (isDueTomorrow)
                    {
                        // Send "due tomorrow" notifications
                        await SendNotifications(status, "Yes");
                    }
                    else
                    {
                        var now = DateTime.Now;
                        var daysSinceDue = (int)(now - status.DueDate.Value).TotalDays;
                        const int maxNotifications = 4;

                        // Only send overdue notifications if:
                        // 1. Task is at least 7 days overdue
                        // 2. It's been exactly 7/14/21/28 days (weekly intervals)
                        // 3. Haven't exceeded max notifications
                        if (daysSinceDue >= 7 && (daysSinceDue % 7 == 0) && (daysSinceDue / 7) <= maxNotifications)
                        {
                            await SendNotifications(status, "No");

                        
                        }
                    }

                    // Update status to indicate notification was sent
                    status.Status = 5;
                    Logger.Info($"Task {status.Id} marked as notified.");
                }

                // Handle document retention
                var DocStatus = _projectFileRepository.GetAllList(u =>
                    u.RetentionDate < DateTime.Now && u.ResolutionStatus != 5);

                foreach (var status in DocStatus)
                {
                    status.ResolutionStatus = 5;
                    Logger.Info($"Document {status.Id} marked as obsolete.");
                }

                 CurrentUnitOfWork.SaveChanges();
            }
        }

        private async Task SendNotifications(Todolist status, string isTomorrow)
        {
            foreach (var user in status.TodoAssignees)
            {
                try
                {
                    await BackgroundJobManager.EnqueueAsync<OverDueTaskNotificationJob, OverDueTaskNotificationJobArgs>(
                        new OverDueTaskNotificationJobArgs
                        {
                            TenantId = null,
                            Task = ObjectMapper.Map<CreateOrEditTodolistDto1>(status),
                            UserId = user.UserId ?? 0,
                            SenderId = status.CreatorUserId,
                            NotificationType = 5,
                            Tommorow = isTomorrow
                        });

                    Logger.Info($"Notification queued for Task {status.Id}, User {user.UserId}, IsTomorrow: {isTomorrow}");
                }
                catch (Exception ex)
                {
                    Logger.Error($"Failed to queue notification for Task {status.Id}, User {user.UserId}: {ex.Message}");
                }
            }
        }
    }
}


