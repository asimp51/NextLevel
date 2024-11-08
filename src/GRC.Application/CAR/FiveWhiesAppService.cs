

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.CAR.Exporting;
using GRC.CAR.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.Linq;
using GRC.Inspection.Dtos;
using GRC.Inspection;

namespace GRC.CAR
{
    public class FiveWhiesAppService : GRCAppServiceBase, IFiveWhiesAppService
    {
		 private readonly IRepository<FiveWhy> _fiveWhyRepository;
		 private readonly IFiveWhiesExcelExporter _fiveWhiesExcelExporter;
		private readonly ICorrectiveActionsAppService _correctiveActionsAppService;
        private readonly IIncidentsAppService _incidentsAppService;

        public IAsyncQueryableExecuter AsyncQueryableExecuter
		{
			get;
			set;
		}


		public FiveWhiesAppService(IIncidentsAppService incidentsAppService,ICorrectiveActionsAppService correctiveActionsAppService,IRepository<FiveWhy> fiveWhyRepository, IFiveWhiesExcelExporter fiveWhiesExcelExporter ) 
		  {
			_fiveWhyRepository = fiveWhyRepository;
			_fiveWhiesExcelExporter = fiveWhiesExcelExporter;
			_correctiveActionsAppService = correctiveActionsAppService;
			_incidentsAppService = incidentsAppService;

          }

