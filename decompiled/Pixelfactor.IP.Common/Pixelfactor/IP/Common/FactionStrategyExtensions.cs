// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Common.dll
// Namespace: Pixelfactor.IP.Common
// TypeDefIndex: 11474
// ============================================================================
namespace Pixelfactor.IP.Common
{
    public static class FactionStrategyExtensions
    {
        // ---- Methods ----

        // RVA: 0x1D67854 Offset: 0x1D67854
        public static bool IsPeaceful(FactionStrategy factionStrategy)
        {
            if (factionStrategy > 0x20) {
                x0 = factionStrategy;
                goto L_1D67880;
            }
            if (((1 << factionStrategy) & 0x1) == 0) goto L_1D67880;
            return 0;
            L_1D67880:
            return (x0 != 0x200 ? 1 : 0);
        }
    }
}
