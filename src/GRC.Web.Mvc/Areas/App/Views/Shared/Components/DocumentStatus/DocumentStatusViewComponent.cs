using Microsoft.AspNetCore.Mvc;
using System;

namespace GRC.Web.Areas.App.Views.Shared.Components.DocumentStatus
{
    public class DocumentStatusViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int resolutionStatus, bool currentFile = false, DateTime? dueDate = null, string size = "default")
        {
            var model = new DocumentStatusViewModel
            {
                ResolutionStatus = resolutionStatus,
                CurrentFile = currentFile,
                DueDate = dueDate,
                Size = size
            };

            return View(model);
        }
    }

    public class DocumentStatusViewModel
    {
        public int ResolutionStatus { get; set; }
        public bool CurrentFile { get; set; }
        public DateTime? DueDate { get; set; }
        public string Size { get; set; }

        public string StatusText
        {
            get
            {
                // Check if document is current (approved and effective date has passed)
                if (ResolutionStatus == 2 && CurrentFile && DueDate.HasValue && DueDate.Value <= DateTime.Now)
                {
                    return "Current";
                }

                return ResolutionStatus switch
                {
                    1 => "Pending",
                    2 => "Approved",
                    3 => "Rejected",
                    4 => "Draft",
                    5 => "Obsolete",
                    _ => "Unknown"
                };
            }
        }

        public string StatusColor
        {
            get
            {
                // Check if document is current
                if (ResolutionStatus == 2 && CurrentFile && DueDate.HasValue && DueDate.Value <= DateTime.Now)
                {
                    return "success";
                }

                return ResolutionStatus switch
                {
                    1 => "warning",
                    2 => "success",
                    3 => "danger",
                    4 => "secondary",
                    5 => "dark",
                    _ => "secondary"
                };
            }
        }

        public string BadgeClass
        {
            get
            {
                var sizeClass = Size == "large" ? "kt-badge--inline" : "";
                return $"label kt-badge kt-badge--{StatusColor} {sizeClass}";
            }
        }

        public string RibbonClass
        {
            get
            {
                return $"ribbon-inner bg-{StatusColor}";
            }
        }

        public string StatusBallClass
        {
            get
            {
                return ResolutionStatus switch
                {
                    1 => "yellow",
                    2 => "green",
                    3 => "red",
                    5 => "dark",
                    _ => "dark"
                };
            }
        }
    }
}
