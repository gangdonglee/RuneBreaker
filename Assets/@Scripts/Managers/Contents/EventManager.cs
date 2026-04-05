using System;
using System.Collections.Generic;
using static Define;

public class EventManager
{
    private Dictionary<EEventType, Action> _events = new Dictionary<EEventType, Action>();
    private Dictionary<EEventType, Action<object>> _eventsWithParam = new Dictionary<EEventType, Action<object>>();

    public void AddEvent(EEventType eventType, Action callback)
    {
        if (_events.ContainsKey(eventType))
            _events[eventType] += callback;
        else
            _events[eventType] = callback;
    }

    public void AddEvent(EEventType eventType, Action<object> callback)
    {
        if (_eventsWithParam.ContainsKey(eventType))
            _eventsWithParam[eventType] += callback;
        else
            _eventsWithParam[eventType] = callback;
    }

    public void RemoveEvent(EEventType eventType, Action callback)
    {
        if (_events.ContainsKey(eventType))
            _events[eventType] -= callback;
    }

    public void RemoveEvent(EEventType eventType, Action<object> callback)
    {
        if (_eventsWithParam.ContainsKey(eventType))
            _eventsWithParam[eventType] -= callback;
    }

    public void TriggerEvent(EEventType eventType)
    {
        if (_events.TryGetValue(eventType, out Action callback))
            callback?.Invoke();
    }

    public void TriggerEvent(EEventType eventType, object param)
    {
        if (_eventsWithParam.TryGetValue(eventType, out Action<object> callback))
            callback?.Invoke(param);

        // Also trigger the parameterless version
        if (_events.TryGetValue(eventType, out Action simpleCallback))
            simpleCallback?.Invoke();
    }

    public void Clear()
    {
        _events.Clear();
        _eventsWithParam.Clear();
    }
}
