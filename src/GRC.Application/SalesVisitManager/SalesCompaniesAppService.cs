using GRC.SalesVisitManager;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.SalesVisitManager.Exporting;
using GRC.SalesVisitManager.Importing;

namespace GRC.SalesVisitManager
{
    [AbpAuthorize(AppPermissions.Pages_SalesCompanies)]
    public class SalesCompaniesAppService : GRCAppServiceBase, ISalesCompaniesAppService
    {
        private readonly IRepository<SalesCompany> _salesCompanyRepository;
        private readonly IRepository<SalesArea, int> _lookup_salesAreaRepository;
        private readonly IRepository<SalesCompanyType, int> _lookup_salesCompanyTypeRepository;
        private readonly ISalesDataExcelExporter _salesDataExcelExporter;
        private readonly ISalesDataExcelImporter _salesDataExcelImporter;

        public SalesCompaniesAppService(IRepository<SalesCompany> salesCompanyRepository, IRepository<SalesArea, int> lookup_salesAreaRepository, IRepository<SalesCompanyType, int> lookup_salesCompanyTypeRepository, ISalesDataExcelExporter salesDataExcelExporter, ISalesDataExcelImporter salesDataExcelImporter)
        {
            _salesCompanyRepository = salesCompanyRepository;
            _lookup_salesAreaRepository = lookup_salesAreaRepository;
            _lookup_salesCompanyTypeRepository = lookup_salesCompanyTypeRepository;
            _salesDataExcelExporter = salesDataExcelExporter;
            _salesDataExcelImporter = salesDataExcelImporter;

        }

