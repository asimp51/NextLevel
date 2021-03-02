using Abp.Application.Services.Dto;

namespace GRC.QMS.InternalAudit.Question.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}