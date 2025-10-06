using corr.integration.common.model;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.core.repo;
public interface IBoardGradeRepo: IScopedService {
    public Task<ResponsePayload> SaveBoardGrades(List<BoardGradeDto> boardGradetDto);
}
