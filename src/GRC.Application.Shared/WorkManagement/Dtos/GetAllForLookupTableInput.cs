using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}