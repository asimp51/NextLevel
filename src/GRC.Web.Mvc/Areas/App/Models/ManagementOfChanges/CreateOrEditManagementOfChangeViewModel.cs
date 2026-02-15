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
        public List<ManagementOfChangeTypeOfChangeLookupTableDto> ManagementOfChangeMOCCategoryList { get; set; }
        public List<ManagementOfChangeTypeOfChangeLookupTableDto> ManagementOfChangeMOCSubCategoryList { get; set; }
        public List<ManagementOfChangeTypeOfChangeLookupTableDto> ManagementOfChangeBIProcessList { get; set; }

        public List<ManagementOfChangeTypeOfChangeLookupTableDto> ManagementOfChangeVendorList { get; set; }

        public List<ManagementOfChangeTypeOfChangeLookupTableDto> ManagementOfChangeSoftwareList { get; set; }

        public List<ManagementOfChangeOrganizationUnitLookupTableDto> ManagementOfChangeOrganizationUnitList { get; set; }
        public List<RiskIdentificationDto> RiskIdentification { get; set; }

        public IEnumerable<Employee> ProjectFileUserList { get; set; }

        public List<ProjectFileWorkflowDto> SelectedApproversId { get; set; }
        //public List<CreateOrEditRiskIdentificationDto> RiskIdentification { get; set; }

        public List<SelectListItem> ChangePriorityList { get; private set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "", Text = "Select Priority" },
            new SelectListItem { Value = "1", Text = "Low (No immediate impact)" },
            new SelectListItem { Value = "2", Text = "Medium (Important but not urgent)" },
            new SelectListItem { Value = "3", Text = "High (Time sensitive)" },
            new SelectListItem { Value = "4", Text = "Critical (Immediate action required)" }
        };

        public List<SelectListItem> CurrencyList { get; private set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "USD", Text = "USD ($)" },
            new SelectListItem { Value = "EUR", Text = "EUR (€)" },
            new SelectListItem { Value = "GBP", Text = "GBP (£)" },
            new SelectListItem { Value = "SAR", Text = "SAR (﷼)" },
            new SelectListItem { Value = "AED", Text = "AED (د.إ)" },
            new SelectListItem { Value = "BHD", Text = "BHD (.د.ب)" },
            new SelectListItem { Value = "INR", Text = "INR (₹)" },
            new SelectListItem { Value = "PKR", Text = "PKR (₨)" },
            new SelectListItem { Value = "JPY", Text = "JPY (¥)" },
            new SelectListItem { Value = "CNY", Text = "CNY (¥)" },
            new SelectListItem { Value = "AUD", Text = "AUD ($)" },
            new SelectListItem { Value = "CAD", Text = "CAD ($)" }
        };

        public bool IsEditMode => ManagementOfChange.Id.HasValue;
    }
}