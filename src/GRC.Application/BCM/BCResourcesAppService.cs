using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.BCM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using Abp.Domain.Uow;

namespace GRC.BCM
{
    public class BCResourcesAppService : GRCAppServiceBase, IBCResourcesAppService
    {
        private readonly IRepository<BCResource> _bcResourceRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public BCResourcesAppService(IUnitOfWorkManager unitOfWorkManager,IRepository<BCResource> bcResourceRepository)
        {
            _bcResourceRepository = bcResourceRepository;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public async Task<PagedResultDto<GetBCResourceForViewDto>> GetAll(GetAllBCResourcesInput input)
        {

            var filteredBCResources = _bcResourceRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.ResourceCategory.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Subcategory.Contains(input.Filter) || e.Icon.Contains(input.Filter) || e.Color.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ResourceCategoryFilter), e => e.ResourceCategory == input.ResourceCategoryFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SubcategoryFilter), e => e.Subcategory == input.SubcategoryFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter), e => e.Icon == input.IconFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter), e => e.Color == input.ColorFilter);

            var pagedAndFilteredBCResources = filteredBCResources
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcResources = from o in pagedAndFilteredBCResources
                              select new
                              {

                                  o.ResourceCategory,
                                  o.Description,
                                  o.Subcategory,
                                  o.Icon,
                                  o.Color,
                                  Id = o.Id
                              };

            var totalCount = await filteredBCResources.CountAsync();

            var dbList = await bcResources.ToListAsync();
            var results = new List<GetBCResourceForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCResourceForViewDto()
                {
                    BCResource = new BCResourceDto
                    {

                        ResourceCategory = o.ResourceCategory,
                        Description = o.Description,
                        Subcategory = o.Subcategory,
                        Icon = o.Icon,
                        Color = o.Color,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCResourceForViewDto>(
                totalCount,
                results
            );

        }
        
       public async Task<GetBCResourceForEditOutput> GetBCAllResource()
        {
            var bcResources =  _bcResourceRepository.GetAll();

           List<CreateOrEditBCResourceDto> BCResource  = new List<CreateOrEditBCResourceDto>();
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "People" });
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "Information and Data" });
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "Physical Infrastructure" });
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "Equipment and Consumables" });
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "Information and Communication Technology" });
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "Transportation and Logistics" });
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "Finance" });
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "Partners and Suppliers" });
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "Raw Material " });
            BCResource.Add(new CreateOrEditBCResourceDto { ResourceCategory = "Method" });

        
            if (bcResources.Count() == 0)
            {
               
                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {
                    foreach (var itm in BCResource)
                    {
                        var bcResource = ObjectMapper.Map<BCResource>(itm);

                        if (AbpSession.TenantId != null)
                        {
                            bcResource.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _bcResourceRepository.InsertAsync(bcResource);

                        await _unitOfWorkManager.Current.SaveChangesAsync();
                        unitOfWork.Complete();

                    }
                    }
                

                var bcAllResource = _bcResourceRepository.GetAll();
                var output = new GetBCResourceForEditOutput { BCResources = ObjectMapper.Map<List<CreateOrEditBCResourceDto>>(bcAllResource) };

                return output;
            }
            else
            {
                var output = new GetBCResourceForEditOutput { BCResources = ObjectMapper.Map<List<CreateOrEditBCResourceDto>>(bcResources) };

                return output;
            }
           
        }

        public async Task<GetBCResourceForEditOutput> GetBCResourceForEdit(EntityDto input)
        {
            var bcResource = await _bcResourceRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCResourceForEditOutput { BCResource = ObjectMapper.Map<CreateOrEditBCResourceDto>(bcResource) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCResourceDto input)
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

        protected virtual async Task Create(CreateOrEditBCResourceDto input)
        {
            var bcResource = ObjectMapper.Map<BCResource>(input);

            if (AbpSession.TenantId != null)
            {
                bcResource.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcResourceRepository.InsertAsync(bcResource);

        }

        protected virtual async Task Update(CreateOrEditBCResourceDto input)
        {
            var bcResource = await _bcResourceRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcResource);

        }

        public async Task Delete(EntityDto input)
        {
            await _bcResourceRepository.DeleteAsync(input.Id);
        }

        public async Task<List<string>> GetSubcategoriesByResourceCategory(string resourceCategory)
        {
            var resource = await _bcResourceRepository.FirstOrDefaultAsync(r => r.ResourceCategory == resourceCategory);
            
            if (resource == null || string.IsNullOrWhiteSpace(resource.Subcategory))
            {
                return new List<string>();
            }
            
            // Split comma-separated subcategories and clean them
            return resource.Subcategory
                .Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();
        }

    }
}