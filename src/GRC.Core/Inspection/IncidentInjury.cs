using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.LookUps;
using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentInjuries")]
    public class IncidentInjury : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string EmployeeName { get; set; }
		
		
		
		public virtual string Organizationname { get; set; }
		
		public virtual string Description { get; set; }

        public virtual int? IsInternal { get; set; }

        public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }
		
		public virtual int? LTDesignationId { get; set; }
		
        [ForeignKey("LTDesignationId")]
		public LTDesignation LTDesignationFk { get; set; }
		
		public virtual int? BodyPartId { get; set; }
		
        [ForeignKey("BodyPartId")]
		public BodyPart BodyPartFk { get; set; }
		
		public virtual int? InjuryNatureId { get; set; }
		
        [ForeignKey("InjuryNatureId")]
		public InjuryNature InjuryNatureFk { get; set; }
		
		public virtual int? IncidentTreatmentId { get; set; }
		
        [ForeignKey("IncidentTreatmentId")]
		public IncidentTreatment IncidentTreatmentFk { get; set; }
		
		public virtual int? InjuryClassificationId { get; set; }
		
        [ForeignKey("InjuryClassificationId")]
		public InjuryClassification InjuryClassificationFk { get; set; }

        public virtual string InjuryNatureData { get; set; }

        public virtual string IncidentTreatmentData { get; set; }

        public virtual string BodyPartData { get; set; }
        public virtual string BodyPartName { get; set; }

        public virtual string PersonalId { get; set; }

        public int? Sex { get; set; }
     
        public string NameAddressOfHospital { get; set; }
        public string NameAddressOfPhysician { get; set; }


        public int? Age { get; set; }
        public virtual int? IncidentId { get; set; }
		
        [ForeignKey("IncidentId")]
		public Incident IncidentFk { get; set; }

        public virtual string Department { get; set; }
        public virtual int? LengthOfEmployment { get; set; }
        public virtual int? OccupationTime { get; set; }
        public virtual int? EmploymentCategory { get; set; }



    }
}