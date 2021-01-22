using Abp.Application.Services.Dto;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}