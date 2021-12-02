using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Dtos
{
    public class GetHSEMainForEditOutput
    {
		public CreateOrEditHSEMainDto HSEMain { get; set; }

		public string HSESiteSiteName { get; set;}


    }
}