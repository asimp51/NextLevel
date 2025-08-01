using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MOC.Dtos
{
    public class GetManagementOfChangeForEditOutput
    {
        public CreateOrEditManagementOfChangeDto ManagementOfChange { get; set; }

        public string UserName { get; set; }

        public string UserName2 { get; set; }

        public string TypeOfChangeTitle { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string MOCCategoryTitle { get; set; }

        public string MOCSubCategoryTitle { get; set; }

    }
}