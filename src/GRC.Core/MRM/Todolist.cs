using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Abp.Collections.Extensions;
using System.Linq;
using Abp.Extensions;

namespace GRC.MRM
{
	[Table("Todolists")]
    [Audited]
    public class Todolist : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        public virtual int? ParentId { get; set; }
        public virtual int? Type { get; set; }
        public virtual int? Category { get; set; }
        public virtual int? Weightage { get; set; }
        public virtual decimal? WeightagePercentage { get; set; }



        [Required]
		public virtual string Title { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual string TaskHistory { get; set; }

        public virtual string Description { get; set; }
        public virtual DateTime? Startdate { get; set; }
        public virtual DateTime? Completiondate { get; set; }
        public virtual int? Duration { get; set; }

        public virtual DateTime? DueDate { get; set; }
		
		public virtual int? ModuleId { get; set; }

		public virtual int? MasterRecordId { get; set; }

		public virtual int? Progress { get; set; }
		public virtual int? Priority { get; set; }

		public virtual int? Status { get; set; }

		public virtual bool IsCompleted { get; set; }

        public virtual int? Usability { get; set; }
        public virtual int? Practicality { get; set; }
        public virtual int? Purpose { get; set; }
        public virtual long? AssignedTo { get; set; }
		
        [ForeignKey("AssignedTo")]
		public User AssignedToFk { get; set; }

        public List<TodoAssignee> TodoAssignees { get; set; }

        public virtual bool IsArchieve { get; set; }
     

        public virtual bool Favorite { get; set; }


        public virtual string ContentType { get; set; }

        public virtual string FilePath { get; set; }

		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }
		public virtual string Color { get; set; }
        //
        // Summary:
        //     Maximum depth of an UO hierarchy.
        public const int MaxDepth = 26;

        //
        // Summary:
        //     Length of a code unit between dots.
        public const int CodeUnitLength = 5;

        //
        // Summary:
        //     Maximum length of the Abp.Organizations.OrganizationUnit.Code property.
        public const int MaxCodeLength = 95;




        [ForeignKey("ParentId")]
        public virtual Todolist Parent
        {
            get;
            set;
        }


        //
        // Summary:
        //     Hierarchical Code of this organization unit. Example: "00001.00042.00005". This
        //     is a unique code for a Tenant. It's changeable if OU hierarch is changed.
        [Required]
        [StringLength(95)]
        public virtual string Code
        {
            get;
            set;
        }



        //
        // Summary:
        //     Children of this OU.
        [JsonIgnore]
        public virtual ICollection<Todolist> Children
        {
            get;
            set;
        }

        //
        // Summary:
        //     Initializes a new instance of the Abp.Organizations.OrganizationUnit class.
        public Todolist()
        {
        }

        public Todolist(int? tenantId, long? assignedTo, int? parentId = null)
        {
            TenantId = tenantId;
            AssignedTo = assignedTo;
            ParentId = parentId;
        }

        //
        // Summary:
        //     Creates code for given numbers. Example: if numbers are 4,2 then returns "00004.00002";
        //
        // Parameters:
        //   numbers:
        //     Numbers
        public static string CreateCode(params int[] numbers)
        {
            if (numbers.IsNullOrEmpty())
            {
                return null;
            }

            return numbers.Select((int number) => number.ToString(new string('0', 5))).JoinAsString(".");
        }

        //
        // Summary:
        //     Appends a child code to a parent code. Example: if parentCode = "00001", childCode
        //     = "00042" then returns "00001.00042".
        //
        // Parameters:
        //   parentCode:
        //     Parent code. Can be null or empty if parent is a root.
        //
        //   childCode:
        //     Child code.
        public static string AppendCode(string parentCode, string childCode)
        {
            if (childCode.IsNullOrEmpty())
            {
                throw new ArgumentNullException("childCode", "childCode can not be null or empty.");
            }

            if (parentCode.IsNullOrEmpty())
            {
                return childCode;
            }

            return parentCode + "." + childCode;
        }

        //
        // Summary:
        //     Gets relative code to the parent. Example: if code = "00019.00055.00001" and
        //     parentCode = "00019" then returns "00055.00001".
        //
        // Parameters:
        //   code:
        //     The code.
        //
        //   parentCode:
        //     The parent code.
        public static string GetRelativeCode(string code, string parentCode)
        {
            if (code.IsNullOrEmpty())
            {
                throw new ArgumentNullException("code", "code can not be null or empty.");
            }

            if (parentCode.IsNullOrEmpty())
            {
                return code;
            }

            if (code.Length == parentCode.Length)
            {
                return null;
            }

            return code.Substring(parentCode.Length + 1);
        }

        //
        // Summary:
        //     Calculates next code for given code. Example: if code = "00019.00055.00001" returns
        //     "00019.00055.00002".
        //
        // Parameters:
        //   code:
        //     The code.
        public static string CalculateNextCode(string code)
        {
            if (code.IsNullOrEmpty())
            {
                throw new ArgumentNullException("code", "code can not be null or empty.");
            }

            string parentCode = GetParentCode(code);
            string lastUnitCode = GetLastUnitCode(code);
            return AppendCode(parentCode, CreateCode(Convert.ToInt32(lastUnitCode) + 1));
        }

        //
        // Summary:
        //     Gets the last unit code. Example: if code = "00019.00055.00001" returns "00001".
        //
        // Parameters:
        //   code:
        //     The code.
        public static string GetLastUnitCode(string code)
        {
            if (code.IsNullOrEmpty())
            {
                throw new ArgumentNullException("code", "code can not be null or empty.");
            }

            return code.Split(new char[1]
            {
                '.'
            })[^1];
        }

        //
        // Summary:
        //     Gets parent code. Example: if code = "00019.00055.00001" returns "00019.00055".
        //
        // Parameters:
        //   code:
        //     The code.
        public static string GetParentCode(string code)
        {
            if (code.IsNullOrEmpty())
            {
                throw new ArgumentNullException("code", "code can not be null or empty.");
            }

            string[] array = code.Split(new char[1]
            {
                '.'
            });
            if (array.Length == 1)
            {
                return null;
            }

            return array.Take(array.Length - 1).JoinAsString(".");
        }

    }
}