// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 27
// ============================================================================
namespace Pixelfactor.IP
{
    public static class LogWrapper
    {
        // ---- Fields ----
        public static int VerboseLevel; // 0x0

        // ---- Methods ----

        // RVA: 0x1D6A638 Offset: 0x1D6A638
        public static void Log(object msg)
        {
            if ((*(0x3B09CCC) & 1) != 0) {
                x19 = msg;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1D6A66C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            *(0x3B09CCC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1D6A66C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D6A67C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D6A67C:
        }

        // RVA: 0x1D6A694 Offset: 0x1D6A694
        public static void Log(object msg, Object context, int msgVerboseLevel)
        {
            if ((*(0x3B09CCD) & 1) != 0) {
                x1 = context;
                x19 = context;
                x2 = msgVerboseLevel;
                x20 = msg;
                x21 = msgVerboseLevel;
                goto L_1D6A6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            *(0x3B09CCD) = 1;
            L_1D6A6D8:
            if (msgVerboseLevel == 1) goto L_1D6A71C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.LogWrapper);
                goto L_1D6A6FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x0 = typeof(Pixelfactor.IP.LogWrapper);
            L_1D6A6FC:
            if (MEM32(MEM64(x0 + 0xB8)) >= msgVerboseLevel) goto L_1D6A71C;
            return;
            L_1D6A71C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) goto L_1D6A734;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            L_1D6A734:
            UnityEngine.Debug.Log(msg, context); // tail call
            return;
        }

        // RVA: 0x1D6A750 Offset: 0x1D6A750
        public static bool get_LogMsgs()
        {
            return 0;
        }

        // RVA: 0x1D6A758 Offset: 0x1D6A758
        private static void .cctor()
        {
            if ((*(0x3B09CCE) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1D6A788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            *(0x3B09CCE) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1D6A788:
            MEM32(MEM64(MEM64(x20) + 0xB8)) = 1;
            return;
        }
    }
}
