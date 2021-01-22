using Abp.Application.Services.Dto;

namespace GRC.FSMS.Master.Planning.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}