using GRC.BCM.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCRevoveryStrategies
{
    public class CreateOrEditBCRevoveryStrategyModalViewModel
    {
        public CreateOrEditBCRevoveryStrategyDto BCRevoveryStrategy { get; set; }

        public bool IsEditMode => BCRevoveryStrategy.Id.HasValue;

        public List<SelectListItem> CategoryOptions { get; set; }

        public CreateOrEditBCRevoveryStrategyModalViewModel()
        {
            CategoryOptions = new List<SelectListItem>
            {
                new SelectListItem { Text = "Prevention", Value = "1" },
                new SelectListItem { Text = "Response", Value = "2" },
                new SelectListItem { Text = "Recovery", Value = "3" },
                new SelectListItem { Text = "Other", Value = "4" }
            };
        }
    }
}