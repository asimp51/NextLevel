namespace GRC.MRM.Dtos
{
    public class GetManagementReviewAgendaForViewDto
    {
		public ManagementReviewAgendaDto ManagementReviewAgenda { get; set; }


    }

       public class ChartDataStructure
    {
        public string[] labels { get; set; }
        public ChartLabelData[] dataSets { get; set; }

    }


    public class ChartLabelData
    {

        public string label { get; set; }
        public string borderColor { get; set; }
        public string backgroundColor { get; set; }
        public string pointBorderColor { get; set; }
        public string pointBackgroundColor { get; set; }
        public string pointBorderWidth { get; set; }
        public string yAxisID { get; set; }

        public string[] xValue { get; set; }
        public double[] data { get; set; }
    }
}