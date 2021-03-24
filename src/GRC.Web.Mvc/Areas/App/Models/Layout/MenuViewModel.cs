using Abp.Application.Navigation;
using GRC.Sessions.Dto;

namespace GRC.Web.Areas.App.Models.Layout
{
    public class MenuViewModel
    {
        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

        public UserMenu Menu { get; set; }

        public string CurrentPageName { get; set; }
    }
}