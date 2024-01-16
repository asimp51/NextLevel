using GRC.Authorization.Users;
using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Common.Exporting;
using GRC.Common.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using System.IO;
using Microsoft.Extensions.Hosting;
using GRC.Authorization.Users.Dto;
using Abp.Domain.Uow;
using GRC.Chat;
using Abp.RealTime;
using Abp.MultiTenancy;
using GRC.Friendships.Cache;
using GRC.WorkManagement;
using Abp;
using System.Text.RegularExpressions;

namespace GRC.Common
{
    public class ApplicationCommentsesAppService : GRCAppServiceBase, IApplicationCommentsesAppService
    {
        private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
        private readonly IApplicationCommentsesExcelExporter _applicationCommentsesExcelExporter;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IChatCommunicator _chatCommunicator;
        private readonly IOnlineClientManager<ChatChannel> _onlineClientManager;
        private readonly UserManager _userManager;
        private readonly ITenantCache _tenantCache;
        private readonly IUserFriendsCache _userFriendsCache;
        private readonly IUserEmailer _userEmailer;
        private readonly IHostEnvironment _env;
        private readonly IRepository<ProjectAssignee> _projectAssigneeRepository;

        public ApplicationCommentsesAppService(IRepository<ProjectAssignee> projectAssigneeRepository,IUserEmailer userEmailer,UserManager _userManager,IOnlineClientManager<ChatChannel> onlineClientManager,IChatCommunicator chatCommunicator ,IUnitOfWorkManager unitOfWorkManager,IHostEnvironment env, IRepository<ApplicationComments> applicationCommentsRepository, IApplicationCommentsesExcelExporter applicationCommentsesExcelExporter, IRepository<User, long> lookup_userRepository)
        {
            _applicationCommentsRepository = applicationCommentsRepository;
            _applicationCommentsesExcelExporter = applicationCommentsesExcelExporter;
            _lookup_userRepository = lookup_userRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _env = env;
            _chatCommunicator = chatCommunicator;
            _onlineClientManager = onlineClientManager;
            _userEmailer = userEmailer;
            _projectAssigneeRepository = projectAssigneeRepository;
        }

        public async Task<PagedResultDto<GetApplicationCommentsForViewDto>> GetAll(GetAllApplicationCommentsesInput input)
        {

            var filteredApplicationCommentses = _applicationCommentsRepository.GetAll()
                        .Include(e => e.UserFk)
                        .Include(e => e.TargetUserFk)
                        //   .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Comment.Contains("[file]") || e.Comment.Contains("[image]") || e.Comment.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) ||  e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Coordinates.Contains(input.Filter))
                        //  .WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter), e => e.Comment == input.CommentFilter)
                        //  .WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter), e => e.Latitude == input.LatitudeFilter)
                        //  .WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter), e => e.Longitude == input.LongitudeFilter)
                        //  .WhereIf(!string.IsNullOrWhiteSpace(input.CoordinatesFilter), e => e.Coordinates == input.CoordinatesFilter)
                        //  .WhereIf(input.MinReadStateFilter != null, e => e.ReadState >= input.MinReadStateFilter)
                        //  .WhereIf(input.MaxReadStateFilter != null, e => e.ReadState <= input.MaxReadStateFilter)
                        //   .WhereIf(input.Id != null, e => e.Id == input.Id)
                        //  .WhereIf(input.MaxReceiverReadStateFilter != null, e => e.ReceiverReadState <= input.MaxReceiverReadStateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.TargetUserFk != null && e.TargetUserFk.Name == input.UserName2Filter)
                        .Where(o => o.MasterRecordId == input.Id && o.ModuleId == input.ModuleId && (o.Comment.Contains("[file]") || o.Comment.Contains("[image]")));



            var pagedAndFilteredApplicationCommentses = filteredApplicationCommentses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var applicationCommentses = from o in pagedAndFilteredApplicationCommentses
                                        join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                        from s1 in j1.DefaultIfEmpty()

                                        join o2 in _lookup_userRepository.GetAll() on o.TargetUserId equals o2.Id into j2
                                        from s2 in j2.DefaultIfEmpty()

                                        
                                        select new GetApplicationCommentsForViewDto()
                                        {
                                            ApplicationComments = new ApplicationCommentsDto
                                            {
                                                UserId = o.UserId,
                                                Comment = StripHTML(o.Comment),
                                                Id = o.Id,
                                                ParentId = o.ParentId,
                                                Coordinates = o.Coordinates,
                                                FileSize = o.FileSize,
                                                FileName = o.FileName,
                                                FileExtension = o.FileExtension,
                                                Latitude = o.Latitude,
                                                Longitude = o.Longitude,
                                                CreationTime = o.CreationTime,
                                                MasterRecordId = o.MasterRecordId,
                                                ModuleId=o.ModuleId,
                                               // Bytes = o.Bytes,
                                                ContentType = o.ContentType,
                                            },
                                            UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                        };

            var totalCount = await filteredApplicationCommentses.CountAsync();

            return new PagedResultDto<GetApplicationCommentsForViewDto>(
                totalCount,
                await applicationCommentses.ToListAsync()
            );
        }

