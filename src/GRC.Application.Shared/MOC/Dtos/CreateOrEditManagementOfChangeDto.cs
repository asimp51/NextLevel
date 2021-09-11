
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MOC.Dtos
{
    public class CreateOrEditManagementOfChangeDto : EntityDto<int?>
    {

		public int? ChangeType { get; set; }
		
		
		public int? ChangeSource { get; set; }
		
		
		public string OtherChange { get; set; }
		
		
		public string OtherSource { get; set; }
		
		
		public string Description { get; set; }
		
		
		public int? IsRisk { get; set; }
		
		
		public int? ModuleId { get; set; }
		
		
		public string ModuleName { get; set; }
		
		
		public int? RecordId { get; set; }
		
		
		public int? IsApproved { get; set; }
		
		
		public string Signature { get; set; }
		
		
		public int? IsImplemented { get; set; }
		
		
		public DateTime? ImplementationDate { get; set; }
		
		
		public string ImplementeeSignature { get; set; }
		
		
		 public long? OrganizationUnitId { get; set; }
		 
		 		 public long? AssignedToId { get; set; }
		 
		 		 public long? ImplementedById { get; set; }
		 
		 
    }
}