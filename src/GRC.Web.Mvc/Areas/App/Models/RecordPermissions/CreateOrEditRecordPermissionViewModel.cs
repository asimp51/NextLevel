using GRC.Common.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.RecordPermissions
{
    public class CreateOrEditRecordPermissionModalViewModel
    {
        public CreateOrEditRecordPermissionDto RecordPermission { get; set; }

        public string UserName { get; set; }

		public IEnumerable<SelectListItem> RecordPermissionUserList { get; set; }

		public bool IsEditMode => RecordPermission.Id.HasValue;
    }
}