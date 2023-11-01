using GRC.Common.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RecordPermissions
{
    public class CreateOrEditRecordPermissionModalViewModel
    {
        public CreateOrEditRecordPermissionDto RecordPermission { get; set; }

        public string UserName { get; set; }

        public List<RecordPermissionUserLookupTableDto> RecordPermissionUserList { get; set; }

        public bool IsEditMode => RecordPermission.Id.HasValue;
    }
}