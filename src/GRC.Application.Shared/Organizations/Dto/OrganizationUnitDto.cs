using Abp.Application.Services.Dto;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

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

        public virtual string Vision { get; set; }

        public virtual string Mission { get; set; }
        public virtual string Values { get; set; }
        public virtual string Sectors { get; set; }
        public virtual int? Sector { get; set; }

        public virtual string QualityPolicy { get; set; }

        public virtual string Scope { get; set; }

        public virtual string Products { get; set; }

        public virtual int? CompanySize { get; set; }
        public virtual int? CountryId { get; set; }
        public virtual string Address { get; set; }

        public virtual string Locations { get; set; }
        public virtual string OrganizationalChart { get; set; }
        public virtual string Sections { get; set; }
        public virtual string Stakeholders { get; set; }

        public virtual string Standards { get; set; }

        public virtual string PESTEL { get; set; }
        public virtual string PESTELAnalyses { get; set; }

        public virtual string SWOT { get; set; }
        public virtual string SWOTAnalyses { get; set; }

        public List<Locations> LocationsList { get; set; }
        public List<Standards> StandardsList { get; set; }
        public virtual string PESTELData { get; set; }
        public virtual string SWOTData { get; set; }

    }
    public class Standards
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Scope { get; set; }
        public string Applicability { get; set; }
        public string IntendedResult { get; set; }

    }
    public class Locations
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Country { get; set; }
        public string Address { get; set; }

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

    public class GetOrganizationUnitForEditOutput
    {
        public OrganizationUnitDto ContextOfOrganization { get; set; }
        public List<Locations> LocationsList { get; set; }
        public List<Standards> StandardsList { get; set; }

    }
}