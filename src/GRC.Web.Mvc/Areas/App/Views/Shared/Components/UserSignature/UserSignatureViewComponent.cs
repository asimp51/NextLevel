using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.MRM;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.UserSignature
{
    public class UserSignatureViewComponent : GRCViewComponent
    {
        private readonly UserManager _userManager;


        public UserSignatureViewComponent(UserManager userManager)
        {

            _userManager = userManager;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? Id)
        {
            if (Id != null)
            {
                var User = ObjectMapper.Map<UserEditDto>(await _userManager.GetUserByIdAsync((long)Id));
                return View(User);

            }
            else
            {
                var User = ObjectMapper.Map<UserEditDto>(await _userManager.GetUserByIdAsync(AbpSession.UserId.Value));
                return View(User);

            }

           // return View();
        }
    }
}
