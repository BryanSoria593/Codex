using Abp.Application.Services;
using Corex.MultiTenancy.Dto;

namespace Corex.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}

