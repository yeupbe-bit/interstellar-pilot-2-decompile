// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing
// TypeDefIndex: 953
// ============================================================================
namespace Pixelfactor.IP.Testing
{
    public static class UnitMiscUtils
    {
        // ---- Methods ----

        // RVA: 0x1EC4674 Offset: 0x1EC4674
        public static void ParalyseUnit(Unit unit)
        {
            if ((*(0x3B0A848) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1EC46A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A848) = 1;
            L_1EC46A4:
            if (unit == 0) goto L_1EC47C4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EC46C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EC46C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EC47B4;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1EC47C4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x100);
                goto L_1EC46F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x100);
            L_1EC46F4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x22 = 0x2add000;
                goto L_1EC4720;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_1EC47C4;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthPoints(x20, 0);
            x22 = 0x2add000;
            L_1EC4720:
            if (MEM64(unit + 0x88) == 0) goto L_1EC47C4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x148);
                goto L_1EC473C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x148);
            L_1EC473C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EC4764;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1EC47C4;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthPoints(x20, 0);
            L_1EC4764:
            if (MEM64(unit + 0x88) == 0) goto L_1EC47C4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(unit + 0x88) + 0xC0);
                goto L_1EC4780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(unit + 0x88) + 0xC0);
            L_1EC4780:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_1EC47B4;
            if (x19 == 0) {
                x0 = t4;
                goto L_1EC47C4;
            }
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.set_Charge(x19, 0); // tail call
            return;
            L_1EC47B4:
            return;
            L_1EC47C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
