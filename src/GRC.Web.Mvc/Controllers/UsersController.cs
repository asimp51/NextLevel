using Abp.AspNetCore.Mvc.Authorization;
using GRC.Authorization;
using GRC.Storage;
using Abp.BackgroundJobs;
using Abp.Authorization;

namespace GRC.Web.Controllers
{
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_Users)]
    public class UsersController : UsersControllerBase
    {
        public UsersController(IBinaryObjectManager binaryObjectManager, IBackgroundJobManager backgroundJobManager)
            : base(binaryObjectManager, backgroundJobManager)
        {
        }
    }
}