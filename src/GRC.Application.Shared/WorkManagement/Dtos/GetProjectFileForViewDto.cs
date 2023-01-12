using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectFileForViewDto
    {
		public ProjectFileDto ProjectFile { get; set; }

		public string ProjectName { get; set;}
        public string FullName { get; set; }

        public string ApprovalStatusName { get; set; }
       
        public DateTime? LastModificationTime
        {
            get;
            set;
        }
        public byte[] Bytes { get; set; }

        public string ContentType { get; set; }

        public string FileExtension { get; set; }

        public string FileName { get; set; }

        public long? FileSize { get; set; }
        public bool ActivateFlow { get; set; }
        public virtual List<ProjectFileDto> ProjectFiles { get; set; }

       

    }
}