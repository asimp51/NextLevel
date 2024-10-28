
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentResponceDto : EntityDto<int?>
    {

		public int? Reportable { get; set; }

		public  int? FiveId { get; set; }

		public string ExternalOrganization { get; set; }
        public virtual string PriorIncidentDescription { get; set; }

        public virtual string IncidentDescription { get; set; }

        public string WhoNoified { get; set; }
		
		
		public DateTime? NotifiedDate { get; set; }
		
		
		public int? PriorIncident { get; set; }
		
		
		public int? IncidentCondition { get; set; }
		
		
		public int? IncidentRisk { get; set; }
		
		
		public int? DirectCause { get; set; }
		
		
		public int? RCA { get; set; }
		
		
		public string RCADescription { get; set; }
		
		
		public decimal? LWD { get; set; }
		
		
		public int? IncidentCostId { get; set; }
		
		
		public int? InvestigationRequired { get; set; }
		
		
		public DateTime? TargetDate { get; set; }
		
		
		public int? IncidentCalculatorId { get; set; }
		
		
		 public long? AssignedToId { get; set; }
		 
		 		 public int? IncidentId { get; set; }
		 
		 
    }
}