// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 33
// ============================================================================
namespace Pixelfactor.IP
{
    public static class PlayerPrefsHelper
    {
        // ---- Methods ----

        // RVA: 0x1D6B8A4 Offset: 0x1D6B8A4
        public static float SafeGetFloat(string key, float defaultValue)
        {
            t1 = UnityEngine.PlayerPrefs.GetFloat(key, 0);
            if (*(0x3B06C12) != 0) {
                f8 = f0;
                f9 = t1;
                goto L_1D6B8DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.BitConverter));
            *(0x3B06C12) = 1;
            f8 = f0;
            f9 = t1;
            L_1D6B8DC:
            if (MEM32(typeof(System.BitConverter) + 0xE0) != 0) {
                x0 = typeof(System.BitConverter);
                goto L_1D6B8F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.BitConverter));
            L_1D6B8F4:
            return x0;
        }
    }
}
