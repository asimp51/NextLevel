
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditUserDesignationDto : EntityDto<int?>
    {

		 public int? DesignationId { get; set; }
		 
		 		 public long? UserId { get; set; }
		 
		 
    }
}