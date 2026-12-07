using System;
using System.Collections.Generic;
using Sandbox.ModAPI;
using VRage.Game.ModAPI;
using VRageMath;

namespace ProtogenShipScreens;

/// <summary>
/// The one part of the Virtual Displays API these screens use: Damage Control hands over pictures of the ship through it.
/// Sent on the same channel in the same shape, with only the version and SetShipPictures in the table (the client leaves
/// what isn't there alone), and only when Virtual Displays isn't loaded.
/// </summary>
internal static class VdApi
{
    public const long Channel = 0x50524F544F564453;
    public const string Request = "ProtogenVirtualDisplays.Request";
    public const int Version = 1;

    public static Func<IMyCubeGrid, float, List<Vector3I>, Dictionary<string, object>> ShipPictures;
    public static string ShipPicturesName;

    private static Dictionary<string, Delegate> table;
    private static bool loaded;
    // MyAPIGateway.Utilities is cleared when a world closes: unregister on the one we registered on, never skip it
    private static IMyUtilities utilities;

    /// <summary>Starts listening, and says so to whoever is there already (once per world).</summary>
    public static void Load()
    {
        if (loaded) return;
        try
        {
            utilities = MyAPIGateway.Utilities;
            utilities.RegisterMessageHandler(Channel, OnMessage);
            loaded = true;
            Announce();
        }
        catch (Exception e) { Plugin.Log.Throttled("ship picture link failed to start: " + e.Message); }
    }

    public static void Unload()
    {
        if (loaded) try { utilities?.UnregisterMessageHandler(Channel, OnMessage); } catch { }
        loaded = false; utilities = null;
        ShipPictures = null; ShipPicturesName = null;
    }

    private static void Announce()
    {
        table ??= new Dictionary<string, Delegate>
        {
            ["Version"] = new Func<int>(() => Version),
            ["SetShipPictures"] = new Action<string, Func<IMyCubeGrid, float, List<Vector3I>, Dictionary<string, object>>>(SetShipPictures),
        };
        try { (utilities ?? MyAPIGateway.Utilities).SendModMessage(Channel, table); } catch (Exception e) { Plugin.Log.Throttled("ship picture link announce failed: " + e.Message); }
    }

    private static void OnMessage(object m)
    {
        if (m is string s && s == Request) Announce();
    }

    private static void SetShipPictures(string name, Func<IMyCubeGrid, float, List<Vector3I>, Dictionary<string, object>> pictures)
    {
        if (pictures == null) { if (name == ShipPicturesName) { ShipPictures = null; ShipPicturesName = null; } return; }
        if (ShipPicturesName != name) Plugin.Log.Write(name + " hands over the ship pictures");
        ShipPictures = pictures; ShipPicturesName = name;
    }
}

/// <summary>The link lives as long as the world, as Virtual Displays' own does.</summary>
[VRage.Game.Components.MySessionComponentDescriptor(VRage.Game.Components.MyUpdateOrder.NoUpdate)]
public class ShipScreensSession : VRage.Game.Components.MySessionComponentBase
{
    public override void BeforeStart()
    {
        if (!Plugin.VirtualDisplaysLoaded) VdApi.Load();
    }

    protected override void UnloadData()
    {
        VdApi.Unload();
        ScreenCaches.Clear();
        TrueVelocity.Unload();
    }
}
