using corr.integration.domain;
using corr.integration.exporthandler;
using corr.integration.intg.entity;

namespace corr.integration.background.service;

public class ListenerUtility
{
    public static List<(string, List<EventListenerWrapper<IEventHandler>>, string)> GroupListeners(List<string> activeGroups, List<EventListenerDto> _eventScanners, List<IEventHandler> exportHandlers)
    {
        List<(string, List<EventListenerWrapper<IEventHandler>>, string)> groups = new List<(string, List<EventListenerWrapper<IEventHandler>>, string)>();
        for (int i = 0; i < activeGroups.Count; i++)
        {
            string group = activeGroups[i];
            if (group != AllConstants.LISTENER_GROUP_NONE)
            {
                List<EventListenerDto> groupEvents = _eventScanners.Where(scanner => scanner.GroupName == group)
                    .OrderBy(scanner => scanner.Sequence).ToList();
                if (groupEvents.Count > 0)
                {
                    List<EventListenerWrapper<IEventHandler>> groupEventHandlers =
                    groupEvents.Select(c => new EventListenerWrapper<IEventHandler>()
                    {
                        GroupName = group,
                        Listener = c,
                        EventHandler = exportHandlers.Where(handler => handler.IsExporterType(c)).FirstOrDefault()
                    }).ToList();
                    groups.Add((group, groupEventHandlers, groupEvents[0].Frequency));
                }
            }
            else
            {
                // Non Grouped List
                List<EventListenerDto> groupEvents = _eventScanners.Where(scanner => scanner.GroupName == group).ToList();
                for (int j = 0; j < groupEvents.Count; j++)
                {
                    var _eh = exportHandlers.Where(handler => handler.IsExporterType(groupEvents[j])).FirstOrDefault();
                    if (_eh != null)
                    {
                        EventListenerWrapper<IEventHandler> _handler = new EventListenerWrapper<IEventHandler>();
                        _handler.GroupName = group;
                        _handler.EventHandler = _eh;
                        _handler.Listener = groupEvents[j];
                        groups.Add((group, new List<EventListenerWrapper<IEventHandler>>() { _handler }, groupEvents[j].Frequency));
                    }
                }
            }
        }
        return groups;
    }
}