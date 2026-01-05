using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Corex.EntityFrameworkCore;
using Corex.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace Corex.Web.Tests;

[DependsOn(
    typeof(CorexWebMvcModule),
    typeof(AbpAspNetCoreTestBaseModule)
)]
public class CorexWebTestModule : AbpModule
{
    public CorexWebTestModule(CorexEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
    }

    public override void PreInitialize()
    {
        Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(CorexWebTestModule).GetAssembly());
    }

    public override void PostInitialize()
    {
        IocManager.Resolve<ApplicationPartManager>()
            .AddApplicationPartsIfNotAddedBefore(typeof(CorexWebMvcModule).Assembly);
    }
}