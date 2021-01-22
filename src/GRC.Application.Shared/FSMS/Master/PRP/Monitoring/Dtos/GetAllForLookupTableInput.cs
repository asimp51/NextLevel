using Abp.Application.Services.Dto;

namespace GRC.FSMS.Master.PRP.Monitoring.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}