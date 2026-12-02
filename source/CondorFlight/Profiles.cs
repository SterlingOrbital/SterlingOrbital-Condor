// Vehicle profiles for the mission autopilot. Everything that differs between the Sterling Orbital launchers lives
// here: which parts are which, engine sets, engine and body numbers, mission design numbers, the panel title and the
// pad save. Autopilot.P is the profile of the current / selected mission.
//   Sparrow: the values the autopilot had hard-coded before profiles (flights 1-6) - Sparrow flies exactly as before.
//   Condor (mod SterlingCondor): 7 separate Talon parts on the aft module, 2 Aerie Vac parts on the second stage,
//                                forward-module decoupler + pushers, always-out steering fins, 6-leg aft module.
using Brutal.Numerics;
using KSA;

namespace CondorFlight
{
    internal sealed class VehicleProfile
    {
        public string Name = "", PanelTitle = "", SaveName = "";
        // parts
        public string BoosterKey = "";            // marks the booster (octaweb / aft module); also its engine bells' reference
        public string S1Tank = "", SepPart = "", S2Tank = "", UpperEngine = "", Fairing = "";
        public string? FinDeployAnim;             // grid fins deploy at staging (null: fins are always out)
        public string LegAnim = "";
        public HashSet<string> BoosterParts = new();
        // engines (booster engine numbers are per engine; MeasureThrust replaces them with what KSA reports at liftoff)
        public int EnginesAll = 9, EnginesBoostback = 3, EnginesEntry = 3, EnginesLandStart = 1, EnginesLandFinal = 1;
        public double EngineSlN = 845e3, Ve = 2950;
        public bool MeasureThrust;
        public double UpperIsp = 348, UpperThrustFallbackN = 981e3;
        public Func<Vehicle, int, bool> SetEngines = (v, n) => false;
        // body
        public double CdA = 10.5;                  // m^2: mass / CdA = fallback ballistic coefficient
        public double BellsBelowKey = 1.35;        // engine bells below the booster key part's origin (m)
        public double LegClearance = 4.1;          // bells -> deployed leg pads (m)
        public double LegDeployDelay = 1.5;        // s after landing-burn ignition
        public double LegDeployBelow = 600;        // ...or by this height of the pads above the ground
        public double LandSwitchSpeed = 0;         // landing burn: drop from EnginesLandStart to EnginesLandFinal by this sink speed (max)
        public double LandFinalPhaseM = 150;       // ...the final set flies roughly this last stretch (switch speed adapts to the mass)
        public bool LandThrustSteerOnly;           // landing burn: always steer on thrust (no reversed aero sign above ~4 kPa)
        // drone ship entry burn: 0 = old "cut when the impact is on the ship"; > 0 = always slow to this speed (m/s) and
        // steer the impact onto the ship by leaning the burn (toward horizontal retro = shorter, toward up = longer)
        public double EntryTargetSpeed = 0;
        public double EntryLeanDegPerKm = 6, EntryMaxLeanDeg = 30;
        public double BurnCarrySec = 3.6;          // aero phase below 5 km: aim past the target by sideways speed x this
                                                   // (Sparrow: the landing burn stalls short); negative = aim short
        public double MinThrottle = 0;            // engines' lowest throttle while lit (KSA MinimumThrottle); below it: off
        // aerodynamic descent
        public double AeroMaxTiltDeg = 15;         // most body tilt the aero steering asks for
        public double AeroGainHigh = 40, AeroGainLow = 12;   // metres of predicted miss per degree of tilt (high / low air)
        public bool AeroGainBlend;                 // blend high -> low between 15 and 5 km (Sparrow: step at 10 km)
        public double AeroTiltTau = 0;             // s, low-pass on the wanted attitude (0 = off)
        public char StrakeLiftAxis = ' ';          // body axis the strakes' lift acts along ('Z': strakes along +-Y); ' ' = none
        public bool AlignShipAtMeco;               // drone ship: at MECO move the ship sideways onto the predicted impact
        // mission design defaults (copied into the mission config when this profile is selected)
        public float SepAltKm = 85f, ShipKm = 480f, ShipKmMin = 250f, ShipKmMax = 700f, OvershootKm = 1.5f, AsdsOvershootKm = 3f;
        public string UpperEngineName = "Anvil Vac";
        // onboard cameras (CameraRig.cs), metres in the vehicle's assembly frame: { dx, radius, target dx, target radius }
        //   BoosterDown: relative to the separation part's origin, on the side of the first stage looking down
        //   InterstageUp: relative to the separation part's origin, inside it looking up at the second stage
        //   S2Aft: relative to the upper engine part's origin, beside the second stage's aft end looking back
        public double[] CamBoosterDown = { -2.0, 2.6, -100, 8.6 };
        public double[] CamInterstageUp = { 1.0, 1.1, 60, -1.5 };
        public double[] CamS2Aft = { 1.2, 2.3, -5.0, -0.4 };

