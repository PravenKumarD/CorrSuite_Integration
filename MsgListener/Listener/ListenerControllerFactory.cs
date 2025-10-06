using System.ComponentModel;
using corr.integration.common;
using corr.integration.core.intgrepo;
using corr.integration.domain;
using corr.integration.metrics.counters;
using corr.integration.msglistener.listener;
using corr.integration.msglistener.listener.impl;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using static System.Formats.Asn1.AsnWriter;

namespace corr.integration.msglistener.factory;

public class ListenerControllerFactory
{
    public static ListenerControllerFactory Instance { get; } = new ListenerControllerFactory();
    
    private IListenerController? _ListenerController;

    private ListenerControllerFactory()
    {

    }
    public IListenerController? GetHandler(string pTopic, IServiceScope scope)
    {
        switch (pTopic)
        {
            case string _ when pTopic.Contains("NotifySchedulePreferred"):
                _ListenerController = scope.ServiceProvider.GetRequiredService<IListenerNotifySchedulePreferredController>();
                return _ListenerController;
            default:
                return null;
        }
    }
}