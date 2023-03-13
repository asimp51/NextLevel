using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class DocumentManagementUserLookupTableDto
    {
		public long Id { get; set; }

		public string DisplayName { get; set; }
        public int? Status { get; set; }
        public DateTime? Date { get; set; }

    }
}