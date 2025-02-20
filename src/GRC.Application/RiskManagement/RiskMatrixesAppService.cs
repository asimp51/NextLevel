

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
using GRC.Authorization.Users;
using Abp.UI;

namespace GRC.RiskManagement
{
	[AbpAuthorize(AppPermissions.Pages_RiskMatrixes)]
    public class RiskMatrixesAppService : GRCAppServiceBase, IRiskMatrixesAppService
    {
		 private readonly IRepository<RiskMatrix> _riskMatrixRepository;
		 private readonly IRiskMatrixesExcelExporter _riskMatrixesExcelExporter;
		private readonly IUnitOfWorkManager _unitOfWorkManager;
		private readonly IRepository<Likelihood> _likelihoodRepository;
		private readonly IRepository<Consequence> _consequenceRepository;
		private readonly IRepository<LegendKey> _legendKeyRepository;
		private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IRepository<Risk> _riskRepository;

		public RiskMatrixesAppService(IRepository<Risk> riskRepository,IRepository<User, long> lookup_userRepository,IRepository<LegendKey> legendKeyRepository, IRepository<Consequence> consequenceRepository, IRepository<Likelihood> likelihoodRepository,IUnitOfWorkManager unitOfWorkManager,IRepository<RiskMatrix> riskMatrixRepository, IRiskMatrixesExcelExporter riskMatrixesExcelExporter ) 
		  {
			_riskMatrixRepository = riskMatrixRepository;
			_riskMatrixesExcelExporter = riskMatrixesExcelExporter;
			_unitOfWorkManager = unitOfWorkManager;
			_likelihoodRepository = likelihoodRepository;
			_consequenceRepository = consequenceRepository;
			_legendKeyRepository = legendKeyRepository;
			_lookup_userRepository = lookup_userRepository;
			_riskRepository = riskRepository;
		}

		 public async Task<PagedResultDto<GetRiskMatrixForViewDto>> GetAll(GetAllRiskMatrixesInput input)
         {

			var filteredRiskMatrixes = _riskMatrixRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
						.Where(c => c.Type == 1);
						//WhereIf(!string.IsNullOrWhiteSpace(input.IsDefaultFilter),  e => e.IsDefault == input.IsDefaultFilter);
			//if(filteredRiskMatrixes==null)
   //         {
			//	using (var unitOfWork = _unitOfWorkManager.Begin())
			//	{
			//		using (_unitOfWorkManager.Current.SetTenantId(null))
			//		{
			//			var riskMatrix = await _riskMatrixRepository.FirstOrDefaultAsync(1);
			//			if (AbpSession.TenantId != null)
			//			{
			//				riskMatrix.TenantId = (int?)AbpSession.TenantId;
			//			}


			//			await _riskMatrixRepository.InsertAsync(riskMatrix);
			//		}
					
			//		await unitOfWork.CompleteAsync();
			//	}
			//	filteredRiskMatrixes = _riskMatrixRepository.GetAll()
			//		   .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) )
			//		   .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter);
			//			//.WhereIf(!string.IsNullOrWhiteSpace(input.IsDefaultFilter), e => e.IsDefault == input.IsDefaultFilter);
			//}

			var pagedAndFilteredRiskMatrixes = filteredRiskMatrixes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var riskMatrixes = from o in pagedAndFilteredRiskMatrixes
							   join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
							   from s7 in j7.DefaultIfEmpty()
							   select new GetRiskMatrixForViewDto() {
							RiskMatrix = new RiskMatrixDto
							{
                                Name = o.Name,
                                IsDefault = o.IsDefault,
                                Id = o.Id,
								CreationTime=o.CreationTime,
								CreatorUserId=o.CreatorUserId
							},

							UserName= s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),

							   };

            var totalCount = await filteredRiskMatrixes.CountAsync();

            return new PagedResultDto<GetRiskMatrixForViewDto>(
                totalCount,
                await riskMatrixes.ToListAsync()
            );
         }


