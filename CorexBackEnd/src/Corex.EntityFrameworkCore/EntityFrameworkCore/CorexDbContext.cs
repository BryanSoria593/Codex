using Abp.Zero.EntityFrameworkCore;
using Corex.Authorization.Roles;
using Corex.Authorization.Users;
using Corex.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace Corex.EntityFrameworkCore;

public class CorexDbContext : AbpZeroDbContext<Tenant, Role, User, CorexDbContext>
{
    /* Define a DbSet for each entity of the application */

    public CorexDbContext(DbContextOptions<CorexDbContext> options)
        : base(options)
    {
    }
}
