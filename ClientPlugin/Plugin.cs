using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using VRage.Plugins;
using VRage.Utils;

namespace ProtogenShipScreens;

/// <summary>Text alignment, as the screen code knows it.</summary>
internal enum Align { Left, Center, Right }

/// <summary>
/// The ship screens of Protogen Systems - Virtual Displays as LCD scripts on their own. With Virtual Displays loaded this
/// plugin does nothing: that one already adds the same scripts.
/// </summary>
public class Plugin : IPlugin
{
    private Harmony harmony;
    private static bool? vdLoaded;

    /// <summary>Virtual Displays is loaded too. Asked from the first update on, when every plugin's code is in.</summary>
    internal static bool VirtualDisplaysLoaded
    {
        get
        {
            if (vdLoaded == null)
            {
                vdLoaded = AppDomain.CurrentDomain.GetAssemblies().Any(HasVirtualDisplays);
                if (vdLoaded == true) Log.Write("Virtual Displays is loaded and has these screens already: nothing to do here");
            }
            return vdLoaded.Value;
        }
    }

    private static bool HasVirtualDisplays(Assembly a)
    {
        try { return a.GetType("ProtogenVirtualDisplays.ReactorLcd", false) != null; }
        catch { return false; }
    }

    public void Init(object gameInstance)
    {
        try
        {
            harmony = new Harmony("ProtogenShipScreens");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
        catch (Exception e) { Log.Write("failed to start: " + e); }
    }

    public void Update()
    {
        try
        {
            if (VirtualDisplaysLoaded) return;
            ReactorLcd.Update();
        }
        catch (Exception e) { Log.Throttled("update failed: " + e.Message); }
    }

    /// <summary>Pulsar's Config button for the plugin.</summary>
    public void OpenConfigDialog() => SettingsScreen.Open();

    public void Dispose()
    {
        VdApi.Unload();
        harmony?.UnpatchAll("ProtogenShipScreens");
    }

    internal static class Log
    {
        private static readonly Stopwatch clock = Stopwatch.StartNew();
        private static readonly Dictionary<string, double> last = new Dictionary<string, double>();

        public static void Write(string msg) => MyLog.Default?.WriteLineAndConsole("Ship Screens: " + msg);

        /// <summary>The same message at most once every 10 s.</summary>
        public static void Throttled(string msg)
        {
            double now = clock.Elapsed.TotalSeconds;
            if (last.TryGetValue(msg, out var at) && now - at < 10) return;
            if (last.Count > 64) last.Clear();
            last[msg] = now;
            Write(msg);
        }
    }
}
