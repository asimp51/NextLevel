using Abp.Application.Services.Dto;

namespace GRC.ISMS.App.Asset.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}