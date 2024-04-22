using Abp.Dependency;
using Abp.Runtime.Session;
using DevExpress.DashboardWeb;
using GRC.Common;
using GRC.Web.Controllers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml.Linq;

namespace GRC.Web.Areas.App
{
    public class DataBaseEditaleDashboardStorage : IEditableDashboardStorage, ITransientDependency
    {


        string _connectionString;
        public IAbpSession AbpSession { get; set; }

        public DataBaseEditaleDashboardStorage(string ConnectionString)
        {
            _connectionString = ConnectionString;
            AbpSession = NullAbpSession.Instance;

        }


        public string AddDashboard(XDocument document, string dashboardName) {
            using (SqlConnection connection = new SqlConnection(_connectionString)) {
                connection.Open();
                MemoryStream stream = new MemoryStream();
                document.Save(stream);
                stream.Position = 0;

                SqlCommand InsertCommand = new SqlCommand(
                    "INSERT INTO Dashboards (DashboardData, Name,TenantId,UserId,CreationTime,CreatorUserId) " +
                    "output INSERTED.ID " +
                    "VALUES (@DashboardData, @Name, @TenantId, @UserId, @CreationTime, @CreatorUserId)");
                InsertCommand.Parameters.Add("Name", SqlDbType.NVarChar).Value = dashboardName;
                InsertCommand.Parameters.Add("DashboardData", SqlDbType.VarBinary).Value = stream.ToArray();
                InsertCommand.Parameters.Add("TenantId", SqlDbType.Int).Value = AbpSession.TenantId;
                InsertCommand.Parameters.Add("UserId", SqlDbType.BigInt).Value = AbpSession.UserId;
                InsertCommand.Parameters.Add("CreationTime", SqlDbType.DateTime2).Value = DateTime.Now;
                InsertCommand.Parameters.Add("CreatorUserId", SqlDbType.BigInt).Value = AbpSession.UserId;

                InsertCommand.Connection = connection;
                string ID = InsertCommand.ExecuteScalar().ToString();
                connection.Close();
                return ID;
            }
        }

        public XDocument LoadDashboard(string dashboardID) {
            using (SqlConnection connection = new SqlConnection(_connectionString)) {
                connection.Open();
                SqlCommand GetCommand = new SqlCommand("SELECT  DashboardData FROM Dashboards WHERE ID=@ID and TenantId=@TenantId and UserId=@UserId");
                GetCommand.Parameters.Add("ID", SqlDbType.Int).Value = Convert.ToInt32(dashboardID);
                GetCommand.Parameters.Add("TenantId", SqlDbType.Int).Value = AbpSession.TenantId;
                GetCommand.Parameters.Add("UserId", SqlDbType.BigInt).Value = AbpSession.UserId;

                GetCommand.Connection = connection;
                SqlDataReader reader = GetCommand.ExecuteReader();
                reader.Read();
                byte[] data = reader.GetValue(0) as byte[];
                MemoryStream stream = new MemoryStream(data);
                connection.Close();
                return XDocument.Load(stream);
            }
        }

        public IEnumerable<DashboardInfo> GetAvailableDashboardsInfo() {
            List<DashboardInfo> list = new List<DashboardInfo>();
            using (SqlConnection connection = new SqlConnection(_connectionString)) {
                connection.Open();
                SqlCommand GetCommand = new SqlCommand("SELECT * FROM Dashboards WHERE TenantId=@TenantId and UserId=@UserId");
                GetCommand.Parameters.Add("TenantId", SqlDbType.Int).Value = AbpSession.TenantId;
                GetCommand.Parameters.Add("UserId", SqlDbType.BigInt).Value = AbpSession.UserId;

                GetCommand.Connection = connection;
                SqlDataReader reader = GetCommand.ExecuteReader();
                while (reader.Read()) {
                    string ID = reader.GetInt32(0).ToString();
                    string Caption = reader.GetString(1);
                    list.Add(new DashboardInfo() { ID = ID, Name = Caption });
                }
                connection.Close();
            }
            return list;
        }

        public void SaveDashboard(string dashboardID, XDocument document) {
            using (SqlConnection connection = new SqlConnection(_connectionString)) {
                connection.Open();
                MemoryStream stream = new MemoryStream();
                document.Save(stream);
                stream.Position = 0;

                SqlCommand InsertCommand = new SqlCommand(
                    "UPDATE Dashboards Set Dashboard = @Dashboard " +
                    "WHERE ID = @ID");
                InsertCommand.Parameters.Add("ID", SqlDbType.Int).Value = Convert.ToInt32(dashboardID);
                InsertCommand.Parameters.Add("Dashboard", SqlDbType.VarBinary).Value = stream.ToArray();
                InsertCommand.Connection = connection;
                InsertCommand.ExecuteNonQuery();

                connection.Close();
            }
        }
    }
}