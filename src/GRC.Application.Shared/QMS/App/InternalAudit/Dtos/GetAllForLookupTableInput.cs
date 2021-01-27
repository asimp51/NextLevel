using Abp.Application.Services.Dto;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}