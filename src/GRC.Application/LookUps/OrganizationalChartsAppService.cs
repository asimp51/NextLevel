using GRC.Authorization.Users;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Abp.Linq;

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_OrganizationalCharts)]
    public class OrganizationalChartsAppService : GRCAppServiceBase, IOrganizationalChartsAppService
    {
		 private readonly IRepository<OrganizationalChart> _organizationalChartRepository;
		 private readonly IOrganizationalChartsExcelExporter _organizationalChartsExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;

		public IAsyncQueryableExecuter AsyncQueryableExecuter
		{
			get;
			set;
		}
		public OrganizationalChartsAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<OrganizationalChart> organizationalChartRepository, IOrganizationalChartsExcelExporter organizationalChartsExcelExporter , IRepository<User, long> lookup_userRepository) 
		  {
			_organizationalChartRepository = organizationalChartRepository;
			_organizationalChartsExcelExporter = organizationalChartsExcelExporter;
			_lookup_userRepository = lookup_userRepository;
			_storeProcedureRepository = storeProcedureRepository;
		  }

		 public async Task<PagedResultDto<GetOrganizationalChartForViewDto>> GetAll(GetAllOrganizationalChartsInput input)
         {
			
			var filteredOrganizationalCharts = _organizationalChartRepository.GetAll()
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var pagedAndFilteredOrganizationalCharts = filteredOrganizationalCharts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var organizationalCharts = from o in pagedAndFilteredOrganizationalCharts
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetOrganizationalChartForViewDto() {
							OrganizationalChart = new OrganizationalChartDto
							{
                                ParentId = o.ParentId,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						};

            var totalCount = await filteredOrganizationalCharts.CountAsync();

            return new PagedResultDto<GetOrganizationalChartForViewDto>(
                totalCount,
                await organizationalCharts.ToListAsync()
            );
         }


		public async Task<List<OrganizationalChartDto>> GetAllList()
		{


			return ObjectMapper.Map<List<OrganizationalChartDto>>(await _organizationalChartRepository.GetAllListAsync());
		
		}

		public async Task<object> GetOrganizationalChartForView()
         {
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
		 
			var data= await _storeProcedureRepository.GetStoreProcedureService("GetOrganizationChart", parameters);

			return data;

		 }
		 
		 [AbpAuthorize(AppPermissions.Pages_OrganizationalCharts_Edit)]
		 public async Task<GetOrganizationalChartForEditOutput> GetOrganizationalChartForEdit(EntityDto input)
         {
            var organizationalChart = await _organizationalChartRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetOrganizationalChartForEditOutput {OrganizationalChart = ObjectMapper.Map<CreateOrEditOrganizationalChartDto>(organizationalChart)};

		    if (output.OrganizationalChart.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.OrganizationalChart.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditOrganizationalChartDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_OrganizationalCharts_Create)]
		 protected virtual async Task<OrganizationalChartDto> Create(CreateOrEditOrganizationalChartDto input)
         {
			var organizationalChart = new OrganizationalChart(AbpSession.TenantId, input.UserId, input.ParentId);
			organizationalChart.Code = await GetNextChildCodeAsync(organizationalChart.ParentId);
			var Id = await _organizationalChartRepository.InsertAndGetIdAsync(organizationalChart);
			await CurrentUnitOfWork.SaveChangesAsync();
			return ObjectMapper.Map<OrganizationalChartDto>(organizationalChart);
		}

		[AbpAuthorize(AppPermissions.Pages_OrganizationalCharts_Edit)]
		 protected virtual async Task Update(CreateOrEditOrganizationalChartDto input)
         {
            var organizationalChart = await _organizationalChartRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, organizationalChart);
         }

		 [AbpAuthorize(AppPermissions.Pages_OrganizationalCharts_Delete)]
         public async Task Delete(EntityDto input)
         {
			foreach (OrganizationalChart item in await FindChildrenAsync(input.Id, recursive: true))
			{
				await _organizationalChartRepository.DeleteAsync(item);
			}

			await _organizationalChartRepository.DeleteAsync(input.Id);
         }

		public async Task<List<OrganizationalChart>> FindChildrenAsync(int? parentId, bool recursive = false)
		{
			if (!recursive)
			{
				return _organizationalChartRepository.GetAllList((OrganizationalChart ou) => ou.ParentId == parentId);
			}

			if (!parentId.HasValue)
			{
				return _organizationalChartRepository.GetAllList();
			}

			string code = await GetCodeAsync(parentId.Value);
			return _organizationalChartRepository.GetAllList((OrganizationalChart ou) => ou.Code.StartsWith(code) && ou.Id != parentId.Value);
		}
		
		public async Task<FileDto> GetOrganizationalChartsToExcel(GetAllOrganizationalChartsForExcelInput input)
         {
			
			var filteredOrganizationalCharts = _organizationalChartRepository.GetAll()
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var query = (from o in filteredOrganizationalCharts
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetOrganizationalChartForViewDto() { 
							OrganizationalChart = new OrganizationalChartDto
							{
                                ParentId = o.ParentId,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						 });


            var organizationalChartListDtos = await query.ToListAsync();

            return _organizationalChartsExcelExporter.ExportToFile(organizationalChartListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_OrganizationalCharts)]
			public async Task<List<OrganizationalChartUserLookupTableDto>> GetAllUserForTableDropdown()
			{
			return (from u in await _lookup_userRepository.GetAllListAsync()
					join oc in await _organizationalChartRepository.GetAllListAsync() on u.Id equals oc.UserId into ps2
					from sub in ps2.DefaultIfEmpty()
					where u.Id != (sub==null ? 0 : sub.UserId)
					select new OrganizationalChartUserLookupTableDto
					{
						Id = u.Id,
						DisplayName =u.FullName
					}).ToList();
					
				
			}


		public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
		{
			OrganizationalChart OrganizationalChart = await GetLastChildOrNullAsync(parentId);
			if (OrganizationalChart == null)
			{
				string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync((int)parentId.Value));
				return OrganizationalChart.AppendCode(parentCode, OrganizationalChart.CreateCode(1));
			}

			return OrganizationalChart.CalculateNextCode(OrganizationalChart.Code);
		}

		public virtual string GetNextChildCode(int? parentId)
		{
			OrganizationalChart lastChildOrNull = GetLastChildOrNull(parentId);
			if (lastChildOrNull == null)
			{
				return OrganizationalChart.AppendCode(parentId.HasValue ? GetCode(parentId.Value) : null, OrganizationalChart.CreateCode(1));
			}

			return OrganizationalChart.CalculateNextCode(lastChildOrNull.Code);
		}

		public virtual async Task<OrganizationalChart> GetLastChildOrNullAsync(int? parentId)
		{
			IOrderedQueryable<OrganizationalChart> queryable = from ou in _organizationalChartRepository.GetAll()
												   where ou.ParentId == parentId
												   orderby ou.Code descending
												   select ou;
			return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
		}

		public virtual OrganizationalChart GetLastChildOrNull(int? parentId)
		{
			return (from ou in _organizationalChartRepository.GetAll()
					where ou.ParentId == parentId
					orderby ou.Code descending
					select ou).FirstOrDefault();
		}

		public virtual async Task<string> GetCodeAsync(int id)
		{
			return (await _organizationalChartRepository.GetAsync(id)).Code;
		}

		public virtual string GetCode(int id)
		{
			return _organizationalChartRepository.Get(id).Code;
		}
	}
}