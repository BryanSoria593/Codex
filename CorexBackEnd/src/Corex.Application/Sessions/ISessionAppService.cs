using Abp.Application.Services;
using Corex.Sessions.Dto;
using System.Threading.Tasks;

namespace Corex.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}
