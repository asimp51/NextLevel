using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Common
{
    [Table("Sectors")]
    public class Sector : FullAuditedEntity
    {

        public virtual string Title { get; set; }

        public virtual string Description { get; set; }

    }
}