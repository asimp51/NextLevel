using Abp.Application.Services.Dto;

namespace GRC.CAR.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}