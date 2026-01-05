using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Corex.EntityFrameworkCore;

public static class CorexDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<CorexDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<CorexDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
