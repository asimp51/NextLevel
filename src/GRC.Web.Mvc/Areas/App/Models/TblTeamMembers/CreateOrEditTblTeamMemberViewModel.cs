using GRC.Lookups.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblTeamMembers
{
    public class CreateOrEditTblTeamMemberModalViewModel
    {
       public CreateOrEditTblTeamMemberDto TblTeamMember { get; set; }

	   		public string TblTeamTeamName { get; set;}


       public List<TblTeamMemberTblTeamLookupTableDto> TblTeamMemberTblTeamList { get; set;}


	   public bool IsEditMode => TblTeamMember.Id.HasValue;
    }
}