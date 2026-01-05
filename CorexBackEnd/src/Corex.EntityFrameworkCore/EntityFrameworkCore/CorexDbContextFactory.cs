using Corex.Configuration;
using Corex.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Corex.EntityFrameworkCore;

/* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
public class CorexDbContextFactory : IDesignTimeDbContextFactory<CorexDbContext>
{
    public CorexDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<CorexDbContext>();

        /*
         You can provide an environmentName parameter to the AppConfigurations.Get method. 
         In this case, AppConfigurations will try to read appsettings.{environmentName}.json.
         Use Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") method or from string[] args to get environment if necessary.
         https://docs.microsoft.com/en-us/ef/core/cli/dbcontext-creation?tabs=dotnet-core-cli#args
         */
        var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder());

        CorexDbContextConfigurer.Configure(builder, configuration.GetConnectionString(CorexConsts.ConnectionStringName));

        return new CorexDbContext(builder.Options);
    }
}
