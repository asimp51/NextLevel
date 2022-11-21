using GRC.Authorization.Users.Dto;
using System.Collections.Generic;

namespace GRC.Common.Dtos
{
    public class GetApplicationCommentsForViewDto
    {
        public ApplicationCommentsDto ApplicationComments { get; set; }
        public List<UserListDto> Assignees { get; set; }

        public string UserName { get; set; }

        public UserListDto Users { get; set; }


    }
}