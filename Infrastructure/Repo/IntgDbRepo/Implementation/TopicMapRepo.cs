using AutoMapper;
using corr.integration.context;
using corr.integration.infra.model;
using domain.DomainObjects.IntgEntity;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.core.intgrepo;

public class TopicMapRepo : ITopicMapRepo
{
    IntgDbContext _context;
    IMapper _mapper;
    public TopicMapRepo(IntgDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<bool> DeleteTopicMaps(int topicMapId)
    {
        var topicMap = await _context.TopicMap.Where(t => t.Id == topicMapId).FirstOrDefaultAsync();
        if (topicMap != null)
        {
            _context.TopicMap.Remove(topicMap);
            return await _context.SaveChangesAsync() > 0;
        }
        return false;
    }

    public async Task<List<TopicMapDto>> GetTopicMapAsync()
    {
        var topicMaps = await _context.TopicMap.ToListAsync();
        return _mapper.Map<List<TopicMapDto>>(topicMaps);
    }

    public async Task<bool> CreateOrUpdateTopicMaps(List<TopicMapDto> topicMaps)
    {
        foreach (var topicMap in topicMaps)
        {
            var existingTopicMap = await _context.TopicMap.Where(t => t.Id == topicMap.Id).FirstOrDefaultAsync();
            if (existingTopicMap != null)
            {
                existingTopicMap.MDate = DateTime.UtcNow;
                existingTopicMap.TopicName = topicMap.TopicName;
                existingTopicMap.PlantId = topicMap.PlantId;
            }
            else
            {
                _context.TopicMap.Add(_mapper.Map<DbTopicMap>(topicMap));
            }
        }
        return await _context.SaveChangesAsync() > 0;
    }
}