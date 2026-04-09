using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameEventBus
{
    private static Dictionary<string, Action<EventArgs>> _handlers = new();

    public static void Subscribe(string eventName, Action<EventArgs> handler)
    {
        if (!_handlers.ContainsKey(eventName))
            _handlers[eventName] = null;

        _handlers[eventName] += handler;
    }

    public static void Unsubscribe(string eventName, Action<EventArgs> handler)
    {
        if (_handlers.ContainsKey(eventName))
            _handlers[eventName] -= handler;
    }

    public static void Raise(string eventName, EventArgs args = null)
    {
        if (!_handlers.ContainsKey(eventName)) return;

        _handlers[eventName]?.Invoke(args);
    }
}

public class DamageEventArgs : EventArgs
{
    public GameObject Source;
    public GameObject Target;
    public int Amount;
}

public class DeathEventArgs : EventArgs
{
    public GameObject Deceased;
    public GameObject Killer;
}
