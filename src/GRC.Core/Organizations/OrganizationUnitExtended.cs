using Abp.Organizations;
using GRC.Authorization.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GRC.Organizations
{
    public class OrganizationUnitExtended : OrganizationUnit
    {
        public virtual long? HOD { get; set; }

        [ForeignKey("HOD")]
        public virtual User User { get; set; }

       
    }
}
