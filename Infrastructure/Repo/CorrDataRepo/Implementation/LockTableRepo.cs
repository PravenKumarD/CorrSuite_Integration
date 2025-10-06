using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;
using corr.integration.ctidb.model;
using corr.integration.common.exception;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.ctidbrepo;

public class LockTableRepo : ILockTableRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    private readonly ILogger<LockTableRepo> _logger;
    public LockTableRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ILogger<LockTableRepo> logger)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<LockTableDto>> LockUnlockTableAsync(int machinelink, LockType lockType)
    {
        if (machinelink <= 0)
        {
            throw new CorrIntgBizException("Machine link must be greater than zero.");
        }  

        var _LockTableDto = new List<LockTableDto>();
        switch (lockType)
        {
            case LockType.Lock:
            var LocksFound = await _ctiDbContext.LockTables
                .Where(x => x.TableName == "OPERATION" && x.DataInt1 == machinelink && (x.DataInt2 == 1 || x.DataInt2 == 2) && x.DataInt3 == -1)
                .ToListAsync();
            if (LocksFound.Count == 0)
            {
                var newUnscheduledLock = new LockTable
                {
                    TableName = "OPERATION",
                    ApplicationID = 5273,
                    NodeLink = -1,
                    DataInt1 = machinelink,
                    DataInt2 = 1,
                    DataInt3 = -1,
                    EventDateTime = DateTime.Now
                };
                await _ctiDbContext.LockTables.AddAsync(newUnscheduledLock);
                _LockTableDto.Add(_mapper.Map<LockTableDto>(newUnscheduledLock));
                var newScheduledLock = new LockTable
                {
                    TableName = "OPERATION",
                    ApplicationID = 5273,
                    NodeLink = -1,
                    DataInt1 = machinelink,
                    DataInt2 = 2,
                    DataInt3 = -1,
                    EventDateTime = DateTime.Now
                };
                await _ctiDbContext.LockTables.AddAsync(newScheduledLock);
                _LockTableDto.Add(_mapper.Map<LockTableDto>(newScheduledLock));
                _logger.LogInformation($"Locking the machine : {machinelink} ");                                
            }           
            break;

            case LockType.Unlock:
            var LocksToRemove = await _ctiDbContext.LockTables
                .Where(x => x.TableName == "OPERATION" && x.ApplicationID == 5273 && x.NodeLink == -1 && x.DataInt1 == machinelink)
                .ToListAsync();
            _ctiDbContext.LockTables.RemoveRange(LocksToRemove);
            _logger.LogInformation($"Unlocking the machine : {machinelink} ");
            break;

            default:
            throw new ArgumentOutOfRangeException(nameof(lockType), "Invalid lock type provided.");
        }
        await _ctiDbContext.SaveChangesAsync();
        return _LockTableDto;
    }
}