using HarmonyLib;
using UnityEngine;

namespace FerriteCore
{
    public static class L1SoftPatches
    {
        [HarmonyPatch(typeof(scrPlanet), "Update")]
        public static class PlanetRendererSleep
        {
            public static void Postfix(scrPlanet __instance)
            {
                if (!ShouldSleep()) return;
                if (__instance == null) return;
                HandleSleep(__instance.gameObject, __instance.transform.position);
            }
        }

        [HarmonyPatch(typeof(scrFloor), "Update")]
        public static class FloorRendererSleep
        {
            public static void Postfix(scrFloor __instance)
            {
                if (!ShouldSleep()) return;
                if (__instance == null) return;
                HandleSleep(__instance.gameObject, __instance.transform.position);
            }
        }

        [HarmonyPatch(typeof(scrDecoration), "Update")]
        public static class DecorationRendererSleep
        {
            public static void Postfix(scrDecoration __instance)
            {
                if (!ShouldSleep()) return;
                if (__instance == null) return;
                HandleSleep(__instance.gameObject, __instance.transform.position);
            }
        }

        [HarmonyPatch(typeof(scnGame), "OnDestroy")]
        public static class ScnGameDestroyGC
        {
            public static void Postfix()
            {
                if (!Main.Settings.L1.enableL1) return;
                L0SafePatches.TriggerSceneGC();
            }
        }

        private static bool ShouldSleep()
        {
            if (!Main.Settings.L1.enableL1) return false;
            if (!Main.Settings.L1.sleepOffscreenRenderers) return false;
            if (Main.IsIridiumLoaded) return false;
            return true;
        }

        private static void HandleSleep(GameObject go, Vector3 pos)
        {
            var cam = Camera.main;
            if (cam == null || go == null) return;

            var dist = (pos - cam.transform.position).sqrMagnitude;
            var threshold = Main.Settings.L1.sleepDistance;
            var shouldShow = dist < threshold * threshold;

            var renderer = go.GetComponent<Renderer>();
            if (renderer != null && renderer.enabled != shouldShow)
                renderer.enabled = shouldShow;
        }
    }
}
