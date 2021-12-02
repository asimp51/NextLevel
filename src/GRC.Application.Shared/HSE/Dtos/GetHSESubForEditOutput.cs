using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Dtos
{
    public class GetHSESubForEditOutput
    {
		public CreateOrEditHSESubDto HSESub { get; set; }

		public string HSECategoryName { get; set;}


    }
}