
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditBodyPartDto : EntityDto<int?>
    {

		public string BodyName { get; set; }
		
		

    }
}