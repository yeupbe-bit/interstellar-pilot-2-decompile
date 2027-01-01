// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 64
// ============================================================================
namespace Pixelfactor.IP
{
    public static class Versioning
    {
        // ---- Fields ----
        public static Version Version; // 0x0
        public static bool IsAlphaVersion; // 0x8

        // ---- Methods ----

        // RVA: 0x1D73A7C Offset: 0x1D73A7C
        private static void .cctor()
        {
            if ((*(0x3B09D2B) & 1) != 0) {
                x20 = &slot(typeof(System.Version));
                goto L_1D73AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Versioning));
            *(0x3B09D2B) = 1;
            x20 = &slot(typeof(System.Version));
            L_1D73AB8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D73B18;
            System.Version.ctor(x0, 2, 0, 0x3d);
            MEM64(MEM64(typeof(Pixelfactor.IP.Versioning) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Versioning) + 0xB8), x0);
            MEM8(MEM64(typeof(Pixelfactor.IP.Versioning) + 0xB8) + 0x8) = 0;
            return;
            L_1D73B18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
