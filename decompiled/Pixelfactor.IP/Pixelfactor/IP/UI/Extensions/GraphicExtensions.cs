// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Extensions
// TypeDefIndex: 903
// ============================================================================
namespace Pixelfactor.IP.UI.Extensions
{
    public static class GraphicExtensions
    {
        // ---- Methods ----

        // RVA: 0x1EB6CB0 Offset: 0x1EB6CB0
        public static void SetAlpha(Graphic graphic, float value)
        {
            if (graphic == 0) {
                x0 = graphic;
                x1 = value;
                goto L_1EB6CF4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(graphic) + 0x298))(graphic, MEM64(MEM64(graphic) + 0x2A0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(graphic) + 0x2A8); // indirect jump / switch
            L_1EB6CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6CF8 Offset: 0x1EB6CF8
        public static float GetAlpha(Graphic graphic)
        {
            if (graphic == 0) {
                x0 = graphic;
                goto L_1EB6D1C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(graphic) + 0x298))(graphic, MEM64(MEM64(graphic) + 0x2A0), x2, x3, x4, x5, x6, x7);
            return t1;
            L_1EB6D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
