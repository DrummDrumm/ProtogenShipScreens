// Copied from Protogen Systems - Virtual Displays by Sync-FromVirtualDisplays.ps1: edit it there.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Sandbox.Definitions;
using Sandbox.Game.Entities;
using Sandbox.Game.Entities.Cube;
using Sandbox.Game.World;
using Sandbox.ModAPI.Ingame;
using VRage;
using VRage.Game;
using VRage.Game.Entity;
using VRage.ObjectBuilders;
using VRageMath;
using IMyCargoContainer = Sandbox.ModAPI.Ingame.IMyCargoContainer;
using IMySolarPanel = SpaceEngineers.Game.ModAPI.Ingame.IMySolarPanel;
using IMyAirVent = SpaceEngineers.Game.ModAPI.Ingame.IMyAirVent;

namespace ProtogenShipScreens;

/// <summary>
/// The built-in ship apps: status, power, fuel (water and hydrogen), life support, cargo and flight, read from the ship
/// you sit in (and anything on it by rotors and pistons, not ships docked by connector). The ship is read on this PC
/// from what your game already has: about once a second for the numbers, every 5 s for the block lists.
/// </summary>
internal static class ShipApps
{
    public const string Status = "ship.status", Power = "ship.power", Reactor = "ship.reactor", ReactorHolo = "ship.reactorholo", Console = "ship.console", ConsolePower = "ship.consolepower", Tunnel = "ship.approach", Drives = "ship.drives", Weapons = "ship.weapons", Railgun = "ship.railgun", Comms = "ship.comms", Reaction = "ship.reaction", Hull = "ship.hull", PowerGrid = "ship.powergrid", Master = "ship.master", Master2 = "ship.master2", Fire = "ship.fire", Scope = "ship.scope", Feed = "ship.feed", FeedView = "ship.feedview", Svc = "ship.services", SvcAir = "ship.services.air", SvcList = "ship.services.list", SvcTanks = "ship.services.tanks", AviFlight = "ship.avi.flight", AviDrives = "ship.avi.drives", AviSensors = "ship.avi.sensors", AviSystems = "ship.avi.systems", AviStrip = "ship.avi.strip", Fuel = "ship.fuel", Life = "ship.o2", Cargo = "ship.cargo", Flight = "ship.flight", CkOhl = "ship.ck.overheadl", CkOhr = "ship.ck.overheadr", CkThrust = "ship.ck.thrust", CkTelemetry = "ship.ck.telemetry", CkDock = "ship.ck.docking", CkReticle = "ship.ck.reticle", CkBoard = "ship.ck.board", CkScanner = "ship.ck.scanner", CkAll = "ship.ck.all", CkColumns = "ship.ck.columns";

