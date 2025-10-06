using corr.integration.common;
using corr.integration.domain;
using corr.integration.model.common;
using eps.radius.common.Interface;

namespace corr.integration.core.handler;

public interface IPaperGradeInfoHandler: IScopedService {
    public Task<Boolean> SavePaperGradeInfo(PaperGradeInfoDto paperGradeInfoDto);
}