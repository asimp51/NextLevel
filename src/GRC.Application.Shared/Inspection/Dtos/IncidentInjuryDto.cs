
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentInjuryDto : EntityDto
    {
		public string EmployeeName { get; set; }

		public int? Sex { get; set; }

		public int? Age { get; set; }

		public string Organizationname { get; set; }

		public string Description { get; set; }


		 public long? UserId { get; set; }

		 		 public long? OrganizationUnitId { get; set; }

		 		 public int? LTDesignationId { get; set; }

		 		 public int? BodyPartId { get; set; }

		 		 public int? InjuryNatureId { get; set; }

		 		 public int? IncidentTreatmentId { get; set; }

		 		 public int? InjuryClassificationId { get; set; }

		 		 public int? IncidentId { get; set; }
		public List<int?> injuryNature { get; set; }
		public List<int?> incidentTreatment { get; set; }

		public List<int?> injurypart { get; set; }
        public virtual int? IsInternal { get; set; }
        public string NameAddressOfHospital { get; set; }
        public string NameAddressOfPhysician { get; set; }
        public List<dynamic> IncidentUserList { get; set; }
		public List<IncidentUserLookupTableDto> IncidentUserReportList { get; set; }
        public virtual string InjuryNatureData { get; set; }
        public virtual string IncidentTreatmentData { get; set; }
        public virtual string BodyPartData { get; set; }

        //sdsd
        public string InjuryDesignation { get; set; }
        public string InjuryDepartment { get; set; }
        public virtual string InjuryNatureDataName { get; set; }

        public virtual string IncidentTreatmentDataName { get; set; }
        public string InjuryClassificationName { get; set; }
        public virtual string BodyPartDataName { get; set; }
        public int IncidentInjuryCount { get; set; }
        public int? IncidentInjuryBook1 { get; set; }
        public int? IncidentInjuryBook2 { get; set; }

    }
}