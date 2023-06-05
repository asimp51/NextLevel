using Abp.Application.Services.Dto;

namespace GRC.KPIManagement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}