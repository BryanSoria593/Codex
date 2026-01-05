using Abp.Authorization;
using Abp.Runtime.Session;
using Corex.Configuration.Dto;
using System.Threading.Tasks;

namespace Corex.Configuration;

[AbpAuthorize]
public class ConfigurationAppService : CorexAppServiceBase, IConfigurationAppService
{
    public async Task ChangeUiTheme(ChangeUiThemeInput input)
    {
        await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
    }
}
