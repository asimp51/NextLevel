
using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class TblTeamDto : EntityDto
    {
		public string TeamName { get; set; }
        public virtual long? ManagerId { get; set; }

       public virtual string TeamMembers { get; set; }


    }
}