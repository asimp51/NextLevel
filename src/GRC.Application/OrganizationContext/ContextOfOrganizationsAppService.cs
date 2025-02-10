

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.OrganizationContext.Exporting;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using NPOI.SS.Formula.Functions;
using GRC.Organizations.Dto;

namespace GRC.OrganizationContext
{
	[AbpAuthorize(AppPermissions.Pages_ContextOfOrganizations)]
    public class ContextOfOrganizationsAppService : GRCAppServiceBase, IContextOfOrganizationsAppService
    {
		 private readonly IRepository<ContextOfOrganization> _contextOfOrganizationRepository;
		 private readonly IContextOfOrganizationsExcelExporter _contextOfOrganizationsExcelExporter;
        private readonly IStoreProcedureRepository _storeProcedureRepository;


        public ContextOfOrganizationsAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<ContextOfOrganization> contextOfOrganizationRepository, IContextOfOrganizationsExcelExporter contextOfOrganizationsExcelExporter ) 
		  {
			_contextOfOrganizationRepository = contextOfOrganizationRepository;
			_contextOfOrganizationsExcelExporter = contextOfOrganizationsExcelExporter;
            _storeProcedureRepository = storeProcedureRepository;

          }

		 public async Task<PagedResultDto<GetContextOfOrganizationForViewDto>> GetAll(GetAllContextOfOrganizationsInput input)
         {
			
			var filteredContextOfOrganizations = _contextOfOrganizationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Question.Contains(input.Filter) || e.Answer.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.QuestionFilter),  e => e.Question == input.QuestionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnswerFilter),  e => e.Answer == input.AnswerFilter);

			var pagedAndFilteredContextOfOrganizations = filteredContextOfOrganizations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var contextOfOrganizations = from o in pagedAndFilteredContextOfOrganizations
                         select new GetContextOfOrganizationForViewDto() {
							ContextOfOrganization = new ContextOfOrganizationDto
							{
                                Question = o.Question,
                                Answer = o.Answer,
                                Id = o.Id
							}
						};

            var totalCount = await filteredContextOfOrganizations.CountAsync();

            return new PagedResultDto<GetContextOfOrganizationForViewDto>(
                totalCount,
                await contextOfOrganizations.ToListAsync()
            );
         }


        public async Task<PagedResultDto<OrganizationUnitDto>> GetAllDepartment(GetAllContextOfOrganizationsInput input)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var allData = ObjectMapper.Map<List<OrganizationUnitDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters));
            var queryableData = allData.AsQueryable();

            var filteredData = queryableData
     .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DisplayName.Contains(input.Filter))
     .Where(c=>c.ParentId!=null);

            var totalCount = filteredData.Count();

            // Create group dictionary
            //var selectListGroups = filteredData
            //    .Where(c => c.ParentId == null)
            //    .Select(i => new
            //    {
            //        Code = i.Code,
            //        Group = new OUListGroup { Name = i.DisplayName }
            //    })
            //    .ToDictionary(x => x.Code, x => x.Group);

            //// Create the SelectListItems with appropriate groups
            //var selectListItems = filteredData
            //    .Where(user => user.ParentId != null) // Exclude parent items from the dropdown
            //    .Select(user => new OUListItem
            //    {
            //        Value = user.Id.ToString(),
            //        Text = user.DisplayName,
            //        Group = selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            //    })
            //    .AsQueryable();

            var pagedAndFilteredData = filteredData
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            return new PagedResultDto<OrganizationUnitDto>(
            totalCount,
            pagedAndFilteredData.ToList()
            );
        }
        public async Task<GetContextOfOrganizationForViewDto> GetContextOfOrganizationForView(int id)
        {
            var contextOfOrganization = await _contextOfOrganizationRepository.GetAsync(id);

            var output = new GetContextOfOrganizationForViewDto { ContextOfOrganization = ObjectMapper.Map<ContextOfOrganizationDto>(contextOfOrganization) };
			
            return output;
         }
		 
		 //[AbpAuthorize(AppPermissions.Pages_ContextOfOrganizations_Edit)]
		 //public async Task<GetContextOfOrganizationForEditOutput> GetContextOfOrganizationForEdit(EntityDto input)
   //      {
   //         var contextOfOrganization = await _contextOfOrganizationRepository.FirstOrDefaultAsync(input.Id);
           
		 //   var output = new GetContextOfOrganizationForEditOutput {ContextOfOrganization = ObjectMapper.Map<CreateOrEditContextOfOrganizationDto>(contextOfOrganization)};
			
   //         return output;
   //      }

		 public async Task CreateOrEdit(IList<CreateOrEditContextOfOrganizationDto> input)
         {
   //         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			foreach(var itm in input)
            {
				var contextOfOrganization = ObjectMapper.Map<ContextOfOrganization>(itm);


				if (AbpSession.TenantId != null)
				{
					contextOfOrganization.TenantId = (int?)AbpSession.TenantId;
				}
				await _contextOfOrganizationRepository.InsertOrUpdateAsync(contextOfOrganization);

			}
		}

		 [AbpAuthorize(AppPermissions.Pages_ContextOfOrganizations_Create)]
		 protected virtual async Task Create(CreateOrEditContextOfOrganizationDto input)
         {
            var contextOfOrganization = ObjectMapper.Map<ContextOfOrganization>(input);

			
			if (AbpSession.TenantId != null)
			{
				contextOfOrganization.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _contextOfOrganizationRepository.InsertAsync(contextOfOrganization);
         }

		 [AbpAuthorize(AppPermissions.Pages_ContextOfOrganizations_Edit)]
		 protected virtual async Task Update(CreateOrEditContextOfOrganizationDto input)
         {
            var contextOfOrganization = await _contextOfOrganizationRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, contextOfOrganization);
         }

		 [AbpAuthorize(AppPermissions.Pages_ContextOfOrganizations_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _contextOfOrganizationRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetContextOfOrganizationsToExcel(GetAllContextOfOrganizationsForExcelInput input)
         {
			
			var filteredContextOfOrganizations = _contextOfOrganizationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Question.Contains(input.Filter) || e.Answer.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.QuestionFilter),  e => e.Question == input.QuestionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnswerFilter),  e => e.Answer == input.AnswerFilter);

			var query = (from o in filteredContextOfOrganizations
                         select new GetContextOfOrganizationForViewDto() { 
							ContextOfOrganization = new ContextOfOrganizationDto
							{
                                Question = o.Question,
                                Answer = o.Answer,
                                Id = o.Id
							}
						 });


            var contextOfOrganizationListDtos = await query.ToListAsync();

            return _contextOfOrganizationsExcelExporter.ExportToFile(contextOfOrganizationListDtos);
         }


    }
}