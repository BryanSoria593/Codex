using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace Corex.Controllers
{
    public abstract class CorexControllerBase : AbpController
    {
        protected CorexControllerBase()
        {
            LocalizationSourceName = CorexConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
