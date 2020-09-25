using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using GRC.Web;

namespace GRC.EntityFrameworkCore
{
    /* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
    public class GRCDbContextFactory : IDesignTimeDbContextFactory<GRCDbContext>
    {
        public GRCDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<GRCDbContext>();
            var configuration = AppConfigurations.Get(
                WebContentDirectoryFinder.CalculateContentRootFolder(),
                addUserSecrets: true
            );

            GRCDbContextConfigurer.Configure(builder, configuration.GetConnectionString(GRCConsts.ConnectionStringName));

            return new GRCDbContext(builder.Options);
        }
    }
}