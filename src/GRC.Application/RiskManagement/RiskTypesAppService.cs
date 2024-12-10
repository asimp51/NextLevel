

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.RiskManagement.Exporting;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.Domain.Uow;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;

namespace GRC.RiskManagement
{
    public class RiskTypesAppService : GRCAppServiceBase, IRiskTypesAppService
    {
		 private readonly IRepository<RiskType> _riskTypeRepository;
		 private readonly IRiskTypesExcelExporter _riskTypesExcelExporter;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public RiskTypesAppService(IHttpContextAccessor httpContextAccessor,IUnitOfWorkManager unitOfWorkManager,IRepository<RiskType> riskTypeRepository, IRiskTypesExcelExporter riskTypesExcelExporter ) 
		  {
			_riskTypeRepository = riskTypeRepository;
			_riskTypesExcelExporter = riskTypesExcelExporter;
			_unitOfWorkManager = unitOfWorkManager;
			_httpContextAccessor = httpContextAccessor;

          }

		 public async Task<PagedResultDto<GetRiskTypeForViewDto>> GetAll(GetAllRiskTypesInput input)
         {
            var claims = _httpContextAccessor.HttpContext.User.Claims;

            
            // Extract claim for Application_OrganizationUnit (single number)
            var ParentOrganizationUnitClaims = claims
                .Where(c => c.Type == "Application_UserParentOrganizationUnit")
                .Select(c => Convert.ToInt64(c.Value)).ToList();
			var filteredRiskTypes = _riskTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
						.Where(c => ParentOrganizationUnitClaims.Contains((long)c.OrganizationUnitId));

				var pagedAndFilteredRiskTypes = filteredRiskTypes
					.OrderBy(input.Sorting ?? "id asc")
					.PageBy(input);

				var riskTypes = from o in pagedAndFilteredRiskTypes
								select new GetRiskTypeForViewDto()
								{
									RiskType = new RiskTypeDto
									{
										Title = o.Title,
										Description = o.Description,
										Id = o.Id
									}
								};

				var totalCount = await filteredRiskTypes.CountAsync();

				return new PagedResultDto<GetRiskTypeForViewDto>(
					totalCount,
					await riskTypes.ToListAsync()
				);
			//}
         }

		public async Task<List<RiskTypeDto>> GetAllType(long OrganizationId)
		{
			//using (_unitOfWorkManager.Current.DisableFilter(AbpDataFilters.MayHaveTenant))
			//{
		
                var filteredRiskTypes = _riskTypeRepository.GetAll().Where(c=>c.OrganizationUnitId== OrganizationId);



				var riskTypes = from o in filteredRiskTypes
								select new RiskTypeDto()
								{
									Title = o.Title,
									Description = o.Description,
									Id = o.Id,
									HighAppetiteDescription = o.HighAppetiteDescription,
									HighAppetiteExample = o.HighAppetiteExample,
									HighAppetiteTitle = o.HighAppetiteTitle,
									ModerateAppetiteDescription = o.ModerateAppetiteDescription,
									ModerateAppetiteExample = o.ModerateAppetiteExample,
									ModerateAppetiteTitle = o.ModerateAppetiteTitle,
									LowAppetiteDescription = o.LowAppetiteDescription,
									LowAppetiteExample = o.LowAppetiteExample,
									LowAppetiteTitle = o.LowAppetiteTitle,
									LowMediumAppetiteDescription = o.LowMediumAppetiteDescription,
									LowMediumAppetiteExample = o.LowMediumAppetiteExample,
									LowMediumAppetiteTitle = o.LowMediumAppetiteTitle,
									ModerateHighAppetiteDescription = o.ModerateHighAppetiteDescription,
									ModerateHighAppetiteExample = o.ModerateHighAppetiteExample,
									ModerateHighAppetiteTitle = o.ModerateHighAppetiteTitle
								};


				return await riskTypes.ToListAsync();
			//}
		}

        public async Task<List<RiskActivityDto>> GetAllType(int?[] Ids)
        {
            //using (_unitOfWorkManager.Current.DisableFilter(AbpDataFilters.MayHaveTenant))
            //{
                var data = (from rt in await _riskTypeRepository.GetAllListAsync()
                            where Ids.Contains(rt.Id)
                            select new RiskActivityDto
                            {
                                Activity = rt.Title,
                                RiskTypeId = 1
                            }).ToList();
                return  data;
           // }
        }


        public async Task<GetRiskTypeForViewDto> GetRiskTypeForView(int id)
         {
            var riskType = await _riskTypeRepository.GetAsync(id);

            var output = new GetRiskTypeForViewDto { RiskType = ObjectMapper.Map<RiskTypeDto>(riskType) };
			
            return output;
         }
		 
		 public async Task<GetRiskTypeForEditOutput> GetRiskTypeForEdit(EntityDto input)
         {
            var riskType = await _riskTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRiskTypeForEditOutput {RiskType = ObjectMapper.Map<CreateOrEditRiskTypeDto>(riskType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRiskTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 protected virtual async Task Create(CreateOrEditRiskTypeDto input)
         {
            var riskType = ObjectMapper.Map<RiskType>(input);

			
			if (AbpSession.TenantId != null)
			{
				riskType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _riskTypeRepository.InsertAsync(riskType);
         }

		 protected virtual async Task Update(CreateOrEditRiskTypeDto input)
         {
            var riskType = await _riskTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, riskType);
         }

         public async Task Delete(EntityDto input)
         {
            await _riskTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetRiskTypesToExcel(GetAllRiskTypesForExcelInput input)
         {
			
			var filteredRiskTypes = _riskTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredRiskTypes
                         select new GetRiskTypeForViewDto() { 
							RiskType = new RiskTypeDto
							{
                                Title = o.Title,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var riskTypeListDtos = await query.ToListAsync();

            return _riskTypesExcelExporter.ExportToFile(riskTypeListDtos);
         }


    }
}