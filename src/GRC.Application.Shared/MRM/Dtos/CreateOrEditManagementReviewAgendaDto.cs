
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditManagementReviewAgendaDto : EntityDto<int?>
    {

		public int ManagementReviewId { get; set; }
		
		
		public string MeetingAgenda { get; set; }
		
		
		public int? Progress { get; set; }
        public string Notes { get; set; }


        public int AgendaId { get; set; }


        public string FilePath { get; set; }


        public bool AssignTask { get; set; }

        public List<CreateOrEditAgendaTaskDto> agendaTask { get; set; }


    }


    public class UpdateManagementReviewAgendaDto : EntityDto<int?>
    {

      public string Notes { get; set; }

    }

}