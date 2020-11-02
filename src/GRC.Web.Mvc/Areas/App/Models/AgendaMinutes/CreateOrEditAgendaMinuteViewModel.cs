using GRC.MRM.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using NPOI.SS.Formula.Functions;
using GRC.Authorization.Users;

namespace GRC.Web.Areas.App.Models.AgendaMinutes
{
    public class CreateOrEditAgendaMinuteModalViewModel
    {
       public CreateOrEditAgendaMinuteDto AgendaMinute { get; set; }

        public List<CreateOrEditAgendaTaskDto> AgendaTask { get; set; }
        public List<User> Responsibility { get; set; }


        public bool IsEditMode => AgendaMinute.Id.HasValue;
    }
}