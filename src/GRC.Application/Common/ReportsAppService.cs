using GRC.Authorization.Users;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Common.Exporting;
using GRC.Common.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.Common
{
    public class ReportsAppService : GRCAppServiceBase, IReportsAppService
    {
        private readonly IRepository<Report> _reportRepository;
        private readonly IReportsExcelExporter _reportsExcelExporter;
        private readonly IRepository<User, long> _lookup_userRepository;

        public ReportsAppService(IRepository<Report> reportRepository, IReportsExcelExporter reportsExcelExporter, IRepository<User, long> lookup_userRepository)
        {
            _reportRepository = reportRepository;
            _reportsExcelExporter = reportsExcelExporter;
            _lookup_userRepository = lookup_userRepository;

        }

        public async Task<PagedResultDto<GetReportForViewDto>> GetAll(GetAllReportsInput input)
        {

            var filteredReports = _reportRepository.GetAll()
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var pagedAndFilteredReports = filteredReports
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var reports = from o in pagedAndFilteredReports
                          join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                          from s1 in j1.DefaultIfEmpty()

                          select new
                          {

                              o.ReportLayout,
                              o.Title,
                              Id = o.Id,
                              UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                          };

            var totalCount = await filteredReports.CountAsync();

            var dbList = await reports.ToListAsync();
            var results = new List<GetReportForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetReportForViewDto()
                {
                    Report = new ReportDto
                    {

                        ReportLayout = o.ReportLayout,
                        Title = o.Title,
                        Id = o.Id,
                    },
                    UserName = o.UserName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetReportForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<List<GetReportForViewDto>> GetAll()
        {

            var filteredReports = _reportRepository.GetAll()
                        .Include(e => e.UserFk);
                     
          

            var reports = from o in filteredReports
                          join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                          from s1 in j1.DefaultIfEmpty()

                          select new
                          {

                              o.ReportLayout,
                              o.Title,
                              Id = o.Id,
                              UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                          };

            

            var dbList = await reports.ToListAsync();
            var results = new List<GetReportForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetReportForViewDto()
                {
                    Report = new ReportDto
                    {

                        ReportLayout = o.ReportLayout,
                        Title = o.Title,
                        Id = o.Id,
                    },
                    UserName = o.UserName
                };

                results.Add(res);
            }

            return results;
        }


        public async Task<GetReportForViewDto> GetReportForView(int id)
        {
            var report = await _reportRepository.GetAsync(id);

            var output = new GetReportForViewDto { Report = ObjectMapper.Map<ReportDto>(report) };

            if (output.Report.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Report.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task<GetReportForEditOutput> GetReportForEdit(EntityDto input)
        {
            var report = await _reportRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetReportForEditOutput { Report = ObjectMapper.Map<CreateOrEditReportDto>(report) };

            if (output.Report.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Report.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task<object> CreateOrEdit(CreateOrEditReportDto input)
        {
            if (input.Id == null)
            {
              return  await Create(input);
            }
            else
            {
                await Update(input);
                return input.Id;
            }
        }

        protected virtual async Task<int> Create(CreateOrEditReportDto input)
        {
            var report = ObjectMapper.Map<Report>(input);

            if (AbpSession.TenantId != null)
            {
                report.TenantId = (int?)AbpSession.TenantId;
            }

           return await _reportRepository.InsertAndGetIdAsync(report);

        }

        protected virtual async Task Update(CreateOrEditReportDto input)
        {
            var report = await _reportRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, report);

        }

        public async Task Delete(EntityDto input)
        {
            await _reportRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetReportsToExcel(GetAllReportsForExcelInput input)
        {

            var filteredReports = _reportRepository.GetAll()
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var query = (from o in filteredReports
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetReportForViewDto()
                         {
                             Report = new ReportDto
                             {
                                 ReportLayout = o.ReportLayout,
                                 Title = o.Title,
                                 Id = o.Id
                             },
                             UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                         });

            var reportListDtos = await query.ToListAsync();

            return _reportsExcelExporter.ExportToFile(reportListDtos);
        }

        public async Task<List<ReportUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new ReportUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

    }
}