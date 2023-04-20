
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentInjuryDto : EntityDto<int?>
    {

		public string EmployeeName { get; set; }


        public virtual int? IsInternal { get; set; }



        public string Organizationname { get; set; }
		
		
		public string Description { get; set; }
		
		
		 public long? UserId { get; set; }
		 
		 		 
		 
		 		 public int? BodyPartId { get; set; }
		 
		 		 public int? InjuryNatureId { get; set; }
		 
		 		 public int? IncidentTreatmentId { get; set; }
		 
		 		 public int? InjuryClassificationId { get; set; }
		 
		 		 public int? IncidentId { get; set; }
		 
		 
    }
}