        public async Task<PagedResultDto<GetRiskMatrixForViewDto>> GetAllAppetite(GetAllRiskMatrixesInput input)
        {

            var filteredRiskMatrixes = _riskMatrixRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .Where(c => c.Type == 2);
            //WhereIf(!string.IsNullOrWhiteSpace(input.IsDefaultFilter),  e => e.IsDefault == input.IsDefaultFilter);
            //if(filteredRiskMatrixes==null)
            //         {
            //	using (var unitOfWork = _unitOfWorkManager.Begin())
            //	{
            //		using (_unitOfWorkManager.Current.SetTenantId(null))
            //		{
            //			var riskMatrix = await _riskMatrixRepository.FirstOrDefaultAsync(1);
            //			if (AbpSession.TenantId != null)
            //			{
            //				riskMatrix.TenantId = (int?)AbpSession.TenantId;
            //			}


            //			await _riskMatrixRepository.InsertAsync(riskMatrix);
            //		}

            //		await unitOfWork.CompleteAsync();
            //	}
            //	filteredRiskMatrixes = _riskMatrixRepository.GetAll()
            //		   .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) )
            //		   .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter);
            //			//.WhereIf(!string.IsNullOrWhiteSpace(input.IsDefaultFilter), e => e.IsDefault == input.IsDefaultFilter);
            //}

            var pagedAndFilteredRiskMatrixes = filteredRiskMatrixes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var riskMatrixes = from o in pagedAndFilteredRiskMatrixes
                               join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                               from s7 in j7.DefaultIfEmpty()
                               select new GetRiskMatrixForViewDto()
                               {
                                   RiskMatrix = new RiskMatrixDto
                                   {
                                       Name = o.Name,
                                       IsDefault = o.IsDefault,
                                       Id = o.Id,
                                       CreationTime = o.CreationTime,
                                       CreatorUserId = o.CreatorUserId
                                   },

                                   UserName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),

                               };

            var totalCount = await filteredRiskMatrixes.CountAsync();

