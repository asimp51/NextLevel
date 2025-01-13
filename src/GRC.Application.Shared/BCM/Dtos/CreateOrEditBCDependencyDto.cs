using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCDependencyDto : EntityDto<int?>
    {

        [Required]
        public string DependencyType { get; set; }

        public string Description { get; set; }

        public string Comments { get; set; }

        public string Processes { get; set; }

        public string Activity { get; set; }

        public string Vendors { get; set; }

        public string UpDepartments { get; set; }

        public string DNDepartments { get; set; }

        public string EActivity { get; set; }

        public string UActivity { get; set; }

        public string DActivity { get; set; }

        public string EComments { get; set; }

        public string DComments { get; set; }

        public string UComments { get; set; }

        public int? BIProcessId { get; set; }

    }
}