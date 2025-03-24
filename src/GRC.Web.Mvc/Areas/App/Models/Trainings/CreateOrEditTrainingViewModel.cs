using GRC.TrainingManagement.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.DocumentControl.Dtos;

namespace GRC.Web.Areas.App.Models.Trainings
{
    public class CreateOrEditTrainingModalViewModel
    {
        public CreateOrEditTrainingDto Training { get; set; }
        public string[] CompaniesList { get; set; }
        public List<DocumentManagementOrganizationUnitLookupTableDto> OrganizationUnitList { get; set; }


        public List<SelectListItem> ExpiryNo { get; private set; } = new List<SelectListItem>
    {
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
        new SelectListItem { Value = "1", Text = "Day" },
         new SelectListItem { Value = "2", Text = "Week" },
        new SelectListItem { Value = "3", Text = "Month" },
        new SelectListItem { Value = "4", Text = "Year" },

    };

        public bool IsEditMode => Training.Id.HasValue;
    }
}