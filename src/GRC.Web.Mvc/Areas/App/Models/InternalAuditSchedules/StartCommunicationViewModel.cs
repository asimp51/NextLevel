using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.InternalAuditSchedules
{
    public class StartCommunicationViewModel
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public List<string> SelectedQuestionGuids { get; set; }
        public List<QuestionDetailDto> QuestionDetails { get; set; }

        public StartCommunicationViewModel()
        {
            SelectedQuestionGuids = new List<string>();
            QuestionDetails = new List<QuestionDetailDto>();
        }
    }

    public class QuestionDetailDto
    {
        public string QuestionGuid { get; set; }
        public string QuestionText { get; set; }
        public string ClauseOrProcess { get; set; }
    }
}
