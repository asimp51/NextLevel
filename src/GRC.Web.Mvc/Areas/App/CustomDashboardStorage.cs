using Abp.Runtime.Session;
using DevExpress.DashboardWeb;
using GRC.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Xml.Linq;

public class CustomDashboardStorage : IEditableDashboardStorage {
    private readonly IHttpContextAccessor _contextAccessor;
    private string _dashboardStorageFolder;
    private readonly IConfigurationRoot _appConfiguration;
    private readonly IAbpSession _session;
    public IFileProvider FileProvider { get; }
    public CustomDashboardStorage(IAbpSession session,IWebHostEnvironment hostingEnvironment, IHttpContextAccessor contextAccessor) {
        _contextAccessor = contextAccessor;
     //   _dashboardStorageFolder = hostingEnvironment.WebRootFileProvider.GetFileInfo("Data/Dashboards").PhysicalPath;
        _appConfiguration = hostingEnvironment.GetAppConfiguration();
        _session = session;
     //   FileProvider = hostingEnvironment.WebRootFileProvider;

    }

    public string AddDashboard(XDocument document, string dashboardName)
    {
        var page = _contextAccessor.HttpContext.Session.GetString("PageName");

        using (SqlConnection connection = new SqlConnection(_appConfiguration["ConnectionStrings:Default"].ToString()))
        {
            connection.Open();
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            stream.Position = 0;

            SqlCommand InsertCommand = new SqlCommand(
                "INSERT INTO Dashboards (DashboardData,Name,TenantId,UserId,CreationTime,CreatorUserId,IsDeleted,PageName) " +
                "output INSERTED.ID " +
                "VALUES (@DashboardData, @Name, @TenantId, @UserId, @CreationTime, @CreatorUserId,@IsDeleted,@PageName)");
            InsertCommand.Parameters.Add("Name", SqlDbType.NVarChar).Value = dashboardName;
            InsertCommand.Parameters.Add("DashboardData", SqlDbType.VarBinary).Value = stream.ToArray();
            InsertCommand.Parameters.Add("TenantId", SqlDbType.Int).Value = _session.TenantId;
            InsertCommand.Parameters.Add("UserId", SqlDbType.BigInt).Value = _session.UserId;
            InsertCommand.Parameters.Add("CreationTime", SqlDbType.DateTime2).Value = DateTime.Now;
            InsertCommand.Parameters.Add("CreatorUserId", SqlDbType.BigInt).Value = _session.UserId;
            InsertCommand.Parameters.Add("IsDeleted", SqlDbType.Bit).Value = false;
            InsertCommand.Parameters.Add("PageName", SqlDbType.NVarChar).Value = page;

            InsertCommand.Connection = connection;
            string ID = InsertCommand.ExecuteScalar().ToString();
            connection.Close();
            return ID;
        }
    }

    public XDocument LoadDashboard(string dashboardID)
    {
        var page = _contextAccessor.HttpContext.Session.GetString("PageName");


        using (SqlConnection connection = new SqlConnection(_appConfiguration["ConnectionStrings:Default"].ToString()))
        {
            connection.Open();
            SqlCommand GetCommand = new SqlCommand("SELECT  DashboardData FROM Dashboards WHERE ID=@ID and TenantId=@TenantId and UserId=@UserId and PageName=@PageName");
            GetCommand.Parameters.Add("ID", SqlDbType.Int).Value = Convert.ToInt32(dashboardID);
            GetCommand.Parameters.Add("TenantId", SqlDbType.Int).Value = _session.TenantId;
            GetCommand.Parameters.Add("UserId", SqlDbType.BigInt).Value = _session.UserId;
            GetCommand.Parameters.Add("PageName", SqlDbType.NVarChar).Value = page;

            GetCommand.Connection = connection;
            SqlDataReader reader = GetCommand.ExecuteReader();
            reader.Read();
            byte[] data = reader.GetValue(0) as byte[];
            MemoryStream stream = new MemoryStream(data);
            connection.Close();
            return XDocument.Load(stream);
        }
    }

    public IEnumerable<DashboardInfo> GetAvailableDashboardsInfo()
    {
        var page = _contextAccessor.HttpContext.Session.GetString("PageName");

        List<DashboardInfo> list = new List<DashboardInfo>();
        using (SqlConnection connection = new SqlConnection(_appConfiguration["ConnectionStrings:Default"].ToString()))
        {
            connection.Open();
            SqlCommand GetCommand = new SqlCommand("SELECT Id,Name FROM Dashboards WHERE TenantId=@TenantId and UserId=@UserId and PageName=@PageName");
            GetCommand.Parameters.Add("TenantId", SqlDbType.Int).Value = _session.TenantId;
            GetCommand.Parameters.Add("UserId", SqlDbType.BigInt).Value = _session.UserId;
            GetCommand.Parameters.Add("PageName", SqlDbType.NVarChar).Value = page;

            GetCommand.Connection = connection;
            SqlDataReader reader = GetCommand.ExecuteReader();
            while (reader.Read())
            {
                string ID = reader.GetInt32(0).ToString();
                string Name = reader.GetString(1);
                list.Add(new DashboardInfo() { ID = ID, Name = Name });
            }
            connection.Close();
        }
        return list;
    }

