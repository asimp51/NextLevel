using System;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using GRC.SalesVisitManager.Dto;
using System.Collections.Generic;
using GRC.Authorization.Users;

namespace GRC.SalesVisitManager
{
    public class SalesVisitsAppService : GRCAppServiceBase, ISalesVisitsAppService
    {
        private readonly IRepository<SalesVisit> _salesVisitRepository;
        private readonly IRepository<SalesVisitService> _salesVisitServiceRepository;
        private readonly IRepository<SalesCompany> _salesCompanyRepository;
        private readonly IRepository<SalesService> _salesServiceRepository;
        private readonly IRepository<User, long> _userRepository;

        public SalesVisitsAppService(
            IRepository<SalesVisit> salesVisitRepository,
            IRepository<SalesVisitService> salesVisitServiceRepository,
            IRepository<SalesCompany> salesCompanyRepository,
            IRepository<SalesService> salesServiceRepository,
            IRepository<User, long> userRepository)
        {
            _salesVisitRepository = salesVisitRepository;
            _salesVisitServiceRepository = salesVisitServiceRepository;
            _salesCompanyRepository = salesCompanyRepository;
            _salesServiceRepository = salesServiceRepository;
            _userRepository = userRepository;
        }

        public async Task<PagedResultDto<SalesVisitDto>> GetSalesVisits(PagedAndSortedResultRequestDto input)
        {
            var query = _salesVisitRepository.GetAll()
                .Include(v => v.User)
                .Include(v => v.SalesCompany)
                .ThenInclude(c => c.SalesArea)
                .Include(v => v.SalesVisitServices)
                .ThenInclude(vs => vs.SalesService);

            var totalCount = await query.CountAsync();

            var visits = await query
                .OrderBy(input.Sorting ?? "VisitDate DESC")
                .PageBy(input)
                .ToListAsync();

            var visitDtos = visits.Select(visit => new SalesVisitDto
            {
                Id = visit.Id,
                VisitDate = visit.VisitDate,
                SalesUserId = (int)visit.UserId,
                SalesUserName = visit.User?.FullName,
                SalesCompanyId = visit.SalesCompanyId,
                SalesCompanyName = visit.SalesCompany?.Name,
                SalesAreaName = visit.SalesCompany?.SalesArea?.Name,
                VisitType = visit.VisitType,
                Outcome = visit.Outcome,
                OutcomeText = GetOutcomeText(visit.Outcome),
                Notes = visit.Notes,
                Services = visit.SalesVisitServices?.Select(vs => new SalesServiceDto
                {
                    Id = vs.SalesService.Id,
                    Name = vs.SalesService.Name,
                    Category = vs.SalesService.Category,
                    IsActive = vs.SalesService.IsActive
                }).ToList() ?? new List<SalesServiceDto>(),
                // CreationTime = visit.CreationTime,
                // CreatorUserId = visit.CreatorUserId,
                // LastModificationTime = visit.LastModificationTime,
                // LastModifierUserId = visit.LastModifierUserId
            }).ToList();

            return new PagedResultDto<SalesVisitDto>(totalCount, visitDtos);
        }

        public async Task<SalesVisitDto> GetSalesVisit(int id)
        {
            var visit = await _salesVisitRepository.GetAll()
                .Include(v => v.User)
                .Include(v => v.SalesCompany)
                .ThenInclude(c => c.SalesArea)
                .Include(v => v.SalesVisitServices)
                .ThenInclude(vs => vs.SalesService)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (visit == null)
            {
                throw new Abp.UI.UserFriendlyException("Sales visit not found");
            }

            return new SalesVisitDto
            {
                Id = visit.Id,
                VisitDate = visit.VisitDate,
                SalesUserId = (int)visit.UserId,
                SalesUserName = visit?.User?.FullName,
                SalesCompanyId = visit.SalesCompanyId,
                SalesCompanyName = visit.SalesCompany?.Name,
                SalesAreaName = visit.SalesCompany?.SalesArea?.Name,
                VisitType = visit.VisitType,
                Outcome = visit.Outcome,
                OutcomeText = GetOutcomeText(visit.Outcome),
                Notes = visit.Notes,
                Services = visit.SalesVisitServices?.Select(vs => new SalesServiceDto
                {
                    Id = vs.SalesService.Id,
                    Name = vs.SalesService.Name,
                    Category = vs.SalesService.Category,
                    IsActive = vs.SalesService.IsActive
                }).ToList() ?? new List<SalesServiceDto>(),
                ServiceIds = visit.SalesVisitServices?.Select(vs => vs.SalesServiceId).ToList() ?? new List<int>(),
                // CreationTime = visit.CreationTime,
                // CreatorUserId = visit.CreatorUserId,
                // LastModificationTime = visit.LastModificationTime,
                // LastModifierUserId = visit.LastModifierUserId
            };
        }

