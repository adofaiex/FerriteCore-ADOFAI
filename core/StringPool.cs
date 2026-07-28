using System;
using System.Collections.Concurrent;

namespace FerriteCore
{
    /// <summary>
    /// Lightweight ToString pool for common number formatting hot paths.
    /// Only kicks in when L1.enableStringPool is true.
    /// </summary>
    public static class StringPool
    {
        private static readonly ConcurrentDictionary<int, string> IntCache = new();
        private static readonly ConcurrentDictionary<float, string> FloatCache = new();
        private const int IntFormatDecimals = 54000;

        public static string Get(int value)
        {
            if (!Main.Settings.L1.enableStringPool) return value.ToString();
            if (value > -IntFormatDecimals && value < IntFormatDecimals)
                return IntCache.GetOrAdd(value, v => v.ToString());
            return value.ToString();
        }

        public static string Get(float value)
        {
            if (!Main.Settings.L1.enableStringPool) return value.ToString();
            var key = (int)(value * 100f);
            return FloatCache.GetOrAdd(key, f =>
            {
                var v = f / 100f;
                return v.ToString("F2");
            });
        }

        public static void Clear()
        {
            IntCache.Clear();
            FloatCache.Clear();
        }
    }
}
