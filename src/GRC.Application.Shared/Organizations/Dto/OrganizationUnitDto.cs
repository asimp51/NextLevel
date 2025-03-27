using Abp.Application.Services.Dto;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System;

namespace GRC.Organizations.Dto
{
    public class OrganizationUnitDto : AuditedEntityDto<long>
    {
        public long? ParentId { get; set; }

        public  Guid? LogoId { get; set; }
        public virtual byte[] Bytes { get; set; }
        public virtual string Image { get; set; }


        public string LogoFileType { get; set; }
        public string Code { get; set; }

        public string DisplayName { get; set; }

        public int UserCount { get; set; }

        public int MemberCount { get; set; }
        
        public int RoleCount { get; set; }
    }

    public class OUListItem
    {
     
        public OUListGroup Group { get; set; }
      
        public string Text { get; set; }

        public string Value { get; set; }
    }
    //
    // Summary:
    //     Represents the optgroup HTML element and its attributes. In a select list, multiple
    //     groups with the same name are supported. They are compared with reference equality.
    public class OUListGroup
    {
         public string Name { get; set; }
    }
}