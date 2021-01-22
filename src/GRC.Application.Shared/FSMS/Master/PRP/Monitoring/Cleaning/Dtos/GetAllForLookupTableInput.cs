using Abp.Application.Services.Dto;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}