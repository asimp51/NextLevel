using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class CreateOrEditSalesVisitServiceDto : EntityDto<int?>
    {

        public bool IsDiscussed { get; set; }

        public string Notes { get; set; }

        public int? SalesVisitId { get; set; }

        public int? SalesServiceId { get; set; }

    }
}