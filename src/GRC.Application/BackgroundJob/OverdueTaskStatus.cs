using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Threading.BackgroundWorkers;
using Abp.Threading.Timers;
using Abp.Timing;
using GRC.MRM;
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

        public OverdueTaskStatus(AbpTimer timer, IRepository<Todolist> todolistRepository)
            : base(timer)
        {
            _todolistRepository = todolistRepository;
            Timer.Period = 3600000; //5000 for 5 seconds (good for tests, but normally will be more)
        }

        [UnitOfWork]
        protected override void DoWork()
        {
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {

                var inactiveTiers = _todolistRepository.GetAllList(u =>u.DueDate < DateTime.Now);

                foreach (var inactiveTier in inactiveTiers)
                {
                    inactiveTier.Status = 5;
                    
                    Logger.Info(inactiveTier + " task status is overdue.");

                }

              
                CurrentUnitOfWork.SaveChanges();
            }
        }
    }
}

