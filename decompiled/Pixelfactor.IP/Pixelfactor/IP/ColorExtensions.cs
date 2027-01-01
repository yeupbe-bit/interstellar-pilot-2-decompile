// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 13
// ============================================================================
namespace Pixelfactor.IP
{
    public static class ColorExtensions
    {
        // ---- Methods ----

        // RVA: 0x1D688E0 Offset: 0x1D688E0
        public static Color WithAlpha(Color color, float alpha)
        {
            return color;
        }

        // RVA: 0x1D688E8 Offset: 0x1D688E8
        public static Vector4 ToVector4(Color color)
        {
            return color;
        }

        // RVA: 0x1D688EC Offset: 0x1D688EC
        public static Color MoveTorwards(Color color, Color otherColor, float maxDistanceDelta)
        {
            if (*(0x3B09D94) != 0) {
                f11 = f7;
                f13 = f6;
                f14 = f5;
                f15 = f4;
                x0 = color;
                x1 = otherColor;
                x2 = maxDistanceDelta;
                goto L_1D68954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D94) = 1;
            f11 = f7;
            f13 = f6;
            f14 = f5;
            f15 = f4;
            L_1D68954:
            if (((f16 * f16) + (((f13 - f2) * (f13 - f2)) + (((f15 - f0) * (f15 - f0)) + ((f14 - f1) * (f14 - f1))))) == 0) goto L_1D68A14;
            if (f17 < 0) {
                f10 = (f14 - f1);
                f12 = (f15 - f0);
                f8 = ((f16 * f16) + (((f13 - f2) * (f13 - f2)) + (((f15 - f0) * (f15 - f0)) + ((f14 - f1) * (f14 - f1)))));
                f9 = (f13 - f2);
                goto L_1D689A0;
            }
            if (((f16 * f16) + (((f13 - f2) * (f13 - f2)) + (((f15 - f0) * (f15 - f0)) + ((f14 - f1) * (f14 - f1))))) <= (f17 * f17)) goto L_1D68A14;
            f10 = (f14 - f1);
            f12 = (f15 - f0);
            f8 = ((f16 * f16) + (((f13 - f2) * (f13 - f2)) + (((f15 - f0) * (f15 - f0)) + ((f14 - f1) * (f14 - f1)))));
            f9 = (f13 - f2);
            L_1D689A0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1D689E0;
            }
            local_8 = f3;
            local_10 = f16;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1D689E0:
            f11 = (f3 + ((f16 / sqrt(f8)) * f17));
            f13 = (f2 + ((f9 / sqrt(f8)) * f17));
            f14 = (f1 + ((f10 / sqrt(f8)) * f17));
            f15 = (f0 + ((f12 / sqrt(f8)) * f17));
            L_1D68A14:
            return x0;
        }
    }
}
