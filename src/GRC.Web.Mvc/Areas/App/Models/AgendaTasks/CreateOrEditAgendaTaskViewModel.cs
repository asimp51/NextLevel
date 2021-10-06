using GRC.MRM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.Web.Areas.App.Models.Todolists;

namespace GRC.Web.Areas.App.Models.AgendaTasks
{
    public class CreateOrEditAgendaTaskModalViewModel
    {
       public CreateOrEditAgendaTaskDto AgendaTask { get; set; }

	   		public string UserName { get; set;}
        public CreateOrEditTodolistViewModel Todo { get; set; }

        public int? ModuleId { get; set; }
        public int? MasterRecordId { get; set; }

        public List<CreateOrEditAgendaTaskDto> AgendaTasks { get; set; }

        public List<AgendaTaskUserLookupTableDto> AgendaTaskUserList { get; set;}


	   public bool IsEditMode => AgendaTask.Id.HasValue;
    }
    public class TaskStatuses
    {
        public int Id { get; set; }

        public string StatusName { get; set; }
    }
}