    private static readonly (string Key, string Label, string Tip)[] Consoles =
    {
        // SHIP
        (Status, "SHIP - Status (simple)", "The ship at a glance: speed, mass, power, the drives' propellant, oxygen, jump drive charge when fitted, cargo, damage, dampeners and docking"),
        (Cargo, "SHIP - Cargo (simple)", "How full the cargo is and the most of what's aboard, by weight"),
        (Console, "SHIP - Ship console", "The ship console: tanks, systems on and damaged, RCS thrust and turning each way, the burn plan to stop, and the battery cells"),
        (ConsolePower, "SHIP - Ship console (power history)", "The ship console with the last two minutes of power load and what the ship can make in place of the burn plan"),
        (Hull, "SHIP - Hull console (orange)", "The orange hull console: Damage Control's picture of the ship recoloured, with its damage, reactor and drives marked; drives, power, antennas and drive controls on the left; power and thrust history, water, the cargo hold and the guns on the right"),
        // POWER
        (Power, "POWER - Power (simple)", "Batteries (charge, in, out, time left), reactors, solar and the load against what the ship can make"),
        (Reactor, "POWER - Reactor", "The reactor console: output, load and battery gauges, and the containment ring with fuel, battery and a lamp for each reactor"),
        (ReactorHolo, "POWER - Reactor hologram", "A spinning hologram of a reactor's sphere (after SDX2's military reactor): the core glows with the output and it fills with the fuel aboard, with output, load, battery and fuel time round it"),
        (PowerGrid, "POWER - Power distribution", "The orange power screen: the reactors' load and the batteries' charge as rings, the main bus and the batteries as relays, where the power goes (drives, RCS, life support, the rest), and the ship's picture with a marker on each power block"),
        (Master, "POWER - Master control (cyan)", "The cyan master control screen: the fusion reactor as a ring schematic (clamp modules lit green with its load, the injectors pulsing while it makes power), the reactor cycle's state (ONLINE, IDLE, HIGH LOAD, OVERLOAD, PENDING when it's off), live traces of the last minute of reactor output, bus load, battery flow and drive thrust, and the water and oxygen tanks"),
        (Master2, "POWER - Master control, detailed reactor (cyan)", "The master control screen with a detailed reactor drawing closer to the show: a glowing shell with a mesh band, injector housings top and bottom, a linked cage of clamps (green pads lit with its load) and a mirrored field of injector pods pulsing while it makes power"),
        // DRIVES
        (Fuel, "DRIVES - Fuel (simple)", "The drives' propellant (water on SDX2, hydrogen for hydrogen thrusters, power for ion and atmospheric ones): how full, how much, the burn at full thrust and how long it lasts, and the other water and hydrogen tanks"),
        (Drives, "DRIVES - Drive status (green)", "A panel for each main drive (SDX2 fusion drives, else the forward thrusters: thrust, force, burn or power draw, integrity, signature on SDX2), ring gauges, the batteries' charge and flow, and the drive core's thrust, drives lit and g"),
        (Reaction, "DRIVES - Reaction monitor", "A tall drive monitor: ladders for the reaction mass (water) and the batteries' charge, the reactor's output from blue to red, a blinking strip with the worst problem aboard, status lamps and a lamp per fusion drive"),
        (Feed, "DRIVES - Feed control (grey)", "The grey mass-feed slate with its red view above: Damage Control's picture of the ship in red with the drives marked, the burn and how long the water lasts at it, columns for water, oxygen, thrust and integrity, a flow tree from the tanks to each drive (its thrust) and to each water tank (its fill and stockpile), and lamps for lit drives, axis, damage and low water"),
        (FeedView, "DRIVES - Feed view (red)", "The red view from the feed slate on its own: Damage Control's picture of the ship in red with each drive boxed, white when lit and red when damaged"),
        // WEAPONS
        (Weapons, "WEAPONS - Weapon status", "The ship's guns (WeaponCore's PDCs, railguns and torpedo launchers, or vanilla turrets, guns, launchers and railguns): rounds and state for each, the guns tracking, the fire control, and a wireframe of the kinds aboard that turns into the railgun while one charges"),
        (Fire, "WEAPONS - Fire control", "The gold fire-control console: the hardpoints with their state, ammunition and heat gauges, the railguns' charge, ready lamps per kind, the torpedoes, the target's name, range and bearing, the target scope, and Damage Control's picture of the ship in gold with the guns marked"),
        (Railgun, "WEAPONS - Railgun", "A hologram of the railgun last charging: the coils and rails light up as it charges, with its round, power draw, heat, mount and target"),
        (Scope, "WEAPONS - Target scope", "The navy target scope on its own: two rings and a band that points at the locked target, the target as a dot where it lies from the nose, its name, range and bearing"),
        // NAV
        (Flight, "NAV - Flight (simple)", "Speed, gravity, thrust each way as acceleration, and how long and far to stop"),
        (Tunnel, "NAV - Approach tunnel", "Your flight path as frames flying past at your speed toward where you're heading, with speed, stopping distance and dampener, docking and gear lamps"),
        (Comms, "NAV - Comms", "The comms console: the ship's antennas, laser antennas and beacons on a patch bay with their range, the signals in range (distance and relation), the chat traffic, and a log of signals found and lost, links, docking and damage"),
        // AVIONICS
        (AviFlight, "AVIONICS - Flight", "Green cockpit flight panel: speed and gravity gauges round an attitude ball (level to the gravity, or the ecliptic in space), altitude and vertical speed, a heading strip, water and battery tubes, a compass with the contacts, reactor and bus load scales"),
        (AviDrives, "AVIONICS - Drives", "Green drives and power panel: a column per drive (thrust and integrity) with water and battery, a thrust ruler, the power table (reactor, batteries, solar, bus, water burn and endurance) and a five-minute power trace"),
        (AviSensors, "AVIONICS - Sensors", "Green sensors panel: a tilted radar plane with the contacts your antennas hear on stalks (friendly, neutral, hostile), an alert box with the nearest hostile's bearing, range and closing speed, the antennas, beacon and laser link, the locked target and a contact list"),
        (AviSystems, "AVIONICS - Systems", "Green systems panel: the power tree from the sources to the main bus to drives, RCS, life support and the rest, ship info (core, class, mass, blocks, damage, connector, gear), alerts, pressure and load dials, O2, water, ice, fuel, cargo and ammunition bars, and the event log"),
        (AviStrip, "AVIONICS - All four", "The four green avionics panels side by side, for a wide screen"),
        // COCKPIT
        (CkOhl, "COCKPIT - Overhead left", "The left overhead lamp bank: a key for each function aboard (lit on, dim off, red damaged), a toggle for each, the load and battery rings and level bars"),
        (CkOhr, "COCKPIT - Overhead right", "The right overhead bank: weapons, sensors and lights cautions, a lamp for each gun ready, the thrust each way as a keyboard, cargo, water and oxygen, speed"),
        (CkThrust, "COCKPIT - Thrust control", "Thruster control: the main drives and RCS groups as bars, the propellant and oxygen columns, the thrust wave and a column of figures for each thrust direction, pitch and yaw"),
        (CkTelemetry, "COCKPIT - Telemetry", "The candle chart of the power load (red while the batteries drain), the thrust history under it, and segment columns for water, oxygen, battery, cargo, hull, reactor and thrust"),
        (CkDock, "COCKPIT - Docking box", "The docking box: steer it onto the centre cross. It follows the locked target, else your drift; the stripes are your closing speed; it turns green with a connector in range"),
        (CkReticle, "COCKPIT - Reticle", "The reticle: rings that roll with the ship, a marker toward the target or your sideways motion, speed, function keys and dampener, gear and dock keys"),
        (CkBoard, "COCKPIT - Propulsion board (green)", "The green main propulsion controller: level ladders, sixteen system keys joined in pairs and the reactor, dampener, docking and fire control keys"),
        (CkScanner, "COCKPIT - Scanner station", "Active scanners: COM, FUS, SPL, RDL and LAN keys (cream while emitting), the half-life tables, sixteen system keys with how many are on, and four counters"),
        (CkColumns, "COCKPIT - Reserve columns", "Three tall columns for propellant, oxygen and battery (red when low), twelve system keys with how many are on, and a dial for the power load and thrust; for a tall screen"),
        (CkAll, "COCKPIT - Whole console", "The whole console from the cockpit, all eight screens in their places with the switch strips, for a tall screen"),
        // SERVICES
        (Life, "SERVICES - Life support (simple)", "Your suit (oxygen, energy, hydrogen), the seat, the rooms' air (vents), oxygen tanks and generators"),
        (Svc, "SERVICES - Services panel", "The long yellow-on-navy ship-services panel from the galley: lamps for vents and doors, fill squares, filling and draining arrows, module buttons, the services list, status dials, store cards, the ship's name and a list of the blocks that need attention"),
        (SvcAir, "SERVICES - Air and doors", "The air slider with the rooms and doors that need attention (leaking, thin air, off, open or moving), and how many are sealed and closed"),
        (SvcList, "SERVICES - List", "The services list in its bracket, the status pies, and what is filling or draining with its level"),
        (SvcTanks, "SERVICES - Tanks", "A card each for oxygen, water (or hydrogen), ice and battery with its history, a card for each tank that needs attention, and the totals under the ship's name"),
    };

