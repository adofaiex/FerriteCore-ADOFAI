using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace FerriteCore
{
    public static class PatchManager
    {
        private static Harmony? _harmony;

        private class PatchDef
        {
            public Type Type;
            public Func<bool> Condition;

            public PatchDef(Type type, Func<bool> condition)
            {
                Type = type;
                Condition = condition;
            }
        }

        private static readonly List<PatchDef> Definitions = new();
        private static bool _applied;

        static PatchManager()
        {
            RegisterPatches();
        }

        private static void RegisterPatches()
        {
            Definitions.Clear();

            var s = Main.Settings;
            Definitions.Add(new PatchDef(
                typeof(L0SafePatches.ScnGameAwakeGC),
                () => s.L0.enableEngineTune && s.L0.gcOnSceneSwitch));

            var l1 = () => s.L1.enableL1 && !Main.IsIridiumLoaded;
            Definitions.Add(new PatchDef(typeof(L1SoftPatches.PlanetRendererSleep), () => l1() && s.L1.sleepOffscreenRenderers));
            Definitions.Add(new PatchDef(typeof(L1SoftPatches.FloorRendererSleep), () => l1() && s.L1.sleepOffscreenRenderers));
            Definitions.Add(new PatchDef(typeof(L1SoftPatches.DecorationRendererSleep), () => l1() && s.L1.sleepOffscreenRenderers));
            Definitions.Add(new PatchDef(typeof(L1SoftPatches.ScnGameDestroyGC), () => s.L1.enableL1));
        }

        public static void SetHarmony(Harmony harmony)
        {
            _harmony = harmony;
        }

        public static void ApplyAll()
        {
            if (_harmony == null || _applied) return;
            ApplyActive();
            _applied = true;
        }

        public static void ReapplyAll()
        {
            if (_harmony == null) return;
            _harmony.UnpatchAll(_harmony.Id);
            _applied = false;
            ApplyActive();
            _applied = true;
        }

        public static void RemoveAll()
        {
            if (_harmony == null || !_applied) return;
            _harmony.UnpatchAll(_harmony.Id);
            _applied = false;
        }

        private static void ApplyActive()
        {
            foreach (var def in Definitions)
            {
                if (!def.Condition()) continue;
                _harmony!.CreateClassProcessor(def.Type).Patch();
            }
        }
    }
}
