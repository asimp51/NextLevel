using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}