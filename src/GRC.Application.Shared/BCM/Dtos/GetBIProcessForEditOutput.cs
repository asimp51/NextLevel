using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBIProcessForEditOutput
    {
        public CreateOrEditBIProcessDto BIProcess { get; set; }

        public string BIDepartmentDepartment { get; set; }

    }
}