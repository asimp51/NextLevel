using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesCompanyForEditOutput
    {
        public CreateOrEditSalesCompanyDto SalesCompany { get; set; }

        public string SalesAreaName { get; set; }

        public string SalesCompanyTypeName { get; set; }

    }
}