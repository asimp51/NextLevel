using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.ObjectMapping;
using Abp.Runtime.Session;
using Abp.Threading.BackgroundWorkers;
using Abp.Threading.Timers;
using Abp.Timing;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.InternalAudit.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.MultiTenancy;
using GRC.MultiTenancy;
using GRC.MultiTenancy.Dto;
using GRC.MultiTenancy.Dto;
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
using static GRC.Authorization.Roles.StaticRoleNames;

namespace GRC.BackgroundJob
{
    public class TenentSubscriptionOverDueDate : PeriodicBackgroundWorkerBase, ITransientDependency
    {
        private readonly IRepository<Todolist> _todolistRepository;

        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IObjectMapper ObjectMapper;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<Risk> _riskRepository;
        private readonly IRepository<Tenant, int> _lookup_TenentRepository;
        private static readonly Dictionary<int, DateTime> SentFallbackReminders = new Dictionary<int, DateTime>();


        public TenentSubscriptionOverDueDate(IObjectMapper objectMapper, IBackgroundJobManager backgroundJobManager, AbpTimer timer, IRepository<Todolist> todolistRepository, IRepository<User, long> lookup_userRepository, IRepository<Tenant, int> lookup_TenentRepository, IRepository<Risk> riskRepository)
            : base(timer)
        {
            _todolistRepository = todolistRepository;
            BackgroundJobManager = backgroundJobManager;
            _lookup_userRepository = lookup_userRepository;
            ObjectMapper = objectMapper;
            _riskRepository = riskRepository;
            _lookup_TenentRepository = lookup_TenentRepository;
            //  _sentReminderLogRepository = sentReminderLogRepository;

          //  Timer.Period = 86400000; //5000 for 5 seconds (good for tests, but normally will be more)
            Timer.Period = 300000;

        }

        [UnitOfWork]
        protected override async void DoWork()
        {


            using (var uow = UnitOfWorkManager.Begin())
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                var today = DateTime.Now.Date;
                var dueUntil2month = today.AddDays(62);
                // Get Due subscription tenant 
                var expirysubscriptionTenants = _lookup_TenentRepository.GetAll()
                    .Where(t => t.SubscriptionEndDateUtc != null && t.SubscriptionEndDateUtc.Value.Date <= dueUntil2month)
                    .ToList();

                foreach (var tenant in expirysubscriptionTenants)
                {
                    if (!tenant.SubscriptionEndDateUtc.HasValue) continue;

                    var endDate = tenant.SubscriptionEndDateUtc.Value.Date;
                    var tanentDto1ds = ObjectMapper.Map<TenantDto1>(tenant);
                    string month = null;
                    string days = "";



                    if (endDate == today.AddMonths(2))
                    {
                        var remainingDays = Math.Abs((endDate - today).TotalDays);
                        month = remainingDays.ToString();
                    }
                    else if (endDate == today.AddMonths(1))
                    {
                        var remainingDays = Math.Abs((endDate - today).TotalDays);
                        month = remainingDays.ToString();
                    }
                    else if (endDate == today.AddDays(15))
                    {
                        var remainingDays = Math.Abs((endDate - today).TotalDays);
                        month = remainingDays.ToString();
                    }
                    //else if (endDate == today)
                    //{
                    //    month = "today";
                    //}

                    if (!string.IsNullOrEmpty(month))
                    {
                        // ✅ Send exact reminder (2m, 1m, 15d, today)
                        await EnqueueReminderAsync(tanentDto1ds, month);
                    }
             //       else
                //    {
                        // run fallback only if within 62 days and backgroundjob run every day but remainder send 1 time in 62 days not every days 
                        // ✅ If within 62 days but no exact match → send one fallback reminder
                        //var remainingDays = Math.Abs((endDate - today).TotalDays);
                        //days = remainingDays.ToString();
                        //const int maxNotifications = 1;
                       
                        //if (!SentFallbackReminders.ContainsKey(tenant.Id))
                        //{
                        //    await EnqueueReminderAsync(tanentDto1ds, $"{remainingDays} Days");
                        //    SentFallbackReminders[tenant.Id] = today;
                        //}
                        //else
                        //{
                        //    var lastSent = SentFallbackReminders[tenant.Id];
                        //    if ((today - lastSent).TotalDays >= 62)
                        //    {
                        //        // Window reset → send again
                        //        await EnqueueReminderAsync(tanentDto1ds, $"{remainingDays} Days");
                        //        SentFallbackReminders[tenant.Id] = today;
                        //    }
                        //}

                  //  }
                }
                await uow.CompleteAsync();
            }
        }
        private async Task EnqueueReminderAsync(TenantDto1 tenant, string expirydays)
        {
            var user = await _lookup_userRepository.FirstOrDefaultAsync(u => u.Id == tenant.CreatorUserId);
            if (user == null) return;

            await BackgroundJobManager.EnqueueAsync<DueTanentSubscriptionNotificationJob, OverDueTanentSubscriptionNotificationJobArgs>(
                new OverDueTanentSubscriptionNotificationJobArgs
                {
                    TenantId = tenant.Id,
                    UserId = user.Id,
                    SenderId = tenant.CreatorUserId,
                    NotificationType = 8,
                    Tenants = tenant,
                    Days = expirydays,
                });
        }

    }

}



