
using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class ConsequenceDto : EntityDto
    {
		public string Name { get; set; }

		public string Description { get; set; }
        public virtual decimal? Min { get; set; }

        public virtual decimal? Max { get; set; }
        public virtual int? Currency { get; set; }

        public virtual string CurrencyName { get; set; }
        public virtual decimal? Capital { get; set; }
        public virtual decimal? Impact { get; set; }

        public string id { get; set; }

        public string Value { get; set; }
        public string Color { get; set; }

        public string Title { get; set; }


    }
}