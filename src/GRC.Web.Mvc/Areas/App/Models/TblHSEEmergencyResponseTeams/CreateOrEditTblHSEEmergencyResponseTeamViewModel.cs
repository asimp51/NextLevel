using GRC.HSE.Master.Operations.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEmergencyResponseTeams
{
    public class CreateOrEditTblHSEEmergencyResponseTeamViewModel
    {
       public CreateOrEditTblHSEEmergencyResponseTeamDto TblHSEEmergencyResponseTeam { get; set; }

	   		public string TblHSEEmergencyTypeEmergencyTypeName { get; set;}


       public List<TblHSEEmergencyResponseTeamTblHSEEmergencyTypeLookupTableDto> TblHSEEmergencyResponseTeamTblHSEEmergencyTypeList { get; set;}


	   public bool IsEditMode => TblHSEEmergencyResponseTeam.Id.HasValue;
    }
}