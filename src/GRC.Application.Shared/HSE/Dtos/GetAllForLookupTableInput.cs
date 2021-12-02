using Abp.Application.Services.Dto;

namespace GRC.HSE.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}