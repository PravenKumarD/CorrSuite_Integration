using AutoMapper;
using corr.integration.context;
using corr.integration.infra.model;
using corr.integration.intg.entity;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.core.intgrepo;

public class AppVersionRepo : IAppVersionRepo
{
    private readonly IntgDbContext _context;
    private readonly IMapper _mapper;

    public AppVersionRepo(IntgDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public List<AppVersionDto> GetAllVersions()
    {
        var result = _context.AppVersion
            .Where(av => av.Active)
            .Join(
                _context.AppVersion
                    .GroupBy(x => x.Module)
                    .Select(g => new { Module = g.Key, MaxCDate = g.Max(v => v.CDate) }),
                av => new { av.Module, av.CDate },
                latest => new { latest.Module, CDate = latest.MaxCDate },
                (av, latest) => av
            );
        // var result = _context.Database.SqlQueryRaw<DbAppVersion>(
        //     $"""
        //         WITH RankedVersions AS (
        //             SELECT 
        //                 id, module, version, major, minor, patch, active, cdate,
        //                 ROW_NUMBER() OVER (PARTITION BY module ORDER BY cdate DESC) AS rn
        //             FROM app_version
        //             WHERE active = 1
        //         )
        //         SELECT 
        //             id, module, version, major, minor, patch, active, cdate
        //         FROM RankedVersions
        //         WHERE rn = 1;
        //     """);
        return _mapper.Map<List<AppVersionDto>>(result);
    }
}