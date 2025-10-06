using corr.integration.common;
using corr.integration.core.intgrepo;
using domain.DomainObjects.IntgEntity;
using Google.Protobuf.WellKnownTypes;

namespace corr.integration.intg.handler;

public class TopicMapHandler : ITopicMapHandler
{
    private readonly ITopicMapRepo _topicRepo;
    public TopicMapHandler(ITopicMapRepo topicRepo)
    {
        _topicRepo = topicRepo;
    }
    public async Task<ApiResponse<bool>> CreateOrUpdateTopicMaps(List<TopicMapDto> topicMaps)
    {
        return new ApiResponse<bool> {
            Data = await _topicRepo.CreateOrUpdateTopicMaps(topicMaps)
        };
    }

    public async Task<ApiResponse<bool>> DeleteTopicMaps(int topicMapId)
    {
        return new ApiResponse<bool> {
            Data = await _topicRepo.DeleteTopicMaps(topicMapId)
        };
    }

    public async Task<ApiResponse<List<TopicMapDto>>> GetTopicMapAsync()
    {
        return new ApiResponse<List<TopicMapDto>> {
            Data = await _topicRepo.GetTopicMapAsync()
        };
    }
}