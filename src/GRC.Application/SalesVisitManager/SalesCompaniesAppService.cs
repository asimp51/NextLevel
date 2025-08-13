using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public class SalesCompaniesAppService : GRCAppServiceBase, ISalesCompaniesAppService
    {
        private readonly IRepository<SalesCompany> _salesCompanyRepository;
        private readonly IRepository<SalesArea> _salesAreaRepository;
        private readonly IRepository<SalesCompanyType> _salesCompanyTypeRepository;
        private readonly IRepository<SalesVisit> _salesVisitRepository;

        public SalesCompaniesAppService(
            IRepository<SalesCompany> salesCompanyRepository,
            IRepository<SalesArea> salesAreaRepository,
            IRepository<SalesCompanyType> salesCompanyTypeRepository,
            IRepository<SalesVisit> salesVisitRepository)
        {
            _salesCompanyRepository = salesCompanyRepository;
            _salesAreaRepository = salesAreaRepository;
            _salesCompanyTypeRepository = salesCompanyTypeRepository;
            _salesVisitRepository = salesVisitRepository;
        }

        public async Task<PagedResultDto<SalesCompanyDto>> GetSalesCompanies(PagedAndSortedResultRequestDto input)
        {
            var query = _salesCompanyRepository.GetAll()
                .Include(c => c.SalesArea)
                .Include(c => c.SalesCompanyType)
                .Where(c => c.IsActive);

            var totalCount = await query.CountAsync();

            var companies = await query
                .OrderBy(input.Sorting ?? "Name")
                .PageBy(input)
                .ToListAsync();

            var companyDtos = companies.Select(company => new SalesCompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                SalesAreaId = company.SalesAreaId,
                SalesAreaName = company.SalesArea?.Name,
                SalesCompanyTypeId = company.SalesCompanyTypeId,
                SalesCompanyTypeName = company.SalesCompanyType?.Name,
                Address = company.Address,
                ContactPerson = company.ContactPerson,
                Designation = company.Designation,
                Phone = company.Phone,
                Email = company.Email,
                InterestLevel = company.InterestLevel,
                InterestLevelText = GetInterestLevelText(company.InterestLevel),
                Latitude = company.Latitude,
                Longitude = company.Longitude,
                LastVisitDate = company.LastVisitDate,
                IsActive = company.IsActive,
                Notes = company.Notes,
                TotalVisits = _salesVisitRepository.Count(v => v.SalesCompanyId == company.Id),
                // CreationTime = company.CreationTime,
                // CreatorUserId = company.CreatorUserId,
                // LastModificationTime = company.LastModificationTime,
                // LastModifierUserId = company.LastModifierUserId
            }).ToList();

            return new PagedResultDto<SalesCompanyDto>(totalCount, companyDtos);
        }

        public async Task<SalesCompanyDto> GetSalesCompany(int id)
        {
            var company = await _salesCompanyRepository.GetAll()
                .Include(c => c.SalesArea)
                .Include(c => c.SalesCompanyType)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
            {
                throw new Abp.UI.UserFriendlyException("Sales company not found");
            }

            return new SalesCompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                SalesAreaId = company.SalesAreaId,
                SalesAreaName = company.SalesArea?.Name,
                SalesCompanyTypeId = company.SalesCompanyTypeId,
                SalesCompanyTypeName = company.SalesCompanyType?.Name,
                Address = company.Address,
                ContactPerson = company.ContactPerson,
                Designation = company.Designation,
                Phone = company.Phone,
                Email = company.Email,
                InterestLevel = company.InterestLevel,
                InterestLevelText = GetInterestLevelText(company.InterestLevel),
                Latitude = company.Latitude,
                Longitude = company.Longitude,
                LastVisitDate = company.LastVisitDate,
                IsActive = company.IsActive,
                Notes = company.Notes,
                TotalVisits = _salesVisitRepository.Count(v => v.SalesCompanyId == company.Id),
                // CreationTime = company.CreationTime,
                // CreatorUserId = company.CreatorUserId,
                // LastModificationTime = company.LastModificationTime,
                // LastModifierUserId = company.LastModifierUserId
            };
        }

        public async Task<SalesCompanyDto> CreateSalesCompany(SalesCompanyDto input)
        {
            var company = new SalesCompany
            {
                Name = input.Name,
                SalesAreaId = input.SalesAreaId,
                SalesCompanyTypeId = input.SalesCompanyTypeId,
                Address = input.Address,
                ContactPerson = input.ContactPerson,
                Designation = input.Designation,
                Phone = input.Phone,
                Email = input.Email,
                InterestLevel = input.InterestLevel,
                Latitude = input.Latitude,
                Longitude = input.Longitude,
                IsActive = input.IsActive,
                Notes = input.Notes
            };

            var createdCompany = await _salesCompanyRepository.InsertAsync(company);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesCompany(createdCompany.Id);
        }

        public async Task<SalesCompanyDto> UpdateSalesCompany(SalesCompanyDto input)
        {
            var company = await _salesCompanyRepository.GetAsync(input.Id);
            
            company.Name = input.Name;
            company.SalesAreaId = input.SalesAreaId;
            company.SalesCompanyTypeId = input.SalesCompanyTypeId;
            company.Address = input.Address;
            company.ContactPerson = input.ContactPerson;
            company.Designation = input.Designation;
            company.Phone = input.Phone;
            company.Email = input.Email;
            company.InterestLevel = input.InterestLevel;
            company.Latitude = input.Latitude;
            company.Longitude = input.Longitude;
            company.IsActive = input.IsActive;
            company.Notes = input.Notes;

            await _salesCompanyRepository.UpdateAsync(company);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesCompany(input.Id);
        }

        public async Task DeleteSalesCompany(int id)
        {
            var company = await _salesCompanyRepository.GetAsync(id);
            
            // Check if company has visits
            var hasVisits = await _salesVisitRepository.CountAsync(v => v.SalesCompanyId == id) > 0;
            if (hasVisits)
            {
                throw new Abp.UI.UserFriendlyException("Cannot delete company with visit history");
            }

            await _salesCompanyRepository.DeleteAsync(id);
        }

        public async Task<ListResultDto<SalesCompanyDto>> GetSalesCompaniesLookup()
        {
            var companies = await _salesCompanyRepository.GetAll()
                .Include(c => c.SalesArea)
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .Select(c => new SalesCompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    SalesAreaId = c.SalesAreaId,
                    SalesAreaName = c.SalesArea.Name,
                    InterestLevel = c.InterestLevel,
                    InterestLevelText = GetInterestLevelText(c.InterestLevel)
                })
                .ToListAsync();

            return new ListResultDto<SalesCompanyDto>(companies);
        }

        private string GetInterestLevelText(int interestLevel)
        {
            if (interestLevel >= 80)
                return "High";
            if (interestLevel >= 60)
                return "Medium";
            if (interestLevel >= 40)
                return "Some";
            if (interestLevel >= 20)
                return "Low";
            return "None";
        }
        public async Task<ListResultDto<SalesCompanyDto>> GetSalesCompaniesLookup1()
        {
            var query = _salesCompanyRepository.GetAll()
                .Include(c => c.SalesArea)
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name);

            // First get the data from database
            var companies = await query
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.SalesAreaId,
                    SalesAreaName = c.SalesArea.Name,
                    c.InterestLevel
                })
                .ToListAsync();

            // Then project in memory
            var result = companies
                .Select(c => new SalesCompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    SalesAreaId = c.SalesAreaId,
                    SalesAreaName = c.SalesAreaName,
                    InterestLevel = c.InterestLevel,
                    InterestLevelText = GetInterestLevelText(c.InterestLevel)
                })
                .ToList();

            return new ListResultDto<SalesCompanyDto>(result);
        }
    }
}