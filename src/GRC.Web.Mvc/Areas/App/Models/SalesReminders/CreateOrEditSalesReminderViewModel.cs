using GRC.SalesVisitManager.Dtos;

namespace GRC.Web.Areas.App.Models.SalesReminders
{
    public class CreateOrEditSalesReminderModalViewModel
    {
        public CreateOrEditSalesReminderDto SalesReminder { get; set; }

        public string SalesCompanyName { get; set; }

        public new bool IsEditMode { get; set; }
    }
}
