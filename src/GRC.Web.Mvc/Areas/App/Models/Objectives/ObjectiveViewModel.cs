using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class ObjectiveViewModel : GetObjectiveForViewDto
    {
        public List<ObjectiveDto> Objectives { get; set; }

    }
}