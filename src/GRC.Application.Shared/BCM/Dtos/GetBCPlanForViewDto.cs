namespace GRC.BCM.Dtos
{
    public class GetBCPlanForViewDto
    {
        public BCPlanDto BCPlan { get; set; }

        public string TblTeamTeamName { get; set; }

        public string BCRevoveryStrategyTitle { get; set; }

        public string BIProcessTitle { get; set; }

        public int FileCount { get; set; }

    }
}