using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Authorization.Users;
using Abp.Domain.Entities;
using GRC.Inspection.Dtos;
using GRC.MRM.Dtos;

namespace GRC.Authorization.Users.Dto
{
    //Mapped to/from User in CustomDtoMapper
    public class UserEditDto : IPassivable
    {
        /// <summary>
        /// Set null to create a new user. Set user's Id to update a user
        /// </summary>
            public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();

        public long? Id { get; set; }

        public int? DesignationId { get; set; }
        public long? OrganizationUnitId { get; set; }
        public long? ParentOrganizationUnitId { get; set; }
        public List<long?> Managers { get; set; }

        public long? ManagerId { get; set; }
        public string ManagerIds { get; set; }

        public string DesignationName { get; set; }
        public string OrganizationUnitName{ get; set; }
        public string ManagerName { get; set; }
        public List<TodolistDto> UserDocTask { get; set; }

        public string FullName { get; set; }

        [Required]
        [StringLength(AbpUserBase.MaxNameLength)]
        public string Name { get; set; }

        [Required]
        [StringLength(AbpUserBase.MaxSurnameLength)]
        public string Surname { get; set; }

        [Required]
        [StringLength(AbpUserBase.MaxUserNameLength)]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(AbpUserBase.MaxEmailAddressLength)]
        public string EmailAddress { get; set; }

        [StringLength(UserConsts.MaxPhoneNumberLength)]
        public string PhoneNumber { get; set; }

        // Not used "Required" attribute since empty value is used to 'not change password'
        [StringLength(AbpUserBase.MaxPlainPasswordLength)]
        [DisableAuditing]
        public string Password { get; set; }
        public string Signature { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? DOJ { get; set; }
        public int? Age { get; set; }
        public bool IsActive { get; set; }
        public string EmployeesNo { get; set; }
        public string ContactMobileNo { get; set; }
        public string ContactOfficeNo { get; set; }

        public int? Sex { get; set; }
        public bool ShouldChangePasswordOnNextLogin { get; set; }

        public virtual bool IsTwoFactorEnabled { get; set; }

        public virtual bool IsLockoutEnabled { get; set; }
        public virtual bool ActivateLogin { get; set; }
        public virtual Guid? ProfilePictureId { get; set; }


    }
}