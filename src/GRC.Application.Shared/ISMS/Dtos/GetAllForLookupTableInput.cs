using Abp.Application.Services.Dto;

namespace GRC.ISMS.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}