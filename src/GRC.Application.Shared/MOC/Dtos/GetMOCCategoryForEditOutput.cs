using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MOC.Dtos
{
    public class GetMOCCategoryForEditOutput
    {
        public CreateOrEditMOCCategoryDto MOCCategory { get; set; }

    }
}