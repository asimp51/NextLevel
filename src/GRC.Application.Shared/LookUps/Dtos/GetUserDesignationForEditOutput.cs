using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class GetUserDesignationForEditOutput
    {
		public CreateOrEditUserDesignationDto UserDesignation { get; set; }

		public string LTDesignationDesignationTitle { get; set;}

		public string UserName { get; set;}


    }
}