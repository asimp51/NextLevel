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

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Meeting")]
    [HighlightedClass]
    public class MeetingDataSource 
    {
        private readonly IRepository<ManagementReview> _managementReviewRepository;
        public IObjectMapper ObjectMapper { get; set; }


        public MeetingDataSource(IRepository<ManagementReview> managementReviewRepository)
        {
        
            _managementReviewRepository = managementReviewRepository;
            ObjectMapper = NullObjectMapper.Instance;

        }

        public MeetingDataSource()
        {
            // We use this parameterless constructor in the Data Source Wizard only, and not for the actual instantiation of the repository object.
             throw new NotSupportedException();
           // Items = GetMinutes();

        }
        public MeetingDataSource(int Id)
        {
            Items = GetMinutes();

        }

        public GetManagementReviewForViewDto GetMinutes()
        {


            var viewModel = _managementReviewRepository.GetAll()
                             .Include(c=>c.ManagementReviewAgendas).ThenInclude(c=>c.MeetingAgenda)
                            .Include(c => c.ManagementReviewParticipants)
                            .Include(c=>c.OrganizationUnitFk)
                            .Include(c=>c.MeetingTypeFk)
                           .ToList();

            var output = new GetManagementReviewForViewDto { ManagementReviews = ObjectMapper.Map<List<ManagementReviewDto>>(viewModel) };
            return output;

        }

        public GetManagementReviewForViewDto Items { get; set; }

    }
}