    /// <summary>Every app: each console followed by its panels.</summary>
    public static readonly (string Key, string Label, string Tip)[] All = Panels.WithPanels(Consoles);

    public static bool Is(string key) => key != null && All.Any(a => a.Key.Equals(key, StringComparison.OrdinalIgnoreCase));

    // ------------------------------------------------------------------ reading the ship

    private sealed class Ship
    {
        public long Grid;
        public double ListsAt = -100, ReadAt = -100;
        public readonly List<MyCubeBlock> Blocks = new List<MyCubeBlock>();
        public string Name = "";
        // power (MW, MWh)
        public float BatStored, BatMax, BatIn, BatOut, ProdOut, ProdMax, ReactorOut, ReactorMax, SolarOut, SolarMax, OtherOut, OtherMax;
        public int Batteries, Reactors, Solars;
        // gas (L)
        public double Water, WaterCap, H2, H2Cap, O2, O2Cap, DriveRate;
        public int WaterTanks, H2Tanks, O2Tanks, Generators, GeneratorsOn, Vents, VentsSealed;
        public float VentMin = 1, VentAvg;
        // cargo (m³ shown as L, kg)
        public double CargoVol, CargoMax, AllVol, AllMax, CargoMass;
        public readonly List<(string Name, double Kg, double Amount)> Items = new List<(string, double, double)>();
        // damage
        public int Functional, Damaged, Broken;
        // flight (N along the seat's axes: +forward, -back, ...)
        public double ThrustFwd, ThrustBack, ThrustUp, ThrustDown, ThrustLeft, ThrustRight, ThrustStop;
        public int Connectors, ConnectorsLocked, Drives;
        /// <summary>Jump drives (vanilla; SDX2 has none) and their charge in MWh.</summary>
        public int Jumps, JumpsReady;
        public double JumpStored, JumpMax;
        /// <summary>The drive reader's view: the main drives and their propellant.</summary>
        public DriveStatus.Data D;
    }

