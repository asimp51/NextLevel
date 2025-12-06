using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.RiskHazards
{
    public class ControlEffectivenessDashboardViewModel
    {
        public int RiskId { get; set; }
        public List<ControlEffectivenessItem> Controls { get; set; }
        public string WeakestRating { get; set; }
        public int WeakestScore { get; set; }
        public string WeakestRatingClass { get; set; }

        // Distribution counts
        public int StrongCount { get; set; }
        public int ModerateCount { get; set; }
        public int WeakCount { get; set; }
        public int IneffectiveCount { get; set; }
    }

    public class ControlEffectivenessItem
    {
        public string Name { get; set; }
        public int Score { get; set; }
        public string Rating { get; set; }
        public string RatingClass { get; set; }
        public string Type { get; set; }  // "Existing Control" or "Mitigation"
    }
}
