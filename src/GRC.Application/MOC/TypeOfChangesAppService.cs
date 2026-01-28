using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MOC.Exporting;
using GRC.MOC.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.MOC
{
    [AbpAuthorize(AppPermissions.Pages_TypeOfChanges)]
    public class TypeOfChangesAppService : GRCAppServiceBase, ITypeOfChangesAppService
    {
        private readonly IRepository<TypeOfChange> _typeOfChangeRepository;
        private readonly ITypeOfChangesExcelExporter _typeOfChangesExcelExporter;

        public TypeOfChangesAppService(IRepository<TypeOfChange> typeOfChangeRepository, ITypeOfChangesExcelExporter typeOfChangesExcelExporter)
        {
            _typeOfChangeRepository = typeOfChangeRepository;
            _typeOfChangesExcelExporter = typeOfChangesExcelExporter;

        }

        public async Task<PagedResultDto<GetTypeOfChangeForViewDto>> GetAll(GetAllTypeOfChangesInput input)
        {
            // Seed default data if no records exist for this tenant
            await SeedDefaultTypeOfChangesAsync();

            var filteredTypeOfChanges = _typeOfChangeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredTypeOfChanges = filteredTypeOfChanges
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var typeOfChanges = from o in pagedAndFilteredTypeOfChanges
                                select new
                                {

                                    o.Title,
                                    o.Description,
                                    o.IsStatic,
                                    Id = o.Id
                                };

            var totalCount = await filteredTypeOfChanges.CountAsync();

            var dbList = await typeOfChanges.ToListAsync();
            var results = new List<GetTypeOfChangeForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTypeOfChangeForViewDto()
                {
                    TypeOfChange = new TypeOfChangeDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        IsStatic = o.IsStatic,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTypeOfChangeForViewDto>(
                totalCount,
                results
            );

        }

        private async Task SeedDefaultTypeOfChangesAsync()
        {
            var existingCount = await _typeOfChangeRepository.CountAsync();

            if (existingCount == 0)
            {
                // No data exists - seed default values
                var defaultTypes = new List<TypeOfChange>
                {
                    new TypeOfChange { Title = "Process Change", Description = "Changes to business processes or workflows", IsStatic = true, TenantId = AbpSession.TenantId },
                    new TypeOfChange { Title = "Equipment Change", Description = "Changes to equipment or machinery", IsStatic = true, TenantId = AbpSession.TenantId },
                    new TypeOfChange { Title = "Organizational Change", Description = "Changes to organizational structure or personnel", IsStatic = true, TenantId = AbpSession.TenantId },
                    new TypeOfChange { Title = "Software/IT Change", Description = "Changes to software, applications or IT systems", IsStatic = true, TenantId = AbpSession.TenantId },
                    new TypeOfChange { Title = "Vendor/Supplier Change", Description = "Changes to vendors, suppliers or third parties", IsStatic = true, TenantId = AbpSession.TenantId },
                    new TypeOfChange { Title = "Document Change", Description = "Changes to documents, procedures or policies", IsStatic = true, TenantId = AbpSession.TenantId },
                    new TypeOfChange { Title = "Facility Change", Description = "Changes to facilities or infrastructure", IsStatic = true, TenantId = AbpSession.TenantId },
                    new TypeOfChange { Title = "Personnel Change", Description = "Changes related to personnel or roles", IsStatic = true, TenantId = AbpSession.TenantId }
                };

                foreach (var typeOfChange in defaultTypes)
                {
                    await _typeOfChangeRepository.InsertAsync(typeOfChange);
                }
            }
            else
            {
                // Data exists - update all records to have IsStatic = true if not already set
                var allTypes = await _typeOfChangeRepository.GetAllListAsync();
                foreach (var typeOfChange in allTypes.Where(t => !t.IsStatic))
                {
                    typeOfChange.IsStatic = true;
                    await _typeOfChangeRepository.UpdateAsync(typeOfChange);
                }
            }
        }

        public async Task<GetTypeOfChangeForViewDto> GetTypeOfChangeForView(int id)
        {
            var typeOfChange = await _typeOfChangeRepository.GetAsync(id);

            var output = new GetTypeOfChangeForViewDto { TypeOfChange = ObjectMapper.Map<TypeOfChangeDto>(typeOfChange) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_TypeOfChanges_Edit)]
        public async Task<GetTypeOfChangeForEditOutput> GetTypeOfChangeForEdit(EntityDto input)
        {
            var typeOfChange = await _typeOfChangeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetTypeOfChangeForEditOutput { TypeOfChange = ObjectMapper.Map<CreateOrEditTypeOfChangeDto>(typeOfChange) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditTypeOfChangeDto input)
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

        [AbpAuthorize(AppPermissions.Pages_TypeOfChanges_Create)]
        protected virtual async Task Create(CreateOrEditTypeOfChangeDto input)
        {
            var typeOfChange = ObjectMapper.Map<TypeOfChange>(input);

            if (AbpSession.TenantId != null)
            {
                typeOfChange.TenantId = (int?)AbpSession.TenantId;
            }

            await _typeOfChangeRepository.InsertAsync(typeOfChange);

        }

        [AbpAuthorize(AppPermissions.Pages_TypeOfChanges_Edit)]
        protected virtual async Task Update(CreateOrEditTypeOfChangeDto input)
        {
            var typeOfChange = await _typeOfChangeRepository.FirstOrDefaultAsync((int)input.Id);
            if (typeOfChange != null && typeOfChange.IsStatic)
            {
                throw new UserFriendlyException(L("CannotEditStaticRecord"));
            }
            ObjectMapper.Map(input, typeOfChange);

        }

        [AbpAuthorize(AppPermissions.Pages_TypeOfChanges_Delete)]
        public async Task Delete(EntityDto input)
        {
            var typeOfChange = await _typeOfChangeRepository.FirstOrDefaultAsync(input.Id);
            if (typeOfChange != null && typeOfChange.IsStatic)
            {
                throw new UserFriendlyException(L("CannotDeleteStaticRecord"));
            }
            await _typeOfChangeRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetTypeOfChangesToExcel(GetAllTypeOfChangesForExcelInput input)
        {

            var filteredTypeOfChanges = _typeOfChangeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredTypeOfChanges
                         select new GetTypeOfChangeForViewDto()
                         {
                             TypeOfChange = new TypeOfChangeDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });

            var typeOfChangeListDtos = await query.ToListAsync();

            return _typeOfChangesExcelExporter.ExportToFile(typeOfChangeListDtos);
        }

    }
}