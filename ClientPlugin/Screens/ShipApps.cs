// Copied from Protogen Systems - Virtual Displays by Sync-FromVirtualDisplays.ps1: edit it there.
using System;
using Sandbox.Definitions;
using Sandbox.Game.Entities;
using Sandbox.Game.Entities.Cube;

namespace ProtogenShipScreens;

/// <summary>The screens' names inside the code, and what a tank holds.</summary>
internal static class ShipApps
{
    public const string Status = "ship.status", Power = "ship.power", Reactor = "ship.reactor", ReactorHolo = "ship.reactorholo", Console = "ship.console", ConsolePower = "ship.consolepower", Tunnel = "ship.approach", Drives = "ship.drives", Weapons = "ship.weapons", Railgun = "ship.railgun", Comms = "ship.comms", Reaction = "ship.reaction", Hull = "ship.hull", PowerGrid = "ship.powergrid", Master = "ship.master", Master2 = "ship.master2", Fire = "ship.fire", Scope = "ship.scope", Feed = "ship.feed", FeedView = "ship.feedview", Svc = "ship.services", SvcAir = "ship.services.air", SvcList = "ship.services.list", SvcTanks = "ship.services.tanks", AviFlight = "ship.avi.flight", AviDrives = "ship.avi.drives", AviSensors = "ship.avi.sensors", AviSystems = "ship.avi.systems", AviStrip = "ship.avi.strip", Fuel = "ship.fuel", Life = "ship.o2", Cargo = "ship.cargo", Flight = "ship.flight", CkOhl = "ship.ck.overheadl", CkOhr = "ship.ck.overheadr", CkThrust = "ship.ck.thrust", CkTelemetry = "ship.ck.telemetry", CkDock = "ship.ck.docking", CkReticle = "ship.ck.reticle", CkBoard = "ship.ck.board", CkScanner = "ship.ck.scanner", CkAll = "ship.ck.all", CkColumns = "ship.ck.columns";

    /// <summary>
    /// An airlock: a door-type block whose subtype says airlock (SDX2's sdx_airlock* blocks are advanced doors). The screens
    /// count airlocks apart from doors.
    /// </summary>
    internal static bool IsAirlock(MyCubeBlock b) =>
        b is Sandbox.ModAPI.Ingame.IMyDoor && (b.BlockDefinition?.Id.SubtypeName ?? "").IndexOf("airlock", StringComparison.OrdinalIgnoreCase) >= 0;

    /// <summary>The gas a tank holds: its definition's, else from its name (SDX2's water tanks are oxygen-tank blocks).</summary>
    internal static string GasOf(MyCubeBlock b)
    {
        string sub = b.BlockDefinition?.Id.SubtypeName ?? "";
        if (sub.IndexOf("Water", StringComparison.OrdinalIgnoreCase) >= 0) return "Water";
        if (b.BlockDefinition is MyGasTankDefinition gd) return gd.StoredGasId.SubtypeName;
        return "";
    }
}
