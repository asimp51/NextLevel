
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;

namespace GRC.MRM.Dtos
{
    public class TodolistDto : AuditedEntityDto
    {
		public string Title { get; set; }
        public  string AutoCode { get; set; }

        public virtual DateTime? Completiondate { get; set; }

        public string Description { get; set; }

		public DateTime? DueDate { get; set; }

		public int? ModuleId { get; set; }
		public int? MasterRecordId { get; set; }
		public virtual int? Priority { get; set; }

        public string PriorityName { get; set; }

        public int? Progress { get; set; }
		public int? Status { get; set; }

		public bool IsCompleted { get; set; }


		 public long? AssignedTo { get; set; }

		public virtual string FilePath { get; set; }
        public virtual string StatusName { get; set; }
        public int SubTaskCount { get; set; }
        public int FileAttachedCount { get; set; }
        public int CommentCount { get; set; }
        public string UserName { get; set; }
        public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }
        public virtual string CreatedOn { get; set; }

        public virtual int? FileSize { get; set; }
        public virtual int? RId { get; set; }

        public virtual string Color { get; set; }

		public UserEditDto AssignedToFk { get; set; }
        public List<UserListDto> Assignees { get; set; }

        public List<UserEditDto> TodoAssignees { get; set; }

        public virtual bool IsArchieve { get; set; }


        public virtual bool Favorite { get; set; }

    }


    public class MyTodolistDto 
    {
        


        public string Description { get; set; }

        public DateTime? DueDate { get; set; }


        public string PriorityName { get; set; }

        
    }
    public class DashboardTodolistDto 
    {
        public string Title { get; set; }

        public string Description { get; set; }

        [Display(Name = "Due Date")]
        public DateTime? DueDate { get; set; }
        [Display(Name = "Completion Date")]
        public DateTime? Completiondate { get; set; }
        [Display(Name = "Creation Date")]
        public DateTime? CreationDate { get; set; }

        public string Priority { get; set; }
        public string Department { get; set; }


        public int? Progress { get; set; }
        public string Status { get; set; }


        [Display(Name = "Assigned To")]
        public string AssignedTo { get; set; }
        [Display(Name = "Assigned By")]
        public string AssignedBy { get; set; }



    }

    public class DashboardDocumentDto
    {
        [Display(Name = "Document Name")]
        public string DocumentName { get; set; }

        [Display(Name = "Document No")]
        public string DocumentNo { get; set; }

        [Display(Name = "Approval Date / Rejection Date")]
        public DateTime? ApprovalDate { get; set; }

        [Display(Name = "Resolution")]
        public string Resolution { get; set; }

        [Display(Name = "Id")]
        public int Id { get; set; }

        [Display(Name = "ParentId")]
        public int ParentId { get; set; }

        [Display(Name = "Creation Date")]
        public DateTime? CreationDate { get; set; }

        [Display(Name = "Resolution Status")]
        public string ResolutionStatus { get; set; }
        public string Department { get; set; }


        [Display(Name = "Document Type")]
        public string DocumentType { get; set; }

        [Display(Name = "User Decision")]
        public string UserDecision { get; set; }

        [Display(Name = "Decision Maker")]
        public string DecisionMaker { get; set; }

        [Display(Name = "Author")]
        public string Author { get; set; }
        [Display(Name = "Document Category")]
        public string DocumentCategory { get; set; }



    }


}