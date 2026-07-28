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
        public static bool IsIridiumLoaded { get; private set; }

        private static string _lastSettingsJson = string.Empty;

        public static bool Initialize(IHandler handler)
        {
            Handler = handler;
            Settings = handler.LoadSettings<Settings>();
            Harmony = new Harmony(handler.ModId);

            IsIridiumLoaded = DetectIridium();
            if (IsIridiumLoaded)
            {
                Handler.Log("[FerriteCore] Iridium detected — overlapping features disabled");
                Settings.L1.sleepOffscreenRenderers = false;
            }

            handler.OnToggle += OnToggle;
            handler.OnGUI += OnGUI;
            handler.OnSaveGUI += OnSaveGUI;
            handler.OnUpdate += OnUpdate;

            _lastSettingsJson = SerializeSettings();

            Handler.Log("[FerriteCore] initialized");
            return true;
        }

        private static bool DetectIridium()
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var name = asm.GetName().Name;
                if (name != null && name.Contains("Iridium"))
                    return true;
            }
            return false;
        }

        private static void OnToggle(bool value)
        {
            if (value)
            {
                Handler.Log("[FerriteCore] enabled");
                if (Harmony != null)
                    Harmony.PatchAll(Assembly.GetExecutingAssembly());
                L0SafePatches.Apply();
            }
            else
            {
                Handler.Log("[FerriteCore] disabled");
                if (Harmony != null)
                    Harmony.UnpatchSelf();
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
                if (Harmony != null)
                {
                    Handler.Log("[FerriteCore] settings changed — reapplying");
                    L0SafePatches.Apply();
                }
            }
        }

        private static void OnSaveGUI()
        {
            Handler.SaveSettings(Settings);
            _lastSettingsJson = SerializeSettings();
            L0SafePatches.Apply();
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
