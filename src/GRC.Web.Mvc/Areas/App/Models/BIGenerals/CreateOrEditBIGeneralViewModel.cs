using GRC.BCM.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BIGenerals
{
    public class CreateOrEditBIGeneralModalViewModel
    {
        public CreateOrEditBIGeneralDto BIGeneral { get; set; }

        public string UserName { get; set; }

        public string BIProcessTitle { get; set; }

        public List<BIGeneralUserLookupTableDto> BIGeneralUserList { get; set; }

        public List<BIGeneralBIProcessLookupTableDto> BIGeneralBIProcessList { get; set; }

        public bool IsEditMode => BIGeneral.Id.HasValue;
    }
}