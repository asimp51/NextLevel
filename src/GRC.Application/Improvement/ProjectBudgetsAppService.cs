//using GRC.Improvement;
//					using System.Collections.Generic;


//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.Improvement.Exporting;
//using GRC.Improvement.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.Improvement
//{
//	[AbpAuthorize(AppPermissions.Pages_ProjectBudgets)]
//    public class ProjectBudgetsAppService : GRCAppServiceBase, IProjectBudgetsAppService
//    {
//		 private readonly IRepository<ProjectBudget> _projectBudgetRepository;
//		 private readonly IProjectBudgetsExcelExporter _projectBudgetsExcelExporter;
//		 private readonly IRepository<ImprovementProject,int> _lookup_improvementProjectRepository;
		 

//		  public ProjectBudgetsAppService(IRepository<ProjectBudget> projectBudgetRepository, IProjectBudgetsExcelExporter projectBudgetsExcelExporter , IRepository<ImprovementProject, int> lookup_improvementProjectRepository) 
//		  {
//			_projectBudgetRepository = projectBudgetRepository;
//			_projectBudgetsExcelExporter = projectBudgetsExcelExporter;
//			_lookup_improvementProjectRepository = lookup_improvementProjectRepository;
		
//		  }

//		 public async Task<PagedResultDto<GetProjectBudgetForViewDto>> GetAll(GetAllProjectBudgetsInput input)
//         {
			
//			var filteredProjectBudgets = _projectBudgetRepository.GetAll()
//						.Include( e => e.ImprovementProjectFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.CurrencyName.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.Comments.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
//						.WhereIf(input.MinBudgetedAmountFilter != null, e => e.BudgetedAmount >= input.MinBudgetedAmountFilter)
//						.WhereIf(input.MaxBudgetedAmountFilter != null, e => e.BudgetedAmount <= input.MaxBudgetedAmountFilter)
//						.WhereIf(input.MinActualAmountFilter != null, e => e.ActualAmount >= input.MinActualAmountFilter)
//						.WhereIf(input.MaxActualAmountFilter != null, e => e.ActualAmount <= input.MaxActualAmountFilter)
//						.WhereIf(input.MinBalancedAmountFilter != null, e => e.BalancedAmount >= input.MinBalancedAmountFilter)
//						.WhereIf(input.MaxBalancedAmountFilter != null, e => e.BalancedAmount <= input.MaxBalancedAmountFilter)
//						.WhereIf(input.MinCurrencyFilter != null, e => e.Currency >= input.MinCurrencyFilter)
//						.WhereIf(input.MaxCurrencyFilter != null, e => e.Currency <= input.MaxCurrencyFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.CurrencyNameFilter),  e => e.CurrencyName == input.CurrencyNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter),  e => e.Comments == input.CommentsFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ImprovementProjectTitleFilter), e => e.ImprovementProjectFk != null && e.ImprovementProjectFk.Title == input.ImprovementProjectTitleFilter);

//			var pagedAndFilteredProjectBudgets = filteredProjectBudgets
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var projectBudgets = from o in pagedAndFilteredProjectBudgets
//                         join o1 in _lookup_improvementProjectRepository.GetAll() on o.ImprovementProjectId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         select new GetProjectBudgetForViewDto() {
//							ProjectBudget = new ProjectBudgetDto
//							{
//                                Description = o.Description,
//                                BudgetedAmount = o.BudgetedAmount,
//                                ActualAmount = o.ActualAmount,
//                                BalancedAmount = o.BalancedAmount,
//                                Currency = o.Currency,
//                                CurrencyName = o.CurrencyName,
//                                FilePath = o.FilePath,
//                                Comments = o.Comments,
//                                Id = o.Id
//							},
//                         	ImprovementProjectTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
//						};

//            var totalCount = await filteredProjectBudgets.CountAsync();

//            return new PagedResultDto<GetProjectBudgetForViewDto>(
//                totalCount,
//                await projectBudgets.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetProjectBudgetForViewDto> GetProjectBudgetForView(int id)
//         {
//            var projectBudget = await _projectBudgetRepository.GetAsync(id);

//            var output = new GetProjectBudgetForViewDto { ProjectBudget = ObjectMapper.Map<ProjectBudgetDto>(projectBudget) };