    public void SaveDashboard(string dashboardID, XDocument document)
    {
        var page = _contextAccessor.HttpContext.Session.GetString("PageName");

        using (SqlConnection connection = new SqlConnection(_appConfiguration["ConnectionStrings:Default"].ToString()))
        {
            connection.Open();
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            stream.Position = 0;

            SqlCommand InsertCommand = new SqlCommand(
                "UPDATE Dashboards Set DashboardData = @DashboardData , LastModificationTime = @LastModificationTime , LastModifierUserId = @LastModifierUserId " +
                "WHERE ID = @ID");
            InsertCommand.Parameters.Add("ID", SqlDbType.Int).Value = Convert.ToInt32(dashboardID);
            InsertCommand.Parameters.Add("DashboardData", SqlDbType.VarBinary).Value = stream.ToArray();
            InsertCommand.Parameters.Add("LastModificationTime", SqlDbType.DateTime2).Value = DateTime.Now;
            InsertCommand.Parameters.Add("LastModifierUserId", SqlDbType.BigInt).Value = _session.UserId;
            InsertCommand.Connection = connection;
            InsertCommand.ExecuteNonQuery();

            connection.Close();
        }
    }

    public void DeleteDashboard(string dashboardID)
    {
        var page = _contextAccessor.HttpContext.Session.GetString("PageName");


        using (SqlConnection connection = new SqlConnection(_appConfiguration["ConnectionStrings:Default"].ToString()))
        {
            connection.Open();
            SqlCommand GetCommand = new SqlCommand("DELETE FROM Dashboards WHERE ID=@ID and TenantId=@TenantId and UserId=@UserId and PageName=@PageName");
            GetCommand.Parameters.Add("ID", SqlDbType.Int).Value = Convert.ToInt32(dashboardID);
            GetCommand.Parameters.Add("TenantId", SqlDbType.Int).Value = _session.TenantId;
            GetCommand.Parameters.Add("UserId", SqlDbType.BigInt).Value = _session.UserId;
            GetCommand.Parameters.Add("PageName", SqlDbType.NVarChar).Value = page;

            GetCommand.Connection = connection;
            GetCommand.ExecuteNonQuery();

            connection.Close();
        }
    }


    //public IEnumerable<DashboardInfo> GetAvailableDashboardsInfo() {
    //    var dashboardInfos = new List<DashboardInfo>();

    //    var files = Directory.GetFiles(dashboardStorageFolder, "*.xml");

    //    foreach (var item in files) {
    //        var name = Path.GetFileNameWithoutExtension(item);
    //        var userName = contextAccessor.HttpContext.Session.GetString("CurrentUser");

    //        if (!string.IsNullOrEmpty(userName) && name.EndsWith(userName, System.StringComparison.InvariantCultureIgnoreCase))
    //            dashboardInfos.Add(new DashboardInfo() { ID = name, Name = name });
    //    }

    //    return dashboardInfos;
    //}

    //public XDocument LoadDashboard(string dashboardID) {
    //    if (GetAvailableDashboardsInfo().Any(di => di.Name == dashboardID)) {
    //        var path = Path.Combine(dashboardStorageFolder, dashboardID + ".xml");
    //        var content = File.ReadAllText(path);
    //        return XDocument.Parse(content);
    //    }
    //    else {
    //        throw new System.ApplicationException("You are not authorized to view this dashboard.");
    //    }
    //}

    //public string AddDashboard(XDocument dashboard, string dashboardName) {
    //    var userName = contextAccessor.HttpContext.Session.GetString("CurrentUser");

    //    if (string.IsNullOrEmpty(userName) || userName != "Admin")
    //        throw new System.ApplicationException("You are not authorized to add dashboards.");

    //    var path = Path.Combine(dashboardStorageFolder, dashboardName + "_" + userName + ".xml");

    //    File.WriteAllText(path, dashboard.ToString());

    //    return Path.GetFileNameWithoutExtension(path);
    //}

    //public void SaveDashboard(string dashboardID, XDocument dashboard) {
    //    var userName = contextAccessor.HttpContext.Session.GetString("CurrentUser");

    //    if (string.IsNullOrEmpty(userName) || userName != "Admin")
    //        throw new System.ApplicationException("You are not authorized to save dashboards.");

    //    var path = Path.Combine(dashboardStorageFolder, dashboardID + ".xml");

    //    File.WriteAllText(path, dashboard.ToString());
    //}
}