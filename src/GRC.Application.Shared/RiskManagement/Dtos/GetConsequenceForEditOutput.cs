using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetConsequenceForEditOutput
    {
		public CreateOrEditConsequenceDto Consequence { get; set; }


    }
}