
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskMatrixDto : EntityDto<int?>
    {

		public string Name { get; set; }
		 public List<LegendKeyDto> LegendKeyList { get; set; }
		public List<LikelihoodDto> LikelihoodList { get; set; }
		public List<ConsequenceDto> ConsequencesList { get; set; }
        public int? Type { get; set; }


        public bool IsDefault { get; set; }

        public string JsonData { get; set; }


    }
}