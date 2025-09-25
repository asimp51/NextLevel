using System;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class TeamDetailDto
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public TeamLeaderDto TeamLeader { get; set; }
        public List<TeamMemberDto> TeamMembers { get; set; }

        public TeamDetailDto()
        {
            TeamMembers = new List<TeamMemberDto>();
        }
    }

    public class TeamLeaderDto
    {
        public long UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string ProfilePictureUrl { get; set; }
    }

    public class TeamMemberDto
    {
        public long UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string ProfilePictureUrl { get; set; }
        public string Role { get; set; }
    }
}