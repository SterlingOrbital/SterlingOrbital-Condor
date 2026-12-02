// CondorPushers - stage-separation pushers on the Condor forward module (mod SterlingCondor, CondorForwardModulePart).
//
// The forward module carries 12 pusher rods (subparts CondorFM_Pusher1..12) and a KeyframeAnimationModule
// "CondorFM_Pushers" whose clip strokes them out. KSA has nothing that ties an animation to a decoupler, so:
//   * VehicleUpdateState.UpdateActiveChutes (once per vehicle update): watch each forward module's top connector
//     (CondorFM_Top). While it is connected remember the part on the other side (the second stage); the moment it
//     lets go, start the stroke (TimeGoal = clip duration) and, for the stroke time, register an equal and opposite
//     push: the second stage away along the module axis, the booster back - while the pads are still within reach.
//   * PhysicsStates.ComputeDerivatives (every physics sub-step): add the registered push to the matching vehicle.
// The stock decoupler kick (Decoupler Force) still fires as well; the pushers add a firm, visible shove on top.
using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using Brutal.Numerics;
using HarmonyLib;
using KSA;

namespace CondorFlight
{
    internal static class Pushers
    {
        public const string PartId = "CondorForwardModulePart";
        public const string ConnectorId = "CondorFM_Top";
        public const string ModuleId = "CondorFM_Pushers";
        public const double Force = 150_000.0;       // N, total of the 12 rods while in contact
        public const double Stroke = 0.90;           // m, rod travel (gen_fm_anim.py)
        public const double PushSeconds = 1.2;       // s, longest the rods can keep pushing

        internal sealed class State
        {
            public bool WasConnected;
            public Part? Other;                // second-stage part that sat on the top connector
            public double Offset0;             // other part origin above the connector while stacked, m
            public double SepTime = double.NaN;
            public Vehicle? OtherVehicle;
        }

        internal readonly struct Push
        {
            public readonly double3 Point, Force;   // body frame (vehicle assembly axes, origin at the CoM)
            public readonly long Stamp;
            public Push(double3 p, double3 f, long s) { Point = p; Force = f; Stamp = s; }
        }

        // keyed by the part's id (stable when KSA splits the vehicle at staging), part object as fallback
        public static readonly ConcurrentDictionary<string, State> ById = new();
        public static readonly ConditionalWeakTable<Part, State> States = new();
        public static State For(Part p) => string.IsNullOrEmpty(p.Id) ? States.GetOrCreateValue(p) : ById.GetOrAdd(p.Id, _ => new State());
        public static readonly ConcurrentDictionary<PartTree, Push> Active = new();
    }

    [HarmonyPatch(typeof(VehicleUpdateState), nameof(VehicleUpdateState.UpdateActiveChutes))]
    internal static class WatchCondorSeparation
    {
        [HarmonyPostfix]
        static void Postfix(VehicleUpdateState __instance)
        {
            try { Update(__instance); }
            catch (Exception e) { Log.ErrorOnce("pushers", e.ToString()); }
        }