    private static readonly Dictionary<long, Ship> ships = new Dictionary<long, Ship>();
    private static readonly Stopwatch clock = Stopwatch.StartNew();
    private static double Now => clock.Elapsed.TotalSeconds;
    private static readonly MyDefinitionId OxygenId = MyDefinitionId.Parse("MyObjectBuilder_GasProperties/Oxygen");
    private static readonly MyDefinitionId HydrogenId = MyDefinitionId.Parse("MyObjectBuilder_GasProperties/Hydrogen");

    private static Ship Read(MyCockpit seat)
    {
        var grid = seat.CubeGrid;
        if (!ships.TryGetValue(grid.EntityId, out var s))
        {
            if (ships.Count > 8) ships.Clear();
            ships[grid.EntityId] = s = new Ship { Grid = grid.EntityId };
        }
        double now = Now;
        if (now - s.ListsAt > 5)
        {
            s.ListsAt = now;
            s.Blocks.Clear();
            try
            {
                foreach (var g in MyCubeGridGroups.Static.Mechanical.GetGroup(grid)?.Nodes.Select(n => n.NodeData) ?? new[] { grid })
                    foreach (var b in g.GetFatBlocks()) s.Blocks.Add(b);
            }
            catch (Exception e) { Plugin.Log.Throttled("ship apps: block list failed: " + e.Message); }
            s.ReadAt = -100;
        }
        if (now - s.ReadAt > 1)
        {
            s.ReadAt = now;
            try { Sum(s, seat); } catch (Exception e) { Plugin.Log.Throttled("ship apps: reading the ship failed: " + e.Message); }
        }
        return s;
    }

