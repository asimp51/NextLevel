
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentAssaultDto : EntityDto<int?>
    {

		 public long? UserId { get; set; }
		 
		 		 public long? OrganizationUnitId { get; set; }
		 
		 		 public int? IncidentId { get; set; }
		 
		 
    }
}