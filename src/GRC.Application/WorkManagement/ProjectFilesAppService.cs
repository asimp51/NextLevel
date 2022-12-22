using GRC.WorkManagement;
using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.WorkManagement.Exporting;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;

namespace GRC.WorkManagement
{
    [AbpAuthorize(AppPermissions.Pages_ProjectFiles)]
    public class ProjectFilesAppService : GRCAppServiceBase, IProjectFilesAppService
    {
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IProjectFilesExcelExporter _projectFilesExcelExporter;
        private readonly IRepository<Project, int> _lookup_projectRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;


        public ProjectFilesAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<ProjectFile> projectFileRepository, IProjectFilesExcelExporter projectFilesExcelExporter, IRepository<Project, int> lookup_projectRepository)
        {
            _projectFileRepository = projectFileRepository;
            _projectFilesExcelExporter = projectFilesExcelExporter;
            _lookup_projectRepository = lookup_projectRepository;
            _storeProcedureRepository = storeProcedureRepository;
        }

        public async Task<PagedResultDto<GetProjectFileForViewDto>> GetAll(GetAllProjectFilesInput input)
        {

            var filteredProjectFiles = _projectFileRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.ContentType.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter))

                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.ContentType == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter);
                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.FileSizeFilter), e => e.FileSize == input.FileSizeFilter)
                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

            var pagedAndFilteredProjectFiles = filteredProjectFiles
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var projectFiles = from o in pagedAndFilteredProjectFiles
                               join o1 in _lookup_projectRepository.GetAll() on o.RecordId equals o1.Id into j1
                               from s1 in j1.DefaultIfEmpty()
                               where o.ModuleId ==input.ModuleId

                               select new GetProjectFileForViewDto()
                               {
                                   ProjectFile = new ProjectFileDto
                                   {
                                       Bytes = o.Bytes,
                                  //     FilePath = o.FilePath,
                                       FileExtension = o.FileExtension,
                                       FileName = o.FileName,
                                   //    FileSize = o.FileSize,
                                       Id = o.Id
                                   },
                                   ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                               };

            var totalCount = await filteredProjectFiles.CountAsync();

            return new PagedResultDto<GetProjectFileForViewDto>(
                totalCount,
                await projectFiles.ToListAsync()
            );
        }

        public async Task<GetProjectFileForViewDto> GetProjectFileForView(int id)
        {
            var projectFile = await _projectFileRepository.GetAsync(id);

            var output = new GetProjectFileForViewDto { ProjectFile = ObjectMapper.Map<ProjectFileDto>(projectFile) };

            //if (output.ProjectFile.RecordId != null)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_ProjectFiles_Edit)]
        public async Task<GetProjectFileForEditOutput> GetProjectFileForEdit(EntityDto input)
        {
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetProjectFileForEditOutput { ProjectFile = ObjectMapper.Map<CreateOrEditProjectFileDto>(projectFile) };

            //if (output.ProjectFile.RecordId != null)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.ProjectId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditProjectFileDto input)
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

        [AbpAuthorize(AppPermissions.Pages_ProjectFiles_Create)]
        protected virtual async Task Create(CreateOrEditProjectFileDto input)
        {
            var projectFile = ObjectMapper.Map<ProjectFile>(input);


            if (AbpSession.TenantId != null)
            {
                projectFile.TenantId = (int?)AbpSession.TenantId;
            }


            await _projectFileRepository.InsertAsync(projectFile);
        }

        [AbpAuthorize(AppPermissions.Pages_ProjectFiles_Edit)]
        protected virtual async Task Update(CreateOrEditProjectFileDto input)
        {
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, projectFile);
        }

        [AbpAuthorize(AppPermissions.Pages_ProjectFiles_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _projectFileRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetProjectFilesToExcel(GetAllProjectFilesForExcelInput input)
        {

            var filteredProjectFiles = _projectFileRepository.GetAll()
                        //    .Include(e => e.ProjectFk)
                        //  .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FilePath.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter) || e.FileSize.Contains(input.Filter))
                        //  .WhereIf(input.MinBytesFilter != null, e => e.Bytes >= input.MinBytesFilter)
                        //  .WhereIf(input.MaxBytesFilter != null, e => e.Bytes <= input.MaxBytesFilter)
                        //  .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter);
                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.FileSizeFilter), e => e.FileSize == input.FileSizeFilter)
                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

            var query = (from o in filteredProjectFiles
                         join o1 in _lookup_projectRepository.GetAll() on o.RecordId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetProjectFileForViewDto()
                         {
                             ProjectFile = new ProjectFileDto
                             {
                                 Bytes = o.Bytes,
                               //  FilePath = o.FilePath,
                                 FileExtension = o.FileExtension,
                                 FileName = o.FileName,
                              //   FileSize = o.FileSize,
                                 Id = o.Id
                             },
                             ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                         });


            var projectFileListDtos = await query.ToListAsync();

            return _projectFilesExcelExporter.ExportToFile(projectFileListDtos);
        }


        [AbpAuthorize(AppPermissions.Pages_ProjectFiles)]
        public async Task<List<ProjectFileProjectLookupTableDto>> GetAllProjectForTableDropdown(int id)
        {
            var parameters1 = new SqlParameter[] {
                new  SqlParameter("@Id", id),
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var space = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetSapceId", parameters1));

           

            var projects = _lookup_projectRepository.GetAll().Where(c=>c.ParentId== space.FirstOrDefault().Id);
            return  projects.Where(c=>c.Type!=4)
                .Select(project => new ProjectFileProjectLookupTableDto
                {
                    Id = project.Id,
                    DisplayName = project == null || project.Name == null ? "" : project.Name.ToString()
                }).ToList();
        }

    }
}