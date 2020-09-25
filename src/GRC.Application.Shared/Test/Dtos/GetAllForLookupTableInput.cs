using Abp.Application.Services.Dto;

namespace GRC.Test.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}