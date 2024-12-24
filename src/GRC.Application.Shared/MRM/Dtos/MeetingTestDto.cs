using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.MRM.Dtos
{
    public class MeetingTestDto
    {
        public int ManagementReviewId { get; set; }
        public string Objective { get; set; }
        public DateTime StartTime { get; set; }
        public int AgendaId { get; set; }
        public string MeetingAgenda { get; set; }
        public int MinuteId { get; set; }
        public string Notes { get; set; }
        public DateTime EndTime { get; set; }
        public int? TenantId { get; set; }
    }
}