    private static void Sum(Ship s, MyCockpit seat)
    {
        s.Name = seat.CubeGrid.DisplayName ?? "";
        s.BatStored = s.BatMax = s.BatIn = s.BatOut = s.ProdOut = s.ProdMax = s.ReactorOut = s.ReactorMax = s.SolarOut = s.SolarMax = s.OtherOut = s.OtherMax = 0;
        s.Batteries = s.Reactors = s.Solars = 0;
        s.Water = s.WaterCap = s.H2 = s.H2Cap = s.O2 = s.O2Cap = s.DriveRate = 0;
        s.WaterTanks = s.H2Tanks = s.O2Tanks = s.Generators = s.GeneratorsOn = s.Vents = s.VentsSealed = 0;
        s.VentMin = 1; s.VentAvg = 0;
        s.CargoVol = s.CargoMax = s.AllVol = s.AllMax = s.CargoMass = 0;
        s.Functional = s.Damaged = s.Broken = 0;
        s.ThrustFwd = s.ThrustBack = s.ThrustUp = s.ThrustDown = s.ThrustLeft = s.ThrustRight = s.ThrustStop = 0;
        s.Connectors = s.ConnectorsLocked = s.Drives = 0;
        var items = new Dictionary<MyDefinitionId, double>();
        var m = seat.WorldMatrix;
        var vel = seat.CubeGrid.Physics?.LinearVelocity ?? Vector3.Zero;
        Vector3D stopDir = vel.LengthSquared() > 0.01 ? -Vector3D.Normalize(vel) : Vector3D.Zero;
        float ventSum = 0;

        foreach (var b in s.Blocks)
        {
            if (b == null || b.Closed) continue;
            if (b is MyTerminalBlock tb)
            {
                s.Functional++;
                if (!b.IsFunctional) s.Broken++;
                else if (b.SlimBlock != null && b.SlimBlock.Integrity < b.SlimBlock.MaxIntegrity - 0.01f) s.Damaged++;
            }
            if (!b.IsFunctional) continue;
            switch (b)
            {
                case IMyBatteryBlock bat:
                    s.Batteries++;
                    s.BatStored += bat.CurrentStoredPower; s.BatMax += bat.MaxStoredPower;
                    s.BatIn += bat.CurrentInput; s.BatOut += bat.CurrentOutput;
                    s.ProdMax += bat.Enabled ? bat.MaxOutput : 0;
                    break;
                case Sandbox.ModAPI.Ingame.IMyJumpDrive jd:
                    s.Jumps++;
                    s.JumpStored += jd.CurrentStoredPower; s.JumpMax += jd.MaxStoredPower;
                    if (jd.Status == Sandbox.ModAPI.Ingame.MyJumpDriveStatus.Ready) s.JumpsReady++;
                    break;
                case IMyReactor r:
                    s.Reactors++;
                    s.ReactorOut += r.CurrentOutput; s.ReactorMax += r.Enabled ? r.MaxOutput : 0;
                    break;
                case IMySolarPanel sp:
                    s.Solars++;
                    s.SolarOut += sp.CurrentOutput; s.SolarMax += sp.MaxOutput;
                    break;
                case IMyPowerProducer pp:
                    s.OtherOut += pp.CurrentOutput; s.OtherMax += pp.Enabled ? pp.MaxOutput : 0;
                    break;
            }
            if (b is IMyGasTank tank)
            {
                double cap = tank.Capacity, fill = cap * tank.FilledRatio;
                switch (GasOf(b))
                {
                    case "Water": s.Water += fill; s.WaterCap += cap; s.WaterTanks++; break;
                    case "Hydrogen": s.H2 += fill; s.H2Cap += cap; s.H2Tanks++; break;
                    case "Oxygen": s.O2 += fill; s.O2Cap += cap; s.O2Tanks++; break;
                }
            }
            if (b is IMyGasGenerator gen) { s.Generators++; if (gen.Enabled && gen.IsWorking) s.GeneratorsOn++; }
            if (b is IMyAirVent vent)
            {
                s.Vents++;
                if (vent.CanPressurize) s.VentsSealed++;
                float o = vent.GetOxygenLevel();
                ventSum += o;
                s.VentMin = Math.Min(s.VentMin, o);
            }
            if (b is IMyShipConnector con) { s.Connectors++; if (con.Status == MyShipConnectorStatus.Connected) s.ConnectorsLocked++; }
            if (b is IMyThrust thr && thr.IsWorking)
            {
                double f = thr.MaxEffectiveThrust;
                // a thruster pushes the ship away from its flame (the block's forward is the flame's side)
                Vector3D push = thr.WorldMatrix.Backward;
                s.ThrustFwd += f * Math.Max(0, Vector3D.Dot(push, m.Forward));
                s.ThrustBack += f * Math.Max(0, Vector3D.Dot(push, m.Backward));
                s.ThrustUp += f * Math.Max(0, Vector3D.Dot(push, m.Up));
                s.ThrustDown += f * Math.Max(0, Vector3D.Dot(push, m.Down));
                s.ThrustLeft += f * Math.Max(0, Vector3D.Dot(push, m.Left));
                s.ThrustRight += f * Math.Max(0, Vector3D.Dot(push, m.Right));
                if (stopDir != Vector3D.Zero) s.ThrustStop += f * Math.Max(0, Vector3D.Dot(push, stopDir));
            }
            if (b.HasInventory)
            {
                bool cargo = b is IMyCargoContainer;
                for (int i = 0; i < b.InventoryCount; i++)
                {
                    if (!(b.GetInventory(i) is VRage.Game.Entity.MyInventoryBase ib) || !(ib is Sandbox.Game.MyInventory inv)) continue;
                    double vol = (double)inv.CurrentVolume, max = (double)inv.MaxVolume;
                    s.AllVol += vol; s.AllMax += max;
                    if (cargo) { s.CargoVol += vol; s.CargoMax += max; }
                    s.CargoMass += (double)inv.CurrentMass;
                    foreach (var it in inv.GetItems())
                    {
                        var id = it.Content.GetId();
                        items.TryGetValue(id, out double a);
                        items[id] = a + (double)it.Amount;
                    }
                }
            }
        }
        s.ProdOut = s.BatOut + s.ReactorOut + s.SolarOut + s.OtherOut;
        s.ProdMax += s.ReactorMax + s.SolarMax + s.OtherMax;
        s.VentAvg = s.Vents > 0 ? ventSum / s.Vents : 0;
        // the main drives and what they burn (SDX2's fusion drives, else the forward thrusters)
        s.D = DriveStatus.Read(seat.CubeGrid);
        s.Drives = s.D.DriveCount;
        s.DriveRate = s.D.BurnMax;

        s.Items.Clear();
        foreach (var kv in items)
        {
            string name = kv.Key.SubtypeName;
            double kg = kv.Value;
            try
            {
                var def = MyDefinitionManager.Static.GetPhysicalItemDefinition(kv.Key);
                if (def != null) { name = def.DisplayNameText ?? name; kg = kv.Value * def.Mass; }
            }
            catch { }
            if (kv.Key.TypeId == typeof(MyObjectBuilder_Ore) && !name.EndsWith("Ore") && name != "Ice" && name != "Stone" && name != "Scrap") name += " Ore";
            s.Items.Add((name, kg, kv.Value));
        }
        s.Items.Sort((a, b) => b.Kg.CompareTo(a.Kg));
    }


