using Abp.Application.Services.Dto;

namespace GRC.CAR.Dtos
{
    public class CorrectiveActionUserLookupTableDto
    {
		public long Id { get; set; }

		public string DisplayName { get; set; }
        public int Count { get; set; }

        public string Optgrp { get; set; }
    }
}