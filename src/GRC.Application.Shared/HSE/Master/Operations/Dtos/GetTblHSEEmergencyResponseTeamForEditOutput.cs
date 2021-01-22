using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetTblHSEEmergencyResponseTeamForEditOutput
    {
		public CreateOrEditTblHSEEmergencyResponseTeamDto TblHSEEmergencyResponseTeam { get; set; }

		public string TblHSEEmergencyTypeEmergencyTypeName { get; set;}


    }
}