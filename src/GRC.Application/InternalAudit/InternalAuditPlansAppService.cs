

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Abp.UI;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;
using GRC.Authorization.Users;
using GRC.Notifications;
using Abp.Net.Mail;
using GRC.MultiTenancy;
using Microsoft.Extensions.Hosting;
using Abp.Notifications;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net;
using Ical.Net.Serialization;
using System.Text;
using Abp.Runtime.Session;
using System.IO;
using System.Net.Mail;
using System.Net.Mime;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM;
using GRC.Authorization.Roles;
using Abp.Authorization.Users;
using Abp.Organizations;
using GRC.LookUps;

namespace GRC.InternalAudit
{
    public class InternalAuditPlansAppService : GRCAppServiceBase, IInternalAuditPlansAppService
    {
		 private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
		private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
		private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
		private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IUserEmailer _userEmailer;
		private readonly IAppNotifier _appNotifier;
		private readonly UserManager _userManager;
		private readonly IEmailSender _emailSender;
		private readonly TenantManager _tenantManager;
		private readonly IHostEnvironment _env;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<InternalAuditActivityDepartment> _internalAuditActivityDepartmentRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;

        public InternalAuditPlansAppService(IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository,IRepository<LTAuditCriteria> ltAuditCriteriaRepository,IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository,IRepository<InternalAuditActivityDepartment> internalAuditActivityDepartmentRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<Role> roleRepository,IRepository<UserRole, long> userRoleRepository,IRepository<User, long> userRepository,IHostEnvironment env, TenantManager tenantManager, IEmailSender emailSender, UserManager userManager, IAppNotifier appNotifier, IUserEmailer userEmailer, IStoreProcedureRepository storeProcedureRepository,IRepository<InternalAuditSchedule> internalAuditScheduleRepository,IRepository<InternalAuditPlan> internalAuditPlanRepository , IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository) 
		  {
            _internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
            _ltAuditCriteriaRepository = ltAuditCriteriaRepository;
            _internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
            _internalAuditActivityDepartmentRepository = internalAuditActivityDepartmentRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _internalAuditActivityDepartmentRepository = internalAuditActivityDepartmentRepository;
            _roleRepository = roleRepository;
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _internalAuditPlanRepository = internalAuditPlanRepository;
			_internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
			_internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
			_internalAuditScheduleRepository = internalAuditScheduleRepository;
			_storeProcedureRepository = storeProcedureRepository;
			_userEmailer = userEmailer;
			_appNotifier = appNotifier;
			_userManager = userManager;
			_emailSender = emailSender;
			_env = env;
			_tenantManager = tenantManager;
		}

		 public async Task<PagedResultDto<GetInternalAuditPlanForViewDto>> GetAll(GetAllInternalAuditPlansInput input)
         {
			
			var filteredInternalAuditPlans = _internalAuditPlanRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId >= input.MinInternalAuditScheduleIdFilter)
						.WhereIf(input.MaxInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId <= input.MaxInternalAuditScheduleIdFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter);

