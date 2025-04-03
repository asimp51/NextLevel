using Abp.Organizations;
using GRC.Authorization.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GRC.Organizations
{
    public class OrganizationUnitExtended : OrganizationUnit
    {
        public const int MaxLogoMimeTypeLength = 64;
        public const int MaxDescriptionLength = 64 * 1024; //64KB

        //public virtual long? HOD { get; set; }

        //[ForeignKey("HOD")]
        //public virtual User User { get; set; }

        public virtual Guid? LogoId { get; set; }

        [MaxLength(MaxLogoMimeTypeLength)]
        public virtual string LogoFileType { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string Vision { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string Mission { get; set; }
        [MaxLength(MaxDescriptionLength)]
        public virtual string Values { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string QualityPolicy { get; set; }
        [NotMapped]
        public virtual string Discriminator { get; set; }

        
        public OrganizationUnitExtended(int? tenantId, string displayName, long? parentId = null)
        {
            TenantId = tenantId;
            DisplayName = displayName;
            ParentId = parentId;
        }

    }
}
