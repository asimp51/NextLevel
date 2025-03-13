using GRC.MOC.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using System;
using GRC.WorkManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using GRC.CAR.Dtos;

namespace GRC.Web.Areas.App.Models.ManagementOfChanges
{
    public class CreateOrEditManagementOfChangeModalViewModel
    {
        public CreateOrEditManagementOfChangeDto ManagementOfChange { get; set; }

        public string UserName { get; set; }
       

        public string UserName2 { get; set; }

        public string TypeOfChangeTitle { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
        // public IEnumerable<Employee> ManagementOfChangeUserList { get; set; }
        public List<ManagementOfChangeUserLookupTableDto> ManagementOfChangeDocumentManagementList { get; set; }

        public List<ManagementOfChangeUserLookupTableDto> ManagementOfChangeUserList { get; set; }

        public List<ManagementOfChangeTypeOfChangeLookupTableDto> ManagementOfChangeTypeOfChangeList { get; set; }
        public List<ManagementOfChangeTypeOfChangeLookupTableDto> ManagementOfChangeRiskCategoryList { get; set; }

        public List<ManagementOfChangeOrganizationUnitLookupTableDto> ManagementOfChangeOrganizationUnitList { get; set; }
        public List<RiskIdentificationDto> RiskIdentification { get; set; }

        public IEnumerable<Employee> ProjectFileUserList { get; set; }

        public List<ProjectFileWorkflowDto> SelectedApproversId { get; set; }
        //public List<CreateOrEditRiskIdentificationDto> RiskIdentification { get; set; }

        public bool IsEditMode => ManagementOfChange.Id.HasValue;
    }
}