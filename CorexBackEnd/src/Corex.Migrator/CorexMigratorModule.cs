using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Corex.Configuration;
using Corex.EntityFrameworkCore;
using Corex.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace Corex.Migrator;

[DependsOn(typeof(CorexEntityFrameworkModule))]
public class CorexMigratorModule : AbpModule
{
    private readonly IConfigurationRoot _appConfiguration;

    public CorexMigratorModule(CorexEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

        _appConfiguration = AppConfigurations.Get(
            typeof(CorexMigratorModule).GetAssembly().GetDirectoryPathOrNull()
        );
    }

    public override void PreInitialize()
    {
        Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
            CorexConsts.ConnectionStringName
        );

        Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        Configuration.ReplaceService(
            typeof(IEventBus),
            () => IocManager.IocContainer.Register(
                Component.For<IEventBus>().Instance(NullEventBus.Instance)
            )
        );
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(CorexMigratorModule).GetAssembly());
        ServiceCollectionRegistrar.Register(IocManager);
    }
}
