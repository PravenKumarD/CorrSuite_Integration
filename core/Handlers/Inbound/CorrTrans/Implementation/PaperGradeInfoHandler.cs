using corr.integration.core.repo;
using corr.integration.domain;

namespace corr.integration.core.handler;

public class PaperGradeInfoHandler : IPaperGradeInfoHandler
{
    IPaperGradeInfoRepo _pagerGradeInfoRepo;
    public PaperGradeInfoHandler(IPaperGradeInfoRepo pagerGradeInfoRepo)
    {
        _pagerGradeInfoRepo = pagerGradeInfoRepo;
    }

    public async Task<bool> SavePaperGradeInfo(PaperGradeInfoDto paperGradeInfoDto)
    {
        // await _pagerGradeInfoRepo.SavePaperGradeInfo(paperGradeInfoDto);
        return true;

    }
}