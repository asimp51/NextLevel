using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}