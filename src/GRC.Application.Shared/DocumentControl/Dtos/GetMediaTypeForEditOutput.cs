using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class GetMediaTypeForEditOutput
    {
		public CreateOrEditMediaTypeDto MediaType { get; set; }


    }
}