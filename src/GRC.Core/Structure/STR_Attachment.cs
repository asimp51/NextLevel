using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Structure
{
   
    public partial class STR_Attachment : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public byte[] AttachedFile { get; set; }

        [StringLength(50)]
        public string RefAttachment { get; set; }

        [NotMapped]
        public String PhotoURL { get { return "data:image/gif;base64," + Convert.ToBase64String(this.AttachedFile); } }




    }
}
