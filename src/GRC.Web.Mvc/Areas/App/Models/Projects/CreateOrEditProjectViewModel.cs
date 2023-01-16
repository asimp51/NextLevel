using GRC.WorkManagement.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.Authorization.Users.Dto;
using GRC.MRM.Dtos;
using GRC.DocumentControl.Dtos;
using GRC.LookUps.Dtos;

namespace GRC.Web.Areas.App.Models.Projects
{
    public class CreateOrEditProjectModalViewModel
    {
       public CreateOrEditProjectDto Project { get; set; }
        public List<DocumentManagementUserLookupTableDto> Statuses { get; set; }
        public List<DocumentManagementUserLookupTableDto> Priorities { get; set; }

        public List<dynamic> ProjectUserList { get; set; }
        public WeekdayDto[] WorkingDays { get; set; }

        public long?[] SelectedAssigneesId { get; set; }
        public List<UserListDto> Assignees { get; set; }
        public List<Days> Days { get; private set; } = new List<Days>
    {
        new Days { id ="Monday" , name = "Monday" },
        new Days { id ="Tuesday" , name = "Tuesday" },
        new Days { id ="Wednesday" , name = "Wednesday" },
        new Days { id ="Thursday" , name = "Thursday" },
        new Days { id ="Friday" , name = "Friday" },
        new Days { id = "Saturday", name = "Saturday" },
        new Days { id = "Sunday", name = "Sunday" },


    };

        public bool IsEditMode => Project.Id.HasValue;
    }
    public class Days
    {

        public string name { get; set; }


        public string id { get; set; }




    }

}