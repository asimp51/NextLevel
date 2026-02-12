using DevExpress.DataAccess.ObjectBinding;
using GRC.Authorization.Users.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.MRM.Dtos;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Comprehensive")]
    [HighlightedClass]
    public class ComprehensiveDataSource
    {
       
        public string Comprehensive { get; set; }
        public string ComprehensiveCheck { get; set; }

    }
}
