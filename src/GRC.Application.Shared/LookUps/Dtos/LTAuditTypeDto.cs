
using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;

namespace GRC.LookUps.Dtos
{
    public class LTAuditTypeDto : EntityDto<int?>
    {

        public string DefaultAuditTypeName { get; set; }
        public List<AutidTypeTranslateDto> Translations { get; set; }


    }
   

    //public class AutidTypeTranslateDto : EntityDto
    //{
    //    public string AuditTypeName { get; set; }
    //    public string Description { get; set; }
    //    public string Language { get; set; }
    //    public int CoreId { get; set; }
    //}

    // Special DTO for lists that uses the multilingual map
    public class LTAuditTypeListDto : EntityDto
    {
        // This will be mapped from the appropriate translation
        public string Name { get; set; }
        public string Description { get; set; }
    }
}