using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class UsersRepo : IUsersRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public UsersRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<UsersDto>> UpdateUsersAsync(List<UsersDto> UsersDto)
    {
        var _UsersDto = new List<UsersDto>();

        foreach (var _UserDto in UsersDto)
        {
            var _UpdateUser = await _ctiDbContext.Users.Where(x => (x.UserLink == _UserDto.UserLink)).FirstOrDefaultAsync();
            if (_UpdateUser is not null)
            {
                _UpdateUser.DataInt2305 = 1;
            }
            _UsersDto.Add(_mapper.Map<UsersDto>(_UpdateUser));
        }
        await _ctiDbContext.SaveChangesAsync();
        return _UsersDto;
    }
}