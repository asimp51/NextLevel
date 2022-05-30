using Abp.Application.Services.Dto;

namespace GRC.Analytics.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}