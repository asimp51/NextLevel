using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GRC.MRM.Dtos
{
    public class TodolistTaskIncidentDto
    {
        public int Id { get; set; }
        public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        public virtual int? ParentId { get; set; }
        public virtual int? Type { get; set; }
        public virtual int? Category { get; set; }
        public virtual int? Weightage { get; set; }
        public virtual decimal? WeightagePercentage { get; set; }



        [Required]
        public virtual string Title { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual string TaskHistory { get; set; }

        public virtual string Description { get; set; }
        public virtual DateTime? Startdate { get; set; }
        public virtual DateTime? Completiondate { get; set; }
        public virtual int? Duration { get; set; }

        public virtual DateTime? DueDate { get; set; }

        public virtual int? ModuleId { get; set; }

        public virtual int? MasterRecordId { get; set; }

        public virtual int? Progress { get; set; }
        public virtual int? Priority { get; set; }

        public virtual int? Status { get; set; }

        public virtual bool IsCompleted { get; set; }


        public virtual long? AssignedTo { get; set; }

        public virtual bool IsArchieve { get; set; }


        public virtual bool Favorite { get; set; }


        public virtual string ContentType { get; set; }

        public virtual string FilePath { get; set; }

        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

        public virtual int? FileSize { get; set; }
        public virtual string Color { get; set; }
        public string AssignedName { get; set; }
    }
}
