
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using GRC.Sessions.Dto;

namespace GRC.MRM.Dtos
{
	public class CreateOrEditManagementReviewDto : EntityDto<int?>
	{

		public DateTime StartTime { get; set; }
		public  string MRMCode { get; set; }
        public string Notification { get; set; }
        public long? TenantId { get; set; }
        public virtual string Duration { get; set; }

        public virtual string AutoCode { get; set; }

        public string Objective { get; set; }

		public string MeetingLocation { get; set; }
		public string Signature { get; set; }

        public bool IsMeeting { get; set; }

        public DateTime EndTime { get; set; }


		public bool IsNotify { get; set; }


		public bool IsCompleted { get; set; }


		public DateTime? NotificationDate { get; set; }


		public DateTime? CompletedDate { get; set; }


		public bool IsCommunicated { get; set; }


		public int Progress { get; set; }


		public int Status { get; set; }


		public int ReminderTime { get; set; }


		public int MeetingTypeId { get; set; }
		public string MeetingTypeName{ get; set; }


		public long? OrganizationUnitId { get; set; }

		public string DepartmentName { get; set; }


		public int MonitoringFrequencyId { get; set; }

		public List<ManagementReviewAgendaDto> Agenda { get; set; }
		public List<UserLoginInfoDto> Participants { get; set; }
        public List<UserLoginInfoDto> Inviteess { get; set; }

        public List<long> Participant { get; set; }
        public List<long> Invitess { get; set; }

        public string MeetingType { get; set; }

		public string OrganizationUnit { get; set; }
		public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

		public string GetLogoUrl(string appPath, string logoSkin)
		{
			if (LoginInformations?.Tenant?.LogoId == null)
			{
				return appPath + $"Common/Images/thinkproxlogo.png";
			}

			//id parameter is used to prevent caching only.
			return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
		}


		public string StartTimeS { get; set; }

		public string TemplateMRM { get; set; }

		public string EndTimeS { get; set; }



	}


	public class Partcipants
    {
		public int Id { get; set; }
		public string Name { get; set; }

	}


    public class ReportCreateOrEditManagementReviewDto : EntityDto<int?>
    {

        public DateTime StartTime { get; set; }
       

        public string Objective { get; set; }

        public string MeetingLocation { get; set; }
      

        public DateTime EndTime { get; set; }


      

      

        public string MeetingTypeName { get; set; }



        public string DepartmentName { get; set; }



        public List<ManagementReviewAgendaDto> Agenda { get; set; }
        public List<UserLoginInfoDto> Participants { get; set; }
        public List<UserLoginInfoDto> Inviteess { get; set; }

        //public List<long> Participant { get; set; }
        //public List<long> Invitess { get; set; }


        //public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

        //public string GetLogoUrl(string appPath, string logoSkin)
        //{
        //    if (LoginInformations?.Tenant?.LogoId == null)
        //    {
        //        return appPath + $"Common/Images/thinkproxlogo.png";
        //    }

        //    //id parameter is used to prevent caching only.
        //    return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
        //}


        //public string StartTimeS { get; set; }

        //[AllowHtml]
        //public string TemplateMRM { get; set; }

        //public string EndTimeS { get; set; }



    }

}