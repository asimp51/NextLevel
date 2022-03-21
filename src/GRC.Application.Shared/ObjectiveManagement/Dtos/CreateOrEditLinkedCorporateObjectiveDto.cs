
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditLinkedCorporateObjectiveDto : EntityDto<int?>
    {

		 public int? ObjectiveId { get; set; }
		 
		 		 public int? CorporateObjectiveId { get; set; }
		 
		 
    }
}