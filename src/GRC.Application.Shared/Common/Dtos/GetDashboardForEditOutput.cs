using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class GetDashboardForEditOutput
    {
        public CreateOrEditDashboardDto Dashboard { get; set; }

    }
}