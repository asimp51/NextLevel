using System.Collections.Generic;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetCompaniesByFilterInput
    {
        public string FilterType { get; set; }

        public int? SalesTeamId { get; set; }

        public List<int> AreaIds { get; set; }

        public List<int> SectorIds { get; set; }
    }
}
