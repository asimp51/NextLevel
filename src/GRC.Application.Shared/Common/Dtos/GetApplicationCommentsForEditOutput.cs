using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class GetApplicationCommentsForEditOutput
    {
		public CreateOrEditApplicationCommentsDto ApplicationComments { get; set; }

		public string UserName { get; set;}

		public string UserName2 { get; set;}


    }
}