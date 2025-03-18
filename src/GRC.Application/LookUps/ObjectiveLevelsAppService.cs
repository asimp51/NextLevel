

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

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_ObjectiveLevels)]
    public class ObjectiveLevelsAppService : GRCAppServiceBase, IObjectiveLevelsAppService
    {
		 private readonly IRepository<ObjectiveLevel> _objectiveLevelRepository;
		 private readonly IObjectiveLevelsExcelExporter _objectiveLevelsExcelExporter;
		 

		  public ObjectiveLevelsAppService(IRepository<ObjectiveLevel> objectiveLevelRepository, IObjectiveLevelsExcelExporter objectiveLevelsExcelExporter ) 
		  {
			_objectiveLevelRepository = objectiveLevelRepository;
			_objectiveLevelsExcelExporter = objectiveLevelsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetObjectiveLevelForViewDto>> GetAll(GetAllObjectiveLevelsInput input)
         {
			
			var filteredObjectiveLevels = _objectiveLevelRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.LevelName.Contains(input.Filter))
                                    .Where(e => e.Type == input.Type);

            var pagedAndFilteredObjectiveLevels = filteredObjectiveLevels
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var objectiveLevels = from o in pagedAndFilteredObjectiveLevels
                         select new GetObjectiveLevelForViewDto() {
							ObjectiveLevel = new ObjectiveLevelDto
							{
                                Id = o.Id,
								LevelName=o.LevelName,
								IsStatic=o.IsStatic
							}
						};

            var totalCount = await filteredObjectiveLevels.CountAsync();

            return new PagedResultDto<GetObjectiveLevelForViewDto>(
                totalCount,
                await objectiveLevels.ToListAsync()
            );
         }

        public async Task<PagedResultDto<GetObjectiveLevelForViewDto>> GetAllInitiative(GetAllObjectiveLevelsInput input)
        {

            var filteredObjectiveLevels = _objectiveLevelRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.LevelName.Contains(input.Filter))
                        .Where(e => e.Type == 1);

            var pagedAndFilteredObjectiveLevels = filteredObjectiveLevels
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var objectiveLevels = from o in pagedAndFilteredObjectiveLevels
                                  select new GetObjectiveLevelForViewDto()
                                  {
                                      ObjectiveLevel = new ObjectiveLevelDto
                                      {
                                          Id = o.Id,
                                          LevelName = o.LevelName,
                                          IsStatic = o.IsStatic
                                      }
                                  };

            var totalCount = await filteredObjectiveLevels.CountAsync();

            return new PagedResultDto<GetObjectiveLevelForViewDto>(
                totalCount,
                await objectiveLevels.ToListAsync()
            );
        }

        public async Task<GetObjectiveLevelForViewDto> GetObjectiveLevelForView(int id)
         {
            var objectiveLevel = await _objectiveLevelRepository.GetAsync(id);

            var output = new GetObjectiveLevelForViewDto { ObjectiveLevel = ObjectMapper.Map<ObjectiveLevelDto>(objectiveLevel) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ObjectiveLevels_Edit)]
		 public async Task<GetObjectiveLevelForEditOutput> GetObjectiveLevelForEdit(EntityDto input)
         {
            var objectiveLevel = await _objectiveLevelRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetObjectiveLevelForEditOutput {ObjectiveLevel = ObjectMapper.Map<CreateOrEditObjectiveLevelDto>(objectiveLevel)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditObjectiveLevelDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ObjectiveLevels_Create)]
		 protected virtual async Task Create(CreateOrEditObjectiveLevelDto input)
         {
            var objectiveLevel = ObjectMapper.Map<ObjectiveLevel>(input);

			
			if (AbpSession.TenantId != null)
			{
				objectiveLevel.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _objectiveLevelRepository.InsertAsync(objectiveLevel);
         }

		 [AbpAuthorize(AppPermissions.Pages_ObjectiveLevels_Edit)]
		 protected virtual async Task Update(CreateOrEditObjectiveLevelDto input)
         {
            var objectiveLevel = await _objectiveLevelRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, objectiveLevel);
         }

		 [AbpAuthorize(AppPermissions.Pages_ObjectiveLevels_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _objectiveLevelRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetObjectiveLevelsToExcel(GetAllObjectiveLevelsForExcelInput input)
         {
			
			var filteredObjectiveLevels = _objectiveLevelRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.LevelName.Contains(input.Filter));

			var query = (from o in filteredObjectiveLevels
                         select new GetObjectiveLevelForViewDto() { 
							ObjectiveLevel = new ObjectiveLevelDto
							{
                                Id = o.Id,
								LevelName=o.LevelName
							}
						 });


            var objectiveLevelListDtos = await query.ToListAsync();

            return _objectiveLevelsExcelExporter.ExportToFile(objectiveLevelListDtos);
         }


    }
}