        static void Update(VehicleUpdateState vus)
        {
            var vehicle = vus.ReadOnlyVehicle;
            if (vehicle == null) return;
            var parts = vehicle.Parts.Parts;
            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                if (part.IsSubPart || part.Template?.Id != Pushers.PartId) continue;
                Part.Connector? top = null;
                foreach (var c in part.Connectors) if (c.Id != null && c.Id.Contains(Pushers.ConnectorId, StringComparison.Ordinal)) { top = c; break; }
                if (top == null) continue;
                var st = Pushers.For(part);
                var M = part.MatrixAsmb2VehicleAsmb;
                var topAsmb = Double3Ex.Transform(top.PositionParentAsmb, M);
                var axisAsmb = V.Norm(V.Sub(Double3Ex.Transform(V.Add(top.PositionParentAsmb, new double3(1, 0, 0)), M), topAsmb));
                double now = Universe.GetElapsedTime().Seconds();

                if (top.Connection != null)
                {
                    var other = top.Connection.OtherPart(part);
                    st.WasConnected = true; st.SepTime = double.NaN; st.OtherVehicle = null;
                    if (other != null)
                    {
                        st.Other = other;
                        st.Offset0 = V.Dot(V.Sub(Double3Ex.Transform(new double3(0, 0, 0), other.MatrixAsmb2VehicleAsmb), topAsmb), axisAsmb);
                    }
                    continue;
                }
                if (st.WasConnected)
                {
                    // just separated: stroke out and start pushing
                    st.WasConnected = false; st.SepTime = now;
                    var mods = vehicle.Parts.Modules.Get<KeyframeAnimationModule>();
                    for (int j = 0; j < mods.Length; j++)
                        if (mods[j].TemplateId == Pushers.ModuleId && mods[j].Parent == part) mods[j].TimeGoal = mods[j].Shared.Duration;
                    Log.Info($"Condor separation on '{vehicle.Id}': pushers out");
                }
                if (double.IsNaN(st.SepTime) || st.Other == null) continue;
                if (now - st.SepTime > Pushers.PushSeconds) { st.SepTime = double.NaN; continue; }

                // the second stage's vehicle (found once)
                st.OtherVehicle ??= FindVehicle(st.Other);
                var ov = st.OtherVehicle;
                if (ov == null || ReferenceEquals(ov, vehicle)) continue;

                // gap between the pads' start line and the second stage, along the module axis (CCI)
                var com = vus.GetReadOnlyProps().CenterOfMassAsmb;
                var b2c = vehicle.GetBody2Cci();
                var topCci = V.Add(vehicle.GetPositionCci(), Double3Ex.Transform(V.Sub(topAsmb, new double3(com.X, com.Y, com.Z)), b2c));
                var axisCci = V.Norm(Double3Ex.Transform(axisAsmb, b2c));
                var oc = ov.FlightComputer.CenterOfMassAsmb;
                var oAsmb = Double3Ex.Transform(new double3(0, 0, 0), st.Other.MatrixAsmb2VehicleAsmb);
                var ob2c = ov.GetBody2Cci();
                var oCci = V.Add(ov.GetPositionCci(), Double3Ex.Transform(V.Sub(oAsmb, new double3(oc.X, oc.Y, oc.Z)), ob2c));
                double gap = V.Dot(V.Sub(oCci, topCci), axisCci) - st.Offset0;
                if (gap > Pushers.Stroke) { st.SepTime = double.NaN; continue; }   // pads out of reach: done

                long stamp = Environment.TickCount64;
                // booster: pushed back along -axis at the flange
                Pushers.Active[vehicle.Parts] = new Pushers.Push(V.Sub(topAsmb, new double3(com.X, com.Y, com.Z)),
                    V.Mul(axisAsmb, -Pushers.Force), stamp);
                // second stage: pushed away along +axis at its separation plane (axis in its own body frame)
                var axisOther = Double3Ex.Transform(axisCci, QuaternionEx.Inverse(ob2c));
                Pushers.Active[ov.Parts] = new Pushers.Push(V.Sub(oAsmb, new double3(oc.X, oc.Y, oc.Z)),
                    V.Mul(axisOther, Pushers.Force), stamp);
            }
        }

        static Vehicle? FindVehicle(Part p)
        {
            var tree = p.FullPart?.Tree;
            if (tree == null || Universe.CurrentSystem == null) return null;
            foreach (var a in Universe.CurrentSystem.All.AsSpan())
                if (a is Vehicle v && ReferenceEquals(v.Parts, tree)) return v;
            return null;
        }
    }

    [HarmonyPatch]
    internal static class ApplyCondorPush
    {
        static MethodBase TargetMethod() =>
            typeof(PhysicsStates).GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == nameof(PhysicsStates.ComputeDerivatives) && m.GetParameters().Length == 11);

        [HarmonyPostfix]
        static void Postfix(ref BubbleOrigin origin, ref KinematicStates kinematic, ref VehicleProperties props,
                            ref PhysicsEnvironment environment, double dt, PartTree? parts, ref Disturbances __result)
        {
            try
            {
                if (parts == null || Pushers.Active.IsEmpty) return;
                if (!Pushers.Active.TryGetValue(parts, out var push)) return;
                if (Environment.TickCount64 - push.Stamp > 250) { Pushers.Active.TryRemove(parts, out _); return; }
                __result.AddForceBody(push.Point, push.Force);
            }
            catch (Exception e) { Log.ErrorOnce("push-apply", e.ToString()); }
        }
    }
}
