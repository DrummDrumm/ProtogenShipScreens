# Protogen Systems - Ship Screens

A Space Engineers client plugin (Pulsar) that adds ship consoles to every LCD's script list.

> **You don't need this if you use [Protogen Systems - Virtual Displays](https://github.com/DrummDrumm/ProtogenVirtualDisplays).** Virtual Displays already adds every one of these
> LCD scripts. With both enabled, Ship Screens does nothing.

Ship Screens is for players who want the screens on their LCDs without the virtual cockpit screens and camera feeds.

**Bugs, questions and feature requests:** join the [Protogen Systems Discord](https://discord.gg/7385kKGj8T), or open an
[issue on GitHub](https://github.com/DrummDrumm/ProtogenShipScreens/issues). For a bug, say what you were doing and what happened, and
add a screenshot or your game log if you can (check the log for personal details before posting it).

![Ship Screens scripts on the LCDs of a cockpit](docs/cockpit-lcds.jpg)

## Using it

On any LCD panel, cockpit screen or programmable block screen, set **Content: Script** and pick a *Protogen ...* script.
The screen shows the ship it is on (and anything joined to it by rotors and pistons).

| Group | Screens |
| --- | --- |
| SHIP | Ship console; Ship console (power history); Hull console (orange) |
| POWER | Reactor; Reactor hologram; Power distribution; Master control (cyan); Master control, detailed reactor (cyan) |
| DRIVES | Drive status (green); Reaction monitor; Feed control (grey); Feed view (red) |
| WEAPONS | Weapon status; Fire control; Railgun; Target scope |
| NAV | Approach tunnel; Comms |
| AVIONICS | Flight; Drives; Sensors; Systems; All four |
| COCKPIT | Overhead left; Overhead right; Thrust control; Telemetry; Docking box; Reticle; Propulsion board (green); Scanner station; Reserve columns; Whole console |
| SERVICES | Services panel; Air and doors; List; Tanks |

**Panel scripts:** most of the dense consoles also come split into single panels (*<console>: <panel>* in the list), each
filling a screen. Put several on neighbouring LCDs to rebuild a console at a size you can read.

Pulsar's **Config** button for the plugin opens its help, with a button for the Discord. There are no settings.

The screens only show things: nothing on them can be clicked, and nothing is switched, aimed or sent.

The screens are drawn after SDX2's ships but work on any server. On SDX2 they read the fusion drives, water tanks and
WeaponCore guns. Elsewhere the main drives are the forward thrusters, the propellant is whatever they burn, and the
weapon screens read the vanilla guns.

**Ship pictures:** the hull console, power distribution, fire control and feed screens draw the picture of your ship from
Protogen Systems Damage Control (on PluginHub). Without it they say there is no ship picture; the rest of
each screen works.

## What others see

Client-side only: the server needs nothing. The screens are drawn on your PC, for players who can use that screen; other
players, and players without the plugin, see them blank. Choosing a script on a real LCD reaches the server, as any LCD
script choice does. A player without the plugin who can use the screen (a faction mate, say) also switches it back to
no script for everyone when they come near it: the game does that with any script it doesn't know. Pick the script
again afterwards, or keep these scripts to screens only you can use.

The weapon, sensor and comms screens show what your game already knows about your ship's surroundings, including the
names, ranges and bearings of targets your guns track or lock and the signals your antennas hear. The comms screen also
shows your recent chat messages, including faction and private ones. A screen shows the readings of the whole ship it
is on to anyone who has the plugin and can use that LCD.

## With Virtual Displays

The script IDs are the same as Virtual Displays', so an LCD keeps its screen if you move from this plugin to Virtual
Displays or back. When Virtual Displays is loaded, Ship Screens adds nothing and writes one line to the game log saying
so. You can turn it off.

## Install

Ship Screens isn't on PluginHub yet, so build it yourself (you need the .NET 10 SDK and the game installed): download or
clone this repository and run `Deploy-LocalDev.ps1` with the game closed, then enable **Protogen Systems - Ship Screens** under Pulsar's local plugins
and restart the game. Add `-Edition Legacy` if you start the game with `Legacy.exe`.

## Building

`dotnet build ClientPlugin -c Release` builds both runtimes (Legacy net48 and Interim net10.0). The game is found
through Steam; set `Bin64` in a `Directory.Build.props.user` file if yours isn't.

`ClientPlugin\Screens` is copied from Virtual Displays, where the screens are developed. Don't edit it here: change the
screen in Virtual Displays, then run `Sync-FromVirtualDisplays.ps1` and build. The script looks for a Virtual Displays
clone beside this folder; `-Source` points it elsewhere.

## Disclaimer

Protogen Systems is an unofficial fan project. I made these plugins for my own personal use on the Sigma Draconis
Expanse 2 server; they are free, and anyone is welcome to use and enjoy them. The name is a nod to *The Expanse*.
This project is not affiliated with, endorsed by or sponsored by the creators or rights holders of *The Expanse*,
Keen Software House (Space Engineers), or the Sigma Draconis server. All trademarks belong to their respective owners.
