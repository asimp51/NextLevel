using Abp.Application.Services.Dto;

namespace GRC.HSE.Operations.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}