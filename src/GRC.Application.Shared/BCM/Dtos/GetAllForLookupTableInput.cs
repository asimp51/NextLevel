using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}