        public async Task<GetApplicationCommentsForViewDto> GetApplicationCommentsForView(int id)
        {
            var applicationComments = await _applicationCommentsRepository.GetAsync(id);

            var output = new GetApplicationCommentsForViewDto { ApplicationComments = ObjectMapper.Map<ApplicationCommentsDto>(applicationComments) };

            if (output.ApplicationComments.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.ApplicationComments.TargetUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.TargetUserId);
            }

            return output;
        }

        public async Task<GetApplicationCommentsForEditOutput> GetApplicationCommentsForEdit(EntityDto input)
        {
            var applicationComments = await _applicationCommentsRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetApplicationCommentsForEditOutput { ApplicationComments = ObjectMapper.Map<CreateOrEditApplicationCommentsDto>(applicationComments) };

            if (output.ApplicationComments.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.ApplicationComments.TargetUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.TargetUserId);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditApplicationCommentsDto input)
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
        [UnitOfWork]
        protected virtual async Task Create(CreateOrEditApplicationCommentsDto input)
        {
            string[] Ids = null;
            var applicationComments = ObjectMapper.Map<ApplicationComments>(input);
            if(input.Comment.Contains("@"))
            {
                Ids = Regex.Matches(input.Comment.ToString(), "<?id=([\"'])(.*?)\\1").Select(c => c.Groups[2]).Select(c=>c.Value).ToArray();

            }
            if (AbpSession.TenantId != null)
            {
                applicationComments.TenantId = (int?)AbpSession.TenantId;
            }
            applicationComments.UserId = AbpSession.UserId;
            using (var unitOfWork = _unitOfWorkManager.Begin())
            {
                await _applicationCommentsRepository.InsertAsync(applicationComments);

                await _unitOfWorkManager.Current.SaveChangesAsync();

                unitOfWork.Complete();
            }
            if(input.ModuleId==(int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            {
                var sharedMessageId = Guid.NewGuid();
                var pAssignees = _projectAssigneeRepository.GetAll().Where(x => x.ProjectId == applicationComments.MasterRecordId && x.UserId!=AbpSession.UserId);
                var UserComment = (from o in _applicationCommentsRepository.GetAll()
                                   join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                   from o1 in j1.DefaultIfEmpty()
                                   let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
                                                    join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                                    where o.MasterRecordId == o7.ProjectId
                                                    select o51).ToList()
                                   where o.MasterRecordId == input.MasterRecordId && o.ModuleId == input.ModuleId && o.Id==applicationComments.Id
                                   select new GetApplicationCommentsForViewDto()
                                   {
                                       ApplicationComments = new ApplicationCommentsDto
                                       {
                                           UserId = o.UserId,
                                           Comment = o.Comment,
                                           Id = o.Id,
                                           ParentId = o.ParentId,
                                           Coordinates = o.Coordinates,
                                           Bytes = o.Bytes,
                                           ContentType = o.ContentType,
                                           FileName = o.FileName,
                                           FileExtension = o.FileExtension,
                                           Latitude = o.Latitude,
                                           Longitude = o.Longitude,
                                           CreationTime = o.CreationTime,
                                           MasterRecordId = o.MasterRecordId,
                                           // TimeAgo = TimeAgo(o.CreationTime)

                                       },
                                       UserName = o1 == null || o1.FullName == null ? "" : o1.FullName.ToString(),
                                       Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                   }).FirstOrDefault();
                foreach (var itm in pAssignees)
                {
                    var receiver = new UserIdentifier(itm.TenantId, itm.UserId.Value);
                    var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                    var clients = _onlineClientManager.GetAllByUserId(receiver);
                    if (clients.Any())
                    {
                        await _chatCommunicator.SendMessageToAll(clients, UserComment);
                    }
                    else
                    {
                        await _chatCommunicator.SendMessageToAll(
               _onlineClientManager.GetAllByUserId(sender),
               UserComment
               );
                        await _chatCommunicator.SendMessageToAll(
              _onlineClientManager.GetAllByUserId(receiver),
              UserComment
              );
                        var senderTenancyName = string.Empty;//sender.TenantId.HasValue ?
                        //       _tenantCache.Get(sender.TenantId.Value).TenancyName :
                        //       null;
                        await _userEmailer.TryToSendCommentMessageMail(
                              _userManager.GetUser(receiver),
                              _userManager.GetUser(sender).UserName,
                              senderTenancyName,
                              applicationComments
                          );
                    } 
                }

                if (Ids != null)
                {
                    foreach (var itm in Ids)
                    {
                        var receiver = new UserIdentifier(AbpSession.TenantId, Convert.ToInt64(itm));
                        var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                        var clients = _onlineClientManager.GetAllByUserId(receiver);
                        if (clients.Any())
                        {
                            await _chatCommunicator.SendMessageToAll(clients, UserComment);
                        }
                        else
                        {
                            
                            await _chatCommunicator.SendMessageToAll(
                  _onlineClientManager.GetAllByUserId(receiver),
                  UserComment
                  );
                            var senderTenancyName = string.Empty; ;//sender.TenantId.HasValue ?
                                                         //       _tenantCache.Get(sender.TenantId.Value).TenancyName :
                                                         //       null;
                            await _userEmailer.TryToSendCommentMessageMail(
                                  _userManager.GetUser(receiver),
                                  _userManager.GetUser(sender).UserName,
                                  senderTenancyName,
                                  applicationComments
                              );
                        }
                    }
                }
              
            }
            else if (input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.CorrectiveAction)
            {
                {
                    var sharedMessageId = Guid.NewGuid();
                    var UserComment = (from o in _applicationCommentsRepository.GetAll()
                                       join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                       from o1 in j1.DefaultIfEmpty()
                                      
                                       where o.MasterRecordId == input.MasterRecordId && o.ModuleId == input.ModuleId && o.Id == applicationComments.Id
                                       select new GetApplicationCommentsForViewDto()
                                       {
                                           ApplicationComments = new ApplicationCommentsDto
                                           {
                                               UserId = o.UserId,
                                               Comment = o.Comment,
                                               Id = o.Id,
                                               ParentId = o.ParentId,
                                               Coordinates = o.Coordinates,
                                               Bytes = o.Bytes,
                                               ContentType = o.ContentType,
                                               FileName = o.FileName,
                                               FileExtension = o.FileExtension,
                                               Latitude = o.Latitude,
                                               Longitude = o.Longitude,
                                               CreationTime = o.CreationTime,
                                               MasterRecordId = o.MasterRecordId,
                                               // TimeAgo = TimeAgo(o.CreationTime)

                                           },
                                           UserName = o1 == null || o1.FullName == null ? "" : o1.FullName.ToString(),
                                        //   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                       }).FirstOrDefault();
                    if (Ids != null)
                    {
                        foreach (var itm in Ids)
                        {
                            var receiver = new UserIdentifier(AbpSession.TenantId, Convert.ToInt64(itm));
                            var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                            var clients = _onlineClientManager.GetAllByUserId(receiver);
                            if (clients.Any())
                            {
                                await _chatCommunicator.SendMessageToAll(clients, UserComment);
                                await _chatCommunicator.SendMessageToAll(_onlineClientManager.GetAllByUserId(sender), UserComment);
                            }
                            else
                            {
                                await _chatCommunicator.SendMessageToAll(
                       _onlineClientManager.GetAllByUserId(sender),
                       UserComment
                       );
                                await _chatCommunicator.SendMessageToAll(
                      _onlineClientManager.GetAllByUserId(receiver),
                      UserComment
                      );
                                var senderTenancyName = string.Empty; ;//sender.TenantId.HasValue ?
                                                             //       _tenantCache.Get(sender.TenantId.Value).TenancyName :
                                                             //       null;
                                await _userEmailer.TryToSendCommentMessageMail(
                                      _userManager.GetUser(receiver),
                                      _userManager.GetUser(sender).UserName,
                                      senderTenancyName,
                                      applicationComments
                                  );
                            }
                        }
                    }
                    else
                    {
                        var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);


                        await _chatCommunicator.SendMessageToAll(
               _onlineClientManager.GetAllByUserId(sender),
               UserComment
               );

                    }
                }
            }

            else if (input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk)
            {
                {
                    var sharedMessageId = Guid.NewGuid();
                    var UserComment = (from o in _applicationCommentsRepository.GetAll()
                                       join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                       from o1 in j1.DefaultIfEmpty()

                                       where o.MasterRecordId == input.MasterRecordId && o.ModuleId == input.ModuleId && o.Id == applicationComments.Id
                                       select new GetApplicationCommentsForViewDto()
                                       {
                                           ApplicationComments = new ApplicationCommentsDto
                                           {
                                               UserId = o.UserId,
                                               Comment = o.Comment,
                                               Id = o.Id,
                                               ParentId = o.ParentId,
                                               Coordinates = o.Coordinates,
                                               Bytes = o.Bytes,
                                               ContentType = o.ContentType,
                                               FileName = o.FileName,
                                               FileExtension = o.FileExtension,
                                               Latitude = o.Latitude,
                                               Longitude = o.Longitude,
                                               CreationTime = o.CreationTime,
                                               MasterRecordId = o.MasterRecordId,
                                               // TimeAgo = TimeAgo(o.CreationTime)

                                           },
                                           UserName = o1 == null || o1.FullName == null ? "" : o1.FullName.ToString(),
                                           //   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                       }).FirstOrDefault();
                    if (Ids != null)
                    {
                        foreach (var itm in Ids)
                        {
                            var receiver = new UserIdentifier(AbpSession.TenantId,Convert.ToInt64(itm));
                            var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                            var clients = _onlineClientManager.GetAllByUserId(receiver);
                            if (clients.Any())
                            {
                                await _chatCommunicator.SendMessageToAll(clients, UserComment);
                                await _chatCommunicator.SendMessageToAll(_onlineClientManager.GetAllByUserId(sender),UserComment);
                            }
                            else
                            {
                                await _chatCommunicator.SendMessageToAll(
                       _onlineClientManager.GetAllByUserId(sender),
                       UserComment
                       );
                                await _chatCommunicator.SendMessageToAll(
                      _onlineClientManager.GetAllByUserId(receiver),
                      UserComment
                      );
                                var senderTenancyName = string.Empty; ;//sender.TenantId.HasValue ?
                                                             //       _tenantCache.Get(sender.TenantId.Value).TenancyName :
                                                             //       null;
                                await _userEmailer.TryToSendCommentMessageMail(
                                      _userManager.GetUser(receiver),
                                      _userManager.GetUser(sender).UserName,
                                      senderTenancyName,
                                      applicationComments
                                  );
                            }
                        }
                    }
                    else
                    {
                        var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                       
                        await _chatCommunicator.SendMessageToAll(
               _onlineClientManager.GetAllByUserId(sender),
               UserComment
               );
                     
                }
                }
            }

            else if (input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Objective)
            {
                {
                    var sharedMessageId = Guid.NewGuid();
                    var UserComment = (from o in _applicationCommentsRepository.GetAll()
                                       join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                       from o1 in j1.DefaultIfEmpty()

                                       where o.MasterRecordId == input.MasterRecordId && o.ModuleId == input.ModuleId && o.Id == applicationComments.Id
                                       select new GetApplicationCommentsForViewDto()
                                       {
                                           ApplicationComments = new ApplicationCommentsDto
                                           {
                                               UserId = o.UserId,
                                               Comment = o.Comment,
                                               Id = o.Id,
                                               ParentId = o.ParentId,
                                               Coordinates = o.Coordinates,
                                               Bytes =o.Bytes,
                                               ContentType= o.ContentType,
                                               FileName =  o.FileName,
                                               FileExtension = o.FileExtension,
                                               Latitude = o.Latitude,
                                               Longitude = o.Longitude,
                                               CreationTime = o.CreationTime,
                                               MasterRecordId = o.MasterRecordId,
                                               // TimeAgo = TimeAgo(o.CreationTime)

                                           },
                                           UserName = o1 == null || o1.FullName == null ? "" : o1.FullName.ToString(),
                                           //   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                       }).FirstOrDefault();
                    if (Ids != null)
                    {
                        foreach (var itm in Ids)
                        {
                            var receiver = new UserIdentifier(AbpSession.TenantId, Convert.ToInt64(itm));
                            var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                            var clients = _onlineClientManager.GetAllByUserId(receiver);
                            if (clients.Any())
                            {
                                await _chatCommunicator.SendMessageToAll(clients, UserComment);
                                await _chatCommunicator.SendMessageToAll(_onlineClientManager.GetAllByUserId(sender), UserComment);
                            }
                            else
                            {
                                await _chatCommunicator.SendMessageToAll(
                       _onlineClientManager.GetAllByUserId(sender),
                       UserComment
                       );
                                await _chatCommunicator.SendMessageToAll(
                      _onlineClientManager.GetAllByUserId(receiver),
                      UserComment
                      );
                                var senderTenancyName = string.Empty; ;//sender.TenantId.HasValue ?
                                                             //       _tenantCache.Get(sender.TenantId.Value).TenancyName :
                                                             //       null;
                                await _userEmailer.TryToSendCommentMessageMail(
                                      _userManager.GetUser(receiver),
                                      _userManager.GetUser(sender).UserName,
                                      senderTenancyName,
                                      applicationComments
                                  );
                            }
                        }
                    }
                    else
                    {
                        var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);


                        await _chatCommunicator.SendMessageToAll(
               _onlineClientManager.GetAllByUserId(sender),
               UserComment
               );

                    }
                }
            }

            else if (input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.InternalAuditPlan)
            {
                {
                    var sharedMessageId = Guid.NewGuid();
                    var UserComment = (from o in _applicationCommentsRepository.GetAll()
                                       join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                       from o1 in j1.DefaultIfEmpty()

                                       where o.MasterRecordId == input.MasterRecordId && o.ModuleId == input.ModuleId && o.Id == applicationComments.Id
                                       select new GetApplicationCommentsForViewDto()
                                       {
                                           ApplicationComments = new ApplicationCommentsDto
                                           {
                                               UserId = o.UserId,
                                               Comment = o.Comment,
                                               Id = o.Id,
                                               ParentId = o.ParentId,
                                               Coordinates = o.Coordinates,
                                               Bytes = o.Bytes,
                                               ContentType = o.ContentType,
                                               FileName = o.FileName,
                                               FileExtension = o.FileExtension,
                                               Latitude = o.Latitude,
                                               Longitude = o.Longitude,
                                               CreationTime = o.CreationTime,
                                               MasterRecordId = o.MasterRecordId,
                                               // TimeAgo = TimeAgo(o.CreationTime)

                                           },
                                           UserName = o1 == null || o1.FullName == null ? "" : o1.FullName.ToString(),
                                           //   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                       }).FirstOrDefault();
                    if (Ids != null)
                    {
                        foreach (var itm in Ids)
                        {
                            var receiver = new UserIdentifier(AbpSession.TenantId, Convert.ToInt64(itm));
                            var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                            var clients = _onlineClientManager.GetAllByUserId(receiver);
                            if (clients.Any())
                            {
                                await _chatCommunicator.SendMessageToAll(clients, UserComment);
                                await _chatCommunicator.SendMessageToAll(_onlineClientManager.GetAllByUserId(sender), UserComment);
                            }
                            else
                            {
                                await _chatCommunicator.SendMessageToAll(
                       _onlineClientManager.GetAllByUserId(sender),
                       UserComment
                       );
                                await _chatCommunicator.SendMessageToAll(
                      _onlineClientManager.GetAllByUserId(receiver),
                      UserComment
                      );
                                var senderTenancyName = string.Empty; ;//sender.TenantId.HasValue ?
                                                             //       _tenantCache.Get(sender.TenantId.Value).TenancyName :
                                                             //       null;
                                await _userEmailer.TryToSendCommentMessageMail(
                                      _userManager.GetUser(receiver),
                                      _userManager.GetUser(sender).UserName,
                                      senderTenancyName,
                                      applicationComments
                                  );
                            }
                        }
                    }
                    else
                    {
                        var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);


                        await _chatCommunicator.SendMessageToAll(
               _onlineClientManager.GetAllByUserId(sender),
               UserComment
               );

                    }
                }
            }

            else if (input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Task)
            {
                {
                    var sharedMessageId = Guid.NewGuid();
                    var UserComment = (from o in _applicationCommentsRepository.GetAll()
                                       join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                       from o1 in j1.DefaultIfEmpty()

                                       where o.MasterRecordId == input.MasterRecordId && o.ModuleId == input.ModuleId && o.Id == applicationComments.Id
                                       select new GetApplicationCommentsForViewDto()
                                       {
                                           ApplicationComments = new ApplicationCommentsDto
                                           {
                                               UserId = o.UserId,
                                               Comment = o.Comment,
                                               Id = o.Id,
                                               ParentId = o.ParentId,
                                               Coordinates = o.Coordinates,
                                               Bytes = o.Bytes,
                                               ContentType = o.ContentType,
                                               FileName = o.FileName,
                                               FileExtension = o.FileExtension,
                                               Latitude = o.Latitude,
                                               Longitude = o.Longitude,
                                               CreationTime = o.CreationTime,
                                               MasterRecordId = o.MasterRecordId,
                                               // TimeAgo = TimeAgo(o.CreationTime)

                                           },
                                           UserName = o1 == null || o1.FullName == null ? "" : o1.FullName.ToString(),
                                           //   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                       }).FirstOrDefault();
                    if (Ids != null)
                    {
                        foreach (var itm in Ids)
                        {
                            var receiver = new UserIdentifier(AbpSession.TenantId, Convert.ToInt64(itm));
                            var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                            var clients = _onlineClientManager.GetAllByUserId(receiver);
                            if (clients.Any())
                            {
                                await _chatCommunicator.SendMessageToAll(clients, UserComment);
                                await _chatCommunicator.SendMessageToAll(_onlineClientManager.GetAllByUserId(sender), UserComment);
                            }
                            else
                            {
                                await _chatCommunicator.SendMessageToAll(
                       _onlineClientManager.GetAllByUserId(sender),
                       UserComment
                       );
                                await _chatCommunicator.SendMessageToAll(
                      _onlineClientManager.GetAllByUserId(receiver),
                      UserComment
                      );
                                var senderTenancyName = string.Empty; ;//sender.TenantId.HasValue ?
                                                             //       _tenantCache.Get(sender.TenantId.Value).TenancyName :
                                                             //       null;
                                await _userEmailer.TryToSendCommentMessageMail(
                                      _userManager.GetUser(receiver),
                                      _userManager.GetUser(sender).UserName,
                                      senderTenancyName,
                                      applicationComments
                                  );
                            }
                        }
                    }
                    else
                    {
                        var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);


                        await _chatCommunicator.SendMessageToAll(
               _onlineClientManager.GetAllByUserId(sender),
               UserComment
               );

                    }
                }
            }



            //var clients = _onlineClientManager.GetAllByUserId(receiverIdentifier);
            //if (clients.Any())
            //{
            //    await _chatCommunicator.SendMessageToClient(clients, sentMessage);
            //}
            //else if (GetUnreadMessageCount(senderIdentifier, receiverIdentifier) == 1)
            //{
            //    var senderTenancyName = senderIdentifier.TenantId.HasValue ?
            //        _tenantCache.Get(senderIdentifier.TenantId.Value).TenancyName :
            //        null;

            //    await _userEmailer.TryToSendChatMessageMail(
            //          _userManager.GetUser(receiverIdentifier),
            //          _userManager.GetUser(senderIdentifier).UserName,
            //          senderTenancyName,
            //          sentMessage
            //      );
            //}
        }

        protected virtual async Task Update(CreateOrEditApplicationCommentsDto input)
        {
            var applicationComments = await _applicationCommentsRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, applicationComments);
        }

        public async Task Delete(EntityDto input)
        {
            await _applicationCommentsRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetApplicationCommentsesToExcel(GetAllApplicationCommentsesForExcelInput input)
        {

            var filteredApplicationCommentses = _applicationCommentsRepository.GetAll()
                        .Include(e => e.UserFk)
                        .Include(e => e.TargetUserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Comment.Contains(input.Filter) || e.ModuleName.Contains(input.Filter)  || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Coordinates.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter), e => e.Comment == input.CommentFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter), e => e.Latitude == input.LatitudeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter), e => e.Longitude == input.LongitudeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CoordinatesFilter), e => e.Coordinates == input.CoordinatesFilter)
                        .WhereIf(input.MinReadStateFilter != null, e => e.ReadState >= input.MinReadStateFilter)
                        .WhereIf(input.MaxReadStateFilter != null, e => e.ReadState <= input.MaxReadStateFilter)
                        .WhereIf(input.MinReceiverReadStateFilter != null, e => e.ReceiverReadState >= input.MinReceiverReadStateFilter)
                        .WhereIf(input.MaxReceiverReadStateFilter != null, e => e.ReceiverReadState <= input.MaxReceiverReadStateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.TargetUserFk != null && e.TargetUserFk.Name == input.UserName2Filter);

            var query = (from o in filteredApplicationCommentses
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_userRepository.GetAll() on o.TargetUserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         select new GetApplicationCommentsForViewDto()
                         {
                             ApplicationComments = new ApplicationCommentsDto
                             {
                                 Comment = o.Comment,
                                 MasterRecordId = o.MasterRecordId,
                                 ModuleName = o.ModuleName,
                                 ModuleId = o.ModuleId,
                                 ParentId = o.ParentId,
                                 Latitude = o.Latitude,
                                 Longitude = o.Longitude,
                                 Coordinates = o.Coordinates,
                                 ReadState = o.ReadState,
                                 ReceiverReadState = o.ReceiverReadState,
                                 Id = o.Id
                             },
                             UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                         });


            var applicationCommentsListDtos = await query.ToListAsync();

            return _applicationCommentsesExcelExporter.ExportToFile(applicationCommentsListDtos);
        }


        public async Task<List<ApplicationCommentsUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new ApplicationCommentsUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }
        public async Task<object> GetAllComments(ApplicationCommentsDto input)
        {
           // if (input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
          //  {
                var UserComment = (from o in  _applicationCommentsRepository.GetAll()

                                   join o1 in  _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                   from o1 in j1.DefaultIfEmpty()
                                   //let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
                                   //                 join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                   //                 where o.MasterRecordId == o7.ProjectId
                                   //                 select o51).ToList()
                                   where o.MasterRecordId == input.MasterRecordId && o.ModuleId == input.ModuleId
                                   select new GetApplicationCommentsForViewDto()
                                   {
                                       ApplicationComments = new ApplicationCommentsDto
                                       {
                                           UserId = o.UserId,
                                           Comment = o.Comment,
                                           Id = o.Id,
                                           ParentId = o.ParentId,
                                           Coordinates = o.Coordinates,
                                           FileSize =  o.FileSize,
                                           FileName =  o.FileName,
                                           FileExtension = o.FileExtension,
                                           Latitude = o.Latitude,
                                           Longitude = o.Longitude,
                                           CreationTime = o.CreationTime,
                                           MasterRecordId = o.MasterRecordId,
                                           Bytes=o.Bytes,
                                           ContentType=o.ContentType,
                                           ModuleId=o.ModuleId,
                                          // TimeAgo = TimeAgo(o.CreationTime)

                                       },
                                       UserName = o1 == null || o1.FullName == null ? "" : o1.FullName.ToString(),
                                      // Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                   }).ToList();
                return UserComment;
            
            
        }


        public  string TimeAgo(DateTime dateTime)
        {
            string result = string.Empty;
            var timeSpan = DateTime.Now.Subtract(dateTime);

            if (timeSpan <= TimeSpan.FromSeconds(60))
            {
                result = string.Format("{0} seconds ago", timeSpan.Seconds);
            }
            else if (timeSpan <= TimeSpan.FromMinutes(60))
            {
                result = timeSpan.Minutes > 1 ?
                    String.Format("about {0} minutes ago", timeSpan.Minutes) :
                    "about a minute ago";
            }
            else if (timeSpan <= TimeSpan.FromHours(24))
            {
                result = timeSpan.Hours > 1 ?
                    String.Format("about {0} hours ago", timeSpan.Hours) :
                    "about an hour ago";
            }
            else if (timeSpan <= TimeSpan.FromDays(30))
            {
                result = timeSpan.Days > 1 ?
                    String.Format("about {0} days ago", timeSpan.Days) :
                    "yesterday";
            }
            else if (timeSpan <= TimeSpan.FromDays(365))
            {
                result = timeSpan.Days > 30 ?
                    String.Format("about {0} months ago", timeSpan.Days / 30) :
                    "about a month ago";
            }
            else
            {
                result = timeSpan.Days > 365 ?
                    String.Format("about {0} years ago", timeSpan.Days / 365) :
                    "about a year ago";
            }

            return result;
        }

        public static string StripHTML(string input)
        {
            return Regex.Replace(input, "<.*?>", String.Empty);
        }
    }
}