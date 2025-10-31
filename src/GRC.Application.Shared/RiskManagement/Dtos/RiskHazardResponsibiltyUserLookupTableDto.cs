using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class RiskHazardResponsibiltyUserLookupTableDto
    {
		public long Id { get; set; }

		public string DisplayName { get; set; }

		// Additional fields from Employee model (from UserListWithDepartment)
		public string UserId { get; set; }
		public string Fullname { get; set; }
		public string DesignationTitle { get; set; }
		public string Icon { get; set; }
		public string ParentId { get; set; }
		public string ActivateLogin { get; set; }
		public string ProfilePictureId { get; set; }
		public bool? HasTeam { get; set; }
		public bool? Expanded { get; set; }
		public bool? Selectable { get; set; }
		public List<RiskHazardResponsibiltyUserLookupTableDto> ChildNodes { get; set; }
    }
}