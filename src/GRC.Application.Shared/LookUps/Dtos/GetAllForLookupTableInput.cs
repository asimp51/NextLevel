using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}