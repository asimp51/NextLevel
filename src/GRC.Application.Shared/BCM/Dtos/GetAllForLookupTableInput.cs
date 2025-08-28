using Abp.Application.Services.Dto;

namespace GRC.BCN.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}