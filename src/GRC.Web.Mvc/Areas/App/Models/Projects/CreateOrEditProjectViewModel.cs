using GRC.WorkManagement.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.Authorization.Users.Dto;
using GRC.MRM.Dtos;
using GRC.DocumentControl.Dtos;
using GRC.LookUps.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.Projects
{
    public class CreateOrEditProjectModalViewModel
    {
       public CreateOrEditProjectDto Project { get; set; }
        public List<DocumentManagementUserLookupTableDto> Statuses { get; set; }
        public List<DocumentManagementUserLookupTableDto> Priorities { get; set; }

        public IEnumerable<SelectListItem> ProjectUserList { get; set; }
        public WeekdayDto[] WorkingDays { get; set; }

        public UserEditDto[] SelectedAssigneesId { get; set; }
        public List<UserListDto> Assignees { get; set; }
        public List<Days> Days { get; private set; } = new List<Days>
    {
        new Days { id ="1" , name = "Monday" },
        new Days { id ="2" , name = "Tuesday" },
        new Days { id ="3" , name = "Wednesday" },
        new Days { id ="4" , name = "Thursday" },
        new Days { id ="5" , name = "Friday" },
        new Days { id = "6", name = "Saturday" },
        new Days { id = "7", name = "Sunday" },


    };

        public bool IsEditMode => Project.Id.HasValue;
    }
    public class Days
    {

        public string name { get; set; }


        public string id { get; set; }




    }

}