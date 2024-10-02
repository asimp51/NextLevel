using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization.Users;
using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Localization;
using Abp.Localization.Sources;
using Abp.ObjectMapping;
using Abp.Threading;
using Abp.UI;
using Microsoft.AspNetCore.Identity;
using GRC.Authorization.Roles;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing.Dto;
using GRC.Notifications;
using GRC.Storage;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Runtime.Session;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Ical.Net;
using System.IO;
using System.Net.Mail;
using System.Text;
using GRC.MRM.Dtos;
using Abp;
using PayPalCheckoutSdk.Orders;
using System.Net.Sockets;
using System.Globalization;

namespace GRC.Authorization.Users.Importing
{
    public class EmailNotificationJob : AsyncBackgroundJob<EmailNotificationJobArgs>, ITransientDependency
    {
        private readonly RoleManager _roleManager;
        private readonly IUserListExcelDataReader _userListExcelDataReader;
        private readonly IInvalidUserExporter _invalidUserExporter;
        private readonly IUserPolicy _userPolicy;
        private readonly IEnumerable<IPasswordValidator<User>> _passwordValidators;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IAppNotifier _appNotifier;
        private readonly IBinaryObjectManager _binaryObjectManager;
        private readonly IObjectMapper _objectMapper;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IUserEmailer _userEmailer;
        private readonly IEmailSender _emailSender;
        public UserManager UserManager { get; set; }

        public EmailNotificationJob(
            RoleManager roleManager,
            IUserListExcelDataReader userListExcelDataReader,
            IInvalidUserExporter invalidUserExporter,
            IUserPolicy userPolicy,
            IEmailSender emailSender,
        IUserEmailer userEmailer,
            IEnumerable<IPasswordValidator<User>> passwordValidators,
            IPasswordHasher<User> passwordHasher,
            IAppNotifier appNotifier,
            IBinaryObjectManager binaryObjectManager,
            IObjectMapper objectMapper,
            IUnitOfWorkManager unitOfWorkManager)
        {
            _roleManager = roleManager;
            _userListExcelDataReader = userListExcelDataReader;
            _invalidUserExporter = invalidUserExporter;
            _userPolicy = userPolicy;
            _passwordValidators = passwordValidators;
            _passwordHasher = passwordHasher;
            _appNotifier = appNotifier;
            _binaryObjectManager = binaryObjectManager;
            _objectMapper = objectMapper;
            _unitOfWorkManager = unitOfWorkManager;
            _userEmailer = userEmailer;
            _emailSender = emailSender;
        }

        protected override async Task ExecuteAsync(EmailNotificationJobArgs args)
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

