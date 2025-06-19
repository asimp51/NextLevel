
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using GRC.Sessions.Dto;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTodolistDto : AuditedEntityDto<int?>
    {

		public string Title { get; set; }
        public List<long?> User { get; set; }
        public virtual int? Type { get; set; }
        public virtual int? Category { get; set; }
        public int? ParentId { get; set; }
        public virtual int? Weightage { get; set; }
        public virtual decimal? WeightagePercentage { get; set; }
        public virtual int? Usability { get; set; }
        public virtual int? Practicality { get; set; }
        public virtual int? Purpose { get; set; }
        public string Description { get; set; }
		 public  ICollection<CreateOrEditTodolistDto> Children {get; set;}
		
		public DateTime? DueDate { get; set; }
		
		
		public int TaskId { get; set; }
		
		
		public int Progress { get; set; }
		
		
		public bool IsCompleted { get; set; }
		
		
		 public long? AssignedTo { get; set; }
		public List<long> UserIds { get; set; }


		public int? ModuleId { get; set; }
		public int? MasterRecordId { get; set; }
		public virtual int? Priority { get; set; }


		public int? Status { get; set; }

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


        public List<dynamic> TodolistUserList { get; set; }
        public List<TodoAssigneeDto> TodoAssignees { get; set; }

        public virtual bool IsArchieve { get; set; }


        public virtual bool Favorite { get; set; }
    }

    public class CreateOrEditTodolistDto1 : EntityDto<int?>
    {
        public List<TodoAssigneeDto> TodoAssignees { get; set; }
        public virtual int? Type { get; set; }
        public virtual int? Category { get; set; }
        public virtual bool IsArchieve { get; set; }

        public virtual int? Usability { get; set; }
        public virtual int? Practicality { get; set; }
        public virtual int? Purpose { get; set; }
        public virtual bool Favorite { get; set; }
        public string Title { get; set; }
        public List<long?> User { get; set; } = new List<long?>();

        public virtual DateTime? Completiondate { get; set; }

        public int? ParentId { get; set; }

        public string Description { get; set; }

        public virtual int? Weightage { get; set; }
        public virtual decimal? WeightagePercentage { get; set; }
        public DateTime? DueDate { get; set; }


        public int TaskId { get; set; }


        public int Progress { get; set; }


        public bool IsCompleted { get; set; }


        public long? AssignedTo { get; set; }
        public List<long> UserIds { get; set; }


        public int? ModuleId { get; set; }
        public int? MasterRecordId { get; set; }
        public virtual int? Priority { get; set; }


        public int? Status { get; set; }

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


        public List<dynamic> TodolistUserList { get; set; }

    }

    public class FolderPermission
    {
        public bool copy { get; set; }
        public bool download { get; set; }
        public bool write { get; set; }
        public bool writeContents { get; set; }
        public bool read { get; set; }
        public bool upload { get; set; }
        public string message { get; set; }
    }

    public class FileData
    {
        public DateTime dateCreated { get; set; }
        public DateTime dateModified { get; set; }
        public DateTime filecreation { get; set; }
        public DateTime filemodification { get; set; }
        public string filterPath { get; set; }
        public bool hasChild { get; set; }
        public string id { get; set; }
        public string fileid { get; set; }

        public bool isFile { get; set; }
        public string name { get; set; }
        public string filename { get; set; }

        public string Hierarchy { get; set; }


        public string parentId { get; set; }
        public int size { get; set; }
        public string type { get; set; }
        public FolderPermission permission { get; set; }
        public string imageUrl { get; set; }
    }
    public class Employee
    {
        public string Id { get; set; }
        public string Icon { get; set; }
        public string ParentId { get; set; }
        public string UserId { get; set; }
        public string DisplayName { get; set; }

        public string Fullname { get; set; }
        public string DesignationTitle { get; set; }
        public string ActivateLogin { get; set; }
        public string ProfilePictureId { get; set; }

        public bool? HasTeam { get; set; } = true;
        public bool? Expanded { get; set; } = true;
        public bool? selectable { get; set; } = true;
        public List<Employee> ChildNodes { get; set; } = new List<Employee>();
    }

    public class Child
    {
        public string Id { get; set; }
        public string UserId { get; set; }

        public string DisplayName { get; set; }
        public string Icon { get; set; }
        public string ParentId { get; set; }
        public string Fullname { get; set; }
        public string DesignationTitle { get; set; }
        public string ActivateLogin { get; set; }
        public string ProfilePictureId { get; set; }

        public bool? HasTeam { get; set; } = true;
        public bool? Expanded { get; set; } = true;
        public bool? selectable { get; set; } = true;
        public List<Employee> ChildNodes { get; set; } = new List<Employee>();
    }
    public class TaskKanban
	{

		public string id { get; set; }
		public string creatorid { get; set; }
		public string title1 { get; set; }
        public string createdon { get; set; }

        public string title { get; set; }
		public string @class { get; set; }

		public string userid { get; set; }
        public string subtaskcount { get; set; }

        public string userimage { get; set; }
		public string username { get; set; }

		public string taskpriority { get; set; }
		public string taskpriorityname { get; set; }
		public List<TaskKanban> item { get; set; }


	}

}