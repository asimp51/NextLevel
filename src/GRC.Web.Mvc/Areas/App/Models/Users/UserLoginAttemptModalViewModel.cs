using System.Collections.Generic;
using GRC.Authorization.Users.Dto;

namespace GRC.Web.Areas.App.Models.Users
{
    public class UserLoginAttemptModalViewModel
    {
        public List<UserLoginAttemptDto> LoginAttempts { get; set; }
    }
}