        public async Task<PagedResultDto<GetSalesCompanyForViewDto>> GetAll(GetAllSalesCompaniesInput input)
        {

            var filteredSalesCompanies = _salesCompanyRepository.GetAll()
                        .Include(e => e.SalesAreaFk)
                        .Include(e => e.SalesCompanyTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Address.Contains(input.Filter) || e.ContactPerson.Contains(input.Filter) || e.Designation.Contains(input.Filter) || e.Phone.Contains(input.Filter) || e.Email.Contains(input.Filter) || e.Notes.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AddressFilter), e => e.Address == input.AddressFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ContactPersonFilter), e => e.ContactPerson == input.ContactPersonFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DesignationFilter), e => e.Designation == input.DesignationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PhoneFilter), e => e.Phone == input.PhoneFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.EmailFilter), e => e.Email == input.EmailFilter)
                        .WhereIf(input.MinInterestLevelFilter != null, e => e.InterestLevel >= input.MinInterestLevelFilter)
                        .WhereIf(input.MaxInterestLevelFilter != null, e => e.InterestLevel <= input.MaxInterestLevelFilter)
                        .WhereIf(input.MinLatitudeFilter != null, e => e.Latitude >= input.MinLatitudeFilter)
                        .WhereIf(input.MaxLatitudeFilter != null, e => e.Latitude <= input.MaxLatitudeFilter)
                        .WhereIf(input.MinLongitudeFilter != null, e => e.Longitude >= input.MinLongitudeFilter)
                        .WhereIf(input.MaxLongitudeFilter != null, e => e.Longitude <= input.MaxLongitudeFilter)
                        .WhereIf(input.MinLastVisitDateFilter != null, e => e.LastVisitDate >= input.MinLastVisitDateFilter)
                        .WhereIf(input.MaxLastVisitDateFilter != null, e => e.LastVisitDate <= input.MaxLastVisitDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesAreaNameFilter), e => e.SalesAreaFk != null && e.SalesAreaFk.Name == input.SalesAreaNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesCompanyTypeNameFilter), e => e.SalesCompanyTypeFk != null && e.SalesCompanyTypeFk.Name == input.SalesCompanyTypeNameFilter);

            var pagedAndFilteredSalesCompanies = filteredSalesCompanies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesCompanies = from o in pagedAndFilteredSalesCompanies
                                 join o1 in _lookup_salesAreaRepository.GetAll() on o.SalesAreaId equals o1.Id into j1
                                 from s1 in j1.DefaultIfEmpty()

                                 join o2 in _lookup_salesCompanyTypeRepository.GetAll() on o.SalesCompanyTypeId equals o2.Id into j2
                                 from s2 in j2.DefaultIfEmpty()

                                 select new
                                 {

                                     o.Name,
                                     o.Address,
                                     o.ContactPerson,
                                     o.Designation,
                                     o.Phone,
                                     o.Email,
                                     o.InterestLevel,
                                     o.Latitude,
                                     o.Longitude,
                                     o.LastVisitDate,
                                     o.Notes,
                                     o.IsActive,
                                     Id = o.Id,
                                     SalesAreaName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                     SalesCompanyTypeName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
                                 };

            var totalCount = await filteredSalesCompanies.CountAsync();

            var dbList = await salesCompanies.ToListAsync();
            var results = new List<GetSalesCompanyForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesCompanyForViewDto()
                {
                    SalesCompany = new SalesCompanyDto
                    {

                        Name = o.Name,
                        Address = o.Address,
                        ContactPerson = o.ContactPerson,
                        Designation = o.Designation,
                        Phone = o.Phone,
                        Email = o.Email,
                        InterestLevel = o.InterestLevel,
                        Latitude = o.Latitude,
                        Longitude = o.Longitude,
                        LastVisitDate = o.LastVisitDate,
                        Notes = o.Notes,
                        IsActive = o.IsActive,
                        Id = o.Id,
                    },
                    SalesAreaName = o.SalesAreaName,
                    SalesCompanyTypeName = o.SalesCompanyTypeName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesCompanyForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesCompanies_Edit)]
        public async Task<GetSalesCompanyForEditOutput> GetSalesCompanyForEdit(EntityDto input)
        {
            var salesCompany = await _salesCompanyRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesCompanyForEditOutput { SalesCompany = ObjectMapper.Map<CreateOrEditSalesCompanyDto>(salesCompany) };

            if (output.SalesCompany.SalesAreaId != null)
            {
                var _lookupSalesArea = await _lookup_salesAreaRepository.FirstOrDefaultAsync((int)output.SalesCompany.SalesAreaId);
                output.SalesAreaName = _lookupSalesArea?.Name?.ToString();
            }

            if (output.SalesCompany.SalesCompanyTypeId != null)
            {
                var _lookupSalesCompanyType = await _lookup_salesCompanyTypeRepository.FirstOrDefaultAsync((int)output.SalesCompany.SalesCompanyTypeId);
                output.SalesCompanyTypeName = _lookupSalesCompanyType?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesCompanyDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_SalesCompanies_Create)]
        protected virtual async Task Create(CreateOrEditSalesCompanyDto input)
        {
            var salesCompany = ObjectMapper.Map<SalesCompany>(input);

            if (AbpSession.TenantId != null)
            {
                salesCompany.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesCompanyRepository.InsertAsync(salesCompany);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesCompanies_Edit)]
        protected virtual async Task Update(CreateOrEditSalesCompanyDto input)
        {
            var salesCompany = await _salesCompanyRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesCompany);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesCompanies_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesCompanyRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_SalesCompanies)]
        public async Task<List<SalesCompanySalesAreaLookupTableDto>> GetAllSalesAreaForTableDropdown()
        {
            return await _lookup_salesAreaRepository.GetAll()
                .Include(a => a.CountryFk)
                .Select(salesArea => new SalesCompanySalesAreaLookupTableDto
                {
                    Id = salesArea.Id,
                    DisplayName = salesArea == null || salesArea.Name == null ? "" : salesArea.Name.ToString(),
                    CountryId = salesArea.CountryId,
                    CountryName = salesArea.CountryFk != null ? salesArea.CountryFk.name : null
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_SalesCompanies)]
        public async Task<List<SalesCompanySalesCompanyTypeLookupTableDto>> GetAllSalesCompanyTypeForTableDropdown()
        {
            return await _lookup_salesCompanyTypeRepository.GetAll()
                .Select(salesCompanyType => new SalesCompanySalesCompanyTypeLookupTableDto
                {
                    Id = salesCompanyType.Id,
                    DisplayName = salesCompanyType == null || salesCompanyType.Name == null ? "" : salesCompanyType.Name.ToString()
                }).ToListAsync();
        }

        public async Task<FileDto> GetSalesCompaniesToExcel()
        {
            var companies = await _salesCompanyRepository.GetAll()
                .Include(e => e.SalesAreaFk)
                .Include(e => e.SalesCompanyTypeFk)
                .ToListAsync();

            var exportList = companies.Select(c => new Dtos.SalesCompanyExportDto
            {
                Name = c.Name,
                Address = c.Address,
                ContactPerson = c.ContactPerson,
                Designation = c.Designation,
                Phone = c.Phone,
                Email = c.Email,
                InterestLevel = c.InterestLevel,
                Latitude = c.Latitude,
                Longitude = c.Longitude,
                Notes = c.Notes,
                WebAddress = c.WebAddress,
                IsActive = c.IsActive,
                AreaName = c.SalesAreaFk?.Name,
                TypeName = c.SalesCompanyTypeFk?.Name
            }).ToList();

            return _salesDataExcelExporter.ExportCompanies(exportList);
        }

        public async Task<Dtos.ImportResultDto> ImportCompaniesFromExcel(byte[] fileBytes)
        {
            var result = new Dtos.ImportResultDto();
            var importedCompanies = _salesDataExcelImporter.GetCompaniesFromExcel(fileBytes);

            var allAreas = await _lookup_salesAreaRepository.GetAll().ToListAsync();
            var allTypes = await _lookup_salesCompanyTypeRepository.GetAll().ToListAsync();

            // Separate error rows from valid rows
            var validRows = new List<ImportSalesCompanyDto>();
            foreach (var dto in importedCompanies)
            {
                if (!string.IsNullOrWhiteSpace(dto.Exception))
                {
                    result.ErrorCount++;
                    result.Errors.Add(dto.Exception);
                }
                else if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    result.ErrorCount++;
                    result.Errors.Add(L("Name") + " " + L("IsRequired"));
                }
                else
                {
                    validRows.Add(dto);
                }
            }

            // Group valid rows by company name (case-insensitive) and merge contacts
            var grouped = validRows.GroupBy(r => r.Name.Trim().ToLower());

            foreach (var group in grouped)
            {
                var first = group.First();

                try
                {
                    int? areaId = null;
                    if (!string.IsNullOrWhiteSpace(first.AreaName))
                    {
                        var area = allAreas.FirstOrDefault(a =>
                            string.Equals(a.Name, first.AreaName.Trim(), StringComparison.OrdinalIgnoreCase));
                        areaId = area?.Id;
                    }

                    int? typeId = null;
                    if (!string.IsNullOrWhiteSpace(first.TypeName))
                    {
                        var type = allTypes.FirstOrDefault(t =>
                            string.Equals(t.Name, first.TypeName.Trim(), StringComparison.OrdinalIgnoreCase));
                        typeId = type?.Id;
                    }

                    // Build ContactsJson from all rows in this group
                    var contactsForJson = group
                        .Where(r => !string.IsNullOrWhiteSpace(r.ContactPerson) || !string.IsNullOrWhiteSpace(r.Phone) || !string.IsNullOrWhiteSpace(r.Email))
                        .Select(r => new
                        {
                            name = r.ContactPerson ?? "",
                            designation = r.Designation ?? "",
                            phones = !string.IsNullOrWhiteSpace(r.Phone) ? new[] { r.Phone } : new string[0],
                            emails = !string.IsNullOrWhiteSpace(r.Email) ? new[] { r.Email } : new string[0]
                        }).ToList();

                    var contactsJson = contactsForJson.Count > 0 ? JsonConvert.SerializeObject(contactsForJson) : null;

                    var existing = await _salesCompanyRepository.GetAll()
                        .FirstOrDefaultAsync(c => c.Name == first.Name.Trim());

                    if (existing != null)
                    {
                        existing.Address = first.Address;
                        existing.ContactPerson = first.ContactPerson;
                        existing.Designation = first.Designation;
                        existing.Phone = first.Phone;
                        existing.Email = first.Email;
                        existing.InterestLevel = first.InterestLevel;
                        existing.Latitude = first.Latitude;
                        existing.Longitude = first.Longitude;
                        existing.Notes = first.Notes;
                        existing.WebAddress = first.WebAddress;
                        existing.SalesAreaId = areaId;
                        existing.SalesCompanyTypeId = typeId;
                        existing.ContactsJson = contactsJson;
                    }
                    else
                    {
                        await _salesCompanyRepository.InsertAsync(new SalesCompany
                        {
                            TenantId = (int?)AbpSession.TenantId,
                            CreatorUserId = AbpSession.UserId,
                            Name = first.Name.Trim(),
                            Address = first.Address,
                            ContactPerson = first.ContactPerson,
                            Designation = first.Designation,
                            Phone = first.Phone,
                            Email = first.Email,
                            InterestLevel = first.InterestLevel,
                            Latitude = first.Latitude,
                            Longitude = first.Longitude,
                            Notes = first.Notes,
                            WebAddress = first.WebAddress,
                            IsActive = true,
                            SalesAreaId = areaId,
                            SalesCompanyTypeId = typeId,
                            ContactsJson = contactsJson
                        });
                    }

                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    result.ErrorCount++;
                    result.Errors.Add(first.Name + ": " + ex.Message);
                }
            }

            return result;
        }

        public async Task<Dtos.ParseImportResultDto> ParseImportFile(byte[] fileBytes)
        {
            var result = new Dtos.ParseImportResultDto();
            var importedCompanies = _salesDataExcelImporter.GetCompaniesFromExcel(fileBytes);

            // Get all existing company names for duplicate detection (case-insensitive)
            var existingNames = await _salesCompanyRepository.GetAll()
                .Select(c => c.Name.Trim().ToLower())
                .ToListAsync();
            var existingNameSet = new HashSet<string>(existingNames);

            // Separate error rows (no name or parse errors) from valid rows
            var errorRows = new List<Dtos.ParsedCompanyRowDto>();
            var validRows = new List<ImportSalesCompanyDto>();
            int rowIndex = 0;

            foreach (var dto in importedCompanies)
            {
                rowIndex++;
                if (!string.IsNullOrWhiteSpace(dto.Exception))
                {
                    errorRows.Add(new Dtos.ParsedCompanyRowDto
                    {
                        RowIndex = rowIndex,
                        Name = dto.Name,
                        Status = "error",
                        ErrorMessage = dto.Exception
                    });
                    result.ErrorCount++;
                }
                else if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    errorRows.Add(new Dtos.ParsedCompanyRowDto
                    {
                        RowIndex = rowIndex,
                        Name = dto.Name,
                        Status = "error",
                        ErrorMessage = L("Name") + " " + L("IsRequired")
                    });
                    result.ErrorCount++;
                }
                else
                {
                    validRows.Add(dto);
                }
            }

            // Group valid rows by company name (case-insensitive)
            var grouped = validRows.GroupBy(r => r.Name.Trim().ToLower());
            int mergedIndex = 0;

            foreach (var group in grouped)
            {
                mergedIndex++;
                var first = group.First();

                // Collect contacts from all rows in this group
                var contacts = group.Select(r => new Dtos.ImportContactDto
                {
                    Name = r.ContactPerson,
                    Designation = r.Designation,
                    Phone = r.Phone,
                    Email = r.Email
                }).Where(c => !string.IsNullOrWhiteSpace(c.Name) || !string.IsNullOrWhiteSpace(c.Phone) || !string.IsNullOrWhiteSpace(c.Email)).ToList();

                // Build ContactsJson matching the UI format: [{name, designation, phones:[], emails:[]}]
                var contactsForJson = contacts.Select(c => new
                {
                    name = c.Name ?? "",
                    designation = c.Designation ?? "",
                    phones = !string.IsNullOrWhiteSpace(c.Phone) ? new[] { c.Phone } : new string[0],
                    emails = !string.IsNullOrWhiteSpace(c.Email) ? new[] { c.Email } : new string[0]
                }).ToList();

                var contactsJson = contactsForJson.Count > 0 ? JsonConvert.SerializeObject(contactsForJson) : null;

                var row = new Dtos.ParsedCompanyRowDto
                {
                    RowIndex = mergedIndex,
                    Name = first.Name?.Trim(),
                    Address = first.Address,
                    ContactPerson = contacts.FirstOrDefault()?.Name,
                    Designation = contacts.FirstOrDefault()?.Designation,
                    Phone = contacts.FirstOrDefault()?.Phone,
                    Email = contacts.FirstOrDefault()?.Email,
                    WebAddress = first.WebAddress,
                    AreaName = first.AreaName,
                    TypeName = first.TypeName,
                    Contacts = contacts,
                    ContactsJson = contactsJson
                };

                if (existingNameSet.Contains(first.Name.Trim().ToLower()))
                {
                    row.Status = "duplicate";
                    result.DuplicateCount++;
                }
                else
                {
                    row.Status = "new";
                    result.NewCount++;
                }

                result.Rows.Add(row);
            }

            // Add error rows at the end
            result.Rows.AddRange(errorRows);

            return result;
        }

        [AbpAuthorize(AppPermissions.Pages_SalesCompanies_Create)]
        public async Task<Dtos.ImportResultDto> ImportValidatedCompanies(Dtos.BulkImportCompaniesInput input)
        {
            var result = new Dtos.ImportResultDto();

            if (input?.Companies == null || input.Companies.Count == 0)
                return result;

            var allAreas = await _lookup_salesAreaRepository.GetAll().ToListAsync();
            var allTypes = await _lookup_salesCompanyTypeRepository.GetAll().ToListAsync();

            foreach (var dto in input.Companies)
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    result.ErrorCount++;
                    result.Errors.Add(L("Name") + " " + L("IsRequired"));
                    continue;
                }

                try
                {
                    int? areaId = null;
                    if (!string.IsNullOrWhiteSpace(dto.AreaName))
                    {
                        var area = allAreas.FirstOrDefault(a =>
                            string.Equals(a.Name, dto.AreaName.Trim(), StringComparison.OrdinalIgnoreCase));
                        areaId = area?.Id;
                    }

                    int? typeId = null;
                    if (!string.IsNullOrWhiteSpace(dto.TypeName))
                    {
                        var type = allTypes.FirstOrDefault(t =>
                            string.Equals(t.Name, dto.TypeName.Trim(), StringComparison.OrdinalIgnoreCase));
                        typeId = type?.Id;
                    }

                    await _salesCompanyRepository.InsertAsync(new SalesCompany
                    {
                        TenantId = (int?)AbpSession.TenantId,
                        CreatorUserId = AbpSession.UserId,
                        Name = dto.Name.Trim(),
                        Address = dto.Address,
                        ContactPerson = dto.ContactPerson,
                        Designation = dto.Designation,
                        Phone = dto.Phone,
                        Email = dto.Email,
                        WebAddress = dto.WebAddress,
                        IsActive = true,
                        SalesAreaId = areaId,
                        SalesCompanyTypeId = typeId,
                        ContactsJson = dto.ContactsJson
                    });

                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    result.ErrorCount++;
                    result.Errors.Add(dto.Name + ": " + ex.Message);
                }
            }

            return result;
        }

        public FileDto GetImportTemplate()
        {
            return _salesDataExcelExporter.GetImportTemplate("companies");
        }

        public async Task<List<CompanyNameSuggestionDto>> GetCompanyNameSuggestions(string filter)
        {
            if (string.IsNullOrWhiteSpace(filter) || filter.Length < 2)
                return new List<CompanyNameSuggestionDto>();

            return await _salesCompanyRepository.GetAll()
                .Include(c => c.SalesAreaFk)
                .Where(c => c.Name.Contains(filter))
                .OrderBy(c => c.Name)
                .Take(10)
                .Select(c => new CompanyNameSuggestionDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    AreaName = c.SalesAreaFk != null ? c.SalesAreaFk.Name : null
                })
                .ToListAsync();
        }

    }
}