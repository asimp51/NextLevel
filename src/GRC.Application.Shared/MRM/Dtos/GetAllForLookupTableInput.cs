using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}