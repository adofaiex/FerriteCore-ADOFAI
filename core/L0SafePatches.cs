using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace FerriteCore
{
    /// <summary>
    /// L0 Safe: engine-level tuning. Zero Harmony on game methods.
    /// Idempotent Apply() — can be called every settings change.
    /// </summary>
    public static class L0SafePatches
    {
        private static bool _originalsCaptured;
        private static int _origFrameRate;
        private static int _origVsync;
        private static int _origQualityLevel;
        private static float _origShadowDist;
        private static float _origFixedDT;
        private static float _origMaxDT;
        private static System.Runtime.GCLatencyMode _origGCMode;

        public static void Apply()
        {
            if (!Main.Settings.L0.enableEngineTune) return;

            CaptureOriginals();

            var s = Main.Settings.L0;

            if (s.enableQualityPreset)
                ApplyQualityPreset(s.qualityPreset);
            else
            {
                if (s.targetFrameRate > 0)
                    Application.targetFrameRate = s.targetFrameRate;
                else
                    Application.targetFrameRate = _origFrameRate;

                if (s.forceVSyncCount)
                    QualitySettings.vSyncCount = s.vsyncCount;
                else
                    QualitySettings.vSyncCount = _origVsync;

                if (s.limitShadowDistance)
                    QualitySettings.shadowDistance = s.shadowDistance;
                else
                    QualitySettings.shadowDistance = _origShadowDist;
            }

            if (s.enableIncrementalGC)
                System.Runtime.GCSettings.LatencyMode = System.Runtime.GCLatencyMode.LowLatency;
            else
                System.Runtime.GCSettings.LatencyMode = _origGCMode;

            if (s.limitFixedTimestep)
                Time.fixedDeltaTime = s.fixedTimestep;
            else
                Time.fixedDeltaTime = _origFixedDT;

            if (s.limitMaxAllowedTimestep)
                Time.maximumDeltaTime = s.maxAllowedTimestep;
            else
                Time.maximumDeltaTime = _origMaxDT;

            if (s.reducePhysicsQueries)
                Physics2D.simulationMode = SimulationMode2D.Script;

            if (s.tuneAudioBuffer)
                ApplyAudioBuffer(s.audioBufferSize);
        }

        public static void Revert()
        {
            if (!_originalsCaptured) return;
            Application.targetFrameRate = _origFrameRate;
            QualitySettings.vSyncCount = _origVsync;
            QualitySettings.SetQualityLevel(_origQualityLevel);
            QualitySettings.shadowDistance = _origShadowDist;
            System.Runtime.GCSettings.LatencyMode = _origGCMode;
            Time.fixedDeltaTime = _origFixedDT;
            Time.maximumDeltaTime = _origMaxDT;
        }

        private static void CaptureOriginals()
        {
            if (_originalsCaptured) return;
            _origFrameRate = Application.targetFrameRate;
            _origVsync = QualitySettings.vSyncCount;
            _origQualityLevel = QualitySettings.GetQualityLevel();
            _origShadowDist = QualitySettings.shadowDistance;
            _origGCMode = System.Runtime.GCSettings.LatencyMode;
            _origFixedDT = Time.fixedDeltaTime;
            _origMaxDT = Time.maximumDeltaTime;
            _originalsCaptured = true;
        }

        public static void TriggerSceneGC()
        {
            if (!Main.Settings.L0.gcOnSceneSwitch) return;
            GC.Collect(2, GCCollectionMode.Optimized, false);
        }

        private static void ApplyAudioBuffer(int bufferSize)
        {
            var config = AudioSettings.GetConfiguration();
            config.dspBufferSize = bufferSize;
            var method = typeof(AudioSettings).GetMethod(
                "SetConfiguration",
                BindingFlags.NonPublic | BindingFlags.Static,
                null,
                new[] { typeof(AudioConfiguration) },
                null
            );
            method?.Invoke(null, new object[] { config });
        }

        private static void ApplyQualityPreset(int preset)
        {
            switch (preset)
            {
                case 0: // Performance
                    Application.targetFrameRate = 60;
                    QualitySettings.vSyncCount = 0;
                    QualitySettings.SetQualityLevel(0);
                    QualitySettings.shadowDistance = 30f;
                    QualitySettings.antiAliasing = 0;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                    break;

                case 1: // Balanced
                    Application.targetFrameRate = 120;
                    QualitySettings.vSyncCount = 0;
                    QualitySettings.SetQualityLevel(3);
                    QualitySettings.shadowDistance = 70f;
                    QualitySettings.antiAliasing = 2;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                    break;

                case 2: // Quality
                    Application.targetFrameRate = -1;
                    QualitySettings.vSyncCount = 1;
                    QualitySettings.SetQualityLevel(5);
                    QualitySettings.shadowDistance = 150f;
                    QualitySettings.antiAliasing = 4;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                    break;
            }

            Main.Handler.Log($"[FerriteCore] quality preset: {preset}");
        }

        [HarmonyPatch(typeof(scnGame), "Awake")]
        public static class ScnGameAwakeGC
        {
            public static void Postfix() => TriggerSceneGC();
        }
    }
}
