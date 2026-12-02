# Sterling Orbital: Condor (v1.0.0)

![Condor above the clouds](condor_hero.jpg)

**[Download the latest release](https://github.com/SterlingOrbital/SterlingOrbital-Condor/releases/latest)** (`SterlingCondor_v1.0.0.zip`)

A heavy reusable two-stage rocket for Kitten Space Agency, with its own engines, a drone ship, and flight software
that flies the whole mission: ascent, staging, and a propulsive landing of the first stage either back at the launch
site (RTLS) or on the drone ship.

## What's included

One mod folder, `SterlingCondor`, with everything in it:

- **Parts:** aft module with 6 deploying landing legs, first stage (methalox, ~1,000 t propellant), 2 strakes for
  lift on descent (the first stage also comes in a plain white variant: switch with < > or V in the editor), forward module with attitude thrusters and stage pushers, 4 all-moving forward fins, second stage
  (hydrolox, attitude thrusters), payload adapter and 7 m fairing halves.
- **Engines:** the Talon (methane + LOX, sea level, 7 on the first stage) and the Aerie Vac (hydrogen + LOX, vacuum,
  2 on the second stage).
- **Drone ship:** the autonomous drone ship "There and Back Again", which spawns at sea for drone ship landings.
- **Flight software (code):** Condor Mission Control panel, launch webcast with automatic camera direction, booster
  guidance and landing, forward fin steering, strake descent, stage-separation pushers, landing leg suspension and
  engine sets (7 / 3 / 1).

![What's included](condor_whats_included.jpg)

![Exploded view](condor_exploded.jpg)

## Requirements

- Kitten Space Agency, build 2026.11.25.5949 or newer.
- The StarMap mod loader (the flight software is a StarMap mod).

Condor runs on its own. It also runs side by side with
[Sterling Orbital: Sparrow Launch System](https://github.com/SterlingOrbital/SterlingOrbital-SparrowLaunchSystem):
both share the **Sterling Orbital** menu.

## Install

- **Borea:** install "Sterling Orbital: Condor" from the Borea launcher.
- **Manual:** copy the `SterlingCondor` folder into `Documents\My Games\Kitten Space Agency\mods\`, enable it in
  that folder's `manifest.toml`, and start the game through StarMap.

## Flying a mission

1. Build the Condor in the editor, bottom to top: aft module with the 7 Talon engines, first stage with the 2 strakes,
   forward module with the 4 forward fins, second stage with the 2 Aerie Vac engines, payload adapter, your payload,
   fairing halves.
2. Put it on the pad at **KSC (LC-39A)**. Automated flights are KSC-only in this version; other launch sites show a
   notice instead of the LAUNCH button.
3. Open the mission panel from the **Sterling Orbital** menu in the top menu bar (**Condor Mission Control**, or
   **Ctrl+Shift+G**). Pick **RTLS** or **DRONESHIP**, set the orbit and inclination (and for the drone ship, its
   distance downrange, 300-900 km) by dragging or scrolling the dials, then press **LAUNCH**.
4. Watch it fly. **ABORT** stops the autopilot. F2 or Ctrl+Shift+W leaves the webcast view.
5. When the booster has landed and the upper stage is in orbit, the panel shows **MISSION COMPLETE**. Press
   **RECOVER VEHICLE** to recover the booster (and the drone ship); the panel closes and is ready for the next flight.
   The upper stage stays in orbit.

## Webcast cameras

During a mission the webcast directs its own cameras and cuts between shots on mission events: pad and tracking
cameras for liftoff, a chase view of the ascent, onboard views at stage separation, a second-stage view, split
screen for the booster and second stage, a long-lens tracking camera that catches the landing burn, and a drone
that circles the drone ship or landing zone for the touchdown.

- **Sterling Orbital** menu > **Webcast Cameras** (Ctrl+Shift+C) turns the camera direction on or off.
- **Sterling Orbital** menu > **Webcast Lens Effects** (Ctrl+Shift+E) turns the lens flare and camera effects on or
  off. The lens effects need the game's CMAA2 anti-aliasing turned off.

## Known limitations

- **The guidance system is not perfect, but excitement is guaranteed.**
- Automated flights only from KSC for now.

## License

- Code (`CondorFlight.dll` and its source): MIT
- Parts, models, textures, liveries: CC BY 4.0
- Bai Jamjuree font: SIL Open Font License 1.1

SPDX: `MIT AND CC-BY-4.0`. Full text in `LICENSE`.

Source code: the [`source/CondorFlight`](source/CondorFlight) folder of this repository. Build notes are in its README.

## Credits

The Condor parts, the Talon and Aerie Vac engines, the drone ship, the liveries, the Sterling Orbital branding and
all code are original work.

Bai Jamjuree by Cadson Demak, SIL Open Font License 1.1 (see `Fonts/OFL.txt`).

Earth imagery in the promo pictures: NASA Blue Marble (public domain).
