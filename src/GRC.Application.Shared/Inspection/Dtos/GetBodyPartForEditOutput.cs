using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetBodyPartForEditOutput
    {
		public CreateOrEditBodyPartDto BodyPart { get; set; }


    }
}