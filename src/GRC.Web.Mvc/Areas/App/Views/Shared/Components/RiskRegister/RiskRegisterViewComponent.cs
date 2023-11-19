using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.RiskManagement;
using GRC.Web.Areas.App.Models.RiskActivities;
using GRC.Web.Areas.App.Models.Risks;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.RiskRegister
{
    public class RiskRegisterViewComponent : GRCViewComponent
    {
        private readonly IRisksAppService _risksAppService;


        public RiskRegisterViewComponent(IRisksAppService risksAppService)
        {
            _risksAppService = risksAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int[] RiskId,bool IsList,bool IsTree)
        {
            ViewBag.Html = string.Empty;
            ViewBag.IsList = false;
            ViewBag.IsTree = false;
            if (IsTree)
            {
                ViewBag.IsTree = IsTree;

                var getRiskActivityForViewDto = await _risksAppService.RiskRegister(RiskId);
                var model = new RiskViewModel()
                {
                    Risks = getRiskActivityForViewDto.Risks

                };
                return View(model);

            }
            if (IsList)
            {
                ViewBag.IsList = IsList;
                return View();

            }
            else
            {
                var getRiskActivityForViewDto = await _risksAppService.RiskRegister(RiskId);
                var model = new RiskViewModel()
                {
                    Risks = getRiskActivityForViewDto.Risks

                };
                string html = string.Empty;
                if (model.Risks.Count > 0)
                {
                    //ViewBag.Register = JsonConvert.SerializeObject(model.Risks);

                    html = "<table id='myTable' class='table m-0 table-sm table-striped  table-bordered  table-responsive-sm table-responsive-ms table-responsive-lg table-responsive-xl'>" +
                         "<thead style='background-color: #cbc3c7f7'>" +
                             "<tr>" +
                                 "<th rowspan='3'>" + @L("SRNo") + "</th>" +
                                 "<th rowspan='3'>" + @L("Project") + "</th>" +
                                 "<th  rowspan='3'>" + @L("Activities") + "</th>" +
                                 //"<th>" + @L("ActivityType") + "</th>" +
                                 "<th rowspan='3'>" + @L("Hazard") + "</th>" +
                                 "<th rowspan='3'>" + @L("RiskImpact") + "</th>" +
                                 "<th rowspan='3'>" + @L("RiskType") + "</th>" +
                                 "<th rowspan='3'>" + @L("LegalConcern") + "</th>" +
                                 "<th rowspan='3'>" + @L("ExistingControl") + "</th>" +
                                 "<th rowspan='3'>" + @L("BaseRisk") + "</th>" +
                                 "<th rowspan='3'>" + @L("IsRiskAcceptable") + "</th>" +
                                 "<th colspan=5 rowspan='1'>" + @L("FurtherControls") + "</th>" +
                                 "<th rowspan='3'>" + @L("ResidualRisk") + "</th>" +
                                 "<th rowspan='3'>" + @L("IsRiskAcceptable") + "</th>" +
                                 "<th rowspan='3'>" + @L("ControlDocument") + "</th>" +
                                 "<th rowspan='3'>" + @L("ResponsibilityOfControls") + "</th>" +


                             "</tr> " +
                             //"<tr> " +
                             //    "<th>" + @L("R") + "</th> " +

                             //"</tr> " +
                             "<tr> " +
                                //" <th>" + @L("N") + "</th> " +
                                " <th>" + @L("Elimination") + "</th> " +
                               "  <th>" + @L("Substitution") + "</th> " +
                               "  <th>" + @L("Engineering") + "</th> " +
                               "  <th>" + @L("AdministrativeControls") + "</th> " +
                                " <th>" + @L("PPE") + " </th>" +
                             "</tr> " +

                         "</thead>";
                    int j = 0;

                    foreach (var itm in model.Risks)
                    {

                        html += "<tr>";
                        html += "<td rowspan='" + model.Risks[j].RiskActivities.Select(x => x.RiskHazards.Count()).Sum() + "'>"+(j+1)+"</td>";
                        html += "<td rowspan='" + model.Risks[j].RiskActivities.Select(x => x.RiskHazards.Count()).Sum() + "'>" + itm.Title + "</td>";



                        int i = 0;


                        foreach (var itm1 in model.Risks[j].RiskActivities)
                        {

                            //if (i == 0)
                            //{
                            html += " <td rowspan='" + model.Risks[j].RiskActivities[i].RiskHazards.Count + "'>" + itm1.Activity + "</td>";
                            //html += "<td rowspan='" + model.Risks[j].RiskActivities[i].RiskHazards.Count + "'>" + (itm1.ActiviyType == 1 ? "R" : "NR") + "</td>";

                            // }
                            //else
                            //{

                            //}

                            foreach (var itm2 in model.Risks[j].RiskActivities[i].RiskHazards)
                            {

                                html += "<td>" + itm2.Description + "</td>";
                                html += "<td>" + (itm2.RiskImpactFk == null ? "" : @itm2.RiskImpactFk.Title) + "</td> ";
                                html += "<td>" + (itm2.RiskTypeFk == null ? "" : @itm2.RiskTypeFk.Title) + "</td>";
                                html += "<td>" + (itm2.IsLegelConcern == 1 ? "Yes" : "No") + "</td>";
                                html += "<td>" + itm2.ExistingControls + "</td>";
                                html += "<td><span class='color-d mr-2' style='background-color:" + itm2.BaseRiskRatingColor + "'></span>" + itm2.BaseRiskRatingName + "</td>";
                                html += " <td>" + (itm2.IsBaseRiskAcceptable == 1 ? "Yes" : "No") + "</td>";
                                int k = 0;
                                foreach (var itm3 in model.Risks[j].RiskActivities[i].RiskHazards[k].RiskMitigations)
                                {
                                    //rowspan = '" + model.Risks[j].RiskActivities[i].RiskHazards[k].RiskMitigations.Count + "'
                                    html += "<td>" + (itm3.ControlId == 1 ? itm3.Description : "NA") + "</td>";
                                    html += "<td>" + (itm3.ControlId == 2 ? itm3.Description : "NA") + "</td>";
                                    html += "<td>" + (itm3.ControlId == 3 ? itm3.Description : "NA") + "</td>";
                                    html += "<td>" + (itm3.ControlId == 4 ? itm3.Description : "NA") + "</td>";
                                    html += "<td>" + (itm3.ControlId == 5 ? itm3.Description : "NA") + "</td>";
                                    //html += "</tr>";
                                    //html += "<tr>";
                                      break;
                                }
                                html += "<td><span class='color-d mr-2' style='background-color:" + itm2.ResidualRiskRatingColor + "'></span>" + itm2.ResidualRiskRatingName + "</td>";

                                html += "<td>" + (itm2.IsResidualRiskAcceptable == 1 ? "Yes" : "No") + "</td>";
                                html += "<td></td>";
                                var Responsibility = itm2.RiskHazardResponsibilties.Select(c => c.UserFk.Name +" "+c.UserFk.Surname).ToList();
                                html += "<td>"+ string.Join(", ", Responsibility) + "</td>";

                                html += "</tr>";
                                html += "<tr>";


                            }


                            i = i + 1;

                        }
                        j = j + 1;
                    }
                    html += "</table>";

                }


                ViewBag.Html = html;
                return View();

            }
        }
    }
}
