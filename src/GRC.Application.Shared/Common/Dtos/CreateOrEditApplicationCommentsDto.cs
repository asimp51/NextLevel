
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditApplicationCommentsDto : EntityDto<int?>
    {

		public string Comment { get; set; }
		
		
		public int MasterRecordId { get; set; }
		
		
		public string ModuleName { get; set; }
		
		
		public string ModuleId { get; set; }
		
		
		public string Username { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public int ParentId { get; set; }
		
		
		public string Latitude { get; set; }
		
		
		public string Longitude { get; set; }
		
		
		public string Coordinates { get; set; }
		
		

    }
}