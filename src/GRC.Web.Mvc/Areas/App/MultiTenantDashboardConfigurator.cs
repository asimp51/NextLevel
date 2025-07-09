using Abp.Dependency;
using Abp.Runtime.Session;
using DevExpress.CodeParser;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWeb;
using DevExpress.Data.Filtering;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Json;
using GRC.Configuration;
using GRC.Web.Areas.App.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using System;
using DevExpress.DataAccess;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Abp.ObjectMapping;
using GRC.MRM.Dtos;
using Abp.Domain.Repositories;
using GRC.RiskManagement;

namespace GRC.Web.Areas.App
{
    public class MultiTenantDashboardConfigurator : DashboardConfigurator, ITransientDependency
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IAbpSession _session;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        public IObjectMapper ObjectMapper { get; set; }
        private readonly IRepository<Risk> _riskRepository;

        public MultiTenantDashboardConfigurator(IStoreProcedureRepository storeProcedureRepository,IAbpSession session, IWebHostEnvironment hostingEnvironment, IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
            _session = session;
            _storeProcedureRepository = storeProcedureRepository;
          //  SetConnectionStringsProvider(new CustomConnectionStringProvider(contextAccessor));
            SetDataSourceStorage(new CustomDataSourceStorage(contextAccessor, _session));
            SetDashboardStorage(new CustomDashboardStorage(_session, hostingEnvironment, _contextAccessor));
            //    SetDBSchemaProvider(new CustomDBSchemaProvider(contextAccessor));
            //ConfigureDataReloadingTimeout += (s, e) => {
            //    e.DataReloadingTimeout = TimeSpan.FromSeconds(5);
            //    // VerifyClientTrustLevel += MultiTenantDashboardConfigurator_VerifyClientTrustLevel;
            //};
            //   CustomParameters += DashboardConfigurator_CustomParameters;
            DataLoading += DashboardConfigurator_DataLoading;
        //    CustomFilterExpression += DashboardConfigurator_CustomFilterExpression;
         //   ConfigureDataConnection += DashboardConfigurator_ConfigureDataConnection;
        }

        // Configure user-specific data caching
        private void DashboardConfigurator_CustomParameters(object sender, CustomParametersWebEventArgs e)
        {
            var userId = _contextAccessor.HttpContext.Session.GetString("CurrentUser").GetHashCode();
            e.Parameters.Add(new Parameter("UserId", typeof(string), userId));
        }