		 public async Task<PagedResultDto<GetFiveWhyForViewDto>> GetAll(GetAllFiveWhiesInput input)
         {
			
			var filteredFiveWhies = _fiveWhyRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Question.Contains(input.Filter) || e.Code.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.QuestionFilter),  e => e.Question == input.QuestionFilter)
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CodeFilter),  e => e.Code == input.CodeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter);

			var pagedAndFilteredFiveWhies = filteredFiveWhies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var fiveWhies = from o in pagedAndFilteredFiveWhies
                         select new GetFiveWhyForViewDto() {
							FiveWhy = new FiveWhyDto
							{
                                Question = o.Question,
                                ParentId = o.ParentId,
                                Code = o.Code,
                                Color = o.Color,
                                Id = o.Id
							}
						};

            var totalCount = await filteredFiveWhies.CountAsync();

            return new PagedResultDto<GetFiveWhyForViewDto>(
                totalCount,
                await fiveWhies.ToListAsync()
            );
         }
		 
		 public async Task<GetFiveWhyForViewDto> GetFiveWhyForView(int id)
         {
            var fiveWhy = await _fiveWhyRepository.GetAsync(id);

            var output = new GetFiveWhyForViewDto { FiveWhy = ObjectMapper.Map<FiveWhyDto>(fiveWhy) };
			
            return output;
         }
		 
		 public async Task<GetFiveWhyForEditOutput> GetFiveWhyForEdit(EntityDto input)
         {
            var fiveWhy = await _fiveWhyRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetFiveWhyForEditOutput {FiveWhy = ObjectMapper.Map<CreateOrEditFiveWhyDto>(fiveWhy)};
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditFiveWhyDto input)
         {
            if(input.Id == null){
			return	await Create(input);
			}
			else{
				await Update(input);
				return input.Id;
			}
         }

		 protected virtual async Task<int> Create(CreateOrEditFiveWhyDto input)
         {
           // var fiveWhy = ObjectMapper.Map<FiveWhy>(input);

			
			//if (AbpSession.TenantId != null)
			//{
			//	fiveWhy.TenantId = (int?) AbpSession.TenantId;
			//}
			//      if(input.ParentId==null)
			//         {
			//	fiveWhy.ParentId = 0;

			//}
			var fiveWhy = new FiveWhy(AbpSession.TenantId, input.Question, input.ParentId);
			fiveWhy.Code = await GetNextChildCodeAsync(fiveWhy.ParentId);
			var Id = await _fiveWhyRepository.InsertAndGetIdAsync(fiveWhy);
			await CurrentUnitOfWork.SaveChangesAsync();
		//	var Id= await _fiveWhyRepository.InsertAndGetIdAsync(fiveWhy);
			foreach(var itm in input.Whys)
            {
				var fiveWhy1 = ObjectMapper.Map<FiveWhy>(itm);
				fiveWhy1.ParentId = Id;

				if (AbpSession.TenantId != null)
				{
					fiveWhy1.TenantId = (int?)AbpSession.TenantId;
				}
				fiveWhy1.Code = await GetNextChildCodeAsync(fiveWhy1.ParentId);
				await _fiveWhyRepository.InsertAsync(fiveWhy1);
				await CurrentUnitOfWork.SaveChangesAsync();

			}
			if(input.ParentId==null && input.CARId !=null)
            {
				var car = new CreateOrEditCorrectiveActionDto {
					Id = input.CARId,
					RCAMethod = input.Type,
					FiveId =Id
                };
				await _correctiveActionsAppService.UpdateFive(car);
			}
			else if(input.ParentId == null && input.IncidentId != null)
			{
                var car = new CreateOrEditIncidentDto
                {
                    Id = input.IncidentId,
                    FiveId = Id
                };
                await _incidentsAppService.UpdateFive(car);
            }
			return Id;
         }

		 protected virtual async Task Update(CreateOrEditFiveWhyDto input)
         {
            var fiveWhy = await _fiveWhyRepository.FirstOrDefaultAsync((int)input.Id);
			fiveWhy.Question = input.Question;
			await _fiveWhyRepository.UpdateAsync(fiveWhy);
			await CurrentUnitOfWork.SaveChangesAsync();
			//input.ParentId = fiveWhy.ParentId;
			foreach (var itm in input.Whys)
			{
				var fiveWhy1 = await _fiveWhyRepository.FirstOrDefaultAsync((int)itm.Id);
				if (fiveWhy1 == null)
				{
					fiveWhy1 = ObjectMapper.Map<FiveWhy>(itm);
					fiveWhy1.ParentId = input.Id;

					if (AbpSession.TenantId != null)
					{
						fiveWhy1.TenantId = (int?)AbpSession.TenantId;
					}
					fiveWhy1.Code = await GetNextChildCodeAsync(fiveWhy1.ParentId);

					await _fiveWhyRepository.InsertAsync(fiveWhy1);
					await CurrentUnitOfWork.SaveChangesAsync();
				}
                else
                {
					//ObjectMapper.Map(input, fiveWhy1);
					fiveWhy1.Question = itm.Question;
					await _fiveWhyRepository.UpdateAsync(fiveWhy1);


				}

			}
			

		}

		public async Task UpdateData(CreateOrEditFiveWhyDto input)
		{

			var fiveWhy = await _fiveWhyRepository.FirstOrDefaultAsync((int)input.Id);
			fiveWhy.Color = input.Color;
			await _fiveWhyRepository.UpdateAsync(fiveWhy);
		}
		

		public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
		{
			FiveWhy fiveWhy = await GetLastChildOrNullAsync(parentId);
			if (fiveWhy == null)
			{
				string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync(parentId.Value));
				return FiveWhy.AppendCode(parentCode, FiveWhy.CreateCode(1));
			}

			return FiveWhy.CalculateNextCode(fiveWhy.Code);
		}

		public virtual string GetNextChildCode(int? parentId)
		{
			FiveWhy lastChildOrNull = GetLastChildOrNull(parentId);
			if (lastChildOrNull == null)
			{
				return FiveWhy.AppendCode(parentId.HasValue ? GetCode(parentId.Value) : null, FiveWhy.CreateCode(1));
			}

			return FiveWhy.CalculateNextCode(lastChildOrNull.Code);
		}

		public virtual async Task<FiveWhy> GetLastChildOrNullAsync(int? parentId)
		{
			IOrderedQueryable<FiveWhy> queryable = from ou in _fiveWhyRepository.GetAll()
															where ou.ParentId == parentId
															orderby ou.Code descending
															select ou;
			return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
		}

		public virtual FiveWhy GetLastChildOrNull(int? parentId)
		{
			return (from ou in _fiveWhyRepository.GetAll()
					where ou.ParentId == parentId
					orderby ou.Code descending
					select ou).FirstOrDefault();
		}

		public virtual async Task<string> GetCodeAsync(int id)
		{
			return (await _fiveWhyRepository.GetAsync(id)).Code;
		}

		public virtual string GetCode(int id)
		{
			return _fiveWhyRepository.Get(id).Code;
		}


		//protected virtual async Task ValidateOrganizationUnitAsync(FiveWhy fiveWhy)
		//{
		//	if ((await FindChildrenAsync(fiveWhy.ParentId)).Where((FiveWhy ou) => ou.Id != fiveWhy.Id).ToList().Any((FiveWhy ou) => ou.Question == fiveWhy.Question))
		//	{
		//		throw new UserFriendlyException(L("OrganizationUnitDuplicateDisplayNameWarning", fiveWhy.Question));
		//	}
		//}

		//protected virtual void ValidateOrganizationUnit(OrganizationUnit organizationUnit)
		//{
		//	if ((from ou in FindChildren(organizationUnit.ParentId)
		//		 where ou.Id != organizationUnit.Id
		//		 select ou).ToList().Any((OrganizationUnit ou) => ou.DisplayName == organizationUnit.DisplayName))
		//	{
		//		throw new UserFriendlyException(L("OrganizationUnitDuplicateDisplayNameWarning", organizationUnit.DisplayName));
		//	}
		//}
		public async Task Delete(EntityDto input)
         {
            await _fiveWhyRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetFiveWhiesToExcel(GetAllFiveWhiesForExcelInput input)
         {
			
			var filteredFiveWhies = _fiveWhyRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Question.Contains(input.Filter) || e.Code.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.QuestionFilter),  e => e.Question == input.QuestionFilter)
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CodeFilter),  e => e.Code == input.CodeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter);

			var query = (from o in filteredFiveWhies
                         select new GetFiveWhyForViewDto() { 
							FiveWhy = new FiveWhyDto
							{
                                Question = o.Question,
                                ParentId = o.ParentId,
                                Code = o.Code,
                                Color = o.Color,
                                Id = o.Id
							}
						 });


            var fiveWhyListDtos = await query.ToListAsync();

            return _fiveWhiesExcelExporter.ExportToFile(fiveWhyListDtos);
         }


    }
}