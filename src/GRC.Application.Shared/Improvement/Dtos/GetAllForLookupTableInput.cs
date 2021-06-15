using Abp.Application.Services.Dto;

namespace GRC.Improvement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}