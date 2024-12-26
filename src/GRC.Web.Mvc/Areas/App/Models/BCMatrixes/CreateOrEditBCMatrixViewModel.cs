using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCMatrixes
{
    public class CreateOrEditBCMatrixModalViewModel
    {
        public CreateOrEditBCMatrixDto BCMatrix { get; set; }

        public bool IsEditMode => BCMatrix.Id.HasValue;
    }
}