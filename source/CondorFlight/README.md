# CondorFlight (StarMap code mod, part of Sterling Orbital: Condor)

`CondorFlight.dll` is the code half of the SterlingCondor mod for Kitten Space Agency: the Condor mission autopilot
(RTLS and drone ship landings), forward fin steering (`FinAero.cs`), stage-separation pushers (`CondorPushers.cs`),
aft-module landing leg suspension (`LandingLegs.cs`), the autonomous drone ship "There and Back Again"
(`DroneShip.cs`), the Condor Mission Control panel and webcast overlay, and the webcast camera director and lens
effects (`CameraRig.cs`, `Director.cs`, `LensFx.cs`, `Shaders/sterling_fx.glsl`).
It loads through the StarMap mod loader (`[StarMap] EntryAssembly = "CondorFlight"` in `mod.toml`).

CondorFlight is a fork of SterlingFlight (the Sparrow Launch System's code), cut down to the Condor. It only acts on
Condor parts and its own drone ship, so it runs side by side with the Sparrow mod. Vehicle numbers live in
`Profiles.cs`; `SterlingShared.cs` is shared with SterlingFlight (the common Sterling Orbital menu).

## Build

Needs the .NET 10 SDK, a Kitten Space Agency install and StarMap.

```
dotnet build -c Release
```

The project compiles against the game's and StarMap's assemblies; nothing from them is copied into the mod.
Paths are MSBuild properties with Windows defaults (see `CondorFlight.csproj`); override them when yours differ:

```
dotnet build -c Release -p:GameDir="D:\Games\Kitten Space Agency" -p:StarMapDir="D:\StarMap"
```

| Property | Default | Meaning |
|---|---|---|
| `GameDir` | `C:\Program Files\Ahwoo\Games\Kitten Space Agency` | folder holding `KSA.dll` |
| `StarMapDir` | `%USERPROFILE%\Documents\KSA_StarMap` | folder holding `StarMap.API.dll` and `0Harmony.dll` |
| `ModOut` | `%USERPROFILE%\Documents\My Games\Kitten Space Agency\mods\SterlingCondor` | where the DLL is copied after the build |
| `DeployMod` | `true` | `false` skips the copy |

Close the game before building: it locks the DLL. The parts, models and textures are not in this folder; take them
from the release zip.

At run time the mod finds its own folder through the game's mod library (`ModPaths`), so it works wherever a mod
manager installs it. Log: `CondorFlight.log` in the mod folder.
