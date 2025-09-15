using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class TeamMemberDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string FullName { get; set; }
        public string ProfilePictureId { get; set; }
    }

    public class TblTeamDto : EntityDto
    {
		public string TeamName { get; set; }
        public virtual long? ManagerId { get; set; }
        public virtual string TeamLead { get; set; }
        public virtual List<TeamMemberDto> Members { get; set; } = new List<TeamMemberDto>();

       public virtual string TeamMembers { get; set; }


    }
}