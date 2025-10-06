using domain.DomainObjects.IntgEntity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface ITopicMapRepo: IScopedService {
    Task<List<TopicMapDto>> GetTopicMapAsync();
    Task<bool> DeleteTopicMaps(int topicMapId);
    Task<bool> CreateOrUpdateTopicMaps(List<TopicMapDto> topicMaps);
}