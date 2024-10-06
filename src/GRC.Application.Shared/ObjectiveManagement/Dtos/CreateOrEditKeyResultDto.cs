
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditKeyResultDto : AuditedEntityDto<int?>
    {

		public string Title { get; set; }

		public List<dynamic> ObjectiveUserList { get; set; }

		public int? ResultType { get; set; }
		
		
		public string ResultTypeName { get; set; }
		
		
		public string StartValue { get; set; }
		
		
		public string TargetValue { get; set; }

		public virtual int? Status { get; set; }

		public virtual decimal? Progress { get; set; }

		public virtual DateTime? DueDate { get; set; }
		public long? UserId { get; set; }
				public string AssignedToName { get; set; }

		 
		 		 public int? ObjectiveId { get; set; }
		private static SelectListGroup Percent { get; } = new SelectListGroup() { Name = "Percent" };
		private static SelectListGroup Currency { get; } = new SelectListGroup() { Name = "Currency" };
		private static SelectListGroup Units { get; } = new SelectListGroup() { Name = "Units" };

		public List<SelectListItem> ResultTypeList { get; private set; } = new List<SelectListItem>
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

		public List<SelectListItem> TaskStatusList { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "New" },
		new SelectListItem { Value = "2", Text = "In Progress" },
		new SelectListItem { Value = "3", Text = "On Hold" },
		new SelectListItem { Value = "4", Text = "Completed" },


	};

		public List<SelectListItem> TaskPriorityList { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Low" },
		new SelectListItem { Value = "2", Text = "Medium" },
		new SelectListItem { Value = "3", Text = "High" },


	};

	}


    public class EditKeyResultDto : EntityDto<int?>
    {

        public string Title { get; set; }
        public bool IsEdit { get; set; }

        public List<dynamic> ObjectiveUserList { get; set; }

        public int? ResultType { get; set; }


        public string ResultTypeName { get; set; }


        public string StartValue { get; set; }


        public string TargetValue { get; set; }

        public virtual int? Status { get; set; }

        public virtual int? Progress { get; set; }

        public virtual DateTime? DueDate { get; set; }
        public long? UserId { get; set; }
        public string AssignedToName { get; set; }


        public int? ObjectiveId { get; set; }
        private static SelectListGroup Percent { get; } = new SelectListGroup() { Name = "Percent" };
        private static SelectListGroup Currency { get; } = new SelectListGroup() { Name = "Currency" };
        private static SelectListGroup Units { get; } = new SelectListGroup() { Name = "Units" };

        public List<SelectListItem> ResultTypeList { get; private set; } = new List<SelectListItem>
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

        public List<SelectListItem> TaskStatusList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "New" },
        new SelectListItem { Value = "2", Text = "In Progress" },
        new SelectListItem { Value = "3", Text = "On Hold" },
        new SelectListItem { Value = "4", Text = "Completed" },


    };

        public List<SelectListItem> TaskPriorityList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Low" },
        new SelectListItem { Value = "2", Text = "Medium" },
        new SelectListItem { Value = "3", Text = "High" },


    };

    }

}