        // Conditional data loading for ObjectDataSource
        private void DashboardConfigurator_DataLoading(object sender, DataLoadingWebEventArgs e)
        {
            var page = _contextAccessor.HttpContext.Session.GetString("PageName");
            var id = _contextAccessor.HttpContext.Session.GetString("Id");

            if (page == "Task")
            {
                 var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };
           
                //if (userName == "Admin")
                //{
                    e.Data = ObjectMapper.Map<List<DashboardTodolistDto>>(_storeProcedureRepository.GetStoreProcedureService1("TaskDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "Form")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0),
                new  SqlParameter("@Id", Convert.ToInt64(id))

            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<dynamic>>(_storeProcedureRepository.GetStoreProcedureService1("FormDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "Document")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardDocumentDto>>(_storeProcedureRepository.GetStoreProcedureService1("DocumentDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }

            else if (page == "Incident")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardIncidentDto>>(_storeProcedureRepository.GetStoreProcedureService1("IncidentDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "CorrectiveAction")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardCorrectiveActionDto>>(_storeProcedureRepository.GetStoreProcedureService1("CorrectiveActionsDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }

            else if (page == "Strategy")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardStrategyDto>>(_storeProcedureRepository.GetStoreProcedureService1("StrategyDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "Risk")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardRiskDto>>(_storeProcedureRepository.GetStoreProcedureService1("RiskDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "Audit")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardTodolistDto>>(_storeProcedureRepository.GetStoreProcedureService1("AuditDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "Meeting")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardTodolistDto>>(_storeProcedureRepository.GetStoreProcedureService1("MeetingDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "DataVisualization")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardTodolistDto>>(_storeProcedureRepository.GetStoreProcedureService1("DataVisualizationDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "KPI")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardTodolistDto>>(_storeProcedureRepository.GetStoreProcedureService1("KPIDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "WorkManagement")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardTodolistDto>>(_storeProcedureRepository.GetStoreProcedureService1("WorkManagementDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
            else if (page == "Training")
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", _session.TenantId ?? 0)
            };

                //if (userName == "Admin")
                //{
                e.Data = ObjectMapper.Map<List<DashboardTodolistDto>>(_storeProcedureRepository.GetStoreProcedureService1("TrainingDashboard", parameters));
                //}
                //else if (userName == "User")
                //{
                //    e.Data = SalesData.GetSalesDataLimited();
                //}
            }
        }

        // Conditional data loading for other datasource types
        //private void DashboardConfigurator_ConfigureDataConnection(object sender, ConfigureDataConnectionWebEventArgs e)
        //{
        //    var userName = _contextAccessor.HttpContext.Session.GetString("CurrentUser");

        //    if (e.ConnectionName == "sqlCategories")
        //    {
        //        var sqlConnectionParameters = e.ConnectionParameters as CustomStringConnectionParameters;
        //        if (userName == "Admin")
        //        {
        //            sqlConnectionParameters.ConnectionString = @"XpoProvider=SQLite; Data Source=App_Data/nwind_admin.db;";
        //        }
        //        else if (userName == "User")
        //        {
        //            sqlConnectionParameters.ConnectionString = @"XpoProvider=SQLite; Data Source=App_Data/nwind_user.db;";
        //        }
        //    }
        //    else if (e.ConnectionName == "jsonCustomers")
        //    {
        //        if (e.DashboardId == "JSON")
        //        {
        //            string jsonFileName = "";
        //            if (userName == "Admin")
        //            {
        //                jsonFileName = "customers_admin.json";
        //            }
        //            else if (userName == "User")
        //            {
        //                jsonFileName = "customers_user.json";
        //            }
        //            var fileUri = new Uri(fileProvider.GetFileInfo("App_Data/").PhysicalPath + jsonFileName, UriKind.RelativeOrAbsolute);
        //            ((JsonSourceConnectionParameters)e.ConnectionParameters).JsonSource = new UriJsonSource(fileUri);
        //        }
        //        else if (e.DashboardId == "JSONFilter")
        //        {
        //            var remoteUri = new Uri(GetBaseUrl() + "Home/GetCustomers");
        //            var jsonSource = new UriJsonSource(remoteUri);
        //            if (userName == "User")
        //            {
        //                jsonSource.QueryParameters.AddRange(new[] {
        //                    // "CountryPattern" is a dashboard parameter whose value is used for the "CountryStartsWith" query parameter
        //                    new QueryParameter("CountryStartsWith", typeof(Expression), new Expression("Parameters.CountryPattern"))
        //                });
        //            }
        //            else if (userName != "Admin")
        //            {
        //                throw new ApplicationException("You are not authorized to access JSON data.");
        //            }
        //            ((JsonSourceConnectionParameters)e.ConnectionParameters).JsonSource = jsonSource;


        //        }
        //    }
        //    else if (e.ConnectionName == "excelSales")
        //    {
        //        var excelConnectionParameters = e.ConnectionParameters as ExcelDataSourceConnectionParameters;
        //        if (userName == "Admin")
        //        {
        //            excelConnectionParameters.FileName = fileProvider.GetFileInfo("App_Data/sales_admin.xlsx").PhysicalPath;
        //        }
        //        else if (userName == "User")
        //        {
        //            excelConnectionParameters.FileName = fileProvider.GetFileInfo("App_Data/sales_user.xlsx").PhysicalPath;
        //        }
        //    }
        //    else if (e.ConnectionName == "extractSalesPerson")
        //    {
        //        if (userName == "Admin")
        //        {
        //            ((ExtractDataSourceConnectionParameters)e.ConnectionParameters).FileName = fileProvider.GetFileInfo("App_Data/SalesPersonExtract.dat").PhysicalPath;
        //        }
        //        else
        //        {
        //            throw new ApplicationException("You are not authorized to access Extract data.");
        //        }
        //    }
        //}

        //// Custom data filtering for SqlDataSource
        //private void DashboardConfigurator_CustomFilterExpression(object sender, CustomFilterExpressionWebEventArgs e)
        //{
        //    var userName = contextAccessor.HttpContext.Session.GetString("CurrentUser");

        //    if (e.DashboardId == "SQLFilter" && e.QueryName == "Categories")
        //    {
        //        if (userName == "User")
        //        {
        //            e.FilterExpression = CriteriaOperator.Parse("StartsWith([CategoryName], 'C')");
        //        }
        //    }
        //}

        //private string GetBaseUrl()
        //{
        //    var request = _contextAccessor.HttpContext.Request;
        //    return UriHelper.BuildAbsolute(request.Scheme, request.Host);
        //}
        //private void MultiTenantDashboardConfigurator_VerifyClientTrustLevel(object sender, VerifyClientTrustLevelEventArgs e)
        //{
        //    var userName = contextAccessor.HttpContext.Session.GetString("CurrentUser");

        //    if (string.IsNullOrEmpty(userName) || userName == "Guest")
        //        e.ClientTrustLevel = ClientTrustLevel.Restricted;
        //}


        //private  void DataLoading(object sender, DataLoadingWebEventArgs e)
        //{
        //    string page = _contextAccessor.HttpContext.Request.Query["page"].ToString();

        //    if (e.DataId == "objectDataSource")
        //    {
        //        e.Data = Invoices.CreateData();
        //    }
        //}
    }
}
