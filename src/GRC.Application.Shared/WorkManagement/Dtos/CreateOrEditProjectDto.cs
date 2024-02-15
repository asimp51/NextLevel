
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.WorkManagement.Dtos
{
    public class CreateOrEditProjectDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		public string Description { get; set; }

        public long? AssignedTo { get; set; }

        public int? AccessType { get; set; }
        public int? SerialNo { get; set; }
        public int? Status { get; set; }
        public int? Priority { get; set; }
        public List<long> UserIds { get; set; }

        public int? Type { get; set; }

		public string Icon { get; set; }

		public int? ParentId { get; set; }

		public string Color { get; set; }

		public string[] WorkingDays { get; set; }

		public DateTime? Startdate { get; set; }
		public long[] AssigneesId { get; set; }


		public DateTime? Enddate { get; set; }

        public string StartdateS { get; set; }

        public string EnddateS { get; set; }

        public DateTime BaselineStartDate { get; set; }
        public DateTime BaselineEndDate { get; set; }
        public decimal? Duration { get; set; }
        public int Progress { get; set; }
        public bool IsManual { get; set; }
        public int Work { get; set; }
        public string Predecessor { get; set; }
        public List<GanttData> SubTasks { get; set; }
        public long[] ResourceId { get; set; }
        public List<ResourceModel> Resources { get; set; }
        public string Notes { get; set; }
        public string TaskType { get; set; }
        public List<GanttIndicators> Indicators { get; set; }
        public List<GanttSegment> Segments { get; set; }
        public virtual List<ProjectAssigneeDto> ProjectAssignees { get; set; }
        public virtual List<ProjectDependencyDto> ProjectDependencies { get; set; }
        public virtual List<ProjectFileDto> ProjectFiles { get; set; }
        public virtual List<ProjectTagDto> ProjectTags { get; set; }
    }


    public class CreateOrEditProjectGanttDto : EntityDto<int?>
    {

        public string Name { get; set; }

        public long? OrganizationUnitId { get; set; }


        public int? SerialNo { get; set; }



        public int? ParentId { get; set; }



        public DateTime? Startdate { get; set; }


        public DateTime? Enddate { get; set; }

        public string StartdateS { get; set; }

        public string EnddateS { get; set; }

        public DateTime BaselineStartDate { get; set; }
        public DateTime BaselineEndDate { get; set; }
        public decimal? Duration { get; set; }
        public int Progress { get; set; }
        public bool IsManual { get; set; }
        public int Work { get; set; }
        public string Predecessor { get; set; }
        public List<GanttData> SubTasks { get; set; }
        public long[] ResourceId { get; set; }
        public List<ResourceModel> Resources { get; set; }
        public string TaskType { get; set; }
        public List<GanttIndicators> Indicators { get; set; }
        public List<GanttSegment> Segments { get; set; }
        public virtual List<ProjectAssigneeDto> ProjectAssignees { get; set; }
        public virtual List<ProjectDependencyDto> ProjectDependencies { get; set; }
        public virtual List<ProjectFileDto> ProjectFiles { get; set; }
        public virtual List<ProjectTagDto> ProjectTags { get; set; }
    }

}