            return new PagedResultDto<GetRiskMatrixForViewDto>(
                totalCount,
                await riskMatrixes.ToListAsync()
            );
        }

        public async Task<GetRiskMatrixForViewDto> GetRiskMatrixForView(int id)
         {
            var riskMatrix = await _riskMatrixRepository.GetAsync(id);

            var output = new GetRiskMatrixForViewDto { RiskMatrix = ObjectMapper.Map<RiskMatrixDto>(riskMatrix) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_RiskMatrixes_Edit)]
		 public async Task<GetRiskMatrixForEditOutput> GetRiskMatrixForEdit(EntityDto input)
         {
            var riskMatrix = await _riskMatrixRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRiskMatrixForEditOutput {RiskMatrix = ObjectMapper.Map<CreateOrEditRiskMatrixDto>(riskMatrix)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRiskMatrixDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskMatrixes_Create)]
		 protected virtual async Task Create(CreateOrEditRiskMatrixDto input)
         {
			//var data = await _riskMatrixRepository.GetAll().Where(c=>c.IsDefault==true).FirstOrDefaultAsync();
			//	data.IsDefault = false;
			//	await _riskMatrixRepository.UpdateAsync(data);
			if (input.Type == 1)
			{
				var riskMatrix = ObjectMapper.Map<RiskMatrix>(input);


				if (AbpSession.TenantId != null)
				{
					riskMatrix.TenantId = (int?)AbpSession.TenantId;
				}


				var id = await _riskMatrixRepository.InsertAndGetIdAsync(riskMatrix);
				
				foreach (var itm in input.LegendKeyList)
				{
					var LegendKey = ObjectMapper.Map<LegendKey>(itm);
					if (AbpSession.TenantId != null)
					{
						LegendKey.TenantId = (int?)AbpSession.TenantId;
					}
					LegendKey.RiskMatrixId = id;

					await _legendKeyRepository.InsertOrUpdateAndGetIdAsync(LegendKey);
				}
			}
			else
			{

			}
		}

		public async Task<object> UpdateStatus(CreateOrEditRiskMatrixDto input)
		{
			var data = await _riskMatrixRepository.GetAll().Where(c => c.IsDefault == true).FirstOrDefaultAsync();
			data.IsDefault = false;
			await _riskMatrixRepository.UpdateAsync(data);

			var riskMatrix = await _riskMatrixRepository.FirstOrDefaultAsync((int)input.Id);
			riskMatrix.IsDefault = input.IsDefault;
		    return await _riskMatrixRepository.InsertOrUpdateAsync(riskMatrix);
			
		}


		[AbpAuthorize(AppPermissions.Pages_RiskMatrixes_Edit)]
		 protected virtual async Task Update(CreateOrEditRiskMatrixDto input)
         {
            var riskMatrix = await _riskMatrixRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, riskMatrix);

			//await _consequenceRepository.DeleteAsync(c => c.RiskMatrixId == (int)input.Id);
			//         await _likelihoodRepository.DeleteAsync(c => c.RiskMatrixId == (int)input.Id);
			//       await _legendKeyRepository.DeleteAsync(c => c.RiskMatrixId == (int)input.Id);


			//         foreach (var itm in input.ConsequencesList)
			//{
			//	var Consequences = ObjectMapper.Map<Consequence>(itm);
			//	if (AbpSession.TenantId != null)
			//	{
			//		Consequences.TenantId = (int?)AbpSession.TenantId;
			//	}
			//	Consequences.RiskMatrixId = input.Id;

			//	await _consequenceRepository.InsertOrUpdateAndGetIdAsync(Consequences);
			//}


			//foreach (var itm in input.LikelihoodList)
			//{
			//	var Likelihood = ObjectMapper.Map<Likelihood>(itm);
			//	if (AbpSession.TenantId != null)
			//	{
			//		Likelihood.TenantId = (int?)AbpSession.TenantId;
			//	}
			//	Likelihood.RiskMatrixId = input.Id;

			//	await _likelihoodRepository.InsertOrUpdateAndGetIdAsync(Likelihood);
			//}


			foreach (var itm in input.LegendKeyList)
			{
				var LegendKey = ObjectMapper.Map<LegendKey>(itm);
				if (AbpSession.TenantId != null)
				{
					LegendKey.TenantId = (int?)AbpSession.TenantId;
				}
				LegendKey.RiskMatrixId = input.Id;

				await _legendKeyRepository.InsertOrUpdateAndGetIdAsync(LegendKey);
			}
		}

		 [AbpAuthorize(AppPermissions.Pages_RiskMatrixes_Delete)]
         public async Task Delete(EntityDto input)
         {
			var ACK = (from ck in _riskRepository.GetAll()
					   where ck.RiskMatrixToolId == input.Id
					   select ck).FirstOrDefault();
			if (ACK == null)
			{
				await _riskMatrixRepository.DeleteAsync(input.Id);
				await _likelihoodRepository.DeleteAsync(c=>c.RiskMatrixId== input.Id);
				await _consequenceRepository.DeleteAsync(c => c.RiskMatrixId == input.Id);
				await _legendKeyRepository.DeleteAsync(c => c.RiskMatrixId == input.Id);

			}
			else
				throw new UserFriendlyException(L("ThisRiskMatrixisLinkedWithSomeRisk"));
         } 

		public async Task<FileDto> GetRiskMatrixesToExcel(GetAllRiskMatrixesForExcelInput input)
         {

			var filteredRiskMatrixes = _riskMatrixRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter);
						//.WhereIf(!string.IsNullOrWhiteSpace(input.IsDefaultFilter),  e => e.IsDefault == input.IsDefaultFilter);

			var query = (from o in filteredRiskMatrixes
                         select new GetRiskMatrixForViewDto() { 
							RiskMatrix = new RiskMatrixDto
							{
                                Name = o.Name,
                                IsDefault = o.IsDefault,
                                Id = o.Id
							}
						 });


            var riskMatrixListDtos = await query.ToListAsync();

            return _riskMatrixesExcelExporter.ExportToFile(riskMatrixListDtos);
         }


    }
}