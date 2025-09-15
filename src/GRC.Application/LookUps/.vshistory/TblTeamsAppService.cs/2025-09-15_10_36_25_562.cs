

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
using GRC.Lookups;
using GRC.Authorization.Users;
using GRC.MRM.Dtos;
using System.Data.SqlClient;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;

namespace GRC.LookUps
{
    public class TblTeamsAppService : GRCAppServiceBase, ITblTeamsAppService
    {
		 private readonly IRepository<TblTeam> _tblTeamRepository;
		 private readonly ITblTeamsExcelExporter _tblTeamsExcelExporter;
		private readonly IRepository<TblTeamMember> _tblTeamMemberRepository;
		private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;


		public TblTeamsAppService(IRepository<User, long> lookup_userRepository,IRepository<TblTeamMember> tblTeamMemberRepository,IRepository<TblTeam> tblTeamRepository, ITblTeamsExcelExporter tblTeamsExcelExporter, IStoreProcedureRepository storeProcedureRepository )
		  {
			_tblTeamRepository = tblTeamRepository;
			_tblTeamsExcelExporter = tblTeamsExcelExporter;
			_tblTeamMemberRepository = tblTeamMemberRepository;
			_lookup_userRepository = lookup_userRepository;
			_storeProcedureRepository = storeProcedureRepository;
		  }

		 public async Task<PagedResultDto<GetTblTeamForViewDto>> GetAll(GetAllTblTeamsInput input)
         {

			var filteredTblTeams = _tblTeamRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.TeamName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TeamNameFilter),  e => e.TeamName == input.TeamNameFilter);

			var pagedAndFilteredTblTeams = filteredTblTeams
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblTeamsData = await pagedAndFilteredTblTeams.ToListAsync();

			var tblTeams = tblTeamsData.Select(o => new GetTblTeamForViewDto() {
							TblTeam = new TblTeamDto
							{
                                TeamName = o.TeamName,
                                Id = o.Id,
                                ManagerId = o.ManagerId,
                                TeamLead = o.ManagerId != null ?
                                    _lookup_userRepository.GetAll()
                                        .Where(u => u.Id == o.ManagerId)
                                        .Select(u => u.Name + " " + u.Surname)
                                        .FirstOrDefault() ?? ""
                                    : "",
								Members = _tblTeamMemberRepository.GetAll()
                                    .Where(tm => tm.TblTeamId == o.Id)
                                    .Join(_lookup_userRepository.GetAll(),
                                          tm => tm.UserId,
                                          u => u.Id,
                                          (tm, u) => new TeamMemberDto {
											  Id = u.Id,
											  Name = u.Name,
											  Surname = u.Surname,
											  FullName = u.Name + " " + u.Surname,
											 ProfilePictureId = u.ProfilePictureId
										  })
                                    .ToList()
							}
						}).AsQueryable();

            var totalCount = await filteredTblTeams.CountAsync();

            return new PagedResultDto<GetTblTeamForViewDto>(
                totalCount,
                tblTeams.ToList()
            );
         }


public async Task<object> GetTeams()
		{
			var team= await _tblTeamRepository.GetAll()
				.Select(Team => new TblTeamDto
				{
					Id = Team.Id,
					TeamName = Team == null || Team.TeamName == null ? "" : Team.TeamName.ToString()
				}).ToListAsync();
			return team;
		}

		public async Task<object> GetTeamPic(int Id)
		{
			var team = (from t in await _tblTeamRepository.GetAllListAsync()
						join tm in await _tblTeamMemberRepository.GetAllListAsync() on t.Id equals tm.TblTeamId
						join u in await _lookup_userRepository.GetAllListAsync() on tm.UserId equals u.Id
						where t.Id == Id
						select u).ToList();

			return team;
		}
		public async Task<GetTblTeamForViewDto> GetTblTeamForView(int id)
         {
            var tblTeam = await _tblTeamRepository.GetAsync(id);

            var output = new GetTblTeamForViewDto { TblTeam = ObjectMapper.Map<TblTeamDto>(tblTeam) };
			
            return output;
         }
		 
		 public async Task<GetTblTeamForEditOutput> GetTblTeamForEdit(EntityDto input)
         {
            var tblTeam = await _tblTeamRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblTeamForEditOutput {TblTeam = ObjectMapper.Map<CreateOrEditTblTeamDto>(tblTeam)};
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditTblTeamDto input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}

			var tblTeam = ObjectMapper.Map<TblTeam>(input);


			if (AbpSession.TenantId != null)
			{
				tblTeam.TenantId = (int?)AbpSession.TenantId;
			}


			var id= await _tblTeamRepository.InsertOrUpdateAndGetIdAsync(tblTeam);
			foreach (var item in input.MemberedTeam)
			{


				var TblTeamMembers = new TblTeamMember();
				TblTeamMembers.TblTeamId = id;
				TblTeamMembers.UserId = Convert.ToInt32(item);
				if (AbpSession.TenantId != null)
				{
					TblTeamMembers.TenantId = (int?)AbpSession.TenantId;
				}

				await _tblTeamMemberRepository.InsertOrUpdateAsync(TblTeamMembers);
			}
			return id;
		}

		 protected virtual async Task Create(CreateOrEditTblTeamDto input)
         {
            var tblTeam = ObjectMapper.Map<TblTeam>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblTeam.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblTeamRepository.InsertAsync(tblTeam);
         }

		 protected virtual async Task Update(CreateOrEditTblTeamDto input)
         {
            var tblTeam = await _tblTeamRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblTeam);
         }

         public async Task Delete(EntityDto input)
         {
            await _tblTeamRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblTeamsToExcel(GetAllTblTeamsForExcelInput input)
         {
			
			var filteredTblTeams = _tblTeamRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.TeamName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TeamNameFilter),  e => e.TeamName == input.TeamNameFilter);

			var query = (from o in filteredTblTeams
                         select new GetTblTeamForViewDto() { 
							TblTeam = new TblTeamDto
							{
                                TeamName = o.TeamName,
                                Id = o.Id
							}
						 });


            var tblTeamListDtos = await query.ToListAsync();

            return _tblTeamsExcelExporter.ExportToFile(tblTeamListDtos);
         }

        public async Task<IEnumerable<Employee>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = false,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = false,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }
                //var parentNode = new Employee
                //{
                //    Id = group.Key.Id,
                //    ParentId = group.Key.ParentId,
                //    Fullname = group.Key.DisplayName,
                //    Icon = "home",
                //    Expanded = true,
                //    HasTeam = true,
                //    selectable = false,
                //    ChildNodes = group.Select(item => new Employee
                //    {
                //        Id = item.Id,
                //        ParentId = item.ParentId == null ? item.Id : item.ParentId,
                //        UserId=item.UserId,
                //        Fullname = item.Fullname,
                //        DesignationTitle = item.DesignationTitle,
                //        Expanded = true,
                //        HasTeam = true,
                //        selectable = true,
                //    }).ToList()
                //};

            }
            return result;
            //var selectListGroups = data
            //      .Select(i => i.Department)
            //      .Distinct()
            //      .ToDictionary(i => i,
            //          i => new SelectListGroup
            //          {
            //              Name = i
            //          });
            //return data
            //           .Select(user => new SelectListItem
            //           {
            //               Value = user.Id.ToString(),
            //               Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
            //               Group = selectListGroups[user.Department],
            //               Disabled = !user.ActivateLogin
            //           });


        }



    }
}