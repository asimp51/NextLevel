using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;
using GRC.Inspection;

namespace GRC.Inpection
{
    [Table("Inspections")]
    [Audited]
    public class Inspection : Entity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Title { get; set; }

        public virtual DateTime Date { get; set; }

        public virtual string Purpose { get; set; }

        public virtual int? Status { get; set; }

        public virtual int? ChecklistId { get; set; }

        /// <summary>
        /// JSON data containing the checklist structure with answers, files, and communications.
        /// This is a copy from ChecklistDetail.JsonData when checklist is attached.
        /// </summary>
        public virtual string JsonData { get; set; }

        /// <summary>
        /// JSON data containing report settings for this inspection (overrides checklist defaults).
        /// Example: {"header":true,"details":true,"summary":true,"questions":true,"notes":true,"media":true,"actions":true,"signatures":true,"footer":true}
        /// </summary>
        public virtual string ReportSettings { get; set; }

        public virtual string Shift { get; set; }

        public virtual string ExternalUser { get; set; }

        public virtual string FilePath { get; set; }

        public virtual string FileExtension { get; set; }

        public virtual string InternalUser { get; set; }

        public virtual string FileName { get; set; }

        public virtual int? FileSize { get; set; }

        public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

        public virtual int? InspectionTypeId { get; set; }

        [ForeignKey("InspectionTypeId")]
        public InpectionType InspectionTypeFk { get; set; }

        public virtual int? InspectionLocationId { get; set; }

        [ForeignKey("InspectionLocationId")]
        public InspectionLocation InspectionLocationFk { get; set; }

    }
}