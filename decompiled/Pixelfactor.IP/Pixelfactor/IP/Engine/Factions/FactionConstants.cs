// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1963
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionConstants
    {
        // ---- Fields ----
        public static int MaxCreditsReserve; // 0x0

        // ---- Methods ----

        // RVA: 0x20EF1A0 Offset: 0x20EF1A0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x20EF1A8 Offset: 0x20EF1A8
        private static void .cctor()
        {
            if ((*(0x3B0BBCA) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionConstants));
                goto L_20EF1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionConstants));
            *(0x3B0BBCA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionConstants));
            L_20EF1D8:
            MEM32(MEM64(MEM64(x20) + 0xB8)) = 0xf;
            return;
        }
    }
}
