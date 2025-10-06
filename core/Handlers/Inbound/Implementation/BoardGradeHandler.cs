using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.domain;
using corr.integration.model.common;

namespace corr.integration.core.handler;

public class BoardGradeHandler: IBoardGradeHandler {
    private readonly IBoardGradeRepo _boardGradeRepo;
    public BoardGradeHandler(IBoardGradeRepo boardGradeRepo)
    {
        _boardGradeRepo = boardGradeRepo;
    }

    public async Task<ApiResponse<List<BoardGradeDto>>> GetBoardGrades(SearchRequest searchRequest)
    {
        return null;
        //return new ApiResponse<List<BoardGradeDto>> (await _boardGradeRepo.GetBoardGrades(searchRequest));
    }
}