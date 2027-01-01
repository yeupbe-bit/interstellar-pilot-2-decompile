// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.TargetScanning
// TypeDefIndex: 1638
// ============================================================================
namespace Pixelfactor.IP.Engine.TargetScanning
{
    public class TargetScanUtils
    {
        // ---- Methods ----

        // RVA: 0x2025790 Offset: 0x2025790
        public static bool CanPlayerScan(Unit unit)
        {
        }

        // RVA: 0x2025794 Offset: 0x2025794
        public static bool CanScan(Unit unit)
        {
            if ((*(0x3B0B50E) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20257C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B50E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20257C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20257D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20257D8:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_202581C;
            if (unit == 0) {
                x0 = t1;
                goto L_2025834;
            }
            if (MEM8(unit + 0x30) == 0) goto L_202581C;
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if ((t2 - 1) < 2) goto L_202582C;
            x0 = (t2 == 0x10 ? 1 : 0);
            goto L_2025820;
            L_202581C:
            x0 = 0;
            L_2025820:
            return x0;
            L_202582C:
            x0 = 1;
            goto L_2025820;
            L_2025834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2025838 Offset: 0x2025838
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
