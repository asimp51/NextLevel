
using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class LikelihoodDto : EntityDto
    {
		public string Name { get; set; }

		public string Description { get; set; }

        public virtual decimal? Percentage { get; set; }

        public string id { get; set; }

        public string Value { get; set; }
        public string Color { get; set; }

        public string Title { get; set; }
    }
}