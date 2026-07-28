namespace FerriteCore
{
    public class Settings
    {
        public L0SafeSettings L0 { get; set; } = new();
        public L1SoftSettings L1 { get; set; } = new();
    }

    public class L0SafeSettings
    {
        public bool enableEngineTune = true;

        public int targetFrameRate = 0;
        public bool forceVSyncCount = false;
        public int vsyncCount = 0;

        public bool enableQualityPreset = false;
        public int qualityPreset = 0;

        public bool limitShadowDistance = false;
        public float shadowDistance = 50f;

        public bool enableIncrementalGC = false;
        public bool gcOnSceneSwitch = false;

        public bool limitFixedTimestep = false;
        public float fixedTimestep = 0.01f;
        public bool limitMaxAllowedTimestep = false;
        public float maxAllowedTimestep = 0.1f;

        public bool reducePhysicsQueries = false;

        public bool tuneAudioBuffer = false;
        public int audioBufferSize = 512;
    }

    public class L1SoftSettings
    {
        public bool enableL1 = false;

        public bool sleepOffscreenRenderers = false;
        public float sleepDistance = 30f;

        public bool enableStringPool = false;

        public bool enableOwnPool = false;
    }

    public enum QualityPreset
    {
        Performance,
        Balanced,
        Quality
    }
}
