using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Corex.Authorization;

namespace Corex;

[DependsOn(
    typeof(CorexCoreModule),
    typeof(AbpAutoMapperModule))]
public class CorexApplicationModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Authorization.Providers.Add<CorexAuthorizationProvider>();
    }

    public override void Initialize()
    {
        var thisAssembly = typeof(CorexApplicationModule).GetAssembly();

        IocManager.RegisterAssemblyByConvention(thisAssembly);

        Configuration.Modules.AbpAutoMapper().Configurators.Add(
            // Scan the assembly for classes which inherit from AutoMapper.Profile
            cfg => cfg.AddMaps(thisAssembly)
        );
    }
}
