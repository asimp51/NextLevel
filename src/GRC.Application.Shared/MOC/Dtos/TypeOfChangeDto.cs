using System;
using Abp.Application.Services.Dto;

namespace GRC.MOC.Dtos
{
    public class TypeOfChangeDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public bool IsStatic { get; set; }
    }
}