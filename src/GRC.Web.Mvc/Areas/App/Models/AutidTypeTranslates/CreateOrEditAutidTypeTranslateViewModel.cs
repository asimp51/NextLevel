using GRC.LookUps.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AutidTypeTranslates
{
    public class CreateOrEditAutidTypeTranslateModalViewModel
    {
        public CreateOrEditAutidTypeTranslateDto AutidTypeTranslate { get; set; }

        public string LTAuditTypeAuditTypeName { get; set; }

        public List<AutidTypeTranslateLTAuditTypeLookupTableDto> AutidTypeTranslateLTAuditTypeList { get; set; }

        public bool IsEditMode => AutidTypeTranslate.Id.HasValue;
    }
}