        public double EngineAccel(double mass, int engines) => engines * EngineSlN / Math.Max(mass, 1000);
        public bool IsBooster(Vehicle v) => Autopilot.HasPart(v, BoosterKey);
        public bool IsUpper(Vehicle v) => Autopilot.HasPart(v, UpperEngine) && !Autopilot.HasPart(v, BoosterKey);
        /// this profile's panel shows for this vehicle (whole stack, booster alone, or upper stage alone)
        public bool Owns(Vehicle v) => Autopilot.HasPart(v, BoosterKey) || Autopilot.HasPart(v, S2Tank);
    }

    internal static class Profiles
    {
        // Condor numbers: Talon ~2.45 MN at sea level (refined from KSA's own numbers at liftoff), 7 m body
        // (+ 8.5 m aft skirt), bells at aft X -6.07, leg pads at -7.05 (aft_kin.py, legs extend 2.7 m) -> 0.98 m below the bells.
        // Legs take 8 s to deploy, so they go out at landing-burn ignition (or by 1.5 km).
        public static readonly VehicleProfile Condor = new()
        {
            Name = "Condor", PanelTitle = "Condor Mission Control", SaveName = "Condor_Pad",
            BoosterKey = "CondorAftSectionPart", S1Tank = "CondorS1TankPart", SepPart = "CondorForwardModulePart",
            S2Tank = "CondorS2Part", UpperEngine = "AerieVacPart", Fairing = "CondorFairingHalfPart",
            FinDeployAnim = null, LegAnim = "CondorAft_LegAnimation",
            BoosterParts = new() { "CondorAftSectionPart", "CondorS1TankPart", "CondorS1TankPartPlain", "CondorForwardModulePart", "CondorFinPart", "CondorStrakePart", "TalonEnginePart" },
            EnginesAll = 7, EnginesBoostback = 3, EnginesEntry = 3, EnginesLandStart = 3, EnginesLandFinal = 1,
            EngineSlN = 2450e3, Ve = 3000, MeasureThrust = true,
            UpperIsp = 440, UpperThrustFallbackN = 1420e3,
            SetEngines = TalonSet,
            CdA = 45, BellsBelowKey = 6.07, LegClearance = 0.98, LegDeployDelay = 0, LegDeployBelow = 1500,
            LandSwitchSpeed = 60, LandFinalPhaseM = 150, LandThrustSteerOnly = true,
            // the booster flies its descent on the strakes (user, 2026-11-29: strakes at KSA 0 / 180 deg, i.e. along
            // body +-Y, so their lift acts along body Z): roll them into the correction plane, allow more tilt
            AeroMaxTiltDeg = 20, StrakeLiftAxis = 'Z',
            // flight 3: with strake lift the Sparrow's 40 -> 12 m/deg step at 10 km made it overshoot back and forth
            // (miss -448 / +25 / -350 m, tilt 0 <-> 14 deg) from 9.8 km down to ~3 km: gentler, blended, smoothed
            // 2026-12-01/02 (4 drone ship flights): every one left the aero phase 30-75 m long; below ~9 km 35 m/deg asked
            // for 1-2 deg, which gave ~0 m/s2 side force (12-20 km at 8-12 deg gave 5-14 m/s2). 20 m/deg at low air.
            AeroGainHigh = 90, AeroGainLow = 20, AeroGainBlend = true, AeroTiltTau = 1.5,
            AlignShipAtMeco = true,
            // 2026-12-02 tests: the "on target" cut left the booster at 1440 m/s (q 122 kPa, landed 219 m off) and, at
            // 700 km, after 2 s at 2350 m/s (broke up in the air). Always slow to 1000 m/s; aim MECO a bit further past
            // the ship (best flight so far: MECO +10 km, 0.7 m off) and steer the impact with the burn's lean.
            EntryTargetSpeed = 1000, EntryLeanDegPerKm = 10,
            // Talon MinimumThrottle 0.40 (TalonEngineAssets.xml): "throttle 0" with the engine lit is still 40 %, which
            // on a near-empty booster is more than its weight - it lifted off the deck again (2026-12-02 900 km tests)
            MinThrottle = 0.40,
            // 2026-12-02 480 km runs: aimed 146-250 m past the ship (Sparrow's +3.6 s carry), lit ~40 m/s sideways and the
            // burn carried another ~100 m long (peak 186-200 m, landed 96-112 m long). The Condor's burn carries LONG by
            // about 2.4 s x sideways speed, so aim that much short.
            BurnCarrySec = -2.4,
            SepAltKm = 85f, ShipKm = 600f, ShipKmMin = 300f, ShipKmMax = 900f, OvershootKm = 2f, AsdsOvershootKm = 6f,
            UpperEngineName = "Aerie Vac",
            // outside the 7 m hull (tank r 3.5, S2 skirt r 3.4): the Sparrow numbers put the cameras inside the Condor
            CamBoosterDown = new[] { -2.0, 4.4, -100, 10.5 },
            CamInterstageUp = new[] { 1.0, 2.6, 60, -1.0 },
            CamS2Aft = new[] { 0.3, 4.1, -6.0, 0.6 },
        };

