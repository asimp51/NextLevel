using Abp.Application.Services.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class DocumentManagementUserLookupTableDto
    {
		public long Id { get; set; }

		public string DisplayName { get; set; }
        public int? Status { get; set; }

    }
}