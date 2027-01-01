// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.ComponentUpgrades
// TypeDefIndex: 2203
// ============================================================================
namespace Pixelfactor.IP.Engine.ComponentUpgrades
{
    public class ComponentUpgradeHelper
    {
        // ---- Methods ----

        // RVA: 0x2134268 Offset: 0x2134268
        public static bool CanUpgradeUnit(Unit unit)
        {
            if ((*(0x3B0BE44) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21342B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BE44) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21342B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21342C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21342C4:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_2134340;
            if (unit == 0) {
                x0 = t1;
                goto L_2134350;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t2 & 1) == 0) goto L_2134340;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2134304;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2134304:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsStation(unit);
            if ((t3 & 1) == 0) goto L_2134340;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) goto L_213432C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_213432C:
            return Pixelfactor.IP.Engine.WorldHelper.CanUpgradeStation(unit); // tail call
            L_2134340:
            return 0;
            L_2134350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2134354 Offset: 0x2134354
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
