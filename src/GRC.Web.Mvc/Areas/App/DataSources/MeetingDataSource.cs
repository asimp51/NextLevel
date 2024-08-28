using Abp.Domain.Repositories;
using Abp.Organizations;
using DevExpress.DataAccess.ObjectBinding;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Users;
using GRC.LookUps;
using GRC.MRM;
using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Linq;
using System.Linq.Dynamic.Core;
using GRC.Sessions.Dto;
using Abp.ObjectMapping;
using GRC.Web.Controllers;
using Microsoft.EntityFrameworkCore;
using GRC.RiskManagement.Dtos;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Meeting")]
    [HighlightedClass]
    public class MeetingDataSource 
    {
        private readonly IManagementReviewsAppService _managementReviewsAppService;
      
        //public IObjectMapper ObjectMapper { get; set; }


        public MeetingDataSource(IManagementReviewsAppService managementReviewsAppService)
        {

            _managementReviewsAppService = managementReviewsAppService;
           
            //ObjectMapper = NullObjectMapper.Instance;
            Items = GetMinutes();

        }

        public MeetingDataSource()
        {
            // We use this parameterless constructor in the Data Source Wizard only, and not for the actual instantiation of the repository object.
             throw new NotSupportedException();
           // Items = GetMinutes();

        }
        //public MeetingDataSource(int Id)
        //{
        //    Items = GetMinutes();

        //}

        public async Task<List<GetManagementReview>> GetMinutes()
        {

            var output = await _managementReviewsAppService.GetMinutes();
            return output;

        }

        public Task<List<GetManagementReview>> Items { get; set; }

    }
}
