using corr.integration.common;
using domain.DomainObjects.IntgEntity;
using eps.radius.common.Interface;

namespace corr.integration.intg.handler;

public interface ITopicMapHandler: IScopedService {
    Task<ApiResponse<List<TopicMapDto>>> GetTopicMapAsync();
    Task<ApiResponse<bool>> DeleteTopicMaps(int topicMapId);
    Task<ApiResponse<bool>> CreateOrUpdateTopicMaps(List<TopicMapDto> topicMaps);
}