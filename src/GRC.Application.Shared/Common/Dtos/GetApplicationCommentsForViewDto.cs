using GRC.Authorization.Users.Dto;

namespace GRC.Common.Dtos
{
    public class GetApplicationCommentsForViewDto
    {
        public ApplicationCommentsDto ApplicationComments { get; set; }

        public string UserName { get; set; }

        public UserListDto Users { get; set; }


    }
}