//		    if (output.ProjectBudget.ImprovementProjectId != null)
//            {
//                var _lookupImprovementProject = await _lookup_improvementProjectRepository.FirstOrDefaultAsync((int)output.ProjectBudget.ImprovementProjectId);
//                output.ImprovementProjectTitle = _lookupImprovementProject?.Title?.ToString();
//            }
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_ProjectBudgets_Edit)]
//		 public async Task<GetProjectBudgetForEditOutput> GetProjectBudgetForEdit(EntityDto input)
//         {
//            var projectBudget = await _projectBudgetRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetProjectBudgetForEditOutput {ProjectBudget = ObjectMapper.Map<CreateOrEditProjectBudgetDto>(projectBudget)};

//		    if (output.ProjectBudget.ImprovementProjectId != null)
//            {
//                var _lookupImprovementProject = await _lookup_improvementProjectRepository.FirstOrDefaultAsync((int)output.ProjectBudget.ImprovementProjectId);
//                output.ImprovementProjectTitle = _lookupImprovementProject?.Title?.ToString();
//            }
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditProjectBudgetDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ProjectBudgets_Create)]
//		 protected virtual async Task Create(CreateOrEditProjectBudgetDto input)
//         {
//            var projectBudget = ObjectMapper.Map<ProjectBudget>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				projectBudget.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _projectBudgetRepository.InsertAsync(projectBudget);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ProjectBudgets_Edit)]
//		 protected virtual async Task Update(CreateOrEditProjectBudgetDto input)
//         {
//            var projectBudget = await _projectBudgetRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, projectBudget);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ProjectBudgets_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _projectBudgetRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetProjectBudgetsToExcel(GetAllProjectBudgetsForExcelInput input)
//         {
			
//			var filteredProjectBudgets = _projectBudgetRepository.GetAll()
//						.Include( e => e.ImprovementProjectFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.CurrencyName.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.Comments.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
//						.WhereIf(input.MinBudgetedAmountFilter != null, e => e.BudgetedAmount >= input.MinBudgetedAmountFilter)
//						.WhereIf(input.MaxBudgetedAmountFilter != null, e => e.BudgetedAmount <= input.MaxBudgetedAmountFilter)
//						.WhereIf(input.MinActualAmountFilter != null, e => e.ActualAmount >= input.MinActualAmountFilter)
//						.WhereIf(input.MaxActualAmountFilter != null, e => e.ActualAmount <= input.MaxActualAmountFilter)
//						.WhereIf(input.MinBalancedAmountFilter != null, e => e.BalancedAmount >= input.MinBalancedAmountFilter)
//						.WhereIf(input.MaxBalancedAmountFilter != null, e => e.BalancedAmount <= input.MaxBalancedAmountFilter)
//						.WhereIf(input.MinCurrencyFilter != null, e => e.Currency >= input.MinCurrencyFilter)
//						.WhereIf(input.MaxCurrencyFilter != null, e => e.Currency <= input.MaxCurrencyFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.CurrencyNameFilter),  e => e.CurrencyName == input.CurrencyNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter),  e => e.Comments == input.CommentsFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ImprovementProjectTitleFilter), e => e.ImprovementProjectFk != null && e.ImprovementProjectFk.Title == input.ImprovementProjectTitleFilter);

//			var query = (from o in filteredProjectBudgets
//                         join o1 in _lookup_improvementProjectRepository.GetAll() on o.ImprovementProjectId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         select new GetProjectBudgetForViewDto() { 
//							ProjectBudget = new ProjectBudgetDto
//							{
//                                Description = o.Description,
//                                BudgetedAmount = o.BudgetedAmount,
//                                ActualAmount = o.ActualAmount,
//                                BalancedAmount = o.BalancedAmount,
//                                Currency = o.Currency,
//                                CurrencyName = o.CurrencyName,
//                                FilePath = o.FilePath,
//                                Comments = o.Comments,
//                                Id = o.Id
//							},
//                         	ImprovementProjectTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
//						 });


//            var projectBudgetListDtos = await query.ToListAsync();

//            return _projectBudgetsExcelExporter.ExportToFile(projectBudgetListDtos);
//         }


//			[AbpAuthorize(AppPermissions.Pages_ProjectBudgets)]
//			public async Task<List<ProjectBudgetImprovementProjectLookupTableDto>> GetAllImprovementProjectForTableDropdown()
//			{
//				return await _lookup_improvementProjectRepository.GetAll()
//					.Select(improvementProject => new ProjectBudgetImprovementProjectLookupTableDto
//					{
//						Id = improvementProject.Id,
//						DisplayName = improvementProject == null || improvementProject.Title == null ? "" : improvementProject.Title.ToString()
//					}).ToListAsync();
//			}
							
//    }
//}