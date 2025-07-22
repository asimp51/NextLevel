using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dto
{
    public class CreateOrEditSalesCompanyTypeDto : EntityDto<int?>
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public CreateOrEditSalesCompanyTypeDto()
        {
            IsActive = true;
        }
    }
}