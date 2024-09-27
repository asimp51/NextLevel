using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Threading;
using Abp.UI;
using GRC.Authorization.Roles;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing.Dto;
using GRC.Authorization.Users.Importing;
using GRC.Authorization.Users;
using GRC.Notifications;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using Abp.Dependency;
using Abp.BackgroundJobs;
using GRC.Storage;
using Abp.ObjectMapping;
using Abp.Domain.Uow;
using System.Threading.Tasks;
using GRC.StoreProcedure;
using GRC.EntityFrameworkCore.StoreProcedure;
using Microsoft.Data.SqlClient;

namespace GRC.RiskManagement.RiskTypeSeedingJob
{
    public class RiskTypeSeedingJob : BackgroundJob<RiskTypeSeedingJobArgs>, ITransientDependency
    {
  
    private readonly IAppNotifier _appNotifier;
    private readonly IBinaryObjectManager _binaryObjectManager;
    private readonly IObjectMapper _objectMapper;
    private readonly IUnitOfWorkManager _unitOfWorkManager;
    private readonly IUserEmailer _userEmailer;
    private readonly IEmailSender _emailSender;
    private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly UserManager _userManager;


        public RiskTypeSeedingJob(
       
        IEmailSender emailSender,
    IUserEmailer userEmailer,
       
        IAppNotifier appNotifier,
        IBinaryObjectManager binaryObjectManager,
        IObjectMapper objectMapper,
        IUnitOfWorkManager unitOfWorkManager,
        IStoreProcedureRepository storeProcedureRepository,
        UserManager userManager)
    {

            _storeProcedureRepository = storeProcedureRepository;
            _userManager = userManager;
        _appNotifier = appNotifier;
        _binaryObjectManager = binaryObjectManager;
        _objectMapper = objectMapper;
        _unitOfWorkManager = unitOfWorkManager;
        _userEmailer = userEmailer;
        _emailSender = emailSender;
    }

    public override void Execute(RiskTypeSeedingJobArgs args)
    {
        // var users = GetUserListFromExcelOrNull(args);

        SendEmailNotification(args);
    }

    //private List<ImportUserDto> GetUserListFromExcelOrNull(ImportUsersFromExcelJobArgs args)
    //{
    //    using (var uow = _unitOfWorkManager.Begin())
    //    {
    //        using (CurrentUnitOfWork.SetTenantId(args.TenantId))
    //        {
    //            try
    //            {
    //                var file = AsyncHelper.RunSync(() => _binaryObjectManager.GetOrNullAsync(args.BinaryObjectId));
    //                return _userListExcelDataReader.GetUsersFromExcel(file.Bytes);
    //            }
    //            catch (Exception)
    //            {
    //                return null;
    //            }
    //            finally
    //            {
    //                uow.Complete();
    //            }
    //        }
    //    }
    //}

    private void SendEmailNotification(RiskTypeSeedingJobArgs args)
    {


        using (var uow = _unitOfWorkManager.Begin())
        {
            using (CurrentUnitOfWork.SetTenantId(args.TenantId))
            {

                try
                {
                    AsyncHelper.RunSync(() => SendNotificationAsync(args));
                }
                catch (UserFriendlyException exception)
                {
                    // user.Exception = exception.Message;
                    //   invalidUsers.Add(user);
                }
                catch (Exception exception)
                {
                    //  user.Exception = exception.ToString();
                    //  invalidUsers.Add(user);
                }

            }
              uow.Complete();

        }




    }

    private async Task SendNotificationAsync(RiskTypeSeedingJobArgs args)
    {
            try
            {
                var parameters = new SqlParameter[] {
                    new  SqlParameter("@TenantId", args.TenantId),
                    new  SqlParameter("@OrganizationUnitId", args.OrganizationUnitId),
                                        new  SqlParameter("@UserId", args.UserId)

                };
                 AsyncHelper.RunSync(() => _storeProcedureRepository.GetStoreProcedureService("SeedRiskTypeData", parameters));
                
            }
            catch (UserFriendlyException Exception)
            {
            }
            finally
            {
                await _appNotifier.SendMessageAsync(
                    args.User,
                    new LocalizableString("RiskTypeDataSuccessfullyImported", GRCConsts.LocalizationSourceName),
                    null,
                    Abp.Notifications.NotificationSeverity.Success);
            }


        }

    private void SendInvalidExcelNotification(ImportUsersFromExcelJobArgs args)
    {
        using (var uow = _unitOfWorkManager.Begin())
        {
            using (CurrentUnitOfWork.SetTenantId(args.TenantId))
            {
                AsyncHelper.RunSync(() => _appNotifier.SendMessageAsync(
                    args.User,
                    new LocalizableString("FileCantBeConvertedToUserList", GRCConsts.LocalizationSourceName),
                    null,
                    Abp.Notifications.NotificationSeverity.Warn));
            }
            uow.Complete();
        }
    }

    private string GetRoleNameFromDisplayName(string displayName, List<Role> roleList)
    {
        return roleList.FirstOrDefault(
            r => r.DisplayName?.ToLowerInvariant() == displayName?.ToLowerInvariant()
        )?.Name;
    }
}


}

