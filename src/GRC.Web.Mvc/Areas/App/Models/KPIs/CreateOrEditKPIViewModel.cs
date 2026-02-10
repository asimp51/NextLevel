using GRC.KPIManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.LookUps.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.KPIs
{
    public class CreateOrEditKPIModalViewModel
    {
        public CreateOrEditKPIDto KPI { get; set; }
        public CreateOrEditKPIDashboardFilterDto KPIDashboardFilter { get; set; }

        public string WidgetId { get; set; }
        public int? FilterType { get; set; }
        public string ChartTypes { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
		public IEnumerable<Employee> KPIlistUserList { get; set; }

		public IEnumerable<SelectListItem> KPIOrganizationUnitList { get; set; }
        public List<KPIOrganizationUnitLookupTableDto> KPICategoryList { get; set; }
        public List<KPIOrganizationUnitLookupTableDto> KPIList { get; set; }
		public int[] WorkingDays { get; set; }

		private static SelectListGroup Percent { get; } = new SelectListGroup() { Name = "Percent" };
		private static SelectListGroup Currency { get; } = new SelectListGroup() { Name = "Currency" };
		private static SelectListGroup Units { get; } = new SelectListGroup() { Name = "Units" };

		public List<SelectListItem> MetricList { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "%", Group = Percent },
		new SelectListItem { Value = "2", Text = "$", Group = Currency },
		new SelectListItem { Value = "3", Text = "€", Group = Currency },
		new SelectListItem { Value = "4", Text = "£", Group = Currency },
		new SelectListItem { Value = "5", Text = "¥", Group = Currency },
		new SelectListItem { Value = "6", Text = "USD", Group = Currency },
		new SelectListItem { Value = "7", Text = "EUR", Group = Currency},
		new SelectListItem { Value = "8", Text = "GBP", Group = Currency },
		new SelectListItem { Value = "9", Text = "dollars", Group = Currency },
		new SelectListItem { Value = "10", Text = "euros", Group = Currency },
		new SelectListItem { Value = "11", Text = "pounds", Group = Currency },
		new SelectListItem { Value = "12", Text = "answers", Group = Units },
		new SelectListItem { Value = "13", Text = "articles", Group = Units },
		new SelectListItem { Value = "14", Text = "clients", Group = Units },
		new SelectListItem { Value = "15", Text = "items", Group = Units },
		new SelectListItem { Value = "16", Text = "meetings#", Group = Units },
		new SelectListItem { Value = "17", Text = "NPS", Group = Units },
		new SelectListItem { Value = "18", Text = "people", Group = Units },
		new SelectListItem { Value = "19", Text = "persons", Group = Units },
		new SelectListItem { Value = "20", Text = "posts", Group = Units },
		new SelectListItem { Value = "21", Text = "projects", Group = Units },
		new SelectListItem { Value = "22", Text = "signups", Group = Units },
		new SelectListItem { Value = "23", Text = "trials", Group = Units },
		new SelectListItem { Value = "24", Text = "visitors", Group = Units },
		new SelectListItem { Value = "25", Text = "Other"},

	};

		public List<SelectListItem> FrequencyList { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Daily" },
		new SelectListItem { Value = "2", Text = "Weekly" },
		new SelectListItem { Value = "3", Text = "Monthly" },
		new SelectListItem { Value = "4", Text = "Quarterly" },
        new SelectListItem { Value = "5", Text = "Yearly" },


    };

        public List<SelectListItem> CalculatedByList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Frequency" },
        new SelectListItem { Value = "2", Text = "Total" },
      


    };

        public List<SelectListItem> PerspectiveList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Financial" },
        new SelectListItem { Value = "2", Text = "Customer" },
        new SelectListItem { Value = "3", Text = "Internal Processes" },
        new SelectListItem { Value = "4", Text = "Learning & Growth" },
		

    };
        public List<SelectListItem> ChartType { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "Widgets_KPI_ColumnStats", Text = "Column graph" },
        new SelectListItem { Value = "Widgets_KPI_LineStats", Text = "Line graph" },
        new SelectListItem { Value = "Widgets_KPI_AreaStats", Text = "Area graph" },
        new SelectListItem { Value = "Widgets_KPI_BarStats", Text = "Bar graph" },


    };
        public List<Days> Days { get; private set; } = new List<Days>
	{
		new Days { id =1 , name = "Monday" },
		new Days { id =2 , name = "Tuesday" },
		new Days { id =3 , name = "Wednesday" },
		new Days { id =4 , name = "Thursday" },
		new Days { id =5 , name = "Friday" },
		new Days { id = 6, name = "Saturday" },
		new Days { id = 0, name = "Sunday" },


	};

		public List<SelectListItem> DirectionList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Up" },
        new SelectListItem { Value = "2", Text = "Down" },
        new SelectListItem { Value = "3", Text = "None" },
    


    };

        public List<SelectListItem> AggregatedList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Sum Total" },
        new SelectListItem { Value = "2", Text = "Average" },



    };

        public List<SelectListItem> IsCalculatedTargetList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "No" },
        new SelectListItem { Value = "2", Text = "Yes" },



    };
        public bool IsEditMode => KPI.Id.HasValue;
        public bool HasEntries { get; set; }
	}
	public class Days
	{

		public string name { get; set; }


		public int id { get; set; }




	}

}