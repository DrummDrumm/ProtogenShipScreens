using System;

namespace ProtogenShipScreens;

/// <summary>
/// Empties the screens' per-ship caches when the world unloads, so the last world's grids and blocks aren't kept in memory.
/// Each cache is named here, so the compiler checks them: a cache added to a screen in Virtual Displays has to be added here
/// too (and to Virtual Displays' own copy of this class). Lookup tables keyed by names or numbers stay. The gun models are
/// cleared through GunWire, which locks them against the threads that load them.
/// </summary>
internal static class ScreenCaches
{
    public static void Clear()
    {
        Try(GunWire.Clear);
        Try(() => Avionics.ships.Clear());
        Try(() => Avionics.lastDist.Clear());
        Try(() => Cockpit.ships.Clear());
        Try(() => CommsConsole.ships.Clear());
        Try(() => CommsConsole.heard.Clear());
        Try(() => DriveStatus.mainIds.Clear());
        Try(() => DriveStatus.ships.Clear());
        Try(() => FeedControl.ships.Clear());
        Try(() => FireControl.ships.Clear());
        Try(() => HullConsole.ships.Clear());
        Try(() => MasterControl.ships.Clear());
        Try(() => PowerGrid.ships.Clear());
        Try(() => ReactorApp.ships.Clear());
        Try(() => Services.ships.Clear());
        Try(() => Services.prevs.Clear());
        Try(() => Services.hist.Clear());
        Try(() => Services.totals.Clear());
        Try(() => ShipBlocks.ships.Clear());
        Try(() => ShipConsole.ships.Clear());
        Try(() => ShipPicRead.cache.Clear());
        Try(() => WeaponStatus.ships.Clear());
    }

    private static void Try(Action clear)
    {
        try { clear(); }
        catch (Exception e) { Plugin.Log.Throttled("couldn't empty a screen cache: " + e.Message); }
    }
}
