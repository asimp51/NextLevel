using System;
using System.ComponentModel.DataAnnotations;

namespace GRC.Dto
{
    public class FileDto
    {
        [Required]
        public string FileName { get; set; }

        public string FileType { get; set; }

        [Required]
        public string FileToken { get; set; }

        public virtual long? OrganizationUnitId { get; set; }
        public virtual long? UserId { get; set; }
        public virtual int? Id { get; set; }
        public string FileExtention { get; set; }


        public FileDto()
        {
            
        }

        public FileDto(string fileName, string fileType)
        {
            FileName = fileName;
            FileType = fileType;
            FileToken = Guid.NewGuid().ToString("N");
        }
    }

    public class LogoDto
    {
    

        public virtual long? OrganizationUnitId { get; set; }
        public virtual long? UserId { get; set; }


     
      
    }
}