    /// <summary>The drives' propellant tanks: name, litres and capacity (electric drives: water, else hydrogen tanks).</summary>
    private static (string Name, double Amt, double Cap) PropTanks(Ship s)
    {
        string gas = s.D?.PropGas;
        if (gas == null) gas = s.WaterCap > 0 ? "Water" : "Hydrogen";
        if (gas == "Water") return ("Water", s.Water, s.WaterCap);
        if (gas == "Hydrogen") return ("Hydrogen", s.H2, s.H2Cap);
        return (gas, s.D?.WaterL ?? 0, s.D != null && s.D.Water > 0 ? s.D.WaterL / s.D.Water : 0);
    }

    /// <summary>The gas a tank holds: its definition's, else from its name (SDX2's water tanks are oxygen-tank blocks).</summary>
    internal static string GasOf(MyCubeBlock b)
    {
        string sub = b.BlockDefinition?.Id.SubtypeName ?? "";
        if (sub.IndexOf("Water", StringComparison.OrdinalIgnoreCase) >= 0) return "Water";
        if (b.BlockDefinition is MyGasTankDefinition gd) return gd.StoredGasId.SubtypeName;
        return "";
    }

    private static readonly Color Warn = new Color(255, 90, 60);
    internal static Color WarnColour => Warn;
}
