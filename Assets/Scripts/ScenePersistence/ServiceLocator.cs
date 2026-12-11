using System.Collections.Generic;
using System;
using UnityEngine;

public static class ServiceLocator
{
    private static Dictionary<Type, object> services = new Dictionary<Type, object>();

    public static void Registe<T>(T service) => services[typeof(T)] = service;

    public static T Get<T>() => services.TryGetValue(typeof(T), out var service) ? (T)service : default;
}
