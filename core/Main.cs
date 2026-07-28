using HarmonyLib;
using System;
using System.Reflection;
using System.Text;

namespace FerriteCore
{
    public static class Main
    {
        public static IHandler Handler { get; private set; } = null!;
        public static Harmony? Harmony { get; private set; }
        public static Settings Settings { get; private set; } = null!;
        private static bool _iridiumDetected;
        public static bool IsIridiumLoaded
        {
            get
            {
                if (!_iridiumDetected)
                {
                    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        var name = asm.GetName().Name;
                        if (name != null && name.Contains("Iridium"))
                        {
                            _iridiumDetected = true;
                            Handler?.Log("[FerriteCore] Iridium detected — overlapping features disabled");
                            break;
                        }
                    }
                }
                return _iridiumDetected;
            }
        }

        private static string _lastSettingsJson = string.Empty;

        public static bool Initialize(IHandler handler)
        {
            Handler = handler;
            Settings = handler.LoadSettings<Settings>();
            Harmony = new Harmony(handler.ModId);
            PatchManager.SetHarmony(Harmony);

            // Iridium detection is lazy — checked on first IsIridiumLoaded access

            handler.OnToggle += OnToggle;
            handler.OnGUI += OnGUI;
            handler.OnSaveGUI += OnSaveGUI;
            handler.OnUpdate += OnUpdate;

            _lastSettingsJson = SerializeSettings();

            Handler.Log("[FerriteCore] initialized");
            return true;
        }

        private static void OnToggle(bool value)
        {
            if (value)
            {
                Handler.Log("[FerriteCore] enabled");
                L0SafePatches.Apply();
                PatchManager.ApplyAll();
            }
            else
            {
                Handler.Log("[FerriteCore] disabled");
                PatchManager.RemoveAll();
                L0SafePatches.Revert();
            }
        }

        private static void OnUpdate(float deltaTime) { }

        private static void OnGUI()
        {
            var currentJson = SerializeSettings();
            if (currentJson != _lastSettingsJson)
            {
                _lastSettingsJson = currentJson;
                Handler.Log("[FerriteCore] settings changed — reapplying");
                L0SafePatches.Apply();
                PatchManager.ReapplyAll();
            }
        }

        private static void OnSaveGUI()
        {
            Handler.SaveSettings(Settings);
            _lastSettingsJson = SerializeSettings();
            L0SafePatches.Apply();
            PatchManager.ReapplyAll();
        }

        private static string SerializeSettings()
        {
            var sb = new StringBuilder();
            sb.Append(Settings.L0.enableEngineTune);
            sb.Append('|'); sb.Append(Settings.L0.targetFrameRate);
            sb.Append('|'); sb.Append(Settings.L0.forceVSyncCount);
            sb.Append('|'); sb.Append(Settings.L0.vsyncCount);
            sb.Append('|'); sb.Append(Settings.L0.enableQualityPreset);
            sb.Append('|'); sb.Append(Settings.L0.qualityPreset);
            sb.Append('|'); sb.Append(Settings.L0.limitShadowDistance);
            sb.Append('|'); sb.Append(Settings.L0.shadowDistance);
            sb.Append('|'); sb.Append(Settings.L0.enableIncrementalGC);
            sb.Append('|'); sb.Append(Settings.L0.gcOnSceneSwitch);
            sb.Append('|'); sb.Append(Settings.L0.limitFixedTimestep);
            sb.Append('|'); sb.Append(Settings.L0.fixedTimestep);
            sb.Append('|'); sb.Append(Settings.L0.limitMaxAllowedTimestep);
            sb.Append('|'); sb.Append(Settings.L0.maxAllowedTimestep);
            sb.Append('|'); sb.Append(Settings.L0.reducePhysicsQueries);
            sb.Append('|'); sb.Append(Settings.L0.tuneAudioBuffer);
            sb.Append('|'); sb.Append(Settings.L0.audioBufferSize);
            sb.Append('|'); sb.Append(Settings.L1.enableL1);
            sb.Append('|'); sb.Append(Settings.L1.sleepOffscreenRenderers);
            sb.Append('|'); sb.Append(Settings.L1.sleepDistance);
            sb.Append('|'); sb.Append(Settings.L1.enableStringPool);
            sb.Append('|'); sb.Append(Settings.L1.enableOwnPool);
            return sb.ToString();
        }
    }
}
