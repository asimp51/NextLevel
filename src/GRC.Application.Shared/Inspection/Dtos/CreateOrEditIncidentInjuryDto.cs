
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentInjuryDto : EntityDto<int?>
    {

		public string EmployeeName { get; set; }


        public int? IsInternal { get; set; }



        public string Organizationname { get; set; }
		
		
		public string Description { get; set; }
		
		
		 public long? UserId { get; set; }

        public int? Sex { get; set; }

        public int? Age { get; set; }
        public long? OrganizationUnitId { get; set; }
        public string NameAddressOfHospital { get; set; }
        public string NameAddressOfPhysician { get; set; }
        public int? LTDesignationId { get; set; }
        public int? BodyPartId { get; set; }
		 
		 		 public int? InjuryNatureId { get; set; }
		 
		 		 public int? IncidentTreatmentId { get; set; }
		 
		 		 public int? InjuryClassificationId { get; set; }
		 
		 		 public int? IncidentId { get; set; }
        public virtual string InjuryNatureData { get; set; }

        public virtual string IncidentTreatmentData { get; set; }

        public virtual string BodyPartData { get; set; }
        public virtual string BodyPartName { get; set; }

        public List<CreateOrEditIncidentInjuryDto> IncidentInjuries { get; set; }

    }
}