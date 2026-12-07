# In-game tests

Run on 2026-11-29 on Pulsar Interim (Legacy is only compile-checked). The game logs show:

- Ship Screens alone: it started in the world, Damage Control handed it the ship pictures, and it logged no errors.
- With Virtual Displays on too: it logged "Virtual Displays is loaded" and did nothing else, while Virtual Displays
  started its screens and got Damage Control's pictures.

Two later runs on 2026-11-29, after unused code was removed from two screen files: with Virtual Displays on, Ship
Screens stood aside again; with it off, Ship Screens ran alone, Damage Control handed it the ship pictures, and the
log has no errors from it.

On 2026-12-06, at `51c0b36` (hub review fixes: caches emptied on unload), with Virtual Displays off: a world loaded,
left and loaded again, and the screens still drew after the reload (checked by eye). Damage Control handed over the
pictures both times. On the reload the ship-picture announce logged a NullReferenceException from a listener on the
channel; Virtual Displays logs the same on a reload, and Damage Control still connected straight after.

The logs don't show how the screens looked, so the steps below aren't ticked off one by one.

Start with Virtual Displays **off** in Pulsar (tests 1-5), then turn it on (test 6).

1. **Scripts listed:** on an LCD panel set Content: Script. The *Protogen ...* screens and panel scripts are in the list.
2. **Screens draw:** try one from each group (SHIP, POWER, DRIVES, WEAPONS, NAV, AVIONICS, COCKPIT, SERVICES) and one
   panel script. Each shows your ship's readings. No "Ship Screens" errors in the newest `SpaceEngineers_*.log`.
3. **World reload:** leave to the menu and load the world again. The LCDs still draw and the scripts are still listed.
4. **Ship picture:** with Damage Control on, *Protogen SHIP - Hull console (orange)* shows the ship's picture. With it off,
   the screen says there is no ship picture.
5. **Kept from Virtual Displays:** an LCD that showed a Protogen script under Virtual Displays shows the same one here.
6. **Stands aside:** enable Virtual Displays too and restart. The screens still draw (from Virtual Displays), its virtual
   screens and Damage Control's pictures work, and the log has "Ship Screens: Virtual Displays is loaded".
