using GRC.MRM.Dtos;

using Abp.Extensions;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.ManagementReviewAgendas
{
    public class CreateOrEditManagementReviewAgendaViewModel
    {
       public CreateOrEditManagementReviewAgendaDto ManagementReviewAgenda { get; set; }

        public List<CreateOrEditAgendaTaskDto> AgendaTask { get; set; }


        public bool IsEditMode => ManagementReviewAgenda.Id.HasValue;
    }
}