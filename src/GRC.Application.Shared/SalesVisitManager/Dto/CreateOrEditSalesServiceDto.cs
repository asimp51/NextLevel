using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dto
{
    public class CreateOrEditSalesServiceDto : EntityDto<int?>
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(50)]
        public string Category { get; set; }

        public bool IsActive { get; set; }

        public CreateOrEditSalesServiceDto()
        {
            IsActive = true;
        }
    }
}