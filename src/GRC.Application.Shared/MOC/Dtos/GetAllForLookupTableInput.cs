using Abp.Application.Services.Dto;

namespace GRC.MOC.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}