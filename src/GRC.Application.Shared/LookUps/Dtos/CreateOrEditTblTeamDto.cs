
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditTblTeamDto : EntityDto<int?>
    {

		public string TeamName { get; set; }
        public virtual long? ManagerId { get; set; }
        public List<long> MemberedTeam { get; set; }



    }
}