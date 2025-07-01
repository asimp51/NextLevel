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
            // Timer.Period = 3600000; //5000 for 5 seconds (good for tests, but normally will be more)
            Timer.Period = 300000;
           
        }

        [UnitOfWork]
        protected override async void DoWork()
        {
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {

                 var TaskStatus = _todolistRepository.GetAll().Where(u => u.DueDate < DateTime.Now && u.Status !=4).Include(u=>u.TodoAssignees);

                //var query = from task in _todolistRepository.GetAll()
                //            where task != null && task.DueDate != null && task.DueDate < DateTime.Now && task.Status != 4
                //            let allAssignees = (from ass in _todoAssigneeRepository.GetAll()
                //                                where ass.TodolistId == task.Id
                //                                select new TodoAssigneeDto
                //                                {
                //                                    Id = ass.Id,
                //                                    TodolistId = ass.TodolistId,
                //                                    UserId = ass.UserId
                //                                }).ToList()
                //            select new CreateOrEditTodolistDto1
                //            {
                //                TaskId = task.Id,
                //                Title = task.Title,
                //                DueDate = task.DueDate,
                //                Status = task.Status,
                //                Description = task.Description,
                //                Priority = task.Priority,
                //                AssignedTo = task.AssignedTo,
                //                Type = task.Type,
                //                Category = task.Category,
                //                IsCompleted = task.IsCompleted,
                //                Completiondate = task.Completiondate,
                //                ModuleId = task.ModuleId,
                //                MasterRecordId = task.MasterRecordId,
                //                Weightage = task.Weightage,
                //                WeightagePercentage = task.WeightagePercentage,
                //                Favorite = task.Favorite,
                //                IsArchieve = task.IsArchieve,
                //                ParentId = task.ParentId,

                //                // Populate UserIds from all related assignees
                //                UserIds = allAssignees.Select(a => a.UserId ?? 0).ToList(),

                //                // Populate the assignee DTO list
                //                TodoAssignees = allAssignees
                //            };


                //var TaskStatus = await query.ToListAsync();


                foreach (var status in TaskStatus)
                {
                    status.Status = 5;
                    //  BackgroundJobManager.Enqueue<TaskNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                    //{
                    //    TenantId = null,
                    //    Task = ObjectMapper.Map<CreateOrEditTodolistDto>(status),
                    //    HostEmail = "noreply@mynextlevel.online"
                    //});
                    var now = DateTime.Now;
                    var daysSinceDue = (now - status.DueDate.Value).TotalDays;

                    // Check if it's time to notify (every 2 days)
                    if (daysSinceDue >= 2 && (daysSinceDue % 2 == 0 ))
                    {


                        foreach (var user in status.TodoAssignees)
                        {
                            BackgroundJobManager.Enqueue<OverDueTaskNotificationJob, OverDueTaskNotificationJobArgs>(
                                new OverDueTaskNotificationJobArgs
                                {
                                    TenantId = null,
                                    Task = ObjectMapper.Map<CreateOrEditTodolistDto1>(status),
                                    UserId = user.UserId ?? 0
                                });

                            Logger.Info($"Sent overdue notification for Task {status.Id} to User {user.UserId}.");
                        }

                        
                    }
                    Logger.Info(status + " task status is overdue.");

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

