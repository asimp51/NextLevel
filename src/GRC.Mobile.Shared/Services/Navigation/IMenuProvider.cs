using System.Collections.Generic;
using MvvmHelpers;
using GRC.Models.NavigationMenu;

namespace GRC.Services.Navigation
{
    public interface IMenuProvider
    {
        ObservableRangeCollection<NavigationMenuItem> GetAuthorizedMenuItems(Dictionary<string, string> grantedPermissions);
    }
}