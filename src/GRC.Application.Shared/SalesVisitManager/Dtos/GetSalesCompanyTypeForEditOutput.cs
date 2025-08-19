using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesCompanyTypeForEditOutput
    {
        public CreateOrEditSalesCompanyTypeDto SalesCompanyType { get; set; }

    }
}