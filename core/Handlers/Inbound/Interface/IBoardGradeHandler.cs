using corr.integration.common;
using corr.integration.domain;
using corr.integration.model.common;
using eps.radius.common.Interface;

namespace corr.integration.core.handler;

public interface IBoardGradeHandler: IScopedService {
    public Task<ApiResponse<List<BoardGradeDto>>> GetBoardGrades(SearchRequest searchRequest);
}