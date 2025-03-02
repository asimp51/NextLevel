
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditApplicationCommentsDto : EntityDto<int?>
    {

		public string Comment { get; set; }
		
		
		public int? MasterRecordId { get; set; }
		
		
		public string ModuleName { get; set; }
		
		
		public int? ModuleId { get; set; }


		public virtual byte[] Bytes { get; set; }

		public virtual string ContentType { get; set; }

		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual long FileSize { get; set; }

		public int ParentId { get; set; }
		
		
		public string Latitude { get; set; }
		
		
		public string Longitude { get; set; }
		
		
		public string Coordinates { get; set; }
		
		
		public int? ReadState { get; set; }
		
		
		public int? ReceiverReadState { get; set; }
		
		
		 public long? UserId { get; set; }
		 
		 		 public long? TargetUserId { get; set; }
		 
		 
    }
}