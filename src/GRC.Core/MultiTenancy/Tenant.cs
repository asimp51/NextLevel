using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;
using Abp.Collections.Extensions;
using Abp.Extensions;
using Abp.MultiTenancy;
using Abp.Timing;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Editions;
using GRC.MRM;
using GRC.MultiTenancy.Payments;

namespace GRC.MultiTenancy
{
    /// <summary>
    /// Represents a Tenant in the system.
    /// A tenant is a isolated customer for the application
    /// which has it's own users, roles and other application entities.
    /// </summary>
    public class Tenant : AbpTenant<User>
    {
        public const int MaxLogoMimeTypeLength = 64;
        public const int MaxDescriptionLength = 64 * 1024; //64KB

        //Can add application specific tenant properties here

        public int? FinancialYearMonth { get; set; }
        public int? StartDayOfWeek { get; set; }

        public virtual int? FileStorageProvider { get; set; }
        public virtual decimal? FileStorageSpace { get; set; }
        public virtual int? Currency { get; set; }

        public virtual int? SectorId { get; set; }
        public virtual int? ParentId { get; set; }
        public virtual bool IsCompany { get; set; }


        [ForeignKey("SectorId")]
        public Sector SectorFk { get; set; }
        public virtual string ClientKeyId { get; set; }
        public virtual string ClientKeySecret { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string Vision { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string Mission { get; set; }
        [MaxLength(MaxDescriptionLength)]
        public virtual string Values { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string QualityPolicy { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string Question { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string Answer { get; set; }

        public virtual string BusinessPlanFilePath  { get; set; }


        public DateTime? SubscriptionEndDateUtc { get; set; }

        public bool IsInTrialPeriod { get; set; }

        public virtual Guid? CustomCssId { get; set; }

        public virtual Guid? LogoId { get; set; }

        [MaxLength(MaxLogoMimeTypeLength)]
        public virtual string LogoFileType { get; set; }

        public SubscriptionPaymentType SubscriptionPaymentType { get; set; }

        protected Tenant()
        {

        }

        public Tenant(string tenancyName, string name)
            : base(tenancyName, name)
        {

        }

        public virtual bool HasLogo()
        {
            return LogoId != null && LogoFileType != null;
        }

        public void ClearLogo()
        {
            LogoId = null;
            LogoFileType = null;
        }

        public void UpdateSubscriptionDateForPayment(PaymentPeriodType paymentPeriodType, EditionPaymentType editionPaymentType)
        {
            switch (editionPaymentType)
            {
                case EditionPaymentType.NewRegistration:
                case EditionPaymentType.BuyNow:
                    {
                        SubscriptionEndDateUtc = Clock.Now.ToUniversalTime().AddDays((int)paymentPeriodType);
                        break;
                    }
                case EditionPaymentType.Extend:
                    ExtendSubscriptionDate(paymentPeriodType);
                    break;
                case EditionPaymentType.Upgrade:
                    if (HasUnlimitedTimeSubscription())
                    {
                        SubscriptionEndDateUtc = Clock.Now.ToUniversalTime().AddDays((int)paymentPeriodType);
                    }
                    break;
                default:
                    throw new ArgumentException();
            }
        }

        private void ExtendSubscriptionDate(PaymentPeriodType paymentPeriodType)
        {
            if (SubscriptionEndDateUtc == null)
            {
                throw new InvalidOperationException("Can not extend subscription date while it's null!");
            }

            if (IsSubscriptionEnded())
            {
                SubscriptionEndDateUtc = Clock.Now.ToUniversalTime();
            }

            SubscriptionEndDateUtc = SubscriptionEndDateUtc.Value.AddDays((int)paymentPeriodType);
        }

        private bool IsSubscriptionEnded()
        {
            return SubscriptionEndDateUtc < Clock.Now.ToUniversalTime();
        }

        public int CalculateRemainingHoursCount()
        {
            return SubscriptionEndDateUtc != null
                ? (int)(SubscriptionEndDateUtc.Value - Clock.Now.ToUniversalTime()).TotalHours //converting it to int is not a problem since max value ((DateTime.MaxValue - DateTime.MinValue).TotalHours = 87649416) is in range of integer.
                : 0;
        }

        public bool HasUnlimitedTimeSubscription()
        {
            return SubscriptionEndDateUtc == null;
        }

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
        public virtual Tenant Parent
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
        public virtual ICollection<Tenant> Children
        {
            get;
            set;
        }

     
        public Tenant(int? parentId = null)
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