using Abp;
using Abp.Authorization.Users;
using Abp.BackgroundJobs;
using Abp.Configuration;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Localization;
using Abp.Localization.Sources;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.ObjectMapping;
using Abp.Runtime.Session;
using Abp.Threading;
using Abp.Timing;
using Abp.UI;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Roles;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing.Dto;
using GRC.MRM.Dtos;
using GRC.Notifications;
using GRC.Storage;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Microsoft.AspNetCore.Identity;
using NodaTime.Extensions;
using NPOI.HPSF;
using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace GRC.Authorization.Users.Importing
{
    public class MeetingNotificationJob : AsyncBackgroundJob<EmailNotificationJobArgs>, ITransientDependency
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
        private readonly ISettingManager _settingManager;

        public UserManager UserManager { get; set; }

        public MeetingNotificationJob(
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
            IUnitOfWorkManager unitOfWorkManager,
            ISettingManager settingManager)
        {
            _settingManager = settingManager;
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
           

            //foreach (var user in args.UserIds)
            //{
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

           // }

         
        }

        private async Task SendNotificationAsync(EmailNotificationJobArgs args)
        {
        
           
                List<Attendee> Attendees = new List<Attendee>();
                using (var uow = _unitOfWorkManager.Begin())
                {
                    using (CurrentUnitOfWork.SetTenantId(args.TenantId))
                    {
                    if(args.Type=="Notification")
                    { 
                        foreach (var itm in args.UserIds)
                        {
                            var userInfo = await UserManager.GetUserByIdAsync(itm);

                            Attendee attendee = new Attendee();
                         //   AsyncHelper.RunSync(() => _appNotifier.SendMessageAsync(userInfo.ToUserIdentifier(), "A meeting has been created", NotificationSeverity.Info));
                            AsyncHelper.RunSync(() => _appNotifier.SendMessageAsync(userInfo.ToUserIdentifier(), new LocalizableString("Ameetinghasbeencreated", GRCConsts.LocalizationSourceName), null, Abp.Notifications.NotificationSeverity.Info));
                            attendee.AttendeeEmail = userInfo.EmailAddress;
                            attendee.AttendeeName = userInfo.FullName;
                            Attendees.Add(attendee);
                        }
                        var usermain = await UserManager.GetUserByIdAsync(args.UserId.Value);
                        // Retrieve user's time zone  
                         var userTimeZoneId = await _settingManager.GetSettingValueForUserAsync(TimingSettingNames.TimeZone, usermain.TenantId, usermain.Id);
                        //var userTimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(userTimeZoneId);

                        //TimeZoneInfo targetTimeZone = TimeZoneInfo.Local; // Example: local time zone
                        //DateTime targetTimeZoneStartTime = TimeZoneInfo.ConvertTime(args.ManagementReview.StartTime, userTimeZoneInfo, targetTimeZone);
                        //DateTime targetTimeZoneEndTime = TimeZoneInfo.ConvertTime(args.ManagementReview.EndTime, userTimeZoneInfo, targetTimeZone);

                        // Convert meeting times to user's time zone  
                      //  var startTime =args.ManagementReview.StartTime;
                     //   var endTime = args.ManagementReview.EndTime;

                        CalDateTime startTime = new CalDateTime(args.ManagementReview.StartTime)
                        {
                            TzId = userTimeZoneId // Set the timezone ID to Kuwait's timezone  
                        };
                        CalDateTime endTime = new CalDateTime(args.ManagementReview.EndTime)
                        {
                            TzId = userTimeZoneId // Set the timezone ID to Kuwait's timezone  
                        };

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
                            Start = startTime,
                            // Ends 3 hours later.
                            End = endTime,
                            Organizer = new Organizer()
                            {
                                CommonName = "Next Level Meeting",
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

                     //   var mailMessage = new StringBuilder();

                     //   mailMessage = await _userEmailer.RepalceBody(args.Template ?? args.ManagementReview.TemplateMRM, args.TenantId);
                        MemoryStream ms = new MemoryStream(bytesCalendar);
                   
                    using (ms)
                        {
                            ms.Position = 0;
                            foreach (var itm in Attendees)
                            {
                                MailMessage mail = new MailMessage
                                {
                                    Subject = "Meeting Notification",
                                    Body = args.Body.ToString(),
                                    IsBodyHtml = true,
                                    To = { itm.AttendeeEmail },
                                    From = new MailAddress(usermain.EmailAddress)
                                };
                            //var emailBody = new BodyBuilder();
                            //emailBody.Attachments.Add("calendar.ics", ms);
                            using (var stream = new MemoryStream(args.attachmentData))
                            {
                                var attachedDoc = new System.Net.Mail.Attachment(stream, args.fileName, args.mimeType);
                                mail.Attachments.Add(attachedDoc);
                                    System.Net.Mail.Attachment attach = new System.Net.Mail.Attachment(ms, "Meeting1.ics");

                                    mail.Attachments.Add(attach);

                                    System.Net.Mime.ContentType contype = new System.Net.Mime.ContentType("text/calendar");
                                    contype.Parameters.Add("charset", "utf-8");
                                    contype.Parameters.Add("method", "REQUEST");
                                    contype.Parameters.Add("name", "Meeting.ics");
                                    AlternateView avCal = AlternateView.CreateAlternateViewFromString(serializedCalendar, contype);
                                   
                                    mail.AlternateViews.Add(avCal);

                                    AsyncHelper.RunSync(() => _emailSender.SendAsync(mail));
                                    // Example of sending the email (Assuming you have a method for this)
                                }
                            //    var attachedDoc = new System.Net.Mail.Attachment(args.attachmentData, fileName, mimeType);
                         //   mail.Attachments.Add(args.Attachment);


                            
                            }
                        }
                    }
                    else if (args.Type == "TaskReport")
                    {
                      
                        var usermain = await UserManager.GetUserByIdAsync(args.UserId.Value);
                       
                       
                            foreach (var itm in args.UserIds)
                            {
                                var userInfo = await UserManager.GetUserByIdAsync(itm);

                            MailMessage mail = new MailMessage
                                {
                                    Subject = "Task Report",
                                    Body = args.Body.ToString(),
                                    IsBodyHtml = true,
                                    To = { userInfo.EmailAddress },
                                    From = new MailAddress(usermain.EmailAddress)
                                };
                                //var emailBody = new BodyBuilder();
                                //emailBody.Attachments.Add("calendar.ics", ms);
                                using (var stream = new MemoryStream(args.attachmentData))
                                {
                                    var attachedDoc = new System.Net.Mail.Attachment(stream, args.fileName, args.mimeType);
                                    mail.Attachments.Add(attachedDoc);

                                  

                                    AsyncHelper.RunSync(() => _emailSender.SendAsync(mail));
                                    // Example of sending the email (Assuming you have a method for this)
                                }
                                //    var attachedDoc = new System.Net.Mail.Attachment(args.attachmentData, fileName, mimeType);
                                //   mail.Attachments.Add(args.Attachment);



                            }
                        
                    }
                    else if (args.Type == "RiskReport")
                    {
                        var usermain = await UserManager.GetUserByIdAsync(args.UserId.Value);

                        foreach (var itm in args.UserIds)
                        {
                            var userInfo = await UserManager.GetUserByIdAsync(itm);

                            MailMessage mail = new MailMessage
                            {
                                Subject = "Risk Report",
                                Body = args.Body.ToString(),
                                IsBodyHtml = true,
                                To = { userInfo.EmailAddress },
                                From = new MailAddress(usermain.EmailAddress)
                            };
                           
                            using (var stream = new MemoryStream(args.attachmentData))
                            {
                                var attachedDoc = new System.Net.Mail.Attachment(stream, args.fileName, args.mimeType);
                                mail.Attachments.Add(attachedDoc);

                                AsyncHelper.RunSync(() => _emailSender.SendAsync(mail));
                            }
                        }
                    }
                    else if (args.Type == "AuditPlan")
                    {
                        var usermain = await UserManager.GetUserByIdAsync(args.UserId.Value);

                        foreach (var itm in args.UserIds)
                        {
                            var userInfo = await UserManager.GetUserByIdAsync(itm);

                            MailMessage mail = new MailMessage
                            {
                                Subject = "Audit Plan",
                                Body = args.Body.ToString(),
                                IsBodyHtml = true,
                                To = { userInfo.EmailAddress },
                                From = new MailAddress(usermain.EmailAddress)
                            };

                            using (var stream = new MemoryStream(args.attachmentData))
                            {
                                var attachedDoc = new System.Net.Mail.Attachment(stream, args.fileName, args.mimeType);
                                mail.Attachments.Add(attachedDoc);

                                AsyncHelper.RunSync(() => _emailSender.SendAsync(mail));
                            }
                        }

                    }
                    else if (args.Type == "AuditReport")
                    {
                        var usermain = await UserManager.GetUserByIdAsync(args.UserId.Value);

                        foreach (var itm in args.UserIds)
                        {
                            var userInfo = await UserManager.GetUserByIdAsync(itm);

                            MailMessage mail = new MailMessage
                            {
                                Subject = "Audit Report",
                                Body = args.Body.ToString(),
                                IsBodyHtml = true,
                                To = { userInfo.EmailAddress },
                                From = new MailAddress(usermain.EmailAddress)
                            };

                            using (var stream = new MemoryStream(args.attachmentData))
                            {
                                var attachedDoc = new System.Net.Mail.Attachment(stream, args.fileName, args.mimeType);
                                mail.Attachments.Add(attachedDoc);

                                AsyncHelper.RunSync(() => _emailSender.SendAsync(mail));
                            }
                        }
                    }
                    else if (args.Type == "IncidentReport")
                    {
                        var usermain = await UserManager.GetUserByIdAsync(args.UserId.Value);

                        foreach (var itm in args.UserIds)
                        {
                            var userInfo = await UserManager.GetUserByIdAsync(itm);

                            MailMessage mail = new MailMessage
                            {
                                Subject = "Incident Report",
                                Body = args.Body.ToString(),
                                IsBodyHtml = true,
                                To = { userInfo.EmailAddress },
                                From = new MailAddress(usermain.EmailAddress)
                            };

                            using (var stream = new MemoryStream(args.attachmentData))
                            {
                                var attachedDoc = new System.Net.Mail.Attachment(stream, args.fileName, args.mimeType);
                                mail.Attachments.Add(attachedDoc);

                                AsyncHelper.RunSync(() => _emailSender.SendAsync(mail));
                            }
                        }
                    }

                    else
                    {
                        foreach (var itm in args.UserIds)
                        {
                            var userInfo = await UserManager.GetUserByIdAsync(itm);

                            Attendee attendee = new Attendee();
                          //  AsyncHelper.RunSync(() => _appNotifier.SendMessageAsync(userInfo.ToUserIdentifier(), "A meeting has been created", NotificationSeverity.Info));
                            AsyncHelper.RunSync(() => _appNotifier.SendMessageAsync(userInfo.ToUserIdentifier(), new LocalizableString("Ameetinghasbeencreated", GRCConsts.LocalizationSourceName), null, Abp.Notifications.NotificationSeverity.Info));
                            attendee.AttendeeEmail = userInfo.EmailAddress;
                            attendee.AttendeeName = userInfo.FullName;
                            Attendees.Add(attendee);
                        }
                        var usermain = await UserManager.GetUserByIdAsync(args.UserId.Value);
                        // Retrieve user's time zone  
                      //  var userTimeZoneId = await _settingManager.GetSettingValueForUserAsync(TimingSettingNames.TimeZone, usermain.TenantId, usermain.Id);
                      //  var userTimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(userTimeZoneId);

                        // Convert meeting times to user's time zone  
                      //  var startTime = TimeZoneInfo.ConvertTime(args.ManagementReview.StartTime, userTimeZoneInfo);
                        //var endTime = TimeZoneInfo.ConvertTime(args.ManagementReview.EndTime, userTimeZoneInfo);

                        Attendee attendeemain = new Attendee();
                        attendeemain.AttendeeEmail = usermain.EmailAddress;
                        attendeemain.AttendeeName = usermain.FullName;
                        Attendees.Add(attendeemain);


                        foreach (var itm in Attendees)
                        {
                            MailMessage mail = new MailMessage
                            {
                                Subject = "Meeting Minutes",
                                Body = args.Body.ToString(),
                                IsBodyHtml = true,
                                To = { itm.AttendeeEmail },
                                From = new MailAddress(usermain.EmailAddress)
                            };
                            //var emailBody = new BodyBuilder();
                            //emailBody.Attachments.Add("calendar.ics", ms);
                            using (var stream = new MemoryStream(args.attachmentData))
                            {
                                var attachedDoc = new System.Net.Mail.Attachment(stream, args.fileName, args.mimeType);
                                mail.Attachments.Add(attachedDoc);
                                AsyncHelper.RunSync(() => _emailSender.SendAsync(mail));

                                // Example of sending the email (Assuming you have a method for this)
                            }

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
