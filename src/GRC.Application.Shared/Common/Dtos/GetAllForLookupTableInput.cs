using Abp.Application.Services.Dto;

namespace GRC.Common.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}