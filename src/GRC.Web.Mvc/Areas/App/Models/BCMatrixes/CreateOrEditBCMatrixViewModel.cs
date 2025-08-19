using GRC.BCM.Dtos;

using Abp.Extensions;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.BCMatrixes
{
    public class CreateOrEditBCMatrixModalViewModel
    {
        public CreateOrEditBCMatrixDto BCMatrix { get; set; }
        public List<MatrixData> MatrixData { get; set; }

        public bool IsEditMode => BCMatrix.Id.HasValue;
    }

    public class ResultData
    {
        public string ConsequenceType { get; set; }
        public List<int> Scores { get; set; }
        public List<int> Scores1 { get; set; }
        public bool HasRTO { get; set; } = false;

    }
    public class MatrixData
    {
        public int Score { get; set; }
        public string Level { get; set; }
        public string Color { get; set; }
        public bool RTO { get; set; } = false;
        public List<Consequence> Consequences { get; set; }
        public List<int> Scores { get; set; }

    }

    public class Consequence
    {
        public string ConsequenceType { get; set; }
        public string Impact { get; set; }
    }
}