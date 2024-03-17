using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.ObjectMapping;
using Abp.Runtime.Session;
using Abp.Threading.BackgroundWorkers;
using Abp.Threading.Timers;
using Abp.Timing;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.WorkManagement;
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
        private readonly IRepository<ProjectFile> _projectFileRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IObjectMapper ObjectMapper;

        public OverdueTaskStatus(IObjectMapper objectMapper,IBackgroundJobManager backgroundJobManager,AbpTimer timer, IRepository<Todolist> todolistRepository, IRepository<ProjectFile> projectFileRepository)
            : base(timer)
        {
            _todolistRepository = todolistRepository;
            _projectFileRepository = projectFileRepository;
            BackgroundJobManager = backgroundJobManager;
            ObjectMapper = objectMapper;
            Timer.Period = 3600000; //5000 for 5 seconds (good for tests, but normally will be more)
        }

        [UnitOfWork]
        protected override void DoWork()
        {
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {

                var TaskStatus = _todolistRepository.GetAllList(u => u.DueDate < DateTime.Now && u.Status !=4);

                foreach (var status in TaskStatus)
                {
                    status.Status = 5;
                    // BackgroundJobManager.Enqueue<TaskNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                    //{
                    //    TenantId = null,
                    //    Task = ObjectMapper.Map<CreateOrEditTodolistDto>(status),
                    //    HostEmail = "noreply@mynextlevel.online"
                    //});
                    Logger.Info(status + " task status is overdue.");

                }
                var DocStatus = _projectFileRepository.GetAllList(u => u.DueDate < DateTime.Now || u.RetentionDate < DateTime.Now);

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

