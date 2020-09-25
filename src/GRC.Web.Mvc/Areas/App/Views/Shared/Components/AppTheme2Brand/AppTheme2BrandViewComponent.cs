using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Layout;
using GRC.Web.Session;
using GRC.Web.Views;

namespace GRC.Web.Areas.App.Views.Shared.Components.AppTheme2Brand
{
    public class AppTheme2BrandViewComponent : GRCViewComponent
    {
        private readonly IPerRequestSessionCache _sessionCache;

        public AppTheme2BrandViewComponent(IPerRequestSessionCache sessionCache)
        {
            _sessionCache = sessionCache;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var headerModel = new HeaderViewModel
            {
                LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync()
            };

            return View(headerModel);
        }
    }
}
