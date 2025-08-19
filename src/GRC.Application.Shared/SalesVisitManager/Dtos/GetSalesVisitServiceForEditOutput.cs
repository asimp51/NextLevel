using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesVisitServiceForEditOutput
    {
        public CreateOrEditSalesVisitServiceDto SalesVisitService { get; set; }

        public string SalesVisitNotes { get; set; }

        public string SalesServiceName { get; set; }

    }
}