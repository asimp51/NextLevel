public class OverdueTaskStatus : PeriodicBackgroundWorkerBase, ITransientDependency
{
    // ... existing field declarations ...

    public OverdueTaskStatus(/* existing parameters */) : base(timer)
    {
        // ... existing initialization ...
        Timer.Period = 86400000; // 24 hours
    }

    [UnitOfWork]
    protected override async void DoWork()
    {
        using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
        {
            // Get tasks that are either:
            // 1. Due tomorrow (for advance notification)
            // 2. Overdue but not yet notified (Status != 4 and Status != 5)
            var TaskStatus = _todolistRepository.GetAll()
                .Where(u => (u.DueDate < DateTime.Now && u.Status != 4 && u.Status != 5) ||
                           (u.DueDate.HasValue && u.DueDate.Value.Date == DateTime.Now.AddDays(1).Date && u.Status != 4))
                .Include(u => u.TodoAssignees);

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

                        // Update status to indicate notification was sent
                        status.Status = 5;
                        Logger.Info($"Task {status.Id} marked as notified.");
                    }
                }
            }

            // Handle document retention
            var DocStatus = _projectFileRepository.GetAllList(u =>
                u.RetentionDate < DateTime.Now && u.ResolutionStatus != 5);

            foreach (var status in DocStatus)
            {
                status.ResolutionStatus = 5;
                Logger.Info($"Document {status.Id} marked as obsolete.");
            }

            await CurrentUnitOfWork.SaveChangesAsync();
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