        public async Task<SalesVisitDto> CreateSalesVisit(SalesVisitDto input)
        {
            var visit = new SalesVisit
            {
                VisitDate = input.VisitDate,
                UserId = input.SalesUserId,
                SalesCompanyId = input.SalesCompanyId,
                VisitType = input.VisitType,
                Outcome = input.Outcome,
                Notes = input.Notes
            };

            //var createdVisit = await _salesVisitRepository.InsertAsync(visit);
            var createdVisit = await _salesVisitRepository.InsertAndGetIdAsync(visit);

            await CurrentUnitOfWork.SaveChangesAsync();

            // Add services
            if (input.ServiceIds != null && input.ServiceIds.Any())
            {
                foreach (var serviceId in input.ServiceIds)
                {
                    var visitService = new SalesVisitService
                    {
                        //SalesVisitId = createdVisit.Id,
                        SalesVisitId = createdVisit,
                        SalesServiceId = serviceId,
                        IsDiscussed = true
                    };
                    await _salesVisitServiceRepository.InsertAsync(visitService);
                }
                await CurrentUnitOfWork.SaveChangesAsync();
            }

            // Update company last visit date and interest level
            var company = await _salesCompanyRepository.GetAsync(input.SalesCompanyId);
            company.LastVisitDate = input.VisitDate;
            if (input.Outcome > company.InterestLevel)
            {
                company.InterestLevel = input.Outcome;
            }
            await _salesCompanyRepository.UpdateAsync(company);

            //return await GetSalesVisit(createdVisit.Id);
            return await GetSalesVisit(createdVisit);
        }

        public async Task<SalesVisitDto> UpdateSalesVisit(SalesVisitDto input)
        {
            var visit = await _salesVisitRepository.GetAsync(input.Id);
            
            visit.VisitDate = input.VisitDate;
            visit.UserId = input.SalesUserId;
            visit.SalesCompanyId = input.SalesCompanyId;
            visit.VisitType = input.VisitType;
            visit.Outcome = input.Outcome;
            visit.Notes = input.Notes;

            await _salesVisitRepository.UpdateAsync(visit);

            // Update services
            var existingServices = await _salesVisitServiceRepository.GetAll()
                .Where(vs => vs.SalesVisitId == input.Id)
                .ToListAsync();

            // Remove old services
            foreach (var existingService in existingServices)
            {
                await _salesVisitServiceRepository.DeleteAsync(existingService);
            }

            // Add new services
            if (input.ServiceIds != null && input.ServiceIds.Any())
            {
                foreach (var serviceId in input.ServiceIds)
                {
                    var visitService = new SalesVisitService
                    {
                        SalesVisitId = input.Id,
                        SalesServiceId = serviceId,
                        IsDiscussed = true
                    };
                    await _salesVisitServiceRepository.InsertAsync(visitService);
                }
            }

            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesVisit(input.Id);
        }

        public async Task DeleteSalesVisit(int id)
        {
            // Delete related services first
            var services = await _salesVisitServiceRepository.GetAll()
                .Where(vs => vs.SalesVisitId == id)
                .ToListAsync();

            foreach (var service in services)
            {
                await _salesVisitServiceRepository.DeleteAsync(service);
            }

            await _salesVisitRepository.DeleteAsync(id);
        }

        public async Task<ListResultDto<SalesVisitDto>> GetRecentSalesVisits(int count = 10)
        {
            var visits = await _salesVisitRepository.GetAll()
                .Include(v => v.User)
                .Include(v => v.SalesCompany)
                .ThenInclude(c => c.SalesArea)
                .OrderByDescending(v => v.VisitDate)
                .Take(count)
                .Select(visit => new SalesVisitDto
                {
                    Id = visit.Id,
                    VisitDate = visit.VisitDate,
                    SalesUserName = visit.User.FullName,
                    SalesCompanyName = visit.SalesCompany.Name,
                    SalesAreaName = visit.SalesCompany.SalesArea.Name,
                    VisitType = visit.VisitType,
                    Outcome = visit.Outcome,
                    OutcomeText = GetOutcomeText(visit.Outcome)
                })
                .ToListAsync();

            return new ListResultDto<SalesVisitDto>(visits);
        }

        public async Task<ListResultDto<NameValueDto<long>>> GetUsersLookup()
        {
            var users = await _userRepository.GetAll()
                .Where(u => u.IsActive)
                .OrderBy(u => u.Name)
                .Select(u => new NameValueDto<long>
                {
                    Value = u.Id,
                    Name = u.FullName
                })
                .ToListAsync();

            return new ListResultDto<NameValueDto<long>>(users);
        }

        private string GetOutcomeText(int outcome)
        {
            switch (outcome)
            {
                case 100:
                    return "Lead generated";
                case 80:
                    return "Positive meeting";
                case 60:
                    return "Partial interest";
                case 40:
                    return "No interest";
                case 20:
                    return "Wrong person";
                case 0:
                    return "No contact";
                default:
                    return "Unknown";
            }
        }
    }
}