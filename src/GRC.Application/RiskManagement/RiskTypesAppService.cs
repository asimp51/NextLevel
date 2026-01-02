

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

        public async Task<List<RiskTypeDto>> GetRiskTypesWithEscalationTriggers(long organizationUnitId)
        {
            var riskTypes = await _riskTypeRepository.GetAll()
                .Where(r => r.OrganizationUnitId == organizationUnitId)
                .OrderBy(r => r.Title)
                .ToListAsync();

            return ObjectMapper.Map<List<RiskTypeDto>>(riskTypes);
        }

        public async Task SaveRiskTypeEscalationTriggersBulk(SaveRiskTypeEscalationBulkInput input)
        {
            foreach (var dto in input.RiskTypes)
            {
                var riskType = await _riskTypeRepository.FirstOrDefaultAsync(dto.RiskTypeId);
                if (riskType != null)
                {
                    riskType.JsonQuestions = dto.JsonQuestions;
                    await _riskTypeRepository.UpdateAsync(riskType);
                }
            }
        }

        public async Task InitializeRiskTypeEscalationTemplates(long organizationUnitId)
        {
            var templates = GetRiskTypeEscalationTemplates();

            foreach (var template in templates)
            {
                var riskType = await _riskTypeRepository.FirstOrDefaultAsync(r =>
                    r.OrganizationUnitId == organizationUnitId &&
                    r.Title == template.Title);

                if (riskType != null && string.IsNullOrEmpty(riskType.JsonQuestions))
                {
                    riskType.JsonQuestions = template.JsonQuestions;
                    await _riskTypeRepository.UpdateAsync(riskType);
                }
            }
        }

        private List<RiskTypeDto> GetRiskTypeEscalationTemplates()
        {
            return new List<RiskTypeDto>
            {
                new RiskTypeDto { Title = "Strategic Risk", JsonQuestions = "[\"Major deviation from long-term business plan\",\"Failure of a key strategic initiative\",\"Significant erosion of competitive advantage\",\"CEO/Board-level decision required due to impact\"]" },
                new RiskTypeDto { Title = "Financial Risk", JsonQuestions = "[\"Could impact credit rating or borrowing ability\",\"Threatens liquidity or solvency\",\"Involves material fraud or misstatement\",\"May trigger regulatory capital breach\"]" },
                new RiskTypeDto { Title = "Operational Risk", JsonQuestions = "[\"Could halt core operations for more than 24 hours\",\"Affects multiple locations or business units\",\"Threatens critical infrastructure or safety\",\"Requires external emergency response\"]" },
                new RiskTypeDto { Title = "Compliance Risk", JsonQuestions = "[\"Could result in suspension of business license\",\"May lead to criminal charges against the organization\",\"Likely to trigger a class-action lawsuit\",\"Violation of international trade or sanctions laws\"]" },
                new RiskTypeDto { Title = "Reputational Risk", JsonQuestions = "[\"Negative national media coverage expected\",\"Loss of a key customer or partner due to trust issues\",\"Social media backlash with viral potential\",\"Association with controversial public issue\"]" },
                new RiskTypeDto { Title = "Market Risk", JsonQuestions = "[\"Sudden loss of >10% market share\",\"New disruptive competitor entry\",\"Major shift in customer preferences impacting core products\",\"Regulatory change invalidating business model\"]" },
                new RiskTypeDto { Title = "Cybersecurity Risk", JsonQuestions = "[\"Potential data breach affecting >10,000 records\",\"Critical system downtime exceeding 4 hours\",\"Confirmed ransomware or extortion incident\",\"Unauthorized access to sensitive intellectual property\"]" },
                new RiskTypeDto { Title = "Environmental Risk", JsonQuestions = "[\"Potential for significant environmental contamination\",\"Violation leading to major fines or shutdown\",\"Climate event disrupting operations in multiple regions\",\"Stakeholder pressure impacting stock price or financing\"]" },
                new RiskTypeDto { Title = "Legal and Regulatory Risk", JsonQuestions = "[\"New legislation with material compliance costs\",\"Pending litigation with potential damages >$5M\",\"Regulatory investigation with criminal implications\",\"Cross-jurisdictional legal conflict\"]" },
                new RiskTypeDto { Title = "Supply Chain Risk", JsonQuestions = "[\"Single-source supplier failure with no short-term alternative\",\"Geopolitical event disrupting key logistics routes\",\"Quality failure affecting end-product safety\",\"Supplier involved in ethical scandal\"]" },
                new RiskTypeDto { Title = "Human Resources Risk", JsonQuestions = "[\"Loss of critical talent or leadership team\",\"Widespread labor strike or union action\",\"Systemic discrimination or harassment finding\",\"Failure of large-scale HR system or payroll\"]" },
                new RiskTypeDto { Title = "Political Risk", JsonQuestions = "[\"Change in government policy directly impacting operations\",\"Expropriation of assets in high-risk regions\",\"Civil unrest disrupting regional operations\",\"Trade war affecting supply or demand\"]" },
                new RiskTypeDto { Title = "Health and Safety Risk", JsonQuestions = "[\"Workplace accident with fatality or multiple hospitalizations\",\"Product safety issue causing consumer harm\",\"Pandemic or health crisis affecting workforce availability\",\"Regulatory shutdown due to safety violations\"]" },
                new RiskTypeDto { Title = "Technology Risk", JsonQuestions = "[\"Core technology platform becoming obsolete\",\"Major IT project failure with >$1M write-off\",\"Integration failure after merger/acquisition\",\"Key software vendor discontinuing support\"]" },
                new RiskTypeDto { Title = "Strategic Partnership Risk", JsonQuestions = "[\"Failure of a joint venture or strategic alliance\",\"Key partner involved in legal/ethical scandal\",\"Partnership dissolution affecting revenue stream\",\"Misalignment in long-term strategic goals\"]" }
            };
        }


    }
}