        public static readonly VehicleProfile[] All = { Condor };

        public static VehicleProfile? For(Vehicle? v)
        {
            if (v == null) return null;
            foreach (var p in All) if (p.Owns(v)) return p;
            return null;
        }

        /// Condor engine set from the Talon parts' positions on the aft module: 1 = the centre engine, 3 = centre + the
        /// opposite outer pair closest to the vehicle's +Y axis, 7 = all. Each Talon is its own part and controller.
        static bool TalonSet(Vehicle v, int n)
        {
            Part? aft = null;
            var talons = new List<Part>();
            foreach (var p in v.Parts.Parts)
            {
                if (p.IsSubPart) continue;
                var id = p.Template?.Id;
                if (id == Condor.BoosterKey) aft = p;
                else if (id == "TalonEnginePart") talons.Add(p);
            }
            if (aft == null || talons.Count == 0) return false;
            var a0 = aft.PositionVehicleAsmb;
            // radial offset of each engine from the aft module's axis (the vehicle axis is assembly X)
            var info = talons.Select(t =>
            {
                var d = V.Sub(t.PositionVehicleAsmb, a0);
                return (Part: t, R: Math.Sqrt(d.Y * d.Y + d.Z * d.Z), Ang: Math.Atan2(d.Z, d.Y));
            }).OrderBy(e => e.R).ToList();
            var want = new HashSet<Part>();
            var centre = info[0];
            if (n <= 0) { }                                          // all off (after touchdown)
            else if (n >= info.Count) foreach (var e in info) want.Add(e.Part);
            else
            {
                want.Add(centre.Part);
                if (n >= 3 && info.Count >= 3)
                {
                    var ring = info.Skip(1).ToList();
                    var first = ring.OrderBy(e => Math.Abs(Math.IEEERemainder(e.Ang - Math.PI / 2, 2 * Math.PI))).First();
                    var opp = ring.Where(e => e.Part != first.Part)
                                  .OrderBy(e => Math.Abs(Math.Abs(Math.IEEERemainder(e.Ang - first.Ang, 2 * Math.PI)) - Math.PI)).First();
                    want.Add(first.Part); want.Add(opp.Part);
                }
            }
            foreach (var e in info)
            {
                var ctrls = e.Part.Modules.Get<EngineController>();
                bool on = want.Contains(e.Part);
                for (int i = 0; i < ctrls.Length; i++) if (ctrls[i].IsActive != on) ctrls[i].SetIsActive(v, on);
            }
            return true;
        }
    }
}
