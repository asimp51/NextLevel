using Abp.Application.Services.Dto;
using System;

namespace GRC.CAR.Dtos
{
    public class GetAllRCAProposedsForExcelInput
    {
		public string Filter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string CorrectiveActionCustomerNameFilter { get; set; }

		 
    }
}