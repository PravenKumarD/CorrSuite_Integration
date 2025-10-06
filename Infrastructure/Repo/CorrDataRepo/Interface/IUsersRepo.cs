using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IUsersRepo : IScopedService
{
    Task<List<UsersDto>> UpdateUsersAsync(List<UsersDto> UsersDto);
}