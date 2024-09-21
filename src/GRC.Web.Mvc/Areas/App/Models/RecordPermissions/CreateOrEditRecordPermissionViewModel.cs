using GRC.Common.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.RecordPermissions
{
    public class CreateOrEditRecordPermissionModalViewModel
    {
        public CreateOrEditRecordPermissionDto RecordPermission { get; set; }

        public string UserName { get; set; }

		public IEnumerable<Employee> RecordPermissionUserList { get; set; }

		public bool IsEditMode => RecordPermission.Id.HasValue;
    }
}