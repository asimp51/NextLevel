using Abp.Application.Services.Dto;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}