using GRC.ObjectiveManagement.Dtos;

using Abp.Extensions;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.CorporateObjectives
{
    public class CreateOrEditCorporateObjectiveViewModel
    {
       public CreateOrEditCorporateObjectiveDto CorporateObjective { get; set; }

        public List<CorporateObjectiveDto> CorporateObjectiveList { get; set; }


        public bool IsEditMode => CorporateObjective.Id.HasValue;
    }
}