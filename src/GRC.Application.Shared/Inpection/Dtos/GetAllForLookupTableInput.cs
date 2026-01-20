using Abp.Application.Services.Dto;

namespace GRC.Inpection.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}