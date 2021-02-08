
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentCollaborationDto : EntityDto<int?>
    {

		 public int? IncidentId { get; set; }
		 
		 		 public long UserId { get; set; }
		 
		 
    }
}