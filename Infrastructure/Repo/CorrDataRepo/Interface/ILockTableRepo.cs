using corr.integration.common;
using corr.integration.ctidb.model;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface ILockTableRepo: IScopedService {
    Task<List<LockTableDto>> LockUnlockTableAsync(int machinelink, LockType lockType);
}