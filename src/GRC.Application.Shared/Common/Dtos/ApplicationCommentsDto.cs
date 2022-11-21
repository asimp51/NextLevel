
using System;
using Abp.Application.Services.Dto;

namespace GRC.Common.Dtos
{
    public class ApplicationCommentsDto : EntityDto
    {
		public string Comment { get; set; }

		public int MasterRecordId { get; set; }

		public string ModuleName { get; set; }

		public byte[] Bytes { get; set; }

		public string ContentType { get; set; }

		public string FileExtension { get; set; }

		public string FileName { get; set; }

		public long FileSize { get; set; }

		public int ModuleId { get; set; }

		public string FilePath { get; set; }

		public int ParentId { get; set; }

		public string Latitude { get; set; }

		public string Longitude { get; set; }

		public string Coordinates { get; set; }
		 public string TimeAgo { get; set; }

		public int? ReadState { get; set; }

		public int? ReceiverReadState { get; set; }


		 public long? UserId { get; set; }

		 		 public long? TargetUserId { get; set; }

		public DateTime CreationTime { get; set; }

	}
}