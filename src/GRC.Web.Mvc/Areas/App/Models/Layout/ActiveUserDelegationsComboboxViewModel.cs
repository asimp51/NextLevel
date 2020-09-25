using System.Collections.Generic;
using GRC.Authorization.Delegation;
using GRC.Authorization.Users.Delegation.Dto;

namespace GRC.Web.Areas.App.Models.Layout
{
    public class ActiveUserDelegationsComboboxViewModel
    {
        public IUserDelegationConfiguration UserDelegationConfiguration { get; set; }
        
        public List<UserDelegationDto> UserDelegations { get; set; }
    }
}
