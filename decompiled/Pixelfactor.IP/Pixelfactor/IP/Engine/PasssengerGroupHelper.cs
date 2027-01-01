// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1341
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class PasssengerGroupHelper
    {
        // ---- Methods ----

        // RVA: 0x1FBCD50 Offset: 0x1FBCD50
        public static int GetMaxPassengerGroupCountAtUnit(Unit unit)
        {
            if ((*(0x3B0B20A) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1FBCD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B20A) = 1;
            L_1FBCD80:
            if (unit == 0) goto L_1FBCE60;
            if (MEM64(unit + 0xE0) == 0) goto L_1FBCE60;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(MEM64(unit + 0xE0) + 0x2C);
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FBCDA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(MEM64(unit + 0xE0) + 0x2C);
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FBCDA8:
            if (*(0x3B07B16) != 0) goto L_1FBCDC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FBCDC8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FBCDDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FBCDDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBCE60;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FBCE60;
            if (*(0x3B0729D) != 0) {
                f9 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x498));
                goto L_1FBCE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x498));
            L_1FBCE18:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_1FBCE34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_1FBCE34:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_1FBCE60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
