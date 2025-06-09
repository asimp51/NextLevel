using GRC.LookUps;
using Abp.Organizations;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;
using GRC.ObjectiveManagement.Dtos;
using System.Linq;
using Abp.Collections.Extensions;
using System.Text.Json.Serialization;
using Abp.Extensions;

namespace GRC.ObjectiveManagement
{
	[Table("Objectives")]
    public class Objective : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
	{
			public int? TenantId { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public int? LocationId { get; set; }
        public virtual string Description { get; set; }
        public virtual int? Weightage { get; set; }
        public virtual decimal? WeightagePercentage { get; set; }

        public virtual bool IsArchieve { get; set; }
		public virtual bool IsLinked { get; set; }
        public virtual bool IsLinkedToStrategy { get; set; }
        public virtual bool IsLinkedToUN { get; set; }

        public virtual bool IsLinkedToObjective{ get; set; }


        public virtual bool Favorite { get; set; }

		public virtual string Score { get; set; }
        public virtual string CurrencyName { get; set; }

        public virtual int? Currency { get; set; }
        public virtual decimal? BudgetAllocated { get; set; }

        public virtual decimal? BudgetForcast { get; set; }
        public virtual decimal? BudgetUtilized { get; set; }
        public virtual decimal? BudgetAvailable { get; set; }

        public virtual string ObjectivePeriod { get; set; }
		
		public virtual DateTime? FromDate { get; set; }
		
		public virtual DateTime? ToDate { get; set; }
		
		public virtual int? IsQuarterly { get; set; }
		
		public virtual int? Progress { get; set; }
		
		public virtual int? IsTeam { get; set; }
		public virtual int? Type { get; set; }


		public virtual int? ObjectiveLevelId { get; set; }
		
        [ForeignKey("ObjectiveLevelId")]
		public ObjectiveLevel ObjectiveLevelFk { get; set; }


        public virtual int? ProjectId { get; set; }

        [ForeignKey("ProjectId")]
        public ObjectiveLevel ObjectiveProjectLevelFk { get; set; }

        public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }
		
		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
		public virtual int? TeamId { get; set; }
		
        [ForeignKey("TeamId")]
		public TblTeam TeamFk { get; set; }
        public virtual string Title { get; set; }

        public virtual int? ResultType { get; set; }

        public virtual string ResultTypeName { get; set; }

        public virtual string StartValue { get; set; }

        public virtual string TargetValue { get; set; }

        public virtual int? Status { get; set; }


        public virtual DateTime? DueDate { get; set; }
        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }
        public virtual int? Duration { get; set; }


        public virtual long? AssignedTo { get; set; }

        [ForeignKey("AssignedTo")]
        public User AssignedToFk { get; set; }


        public virtual int? ParentId { get; set; }

        public virtual int? CategoryId { get; set; }

        public virtual int? LookAhead { get; set; }


        public List<LinkedObjective> LinkedObjectives { get; set; }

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
        public virtual Objective Parent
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
        public virtual ICollection<Objective> Children
        {
            get;
            set;
        }


        public Objective(int? parentId = null)
        {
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

            return numbers.Select((int number) => number.ToString(new string('0', 6))).JoinAsString(".");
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