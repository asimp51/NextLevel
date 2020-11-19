using Abp.Application.Services.Dto;

namespace GRC.CalibrationManagement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}