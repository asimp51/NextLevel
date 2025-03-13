using System;
using System.Collections.Generic;
using System.Text;
using GRC.Inspection.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace GRC.CAR.Dtos
{
    public class GetCorrectiveActionDropdownName
    {
        public CreateOrEditCorrectiveActionDto CorrectiveAction { get; set; }
        
        public string CategoryName { get; set; }
        public string NCSourceName { get; set; }
        public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();

        public string InternalAuditScheduleAuditPurpose { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string DocumentManagementDocumentName { get; set; }

        public string OrganizationUnitDisplayName2 { get; set; }

        public string UserName { get; set; }

        public string OrganizationUnitDisplayName3 { get; set; }

        public string UserName2 { get; set; }

        public string UserName3 { get; set; }

        public string UserName4 { get; set; }

        public string UserName5 { get; set; }

        public string UserName6 { get; set; }

        public string UserName7 { get; set; }

        public string UserName8 { get; set; }

        public string UserName9 { get; set; }

        public string UserName10 { get; set; }

        public string UserName11 { get; set; }

        public string UserName12 { get; set; }

        public string UserName13 { get; set; }

        public string UserName14 { get; set; }

        public string OrganizationUnitDisplayName4 { get; set; }
        public string UserName15TakekBy { get; set; }
        public string UserName16ActionVerificationUsers { get; set; }

        public string UserName17changesCommunicatedUsers { get; set; }
        public string UserName18rcaUsers { get; set; }
        public string UserName19 { get; set; }
        public string UserName20rvUsers { get; set; }
        public string UserName21catakenByIdsUsers { get; set; }
        public string UserName22caImpUsers { get; set; }
        public string AuditFinding { get; set; }
        public string CVDurationName { get; set; }
        public string CVFrequencyName { get; set; }
        public string ReviewApprovalDurationName { get; set; }
        public string ReviewApprovalFrequencyName { get; set; }
        public string CorrectiveDurationName { get; set; }
        public string CorrectiveFrequencyName { get; set; }
        public string ReviewVerificationDurationName { get; set; }
        public string ReviewVerificationFrequencyName { get; set; }
        public string RCAMethodName { get; set; }
        public string CorrectiveActionName { get; set; }

        public List<SelectListItem> CategoryType { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Audit Finding" },
        new SelectListItem { Value = "2", Text = "Customer Complaint" },
        new SelectListItem { Value = "3", Text = "Process Issue/ Failure" },
        new SelectListItem { Value = "4", Text = "Product Quality Issue/ Failure" },
        new SelectListItem { Value = "5", Text = "Design Issue"},
        new SelectListItem { Value = "6", Text = "Service/ Delivery Issue/ failure"},
        new SelectListItem { Value = "7", Text = "Legal/ Compliance Issue"},
        new SelectListItem { Value = "8", Text = "Supply Chain Issue "},
        new SelectListItem { Value = "9", Text = "Documentation Issue "},
        new SelectListItem { Value = "10", Text = "Equipment Issue/ Failure "},
        new SelectListItem { Value = "11", Text = "HSE - Health, Safety and Environmental Issue "},
        new SelectListItem { Value = "12", Text = "HR Related (Workplace Issue) "},
        new SelectListItem { Value = "13", Text = "Risk "},
    };
        public List<SelectListItem> Status { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "In Process" },
        new SelectListItem { Value = "2", Text = "Not Yet Started" },
        new SelectListItem { Value = "3", Text = "Not Assigned" },
        new SelectListItem { Value = "4", Text = "Delay" },

    };

        public List<SelectListItem> Staff { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Document based Training" },
        new SelectListItem { Value = "2", Text = "Instructor led Training" },
        new SelectListItem { Value = "3", Text = "Hand on Training" },
        new SelectListItem { Value = "4", Text = "Coaching and Mentoring" },

    };

        public List<SelectListItem> Implementation { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Fully Implemented" },
        new SelectListItem { Value = "2", Text = "Partially Implemented" },
        new SelectListItem { Value = "3", Text = "Not Implemented" },

    };

        public List<SelectListItem> Method { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "5 Why Analysis" },
        new SelectListItem { Value = "2", Text = "Fishbone Diagram" },
        new SelectListItem { Value = "3", Text = "AI Assisted Analysis" },
        new SelectListItem { Value = "4", Text = "Brain Storming"},

    };


        public List<SelectListItem> Source { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Internal" },
        new SelectListItem { Value = "2", Text = "External" },


    };
        public List<SelectListItem> Duration { get; private set; } = new List<SelectListItem>
    {
                    new SelectListItem { Value = "0", Text = "0" },

        new SelectListItem { Value = "1", Text = "1" },
        new SelectListItem { Value = "2", Text = "2" },
        new SelectListItem { Value = "3", Text = "3" },
        new SelectListItem { Value = "4", Text = "4" },
        new SelectListItem { Value = "5", Text = "5" },
        new SelectListItem { Value = "6", Text = "6" },
        new SelectListItem { Value = "7", Text = "7" },
        new SelectListItem { Value = "8", Text = "8" },
        new SelectListItem { Value = "9", Text = "9" },
        new SelectListItem { Value = "10", Text = "10" },

    };

        public List<SelectListItem> Frequency { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Day (Cal.)" },
         new SelectListItem { Value = "2", Text = "Week" },
        new SelectListItem { Value = "3", Text = "Month" },

    };
    }
}
