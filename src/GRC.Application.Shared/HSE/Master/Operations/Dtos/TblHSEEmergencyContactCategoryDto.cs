
using System;
using Abp.Application.Services.Dto;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class TblHSEEmergencyContactCategoryDto : EntityDto
    {
		public string EmergencyContactCategoryName { get; set; }

		public bool IsActive { get; set; }



    }
}