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
           // Timer.Period = 300000;
           
        }

        [UnitOfWork]
        protected override async void DoWork()
        {
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {

                var TaskStatus = _todolistRepository.GetAll().Where(u => u.DueDate < DateTime.Now && u.Status !=4).Include(u=>u.TodoAssignees);
                var tomorrow = DateTime.Now.AddDays(1).Date;
              //  var tasksDueTomorrow = _todolistRepository.GetAll().Where(u => u.DueDate.HasValue && u.DueDate.Value.Date == tomorrow && u.Status != 4).Include(u => u.TodoAssignees);
                foreach (var status in TaskStatus)
                {
                    var isDueTomorrow = status.DueDate.HasValue && status.DueDate.Value.Date == tomorrow;
                    if (isDueTomorrow)
                    {
                        foreach (var user in status.TodoAssignees)
                        {
                            BackgroundJobManager.Enqueue<OverDueTaskNotificationJob, OverDueTaskNotificationJobArgs>(
                                new OverDueTaskNotificationJobArgs
                                {
                                    TenantId = null,
                                    Task = ObjectMapper.Map<CreateOrEditTodolistDto1>(status),
                                    UserId = user.UserId ?? 0,
                                    SenderId = status.CreatorUserId,
                                    NotificationType = 5,
                                    Tommorow = "Yes",
                                });

                        }
                    }
                    else
                    {
                        status.Status = 5;
                        //  BackgroundJobManager.Enqueue<TaskNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                        //{
                        //    TenantId = null,
                        //    Task = ObjectMapper.Map<CreateOrEditTodolistDto>(status),
                        //    HostEmail = "noreply@mynextlevel.online"
                        //});
                        var now = DateTime.Now;
                        var daysSinceDue = (int)(now - status.DueDate.Value).TotalDays;

                        const int maxNotifications = 4; // Stop after 4 notifications
                        // Check if it's time to notify (every 7 days)
                        if (daysSinceDue >= 7 && (daysSinceDue % 7 == 0) && (daysSinceDue / 7) <= maxNotifications)
                        {

                            foreach (var user in status.TodoAssignees)
                            {
                                BackgroundJobManager.Enqueue<OverDueTaskNotificationJob, OverDueTaskNotificationJobArgs>(
                                    new OverDueTaskNotificationJobArgs
                                    {
                                        TenantId = null,
                                        Task = ObjectMapper.Map<CreateOrEditTodolistDto1>(status),
                                        UserId = user.UserId ?? 0,
                                        SenderId = status.CreatorUserId,
                                        NotificationType = 5,
                                        Tommorow = "No",
                                    });

                                Logger.Info($"Sent overdue notification for Task {status.Id} to User {user.UserId}.");
                            }


                        }
                        Logger.Info(status + " task status is overdue.");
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

