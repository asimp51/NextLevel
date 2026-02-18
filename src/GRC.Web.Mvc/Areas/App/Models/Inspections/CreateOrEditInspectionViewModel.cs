using GRC.Inpection.Dtos;
using GRC.Inspection.Dtos;
using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Inspections
{
    public class CreateOrEditInspectionModalViewModel
    {
        public CreateOrEditInspectionDto Inspection { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string InspectionTypeTitle { get; set; }

        public string InspectionLocationTitle { get; set; }

        public List<InspectionOrganizationUnitLookupTableDto> InspectionOrganizationUnitList { get; set; }

        public List<InspectionTypeLookupTableDto> InspectionTypeList { get; set; }

        public List<InspectionLocationLookupTableDto> InspectionLocationList { get; set; }

        public List<IncidentUserLookupTableDto1> InspectionUserReportList { get; set; }

        public string[] InternalUserList { get; set; }

        public List<InspectionFileDto> InspectionFiles { get; set; }

        public bool IsEditMode => Inspection.Id.HasValue;
    }

    /// <summary>
    /// ViewModel for ExecuteChecklist with horizontal/vertical tabs (Audit style)
    /// </summary>
    public class ExecuteChecklistViewModel
    {
        public int InspectionId { get; set; }
        public string InspectionTitle { get; set; }
        public DateTime InspectionDate { get; set; }
        public string InspectionType { get; set; }
        public string InspectionLocation { get; set; }
        public string Department { get; set; }
        public string ChecklistName { get; set; }
        public int? ChecklistId { get; set; }
    }

    /// <summary>
    /// Title (horizontal tab) - equivalent to Masters in Audit
    /// </summary>
    public class InspectionTitle
    {
        public int TitleId { get; set; }
        public string TitleGuid { get; set; }
        public string TitleName { get; set; }
        public List<InspectionSubtitle> Subtitles { get; set; } = new List<InspectionSubtitle>();
    }

    /// <summary>
    /// Subtitle (vertical tab) - equivalent to Clauses in Audit
    /// </summary>
    public class InspectionSubtitle
    {
        public int SubtitleId { get; set; }
        public string SubtitleGuid { get; set; }
        public string SubtitleName { get; set; }
        public List<InspectionQuestion> Questions { get; set; } = new List<InspectionQuestion>();
    }

    /// <summary>
    /// Question for pagination
    /// </summary>
    public class InspectionQuestion
    {
        public int QuestionId { get; set; }
        public string QuestionGuid { get; set; }
        public string Question { get; set; }
    }

    /// <summary>
    /// ViewModel for ExecuteVisualChecklist - handles Visual Builder JSON structure
    /// </summary>
    public class ExecuteVisualChecklistViewModel
    {
        public int InspectionId { get; set; }
        public string InspectionTitle { get; set; }
        public DateTime InspectionDate { get; set; }
        public string InspectionType { get; set; }
        public string InspectionLocation { get; set; }
        public string Department { get; set; }
        public string ChecklistName { get; set; }
        public int? ChecklistId { get; set; }

        /// <summary>
        /// JSON data from Visual Builder (serialized for JavaScript)
        /// </summary>
        public string ChecklistJsonData { get; set; }

        /// <summary>
        /// Current user ID for communication
        /// </summary>
        public long CurrentUserId { get; set; }

        /// <summary>
        /// Current user name for communication
        /// </summary>
        public string CurrentUserName { get; set; }

        /// <summary>
        /// List of internal users for assignment
        /// </summary>
        public List<UserLookupDto> InternalUsers { get; set; } = new List<UserLookupDto>();

        /// <summary>
        /// Employee list with department hierarchy for DropDownTree
        /// </summary>
        public IEnumerable<Employee> EmployeeList { get; set; } = new List<Employee>();

        /// <summary>
        /// List of vendors for external communication
        /// </summary>
        public List<VendorLookupDto> Vendors { get; set; } = new List<VendorLookupDto>();
    }

    /// <summary>
    /// User lookup DTO for internal user selection
    /// </summary>
    public class UserLookupDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ProfilePicture { get; set; }
    }

    // VendorLookupDto is defined in GRC.Inpection.Dtos namespace
    // Use: using GRC.Inpection.Dtos; to access VendorLookupDto
}