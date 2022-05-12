using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LinkedCorporateObjectives
{
    public class CreateOrEditLinkedCorporateObjectiveViewModel
    {
        public CreateOrEditLinkedCorporateObjectiveDto LinkedCorporateObjective { get; set; }

        public string ObjectiveDescription { get; set; }

        public string CorporateObjectiveObjective { get; set; }


        public List<LinkedCorporateObjectiveObjectiveLookupTableDto> LinkedCorporateObjectiveObjectiveList { get; set; }

        public List<LinkedCorporateObjectiveCorporateObjectiveLookupTableDto> LinkedCorporateObjectiveCorporateObjectiveList { get; set; }


        public bool IsEditMode => LinkedCorporateObjective.Id.HasValue;
    }
}