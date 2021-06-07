using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblTeams
{
    public class CreateOrEditTblTeamModalViewModel
    {
       public CreateOrEditTblTeamDto TblTeam { get; set; }

	   
       
	   public bool IsEditMode => TblTeam.Id.HasValue;
    }
}