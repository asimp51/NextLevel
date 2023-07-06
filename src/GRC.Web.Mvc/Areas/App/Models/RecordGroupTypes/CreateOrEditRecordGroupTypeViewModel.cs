using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RecordGroupTypes
{
    public class CreateOrEditRecordGroupTypeModalViewModel
    {
        public CreateOrEditRecordGroupTypeDto RecordGroupType { get; set; }

        public bool IsEditMode => RecordGroupType.Id.HasValue;
    }
}