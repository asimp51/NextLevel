using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace GRC.EntityFrameworkCore
{
    public static class GRCDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<GRCDbContext> builder, string connectionString)
        {
            builder.UseSqlServer(connectionString, sqlServerOptions => sqlServerOptions.CommandTimeout(600));
          //  builder.UseMySql(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<GRCDbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(connection, sqlServerOptions => sqlServerOptions.CommandTimeout(600));
         //   builder.UseMySql(connection);

        }
    }
}