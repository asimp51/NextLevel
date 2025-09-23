using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Organizations;
//using Antlr4.Runtime.Misc;
using Azure;
using Azure.AI.OpenAI;
using DevExpress.Web.Internal.Dialogs;
using DevExpress.XtraReports.UI;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using GRC.Authorization;
using GRC.BCM.Dtos;
using GRC.Common;
using GRC.Configuration;
using GRC.Inspection.Dtos;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using GRC.Organizations.Dto;
using GRC.RiskManagement;
using GRC.Web.Areas.App.Models.BIProcesses;
using GRC.Web.Areas.App.Models.ContextOfOrganizations;
using GRC.Web.Areas.App.Models.OrganizationUnits;
using GRC.Web.Areas.App.Models.RiskAppetites;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using GRC.LookUps;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Rest.Azure;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using GRC.Authorization.Users;
using Abp.Authorization.Users;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ContextOfOrganizations)]
    public class ContextOfOrganizationsController : GRCControllerBase
    {
        private readonly IRepository<ContextOfOrganization> _contextOfOrganizationRepository;
        private readonly IRepository<InterestedParty> _interestedPartyRepository;
        private readonly IRepository<InterestedPartyIssue> _interestedPartyIssueRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<ContextIssue> _contextIssueRepository;
        private readonly IRepository<ContextImpact> _contextImpactRepository;
        private readonly IContextIssuesAppService _contextIssuesAppService;
        private readonly ISectorsAppService _sectorsAppService;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IRepository<Sector> _sectorRepository;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<LTDesignation> _designationRepository;
        public ContextOfOrganizationsController(IAppConfigurationAccessor configurationAccessor,ISectorsAppService sectorsAppService,IRepository<ContextImpact> contextImpactRepository,IRepository<ContextIssue> contextIssueRepository,IRepository<InterestedPartyIssue> interestedPartyIssueRepository,IRepository<InterestedParty> interestedPartyRepository,IContextIssuesAppService contextIssuesAppService,IRepository<OrganizationUnit, long> lookup_organizationUnitRepository,IRepository<ContextOfOrganization> contextOfOrganizationRepository, IRepository<Sector> sectorRepository, IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository, IRepository<User, long> userRepository, IRepository<LTDesignation> designationRepository)
        {
            _sectorsAppService = sectorsAppService;
            _contextOfOrganizationRepository = contextOfOrganizationRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _contextIssuesAppService = contextIssuesAppService;
            _interestedPartyRepository = interestedPartyRepository;
            _interestedPartyIssueRepository = interestedPartyIssueRepository;
            _contextIssueRepository = contextIssueRepository;
            _contextImpactRepository = contextImpactRepository;
            _appConfiguration = configurationAccessor.Configuration;
            _sectorRepository = sectorRepository;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
            _userRepository = userRepository;
            _designationRepository = designationRepository;
        }
        [AbpMvcAuthorize(AppPermissions.Pages_ContextOfOrganizations_Create, AppPermissions.Pages_ContextOfOrganizations_Edit)]
        public async Task<ActionResult> Index()
        {
            var viewModel = new CreateOrEditContextOfOrganizationViewModel()
            {
                //ContextOfOrganization = ContextOfOrganization,
                ContextOrganizationUnitList = await _contextIssuesAppService.GetAllOrganizationUnitForTableDropdown(),
                ContextUserList = await _contextIssuesAppService.UserListWithDepartment(),
            };


            return View(viewModel);
		}

        public async Task<PartialViewResult> GetDepartments(long Id)
        {
            var viewModel = new CreateOrEditContextOfOrganizationViewModel()
            {
                //ContextOfOrganization = ContextOfOrganization,
                ContextOrganizationUnitList = await _contextIssuesAppService.GetAllOrganizationUnitDepartmentsForTableDropdown(Id),
            };

            return PartialView("_GetDepartments", viewModel);
        }

        public async Task<PartialViewResult> GetCompanyInfo(long Id)
        {
            GetOrganizationUnitForEditOutput getOrganizationUnitForEditOutput;
            getOrganizationUnitForEditOutput = await _contextIssuesAppService.GetContextOfOrganization(Id);
            var viewModel = new CreateOrEditOrganizationUnitViewModel()
            {
                //ContextOrganizationUnitList = await _contextIssuesAppService.GetAllOrganizationUnitDepartmentsForTableDropdown(Id),
                ContextOfOrganization = getOrganizationUnitForEditOutput.ContextOfOrganization,
                LocationList=getOrganizationUnitForEditOutput.LocationsList,
                StandardList= getOrganizationUnitForEditOutput.StandardsList,
                SectorsList= await _contextIssuesAppService.GetAllSector(),
                ContextUserList = await _contextIssuesAppService.UserListWithDepartment(),

            };

            return PartialView("_GetCompanyInfo", viewModel);
        }
        public async Task<PartialViewResult> ContextBook(int? id)
        {
            //ViewBag.Issue = (from ci in  _contextIssueRepository.GetAll()
            //             where ci.OrganizationUnitId == id
            //             let Impact =(from cm in  _contextImpactRepository.GetAll() where cm.ContextIssueId==ci.Id select cm).ToList()
            //             select new CreateOrEditContextIssueDto
            //             { 
            //             IssueTypeId=ci.IssueTypeId,
            //             ContextImpactList= ObjectMapper.Map<List<ContextImpactDto>>(Impact)

            //             }).ToList();
            //ViewBag.Parties = (from ci in _interestedPartyRepository.GetAll()
            //               where ci.OrganizationUnitId == id

            //             let Impact = (from cm in _interestedPartyIssueRepository.GetAll() where cm.InterestedPartyId == ci.Id select cm).ToList()
            //               select new CreateOrEditInterestedPartyDto
            //             {
            //                 InterestedPartyName = ci.InterestedPartyName,
            //                 InterestedPartyIssueList = ObjectMapper.Map<List<InterestedPartyIssueDto>>(Impact)

            //             }).ToList();
            //               if(ViewBag.Parties.Count==0)
            //{
            //    ViewBag.Parties = (from ci in _interestedPartyRepository.GetAll()

            //     let Impact = (from cm in _interestedPartyIssueRepository.GetAll() where cm.InterestedPartyId == ci.Id select cm).ToList()
            //     select new CreateOrEditInterestedPartyDto
            //     {
            //         InterestedPartyName = ci.InterestedPartyName,
            //         InterestedPartyIssueList = ObjectMapper.Map<List<InterestedPartyIssueDto>>(Impact)

            //     }).ToList();
            //}

            GetBIProcessForEditOutput getBIProcessForEditOutput;

            getBIProcessForEditOutput = await _contextIssuesAppService.GetAllBIProcess(id);

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcesses = getBIProcessForEditOutput.BIProcesses,
                RiskActivityId = id,
             //   RiskActivityActivity = Activityname,
            };


            return PartialView("_ContextBook", viewModel);
        }



        public async Task GetResult(string Company, string Scope, string Country)
        {
            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");

            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string apiKey = _appConfiguration["AzureOpenAI:Key"];
            AzureOpenAIClient azureClient;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
            }
            catch (Exception ex)
            {
                await response.WriteAsync($"data: Error initializing AzureOpenAIClient: {ex.Message}\n\n");
                await response.Body.FlushAsync();
                return;
            }

            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");

            try
            {
                var completionUpdates = chatClient.CompleteChatStreaming(
                    new UserChatMessage($"You are a Management Consultant assisting an organization named {Company}. " +
                                        $"The organization is primarily involved in the business of {Scope} in the {Country}. " +
                                        $"Please identify their interested parties (individual or group of people) who could impact the organization, " +
                                        $"or the organization can impact them in both positive and negative terms. " +
                                        $"Also list the needs and expectations of each interested party and the possible risks when the organization fails to meet their needs and expectations " +
                                        $"and opportunities when the needs and expectations are met. " +
                                        $"Your answer must be in an HTML table with thead and tbody format with six columns (S/No, Interested Parties, Needs and Expectations, Risks, Opportunities,Action).In action column give me delete <a> tag with i tag class fal fa-trash for every row")
                );

                // Write the opening table tag once
             //   await response.WriteAsync("data: <table border='1'><thead><tr><th>S/No</th><th><img width='35px' src=\"/Images/engagement.png\" alt=\"Interested Parties\" />Interested Parties</th><th><img width='35px' src=\"/Images/needs.png\" alt=\"Needs and Expectations\" />Needs and Expectations</th><th><img width='35px' src=\"/Images/risk.png\" alt=\"Risks\" />Risks</th><th><img width='35px' src=\"/Images/opportunity.png\" alt=\"Opportunities\" />Opportunities</th></tr></thead><tbody>\n\n");
             //   await response.Body.FlushAsync();
               
                foreach (var completionUpdate in completionUpdates)
                {
                    if (completionUpdate.FinishReason == ChatFinishReason.Stop)
                    {
                        // Write the closing table tag
                        await response.WriteAsync("data: </tbody></table>\n\n");
                        await response.Body.FlushAsync();
                        return;
                    }

                    foreach (var contentPart in completionUpdate.ContentUpdate)
                    {
                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            // Stream the rows incrementally
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await response.WriteAsync($"data: Error processing OpenAI response: {ex.Message}\n\n");
                await response.Body.FlushAsync();
            }
        }



        //public async Task SWOTChat(string Scope)
        //{
        //    var response = Response;
        //    response.Headers.Add("Content-Type", "text/event-stream");

        //    string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
        //    string apiKey = _appConfiguration["AzureOpenAI:Key"];
        //    AzureOpenAIClient azureClient;

        //    try
        //    {
        //        azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
        //    }
        //    catch (Exception ex)
        //    {
        //        await response.WriteAsync($"data: Error initializing AzureOpenAIClient: {ex.Message}\n\n");
        //        await response.Body.FlushAsync();
        //        return;
        //    }

        //    ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");

        //    try
        //    {
        //        var completionUpdates = chatClient.CompleteChatStreaming(
        //            new UserChatMessage($"You are a Management Consultant assisting an organization named {Company}. " +
        //                                $"The organization is primarily involved in the business of {Scope} in the {Country}. " +
        //                                $"Please identify their interested parties (individual or group of people) who could impact the organization, " +
        //                                $"or the organization can impact them in both positive and negative terms. " +
        //                                $"Also list the needs and expectations of each interested party and the possible risks when the organization fails to meet their needs and expectations " +
        //                                $"and opportunities when the needs and expectations are met. " +
        //                                $"Your answer must be in an HTML table with thead and tbody format with six columns (S/No, Interested Parties, Needs and Expectations, Risks, Opportunities,Action).In action column give me delete <a> tag with i tag class fal fa-trash for every row")
        //        );

        //        // Write the opening table tag once
        //        //   await response.WriteAsync("data: <table border='1'><thead><tr><th>S/No</th><th><img width='35px' src=\"/Images/engagement.png\" alt=\"Interested Parties\" />Interested Parties</th><th><img width='35px' src=\"/Images/needs.png\" alt=\"Needs and Expectations\" />Needs and Expectations</th><th><img width='35px' src=\"/Images/risk.png\" alt=\"Risks\" />Risks</th><th><img width='35px' src=\"/Images/opportunity.png\" alt=\"Opportunities\" />Opportunities</th></tr></thead><tbody>\n\n");
        //        //   await response.Body.FlushAsync();

        //        foreach (var completionUpdate in completionUpdates)
        //        {
        //            if (completionUpdate.FinishReason == ChatFinishReason.Stop)
        //            {
        //                // Write the closing table tag
        //                await response.WriteAsync("data: </tbody></table>\n\n");
        //                await response.Body.FlushAsync();
        //                return;
        //            }

        //            foreach (var contentPart in completionUpdate.ContentUpdate)
        //            {
        //                if (!string.IsNullOrWhiteSpace(contentPart.Text))
        //                {
        //                    // Stream the rows incrementally
        //                    await response.WriteAsync($"data: {contentPart.Text}\n\n");
        //                    await response.Body.FlushAsync();
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        await response.WriteAsync($"data: Error processing OpenAI response: {ex.Message}\n\n");
        //        await response.Body.FlushAsync();
        //    }
        //}


        private async Task WriteStreamError(HttpResponse response, string errorMessage)
        {
            await response.WriteAsync($"data: {errorMessage}\n\n");
            await response.Body.FlushAsync();
        }

        public ActionResult Setup()
        {

            var model = new ContextOfOrganizationViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
        public async Task<ActionResult> Report(long? Id)
        {

            var report = new OrganizationalContextReport();
            GetOrganizationUnitForEditOutput getOrganizationUnitForEditOutput;
            getOrganizationUnitForEditOutput = await _contextIssuesAppService.GetContextOfOrganizationReport(Id);
            var departmentwithKeyProcess = await _contextIssuesAppService.GetAllOrganizationUnitDepartmentsForTableDropdown2(Id);
            if (getOrganizationUnitForEditOutput != null)
            {
                //var analyses = JsonConvert.DeserializeObject<List<AnalysisModel>>(getOrganizationUnitForEditOutput.ContextOfOrganization.SWOTData);
                //var mostRecentUpdatedate = analyses.OrderByDescending(a => a.UpdatedAt).Select(a => a.UpdatedAt).FirstOrDefault();
                //DateTime swotparsedDate = DateTime.Parse(mostRecentUpdatedate);
                //var pestelAnalyses = JsonConvert.DeserializeObject<List<PestelAnalysisModel>>(getOrganizationUnitForEditOutput.ContextOfOrganization.PESTELData);
                //var mostRecentUpdatedatePestel = pestelAnalyses.OrderByDescending(a => a.UpdatedAt).Select(a => a.UpdatedAt).FirstOrDefault();
                //DateTime pestelparsedDate = DateTime.Parse(mostRecentUpdatedatePestel);
                //string Stakeholdershtml = getOrganizationUnitForEditOutput.ContextOfOrganization.Stakeholders;
                //Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"<th>Action</th>\s*</tr>","</tr>",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                //Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"<td[^>]*>\s*<a[^>]*>.*?</a>\s*</td>\s*</tr>", "</tr>",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                //Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"<th[^>]*>(\s*<img[^>]*>\s*)*(.*?)\s*</th>",@"<th>$2</th>", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                //var strengths = analyses.SelectMany(a => a.Factors.Strengths).ToList();
                //var weaknesses = analyses.SelectMany(a => a.Factors.Weaknesses).ToList();

                //int maxLength = Math.Max(strengths.Count, weaknesses.Count);
                //var swotPairs = new List<SwotPairSWDto>();

                //for (int i = 0; i < maxLength; i++)
                //{
                //    swotPairs.Add(new SwotPairSWDto
                //    {
                //        Strength = i < strengths.Count ? strengths[i].Text : string.Empty,
                //        Weakness = i < weaknesses.Count ? weaknesses[i].Text : string.Empty,
                //       // SwotLastUpdated  = i == 0 ? DateTime.Parse(strengths[i].Text) : DateTime.MinValue
                //    });
                //}
                //var opportunities = analyses.SelectMany(a => a.Factors.Opportunities).ToList();
                //var threats = analyses.SelectMany(a => a.Factors.Threats).ToList();

                //int maxLength1 = Math.Max(opportunities.Count, threats.Count);
                //var swotOTPairs = new List<SwotPairOTDto>();

                //for (int i = 0; i < maxLength1; i++)
                //{
                //    swotOTPairs.Add(new SwotPairOTDto
                //    {
                //        Opportunites = i < strengths.Count ? opportunities[i].Text : string.Empty,
                //        Threats = i < threats.Count ? threats[i].Text : string.Empty
                //    });
                //}
                //// PestelPE
                //var political = pestelAnalyses.SelectMany(a => a.Factors.Political).ToList();
                //var economic = pestelAnalyses.SelectMany(a => a.Factors.Economic).ToList();

                //int maxLengthpe = Math.Max(political.Count, economic.Count);
                //var pestelPairPE = new List<PestelPairPEDto>();

                //for (int i = 0; i < maxLengthpe; i++)
                //{
                //    pestelPairPE.Add(new PestelPairPEDto
                //    {
                //        Political = i < political.Count ? political[i].Text : string.Empty,
                //        Economic = i < economic.Count ? economic[i].Text : string.Empty,
                //       // PestelLastUpdated = i == 0 ? DateTime.Parse(political[i].Text) : DateTime.MinValue

                //    });
                //}
                //// PestelST
                //var social = pestelAnalyses.SelectMany(a => a.Factors.Social).ToList();
                //var technological = pestelAnalyses.SelectMany(a => a.Factors.Technological).ToList();

                //int maxLengthst = Math.Max(social.Count, technological.Count);
                //var pestelPairST = new List<PestelPairSTDto>();

                //for (int i = 0; i < maxLengthst; i++)
                //{
                //    pestelPairST.Add(new PestelPairSTDto
                //    {
                //        Social = i < social.Count ? social[i].Text : string.Empty,
                //        Technological = i < technological.Count ? technological[i].Text : string.Empty
                //    });
                //}
                //// PestelEL
                //var environment = pestelAnalyses.SelectMany(a => a.Factors.Environmental).ToList();
                //var legel = pestelAnalyses.SelectMany(a => a.Factors.Legal).ToList();

                //int maxLengthel = Math.Max(environment.Count, legel.Count);
                //var pestelPairEL = new List<PestelPairELDto>();

                //for (int i = 0; i < maxLengthel; i++)
                //{
                //    pestelPairEL.Add(new PestelPairELDto
                //    {
                //        Environmental = i < environment.Count ? environment[i].Text : string.Empty,
                //        Legel = i < legel.Count ? legel[i].Text : string.Empty
                //    });
                //}
                List<AnalysisModel> analyses = null;
                List<PestelAnalysisModel> pestelAnalyses = null;
                List<FactorItem> strengths = null;
                List<FactorItem> weaknesses = null;
                var swotPairs = new List<SwotPairSWDto>();
                var swotOTPairs = new List<SwotPairOTDto>();
                var political = new List<PestelFactorItem>();
                var economic = new List<PestelFactorItem>();
                var pestelPairST = new List<PestelPairSTDto>();
                var pestelPairEL = new List<PestelPairELDto>();
                var pestelPairPE = new List<PestelPairPEDto>();

                DateTime? swotparsedDate = null;
                DateTime? pestelparsedDate = null;

                if (getOrganizationUnitForEditOutput.ContextOfOrganization.SWOTData != null)
                {
                    analyses = JsonConvert.DeserializeObject<List<AnalysisModel>>(getOrganizationUnitForEditOutput.ContextOfOrganization.SWOTData);
                    var mostRecentUpdatedate = analyses.OrderByDescending(a => a.UpdatedAt).Select(a => a.UpdatedAt).FirstOrDefault();
                    swotparsedDate = DateTime.Parse(mostRecentUpdatedate);
                    strengths = analyses.SelectMany(a => a.Factors.Strengths).ToList();
                    weaknesses = analyses.SelectMany(a => a.Factors.Weaknesses).ToList();

                    int maxLength = Math.Max(strengths.Count, weaknesses.Count);


                    for (int i = 0; i < maxLength; i++)
                    {
                        swotPairs.Add(new SwotPairSWDto
                        {
                            Strength = i < strengths.Count ? strengths[i].Text : string.Empty,
                            Weakness = i < weaknesses.Count ? weaknesses[i].Text : string.Empty,
                            // SwotLastUpdated  = i == 0 ? DateTime.Parse(strengths[i].Text) : DateTime.MinValue
                        });
                    }
                    var opportunities = analyses.SelectMany(a => a.Factors.Opportunities).ToList();
                    var threats = analyses.SelectMany(a => a.Factors.Threats).ToList();

                    int maxLength1 = Math.Max(opportunities.Count, threats.Count);


                    for (int i = 0; i < maxLength1; i++)
                    {
                        swotOTPairs.Add(new SwotPairOTDto
                        {
                            Opportunites = i < strengths.Count ? opportunities[i].Text : string.Empty,
                            Threats = i < threats.Count ? threats[i].Text : string.Empty
                        });
                    }

                }
                if (getOrganizationUnitForEditOutput.ContextOfOrganization.PESTELData != null)
                {
                    pestelAnalyses = JsonConvert.DeserializeObject<List<PestelAnalysisModel>>(getOrganizationUnitForEditOutput.ContextOfOrganization.PESTELData);
                    var mostRecentUpdatedatePestel = pestelAnalyses.OrderByDescending(a => a.UpdatedAt).Select(a => a.UpdatedAt).FirstOrDefault();
                    pestelparsedDate = DateTime.Parse(mostRecentUpdatedatePestel);
                    // PestelPE
                    political = pestelAnalyses.SelectMany(a => a.Factors.Political).ToList();
                    economic = pestelAnalyses.SelectMany(a => a.Factors.Economic).ToList();

                    int maxLengthpe = Math.Max(political.Count, economic.Count);


                    for (int i = 0; i < maxLengthpe; i++)
                    {
                        pestelPairPE.Add(new PestelPairPEDto
                        {
                            Political = i < political.Count ? political[i].Text : string.Empty,
                            Economic = i < economic.Count ? economic[i].Text : string.Empty,
                            // PestelLastUpdated = i == 0 ? DateTime.Parse(political[i].Text) : DateTime.MinValue

                        });
                    }
                    // PestelST
                    var social = pestelAnalyses.SelectMany(a => a.Factors.Social).ToList();
                    var technological = pestelAnalyses.SelectMany(a => a.Factors.Technological).ToList();

                    int maxLengthst = Math.Max(social.Count, technological.Count);


                    for (int i = 0; i < maxLengthst; i++)
                    {
                        pestelPairST.Add(new PestelPairSTDto
                        {
                            Social = i < social.Count ? social[i].Text : string.Empty,
                            Technological = i < technological.Count ? technological[i].Text : string.Empty
                        });
                    }
                    // PestelEL
                    var environment = pestelAnalyses.SelectMany(a => a.Factors.Environmental).ToList();
                    var legel = pestelAnalyses.SelectMany(a => a.Factors.Legal).ToList();

                    int maxLengthel = Math.Max(environment.Count, legel.Count);


                    for (int i = 0; i < maxLengthel; i++)
                    {
                        pestelPairEL.Add(new PestelPairELDto
                        {
                            Environmental = i < environment.Count ? environment[i].Text : string.Empty,
                            Legel = i < legel.Count ? legel[i].Text : string.Empty
                        });
                    }

                }
                string Stakeholdershtml = "";
                if (getOrganizationUnitForEditOutput.ContextOfOrganization.Stakeholders != null)
                {
                    Stakeholdershtml = getOrganizationUnitForEditOutput.ContextOfOrganization.Stakeholders;
                    Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"<th>Action</th>\s*</tr>", "</tr>", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"<td[^>]*>\s*<a[^>]*>.*?</a>\s*</td>\s*</tr>", "</tr>", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"<th[^>]*>(\s*<img[^>]*>\s*)*(.*?)\s*</th>", @"<th>$2</th>", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                }
                var viewModel = new GetContextOrganizationReportDto()
                {
                    ContextOfOrganization = getOrganizationUnitForEditOutput.ContextOfOrganization,
                    LocationList = getOrganizationUnitForEditOutput.LocationsList,
                    StandardList = getOrganizationUnitForEditOutput.StandardsList,
                    SectorsList = await _contextIssuesAppService.GetAllSector(),
                    ContextUserList = await _contextIssuesAppService.UserListWithDepartment(),
                    Analyses = analyses,
                    PestelAnalyses = pestelAnalyses,
             //     SectorName = await _sectorRepository.GetAll().Where(x => x.Id == (int)getOrganizationUnitForEditOutput.ContextOfOrganization.Sector).Select(x => x.Title).FirstOrDefaultAsync(),
                    SectorName = await _sectorRepository.GetAll().Where(x => x.Id == (getOrganizationUnitForEditOutput.ContextOfOrganization.Sector ?? 0)).Select(x => x.Title).FirstOrDefaultAsync(),
                    swotUpdateDate = swotparsedDate,
                    PestelUpdateDate = pestelparsedDate

                };

                viewModel.SwotSWPairs = swotPairs;
                viewModel.SwotOTPairs = swotOTPairs;
                viewModel.PestelPairPE = pestelPairPE;
                viewModel.PestelPairST = pestelPairST;
                viewModel.PestelPairEL = pestelPairEL;
                viewModel.Stakeholders = Stakeholdershtml;
                viewModel.DepartmentWithKeyProcess =  departmentwithKeyProcess;
                
                report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
                report.Parameters["UserId"].Value = AbpSession.UserId ?? 0;
                report.DataSource = new List<GetContextOrganizationReportDto> { viewModel };
                return View(report);
            }
            else
            {                            
                return View(report);
            }

            
        }

        // Organizational Chart Methods for Context Page
        public async Task<JsonResult> GetOrganizationalChartData(long organizationUnitId)
        {
            try
            {
                // Get all users linked to this organization unit from AbpUserOrganizationUnits table
                var usersInOrgUnit = from uou in _userOrganizationUnitRepository.GetAll()
                                   join user in _userRepository.GetAll() on uou.UserId equals user.Id
                                   join orgUnit in _lookup_organizationUnitRepository.GetAll() on uou.OrganizationUnitId equals orgUnit.Id
                                   join designation in _designationRepository.GetAll() on user.DesignationId equals designation.Id into designationJoin
                                   from designation in designationJoin.DefaultIfEmpty()
                                   where uou.OrganizationUnitId == organizationUnitId
                                   select new
                                   {
                                       UserId = user.Id,
                                       Name = user.Name,
                                       Surname = user.Surname,
                                       UserName = user.UserName,
                                       EmailAddress = user.EmailAddress,
                                       IsActive = user.IsActive,
                                       DesignationTitle = designation != null ? designation.DesignationTitle : "Employee",
                                       DesignationId = user.DesignationId,
                                       Department = orgUnit.DisplayName,
                                       OrganizationUnitId = orgUnit.Id
                                   };

                var usersList = await Task.FromResult(usersInOrgUnit.ToList());
                
                if (!usersList.Any())
                {
                    return Json(new { success = false, isEmpty = true, message = "No users found in this organization unit" });
                }

                // Build tree structure for ApexTree
                List<dynamic> dynamicList = usersList.Select(item => (dynamic)item).ToList();

                var treeData = BuildApexTreeStructure(dynamicList);
                
                return Json(new { success = true, data = treeData, isEmpty = false });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, isEmpty = true });
            }
        }

        private object BuildApexTreeStructure(List<dynamic> users)
        {
            // Return structure compatible with ApexTree
            if (users.Any())
            {
                // For now, create a simple flat structure - first user as root, others as children
                var rootUser = users.First();
                var childUsers = users.Skip(1).Select(user => new
                {
                    id = user.UserId,
                    name = user.Name + " " + user.Surname,
                    title = user.DesignationTitle,
                    department = user.Department,
                    email = user.EmailAddress,
                    image = "/Profile/GetProfilePictureByUser?userId=" + user.UserId,
                    children = new List<object>()
                }).ToList();
                
                return new
                {
                    id = rootUser.UserId,
                    name = rootUser.Name + " " + rootUser.Surname,
                    title = rootUser.DesignationTitle,
                    department = rootUser.Department,
                    email = rootUser.EmailAddress,
                    image = "/Profile/GetProfilePictureByUser?userId=" + rootUser.UserId,
                    children = childUsers
                };
            }
            else
            {
                return new
                {
                    id = 0,
                    name = "No organizational structure",
                    title = "Create organizational chart",
                    department = "N/A",
                    email = "",
                    children = new List<object>()
                };
            }
        }
        //[AbpMvcAuthorize(AppPermissions.Pages_ContextOfOrganizations_Create, AppPermissions.Pages_ContextOfOrganizations_Edit)]
        //			public async Task<ActionResult> CreateOrEdit(int? id)
        //			{
        //				GetContextOfOrganizationForEditOutput getContextOfOrganizationForEditOutput;

        //				if (id.HasValue){
        //					getContextOfOrganizationForEditOutput = await _contextOfOrganizationsAppService.GetContextOfOrganizationForEdit(new EntityDto { Id = (int) id });
        //				}
        //				else {
        //					getContextOfOrganizationForEditOutput = new GetContextOfOrganizationForEditOutput{
        //						ContextOfOrganization = new CreateOrEditContextOfOrganizationDto()
        //					};
        //				}

        //				var viewModel = new CreateOrEditContextOfOrganizationViewModel()
        //				{
        //					ContextOfOrganization = getContextOfOrganizationForEditOutput.ContextOfOrganization,                
        //				};

        //				return View(viewModel);
        //			}


        //     public async Task<ActionResult> ViewContextOfOrganization(int id)
        //     {
        //var getContextOfOrganizationForViewDto = await _contextOfOrganizationsAppService.GetContextOfOrganizationForView(id);

        //         var model = new ContextOfOrganizationViewModel()
        //         {
        //             ContextOfOrganization = getContextOfOrganizationForViewDto.ContextOfOrganization
        //         };

        //         return View(model);
        //     }

        // Organizational Chart Methods
        [HttpGet]
        public async Task<JsonResult> GetAvailableUsersForOrgChart(long organizationUnitId, string excludeUserIds = "")
        {
            try
            {
                Logger.Info($"GetAvailableUsersForOrgChart called with organizationUnitId: {organizationUnitId}, excludeUserIds: {excludeUserIds}");
                
                var users = await _contextIssuesAppService.GetAvailableUsersForOrgChart(organizationUnitId, excludeUserIds);
                
                Logger.Info($"Found {users?.Count ?? 0} users");
                
                return Json(users);
            }
            catch (Exception ex)
            {
                Logger.Error("Error in GetAvailableUsersForOrgChart", ex);
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveOrgChartData(long organizationUnitId, string chartData)
        {
            try
            {
                var result = await _contextIssuesAppService.SaveOrgChartData(organizationUnitId, chartData);
                if (result)
                {
                    return Json(new { success = true, message = "Organizational chart saved successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to save organizational chart" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> LoadOrgChartData(long organizationUnitId)
        {
            try
            {
                var (hasData, data) = await _contextIssuesAppService.LoadOrgChartData(organizationUnitId);
                return Json(new { success = true, hasData = hasData, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        public async Task<ActionResult> ReportTest(long? Id)
        {

            var report = new OrganizationalContextReport();
            GetOrganizationUnitForEditOutput getOrganizationUnitForEditOutput;
            getOrganizationUnitForEditOutput = await _contextIssuesAppService.GetContextOfOrganizationReport(Id);
            var departmentwithKeyProcess = await _contextIssuesAppService.GetAllOrganizationUnitDepartmentsForTableDropdown2(Id);
            if (getOrganizationUnitForEditOutput != null)
            {
                List<AnalysisModel> analyses = null;
                List<PestelAnalysisModel> pestelAnalyses = null;
                List<FactorItem> strengths = null;
                List<FactorItem> weaknesses = null;
                var swotPairs = new List<SwotPairSWDto>();
                var swotOTPairs = new List<SwotPairOTDto>();
                var political = new List<PestelFactorItem>();
                var economic = new List<PestelFactorItem>();
                var pestelPairST = new List<PestelPairSTDto>();
                var pestelPairEL = new List<PestelPairELDto>();
                var pestelPairPE = new List<PestelPairPEDto>();

                DateTime? swotparsedDate = null;
                DateTime? pestelparsedDate = null;

                if (getOrganizationUnitForEditOutput.ContextOfOrganization.SWOTData != null)
                {
                    analyses = JsonConvert.DeserializeObject<List<AnalysisModel>>(getOrganizationUnitForEditOutput.ContextOfOrganization.SWOTData);
                    var mostRecentUpdatedate = analyses.OrderByDescending(a => a.UpdatedAt).Select(a => a.UpdatedAt).FirstOrDefault();
                    swotparsedDate = DateTime.Parse(mostRecentUpdatedate);
                    strengths = analyses.SelectMany(a => a.Factors.Strengths).ToList();
                    weaknesses = analyses.SelectMany(a => a.Factors.Weaknesses).ToList();

                    int maxLength = Math.Max(strengths.Count, weaknesses.Count);


                    for (int i = 0; i < maxLength; i++)
                    {
                        swotPairs.Add(new SwotPairSWDto
                        {
                            Strength = i < strengths.Count ? strengths[i].Text : string.Empty,
                            Weakness = i < weaknesses.Count ? weaknesses[i].Text : string.Empty,
                            // SwotLastUpdated  = i == 0 ? DateTime.Parse(strengths[i].Text) : DateTime.MinValue
                        });
                    }
                    var opportunities = analyses.SelectMany(a => a.Factors.Opportunities).ToList();
                    var threats = analyses.SelectMany(a => a.Factors.Threats).ToList();

                    int maxLength1 = Math.Max(opportunities.Count, threats.Count);


                    for (int i = 0; i < maxLength1; i++)
                    {
                        swotOTPairs.Add(new SwotPairOTDto
                        {
                            Opportunites = i < strengths.Count ? opportunities[i].Text : string.Empty,
                            Threats = i < threats.Count ? threats[i].Text : string.Empty
                        });
                    }

                }
                if (getOrganizationUnitForEditOutput.ContextOfOrganization.PESTELData != null)
                {
                    pestelAnalyses = JsonConvert.DeserializeObject<List<PestelAnalysisModel>>(getOrganizationUnitForEditOutput.ContextOfOrganization.PESTELData);
                    var mostRecentUpdatedatePestel = pestelAnalyses.OrderByDescending(a => a.UpdatedAt).Select(a => a.UpdatedAt).FirstOrDefault();
                    pestelparsedDate = DateTime.Parse(mostRecentUpdatedatePestel);
                    // PestelPE
                    political = pestelAnalyses.SelectMany(a => a.Factors.Political).ToList();
                    economic = pestelAnalyses.SelectMany(a => a.Factors.Economic).ToList();

                    int maxLengthpe = Math.Max(political.Count, economic.Count);


                    for (int i = 0; i < maxLengthpe; i++)
                    {
                        pestelPairPE.Add(new PestelPairPEDto
                        {
                            Political = i < political.Count ? political[i].Text : string.Empty,
                            Economic = i < economic.Count ? economic[i].Text : string.Empty,
                            // PestelLastUpdated = i == 0 ? DateTime.Parse(political[i].Text) : DateTime.MinValue

                        });
                    }
                    // PestelST
                    var social = pestelAnalyses.SelectMany(a => a.Factors.Social).ToList();
                    var technological = pestelAnalyses.SelectMany(a => a.Factors.Technological).ToList();

                    int maxLengthst = Math.Max(social.Count, technological.Count);


                    for (int i = 0; i < maxLengthst; i++)
                    {
                        pestelPairST.Add(new PestelPairSTDto
                        {
                            Social = i < social.Count ? social[i].Text : string.Empty,
                            Technological = i < technological.Count ? technological[i].Text : string.Empty
                        });
                    }
                    // PestelEL
                    var environment = pestelAnalyses.SelectMany(a => a.Factors.Environmental).ToList();
                    var legel = pestelAnalyses.SelectMany(a => a.Factors.Legal).ToList();

                    int maxLengthel = Math.Max(environment.Count, legel.Count);


                    for (int i = 0; i < maxLengthel; i++)
                    {
                        pestelPairEL.Add(new PestelPairELDto
                        {
                            Environmental = i < environment.Count ? environment[i].Text : string.Empty,
                            Legel = i < legel.Count ? legel[i].Text : string.Empty
                        });
                    }

                }
                string Stakeholdershtml = "";
                if (getOrganizationUnitForEditOutput.ContextOfOrganization.Stakeholders != null)
                {
                    Stakeholdershtml = getOrganizationUnitForEditOutput.ContextOfOrganization.Stakeholders;
                    Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"<th>Action</th>\s*</tr>", "</tr>", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"<td[^>]*>\s*<a[^>]*>.*?</a>\s*</td>\s*</tr>", "</tr>", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"<th[^>]*>(\s*<img[^>]*>\s*)*(.*?)\s*</th>", @"<th>$2</th>", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                }
                //   Stakeholdershtml = System.Text.RegularExpressions.Regex.Replace(Stakeholdershtml, @"(<th[^>]*?)\s+src\s*=\s*[""'][^""']*[""']", "$1", System.Text.RegularExpressions.RegexOptions.IgnoreCase);



                var viewModel = new GetContextOrganizationReportDto()
                {
                    ContextOfOrganization = getOrganizationUnitForEditOutput.ContextOfOrganization,
                    LocationList = getOrganizationUnitForEditOutput.LocationsList,
                    StandardList = getOrganizationUnitForEditOutput.StandardsList,
                    SectorsList = await _contextIssuesAppService.GetAllSector(),
                    ContextUserList = await _contextIssuesAppService.UserListWithDepartment(),
                    Analyses = analyses,
                    PestelAnalyses = pestelAnalyses,
                    //  SectorName = await _sectorRepository.GetAll().Where(x => x.Id == (int)getOrganizationUnitForEditOutput.ContextOfOrganization.Sector).Select(x => x.Title).FirstOrDefaultAsync(),
                    SectorName = await _sectorRepository.GetAll().Where(x => x.Id == (getOrganizationUnitForEditOutput.ContextOfOrganization.Sector ?? 0)).Select(x => x.Title).FirstOrDefaultAsync(),
                    swotUpdateDate = swotparsedDate,
                    PestelUpdateDate = pestelparsedDate

                };

                viewModel.SwotSWPairs = swotPairs;
                viewModel.SwotOTPairs = swotOTPairs;
                viewModel.PestelPairPE = pestelPairPE;
                viewModel.PestelPairST = pestelPairST;
                viewModel.PestelPairEL = pestelPairEL;
                viewModel.Stakeholders = Stakeholdershtml;
                viewModel.DepartmentWithKeyProcess = departmentwithKeyProcess;

                report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
                report.Parameters["UserId"].Value = AbpSession.UserId ?? 0;
                report.DataSource = new List<GetContextOrganizationReportDto> { viewModel };
                return View(report);
            }
            else
            {
                return View(report);
            }


        }


    }
}