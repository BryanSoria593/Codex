using Corex.Configuration.Dto;
using System.Threading.Tasks;

namespace Corex.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}
