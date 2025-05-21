using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Abp.Organizations;
using GRC.LookUps.Dtos;
using GRC.TrainingManagement.Dtos;

namespace GRC.Authorization.Users.Dto
{
    public class UserListDto : EntityDto<long>, IPassivable, IHasCreationTime
    {
        public string Name { get; set; }

        public string Surname { get; set; }

        public string UserName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }

        public string EmailAddress { get; set; }

        public string PhoneNumber { get; set; }

        public Guid? ProfilePictureId { get; set; }

        public bool IsEmailConfirmed { get; set; }
        public LTDesignationDto LTDesignationFk { get; set; }

        public OrganizationUnit OrganizationUnitFk { get; set; }

        public List<UserListRoleDto> Roles { get; set; }

        public virtual int RoleCount { get; set; }
        public virtual int? TrainingCount { get; set; }
        public List<TrainingDto> TrainingList { get; set; }

        public virtual int? PersonnelCount { get; set; }
        public bool IsActive { get; set; }

        public DateTime CreationTime { get; set; }
        //
        // Summary:
        //     Return full name (Name Surname )
        public  string FullName => Name + " " + Surname;

    }
}