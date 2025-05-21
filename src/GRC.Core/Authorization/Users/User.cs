
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Authorization.Users;
using Abp.Extensions;
using Abp.Organizations;
using Abp.Timing;
using GRC.LookUps;

namespace GRC.Authorization.Users
{
    /// <summary>
    /// Represents a user in the system.
    /// </summary>
    public class User : AbpUser<User>
    {
        public virtual Guid? ProfilePictureId { get; set; }

        public virtual bool ShouldChangePasswordOnNextLogin { get; set; }

        public DateTime? SignInTokenExpireTimeUtc { get; set; }

        public string SignInToken { get; set; }

        public string GoogleAuthenticatorKey { get; set; }
        public string RecoveryCode { get; set; }

        public List<UserOrganizationUnit> OrganizationUnits { get; set; }

        //Can add application specific user properties here
        public string Signature { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public string ContactMobileNo { get; set; }
        public string ContactOfficeNo { get; set; }
        public int? LocationId { get; set; }
        public int? Sex { get; set; }

        public virtual int? DesignationId { get; set; }
        [ForeignKey("DesignationId")]
        public LTDesignation LTDesignationFk { get; set; }
        public virtual long? ManagerId { get; set; }
        public virtual string ManagerIds { get; set; }

        public virtual int? Status { get; set; }

        public DateTime? DOB { get; set; }
        public DateTime? DOJ { get; set; }
        public  int? Age { get; set; }

        public virtual bool ActivateLogin { get; set; }

        public override string FullName => Name + " " + Surname;

        public long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFK { get; set; }

        public long? ParentOrganizationUnitId { get; set; }
        public int? OrganizationUnitLogo { get; set; }


        public User()
        {
            IsLockoutEnabled = true;
            IsTwoFactorEnabled = true;
        }

        /// <summary>
        /// Creates admin <see cref="User"/> for a tenant.
        /// </summary>
        /// <param name="tenantId">Tenant Id</param>
        /// <param name="emailAddress">Email address</param>
        /// <returns>Created <see cref="User"/> object</returns>
        public static User CreateTenantAdminUser(int tenantId, string emailAddress)
        {
            var user = new User
            {
                TenantId = tenantId,
                UserName = AdminUserName,
                Name = AdminUserName,
                Surname = AdminUserName,
                EmailAddress = emailAddress,
                ActivateLogin=true,
                Roles = new List<UserRole>(),
                OrganizationUnits = new List<UserOrganizationUnit>()
            };

            user.SetNormalizedNames();

            return user;
        }

        public override void SetNewPasswordResetCode()
        {
            /* This reset code is intentionally kept short.
             * It should be short and easy to enter in a mobile application, where user can not click a link.
             */
            PasswordResetCode = Guid.NewGuid().ToString("N").Truncate(10).ToUpperInvariant();
        }

        public void Unlock()
        {
            AccessFailedCount = 0;
            LockoutEndDateUtc = null;
        }

        public void SetSignInToken()
        {
            SignInToken = Guid.NewGuid().ToString();
            SignInTokenExpireTimeUtc = Clock.Now.AddMinutes(1).ToUniversalTime();
        }
    }
}