			var pagedAndFilteredInternalAuditPlans = filteredInternalAuditPlans
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditPlans = from o in pagedAndFilteredInternalAuditPlans
                         select new GetInternalAuditPlanForViewDto() {
							InternalAuditPlan = new InternalAuditPlanDto
							{
                                InternalAuditScheduleId = o.InternalAuditScheduleId,
                                StartDate = o.StartDate,
                                EndDate = o.EndDate,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditPlans.CountAsync();

            return new PagedResultDto<GetInternalAuditPlanForViewDto>(
                totalCount,
                await internalAuditPlans.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditPlanForViewDto> GetInternalAuditPlanForView(int id)
         {
            var internalAuditPlan = await _internalAuditPlanRepository.GetAsync(id);

            var output = new GetInternalAuditPlanForViewDto { InternalAuditPlan = ObjectMapper.Map<InternalAuditPlanDto>(internalAuditPlan) };
			
            return output;
         }
		 
		 public async Task<GetInternalAuditPlanForEditOutput> GetInternalAuditPlanForEdit(EntityDto input)
         {
				var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditPlanForEditOutput {InternalAuditPlan = ObjectMapper.Map<CreateOrEditInternalAuditPlanDto>(internalAuditPlan)};
			
            return output;
         }
		[IgnoreAntiforgeryToken]
		public async Task<object> CreateOrEdit(CreateOrEditInternalAuditPlanDto input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			//var IsPlanExist = (from a in _internalAuditPlanRepository.GetAll()
			//				   where a.InternalAuditScheduleId == input.InternalAuditScheduleId
			//				   select a).FirstOrDefault();
			//if(IsPlanExist!=null)
			//         {
			//	throw new UserFriendlyException(L("InternalPlanAlreadyExist"));

			//}
			if (input.Id == null)
			{
				var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.InternalAuditScheduleId);
				internalAuditSchedule.Status = 2;
				
				await _internalAuditScheduleRepository.InsertOrUpdateAsync(internalAuditSchedule);
			}
			var internalAuditPlan = ObjectMapper.Map<InternalAuditPlan>(input);
			if (AbpSession.TenantId != null)
			{
				internalAuditPlan.TenantId = (int?)AbpSession.TenantId;
			}
			var id = await _internalAuditPlanRepository.InsertOrUpdateAndGetIdAsync(internalAuditPlan);
            if (input.Id == null)
            {
                foreach (var item in input.MemberedAuditor)
				{
				//	var Auditor= await _internalAuditPlanAuditorRepository.FirstOrDefaultAsync((int)item);
					//if (Auditor == null)
					//{
						var InternalAuditPlanAuditor = new InternalAuditPlanAuditor();
						InternalAuditPlanAuditor.InternalAuditPlanId = id;
						InternalAuditPlanAuditor.AuditorId = Convert.ToInt64(item);
                    if (AbpSession.TenantId != null)
                    {
                        InternalAuditPlanAuditor.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _internalAuditPlanAuditorRepository.InsertAsync(InternalAuditPlanAuditor);
				//	}
				}
				if (input.MemberedAuditTeam != null)
				{
					foreach (var item in input.MemberedAuditTeam)
					{
						//var AuditTeam = await _internalAuditPlanAuditTeamRepository.FirstOrDefaultAsync((int)item);
						//if (AuditTeam == null)
						//{
						var InternalAuditPlanAuditTeam = new InternalAuditPlanAuditTeam();
						InternalAuditPlanAuditTeam.InternalAuditPlanId = id;
						InternalAuditPlanAuditTeam.AuditTeamId = Convert.ToInt32(item);
                        if (AbpSession.TenantId != null)
                        {
                            InternalAuditPlanAuditTeam.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _internalAuditPlanAuditTeamRepository.InsertAsync(InternalAuditPlanAuditTeam);
						//	}
					}
				}
            }
            else
            {

                var InternalAuditPlanAuditors = (from a in _internalAuditPlanAuditorRepository.GetAll()
                                                 join i in _internalAuditPlanRepository.GetAll() on a.InternalAuditPlanId equals i.Id
                                                 where a.InternalAuditPlanId == input.Id
                                                 select a).ToList();
                foreach (var item in InternalAuditPlanAuditors)
                {
                    _internalAuditPlanAuditorRepository.Delete(item);

                }
                var InternalAuditPlanAuditTeams = (from a in _internalAuditPlanAuditTeamRepository.GetAll()
                                                   join i in _internalAuditPlanRepository.GetAll() on a.InternalAuditPlanId equals i.Id
                                                   where a.InternalAuditPlanId == input.Id
                                                   select a).ToList();
                foreach (var item in InternalAuditPlanAuditTeams)
                {
                    _internalAuditPlanAuditTeamRepository.Delete(item);
                }
				if (input.MemberedAuditor != null)
				{
					foreach (var item in input.MemberedAuditor)
					{
						var InternalAuditPlanAuditor = new InternalAuditPlanAuditor();
						InternalAuditPlanAuditor.InternalAuditPlanId = id;
						InternalAuditPlanAuditor.AuditorId = Convert.ToInt64(item);
                        if (AbpSession.TenantId != null)
                        {
                            InternalAuditPlanAuditor.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _internalAuditPlanAuditorRepository.InsertAsync(InternalAuditPlanAuditor);
					}
				}
				if (input.MemberedAuditTeam != null)
				{
					foreach (var item in input.MemberedAuditTeam)
					{
						var InternalAuditPlanAuditTeam = new InternalAuditPlanAuditTeam();
						InternalAuditPlanAuditTeam.InternalAuditPlanId = id;
						InternalAuditPlanAuditTeam.AuditTeamId = Convert.ToInt32(item);
                        if (AbpSession.TenantId != null)
                        {
                            InternalAuditPlanAuditTeam.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _internalAuditPlanAuditTeamRepository.InsertAsync(InternalAuditPlanAuditTeam);
					}
				}
            }

            return id;
		}

		
		 protected virtual async Task Create(CreateOrEditInternalAuditPlanDto input)
         {
            var internalAuditPlan = ObjectMapper.Map<InternalAuditPlan>(input);

			
			
		

            await _internalAuditPlanRepository.InsertOrUpdateAndGetIdAsync(internalAuditPlan);
         }

		 protected virtual async Task Update(CreateOrEditInternalAuditPlanDto input)
         {
            var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditPlan);
         }


		public async Task SendAndNotify(CreateOrEditInternalAuditPlanDto input)
		{
			var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync((int)input.Id);
			internalAuditPlan.NotificationDate = DateTime.Now;
			internalAuditPlan.TemplateMRM = input.TemplateMRM;
			await _internalAuditPlanRepository.UpdateAsync(internalAuditPlan);

            var memberparticipent = (from mp in _internalAuditPlanAuditTeamRepository.GetAll()
                                     where mp.InternalAuditPlanId == input.Id
                                     select mp).ToList();
            var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
            var mailMessage = new StringBuilder();


            mailMessage = await _userEmailer.RepalceBody(input.TemplateMRM, AbpSession.TenantId);
            foreach (var itm in memberparticipent)
            {
                Attendee attendee = new Attendee();
                var user = await UserManager.GetUserByIdAsync(itm.AuditTeamId);
                //await _userEmailer.(
                await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A Audit plan has been notified", NotificationSeverity.Info);
                MailMessage mail = new MailMessage
                {
                    Subject ="Audit Plan Notification",
                    Body = mailMessage.ToString(),
                    IsBodyHtml = true,
                    To = { user.EmailAddress },
                    From = new MailAddress(usermain.EmailAddress)
                };



                await _emailSender.SendAsync(mail);
            }



          

            //List<Attendee> Attendees = new List<Attendee>();
            //foreach (var itm in input.Participant)
            //{
            //	var ManagementReviewParticipant = new ManagementReviewParticipant();
            //	if (AbpSession.TenantId != null)
            //	{
            //		ManagementReviewParticipant.TenantId = (int?)AbpSession.TenantId;
            //	}
            //	ManagementReviewParticipant.ManagementReviewId = id;
            //	ManagementReviewParticipant.ParticipantId = itm;
            //	await _managementReviewParticipantRepository.InsertAsync(ManagementReviewParticipant);
            //	Attendee attendee = new Attendee();
            //	var user = await UserManager.GetUserByIdAsync(itm);
            //	//await _userEmailer.(
            //	await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "A audit plan has been", NotificationSeverity.Info);
            //	attendee.AttendeeEmail = user.EmailAddress;
            //	attendee.AttendeeName = user.FullName;
            //	Attendees.Add(attendee);
            //}
            //var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
            //Attendee attendeemain = new Attendee();
            //attendeemain.AttendeeEmail = usermain.EmailAddress;
            //attendeemain.AttendeeName = usermain.FullName;
            //Attendees.Add(attendeemain);
            //var attendees = Attendees.Select(x => new Ical.Net.DataTypes.Attendee()
            //{
            //	CommonName = x.AttendeeName,
            //	ParticipationStatus = "REQ-PARTICIPANT",
            //	Rsvp = true,
            //	Value = new Uri($"mailto:{x.AttendeeEmail}")
            //}).ToList();

            //var e = new CalendarEvent
            //{
            //	Summary = input.Objective,
            //	Description = input.Objective,
            //	Location = input.MeetingLocation,
            //	// 15th of march 2021 12 o'clock.
            //	Start = new CalDateTime(input.StartTime),
            //	// Ends 3 hours later.
            //	End = new CalDateTime(input.EndTime),
            //	Organizer = new Organizer()
            //	{
            //		CommonName = "Nexel Level Meeting",
            //		Value = new Uri($"mailto:{usermain.EmailAddress}")
            //	},
            //	Attendees = attendees,
            //	Transparency = TransparencyType.Transparent,

            //};

            //var calendar = new Ical.Net.Calendar();
            //calendar.Method = "REQUEST";
            //calendar.ProductId = "-//Next Level";
            //calendar.AddProperty("X-WR-CALNAME", "Next Level Calendar");
            //calendar.Events.Add(e);

            //var serializer = new CalendarSerializer();
            //var serializedCalendar = serializer.SerializeToString(calendar);

            //var bytesCalendar = Encoding.ASCII.GetBytes(serializedCalendar);
            //string base64 = input.TemplateMRM.Split(',')[1];
            //byte[] bytes = Convert.FromBase64String(base64);

            //var mailMessage = new StringBuilder();
            ////	var data=System.Net.WebUtility.HtmlDecode(input.TemplateMRM);
            ////	var eBody = await _userEmailer.RepalceBody(data, AbpSession.TenantId);
            //var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

            //string tenant = "Next Level";

            //if (AbpSession.TenantId != null)
            //{
            //	tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
            //}

            //string filePath = string.Empty;
            //string DirPath = "/Clients/" + tenant + "/ManagementReview/" + input.Objective + "/";

            //var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "ManagementReview\\" + input.Objective);
            //filePath = Path.Combine(dir, "Meeting.png");

            //if (!Directory.Exists(dir))
            //{
            //	Directory.CreateDirectory(dir);
            //}
            ////  fileName = Path.GetFileNameWithoutExtension(file.FileName);
            ////  fileExt = Path.GetExtension(file.FileName);
            //File.WriteAllBytes(filePath, bytes);


            //mailMessage.AppendLine("<html><body><img src=\"cid:filename\"></body></html>");
            //MemoryStream ms = new MemoryStream(bytesCalendar);
            //using (ms)
            //{
            //	ms.Position = 0;
            //	foreach (var itm in Attendees)
            //	{
            //		MailMessage mail = new MailMessage
            //		{
            //			Subject = "Meeting Notification",
            //			Body = mailMessage.ToString(),
            //			IsBodyHtml = true,
            //			To = { itm.AttendeeEmail },
            //			From = new MailAddress(usermain.EmailAddress)
            //		};
            //		//var emailBody = new BodyBuilder();
            //		//emailBody.Attachments.Add("calendar.ics", ms);
            //		System.Net.Mail.Attachment attach = new System.Net.Mail.Attachment(ms, "AuditPlan.ics");

            //		mail.Attachments.Add(attach);

            //		System.Net.Mime.ContentType contype = new System.Net.Mime.ContentType("text/calendar");
            //		contype.Parameters.Add("charset", "utf-8");
            //		contype.Parameters.Add("method", "REQUEST");
            //		contype.Parameters.Add("name", "Meeting.ics");
            //		AlternateView avCal = AlternateView.CreateAlternateViewFromString(serializedCalendar, contype);
            //		LinkedResource inline = new LinkedResource(filePath, MediaTypeNames.Image.Jpeg);
            //		inline.ContentId = "filename";
            //		avCal.LinkedResources.Add(inline);
            //		mail.AlternateViews.Add(avCal);

            //		await _emailSender.SendAsync(mail);
            //	}
            //	}
        }
         public async Task Delete(EntityDto input)
         {
            await _internalAuditPlanRepository.DeleteAsync(input.Id);
         }

		public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentOld", parameters);
            var selectListGroups = data
                    .Select(i => i.Department)
                    .Distinct()
                    .ToDictionary(i => i,
                        i => new SelectListGroup
                        {
                            Name = i
                        });
            return data
                       .Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                           Group = selectListGroups[user.Department],
                           Disabled = !user.ActivateLogin
                       });

        }


        public async Task<IEnumerable<SelectListItem>> Auditor()
        {
          var data = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.Auditor);
            return data
                       .Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                       });

        }

        public async Task<string> MemberedAuditCriteria(int? InternalAuditScheduleId)
        {
            return String.Join(",", (from o in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                     join ac in _ltAuditCriteriaRepository.GetAll() on o.LTAuditCriteriaId equals ac.Id
                                     where o.InternalAuditScheduleId == InternalAuditScheduleId
                                     select ac.AuditCriteriaName).ToList());

        }
        public async Task<string> MemberedOrganizationUnits(int? InternalAuditScheduleId)
        {
            return String.Join(",", (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                     join ou in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals ou.Id
                                     where o1.InternalAuditScheduleId == InternalAuditScheduleId
                                     select ou.DisplayName).ToList());

        }
        //public async Task<string> MemberedOrganizationUnits(int? InternalAuditScheduleId)
        //{
        //    return String.Join(",", (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
        //                             join ou in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals ou.Id
        //                             where o1.InternalAuditScheduleId == InternalAuditScheduleId
        //                             select ou.DisplayName).ToList());

        //}

        public class Attendee
		{
			public string AttendeeName { get; set; }
			public string AttendeeEmail { get; set; }
		}
	}
}