        private void SendEmailNotification(EmailNotificationJobArgs args)
        {
           

            foreach (var user in args.UserIds)
            {
                using (var uow = _unitOfWorkManager.Begin())
                {
                    using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                    {

                        try
                        {
                            AsyncHelper.RunSync(() => SendNotificationAsync(user, args));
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

         
        }

        private async Task SendNotificationAsync(long user ,EmailNotificationJobArgs args)
        {
         //   var tenantId = CurrentUnitOfWork.GetTenantId();

         //   await UserManager.InitializeOptionsAsync(tenantId);
            List<Attendee> Attendees = new List<Attendee>();
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                {

                    var userInfo = await UserManager.GetUserByIdAsync(user);

                    Attendee attendee = new Attendee();
                    AsyncHelper.RunSync(() => _appNotifier.SendMessageAsync(userInfo.ToUserIdentifier(), "A meeting has been created", NotificationSeverity.Info));
                    attendee.AttendeeEmail = userInfo.EmailAddress;
                    attendee.AttendeeName = userInfo.FullName;
                    Attendees.Add(attendee);

                    var usermain = await UserManager.GetUserByIdAsync(args.UserId.Value);
                    Attendee attendeemain = new Attendee();
                    attendeemain.AttendeeEmail = usermain.EmailAddress;
                    attendeemain.AttendeeName = usermain.FullName;
                    Attendees.Add(attendeemain);
                    var attendees = Attendees.Select(x => new Ical.Net.DataTypes.Attendee()
                    {
                        CommonName = x.AttendeeName,
                        ParticipationStatus = "REQ-PARTICIPANT",
                        Rsvp = true,
                        Value = new Uri($"mailto:{x.AttendeeEmail}")
                    }).ToList();

                    var e = new CalendarEvent
                    {
                        Summary = args.ManagementReview.Objective,
                        Description = args.ManagementReview.Objective,
                        Location = args.ManagementReview.MeetingLocation,
                        // 15th of march 2021 12 o'clock.
                        Start = new CalDateTime(DateTime.ParseExact(args.ManagementReview.StartTimeS, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture)),
                        // Ends 3 hours later.
                        End = new CalDateTime(DateTime.ParseExact(args.ManagementReview.EndTimeS, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture)),
                        Organizer = new Organizer()
                        {
                            CommonName = "Nexel Level Meeting",
                            Value = new Uri($"mailto:{usermain.EmailAddress}")
                        },
                        Attendees = attendees,
                        Transparency = TransparencyType.Transparent,

                    };

                    var calendar = new Ical.Net.Calendar();
                    calendar.Method = "REQUEST";
                    calendar.ProductId = "-//Next Level";
                    calendar.AddProperty("X-WR-CALNAME", "Next Level Calendar");
                    calendar.Events.Add(e);

                    var serializer = new CalendarSerializer();
                    var serializedCalendar = serializer.SerializeToString(calendar);

                    var bytesCalendar = Encoding.ASCII.GetBytes(serializedCalendar);
                    //	string base64 = input.TemplateMRM.Split(',')[1];

                    //	byte[] bytes = Convert.FromBase64String(base64);
                    //	string base64 = input.TemplateMRM.Split(',')[1];
                    //	var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
                    //System.Convert.ToBase64String(plainTextBytes);
                    //var converter = new HtmlConverter();

                    //byte[] bytes = Convert.FromBase64String(input.TemplateMRM);//converter.FromHtmlString(input.TemplateMRM); 

                    var mailMessage = new StringBuilder();

                    //var Username = UserManager.FindByIdAsync(User.ToString()).Result.FullName;

                    // string tenant = "Next Level";

                    //if (AbpSession.TenantId != null)
                    //{
                    //    tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
                    //}

                    //string filePath = string.Empty;
                    //string DirPath = "/Clients/" + tenant + "/ManagementReview/" + input.Objective + "/";

                    //var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "ManagementReview\\" + input.Objective);
                    //filePath = Path.Combine(dir, "Meeting.png");

                    //if (!Directory.Exists(dir))
                    //{
                    //    Directory.CreateDirectory(dir);
                    //}
                    ////  fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    ////  fileExt = Path.GetExtension(file.FileName);
                    //File.WriteAllBytes(filePath, bytes);


                    // mailMessage.AppendLine("<html><body><img src=\"cid:filename\"></body></html>");
                    mailMessage = await _userEmailer.RepalceBody(args.ManagementReview.TemplateMRM, args.TenantId);
                    MemoryStream ms = new MemoryStream(bytesCalendar);
                    using (ms)
                    {
                        ms.Position = 0;
                        foreach (var itm in Attendees)
                        {
                            MailMessage mail = new MailMessage
                            {
                                Subject = args.ManagementReview.Notification,
                                Body = mailMessage.ToString(),
                                IsBodyHtml = true,
                                To = { itm.AttendeeEmail },
                                From = new MailAddress(usermain.EmailAddress)
                            };
                            //var emailBody = new BodyBuilder();
                            //emailBody.Attachments.Add("calendar.ics", ms);
                            System.Net.Mail.Attachment attach = new System.Net.Mail.Attachment(ms, "Meeting.ics");

                            mail.Attachments.Add(attach);

                            System.Net.Mime.ContentType contype = new System.Net.Mime.ContentType("text/calendar");
                            contype.Parameters.Add("charset", "utf-8");
                            contype.Parameters.Add("method", "REQUEST");
                            contype.Parameters.Add("name", "Meeting.ics");
                            AlternateView avCal = AlternateView.CreateAlternateViewFromString(serializedCalendar, contype);
                            //LinkedResource inline = new LinkedResource(filePath, MediaTypeNames.Image.Jpeg);
                            //inline.ContentId = "filename";
                            //avCal.LinkedResources.Add(inline);
                            mail.AlternateViews.Add(avCal);

                            AsyncHelper.RunSync(() => _emailSender.SendAsync(mail));
                        }
                    }
                }
                uow.Complete();
            }
        }
        private async Task ProcessImportUsersResultAsync(ImportUsersFromExcelJobArgs args, List<ImportUserDto> invalidUsers)
        {
            if (invalidUsers.Any())
            {
                var file = _invalidUserExporter.ExportToFile(invalidUsers);
                await _appNotifier.SomeUsersCouldntBeImported(args.User, file.FileToken, file.FileType, file.FileName);
            }
            else
            {
                await _appNotifier.SendMessageAsync(
                    args.User,
                    new LocalizableString("AllUsersSuccessfullyImportedFromExcel", GRCConsts.LocalizationSourceName),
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

    public class Attendee
    {
        public string AttendeeName { get; set; }
        public string AttendeeEmail { get; set; }
    }

}
