using Abp.Modules;
using Abp.Reflection.Extensions;
using Corex.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Corex.Web.Host.Startup
{
    [DependsOn(
       typeof(CorexWebCoreModule))]
    public class CorexWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public CorexWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(CorexWebHostModule).GetAssembly());
        }
    }
}
