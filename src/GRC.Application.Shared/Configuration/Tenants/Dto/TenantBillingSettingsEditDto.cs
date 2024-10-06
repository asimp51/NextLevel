using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GRC.Configuration.Tenants.Dto
{
    public class TenantBillingSettingsEditDto
    {
        public string LegalName { get; set; }
        public string Address { get; set; }
        public string TaxVatNo { get; set; }

        public int? FinancialYearMonth { get; set; }
        public int? StartDayOfWeek { get; set; }

        public List<SelectListItem> Months { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "January" },
        new SelectListItem { Value = "2", Text = "February" },
        new SelectListItem { Value = "3", Text = "March" },
        new SelectListItem { Value = "4", Text = "April" },
        new SelectListItem { Value = "5", Text = "May" },
        new SelectListItem { Value = "6", Text = "June" },
        new SelectListItem { Value = "7", Text = "July" },
        new SelectListItem { Value = "8", Text = "August" },
        new SelectListItem { Value = "9", Text = "September" },
        new SelectListItem { Value = "10", Text = "October" },
         new SelectListItem { Value = "11", Text = "November" },
        new SelectListItem { Value = "12", Text = "December" },

    };
        public List<SelectListItem> WeekDays { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Monday" },
        new SelectListItem { Value = "6", Text = "Saturday" },
        new SelectListItem { Value = "7", Text = "Sunday" },

    };

        public List<SelectListItem> FileStorageCategory { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Azure" },
        new SelectListItem { Value = "2", Text = "AWS" },

    };
    }
}