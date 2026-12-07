using System;
using System.Linq;
using System.Reflection;
using VRage.Game.Entity;

namespace ProtogenShipScreens;

/// <summary>
/// Empties the screens' per-ship caches when the world unloads, so the last world's grids and blocks aren't kept in memory.
/// The screens are copied from Virtual Displays, so their caches are found by what they hold rather than named here: every
/// static readonly Dictionary or HashSet in this plugin keyed by an entity ID (long, or a tuple starting with one) or by an
/// entity's component. Lookup tables keyed by names or numbers stay. The gun models are cleared through GunWire, which
/// locks them against the threads that load them.
/// </summary>
internal static class ScreenCaches
{
    public static void Clear()
    {
        int n = 0;
        try
        {
            GunWire.Clear();
            foreach (var type in typeof(ScreenCaches).Assembly.GetTypes())
            {
                if (type == typeof(GunWire) || type == typeof(MwmMesh) || type.ContainsGenericParameters) continue;
                foreach (var f in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (!f.IsInitOnly || !PerShip(f.FieldType)) continue;
                    var clear = f.FieldType.GetMethod("Clear", Type.EmptyTypes);
                    var value = f.GetValue(null);
                    if (clear == null || value == null) continue;
                    clear.Invoke(value, null);
                    n++;
                }
            }
        }
        catch (Exception e) { Plugin.Log.Throttled("couldn't empty the screens' caches: " + e.Message); }
        if (n == 0) Plugin.Log.Throttled("found no screen caches to empty");
    }

    private static bool PerShip(Type t)
    {
        if (!t.IsGenericType) return false;
        var def = t.GetGenericTypeDefinition();
        if (def != typeof(System.Collections.Generic.Dictionary<,>) && def != typeof(System.Collections.Generic.HashSet<>)) return false;
        var key = t.GetGenericArguments()[0];
        if (key == typeof(long)) return true;
        if (key.IsGenericType && key.FullName != null && key.FullName.StartsWith("System.ValueTuple`", StringComparison.Ordinal))
            return key.GetGenericArguments().FirstOrDefault() == typeof(long);
        return typeof(MyEntity).IsAssignableFrom(key) || typeof(VRage.Game.Components.MyEntityComponentBase).IsAssignableFrom(key);
    }
}
