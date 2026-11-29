# In-game tests

None of these have been run yet. Nothing here has been seen in game: the plugin has only been compiled.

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
