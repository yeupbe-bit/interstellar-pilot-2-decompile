// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing
// TypeDefIndex: 952
// ============================================================================
namespace Pixelfactor.IP.Testing
{
    public static class UnitMassUtils
    {
        // ---- Fields ----
        public const float MinMass = 0.05;
        public const float MaxMass = 1000;

        // ---- Methods ----

        // RVA: 0x1EC44F4 Offset: 0x1EC44F4
        public static void ChangeUnitMassWithMultiplier(Unit unit, float multiplier)
        {
            if ((*(0x3B0A846) & 1) != 0) {
                f8 = f0;
                x0 = unit;
                x1 = multiplier;
                x19 = unit;
                goto L_1EC4528;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A846) = 1;
            f8 = f0;
            L_1EC4528:
            if (unit == 0) goto L_1EC45B4;
            MEM32(unit + 0x38) = ((MEM32(unit + 0x38) * f8) >= 0 ? min((MEM32(unit + 0x38) * f8), 0x447a0000) : *(0x2ADDD88));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xC0);
                goto L_1EC4570;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xC0);
            L_1EC4570:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EC45A4;
            if (MEM64(unit + 0xC0) == 0) {
                x0 = MEM64(unit + 0xC0);
                goto L_1EC45B4;
            }
            UnityEngine.Rigidbody.set_mass(MEM64(unit + 0xC0), 0); // tail call
            return;
            L_1EC45A4:
            return;
            L_1EC45B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC45B8 Offset: 0x1EC45B8
        public static void ChangeUnitMass(Unit unit, float mass)
        {
            if ((*(0x3B0A847) & 1) != 0) {
                f8 = f0;
                x0 = unit;
                x1 = mass;
                x19 = unit;
                goto L_1EC45EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A847) = 1;
            f8 = f0;
            L_1EC45EC:
            if (unit == 0) goto L_1EC4670;
            MEM32(unit + 0x38) = (f8 >= 0 ? min(f8, 0x447a0000) : *(0x2ADDD88));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xC0);
                goto L_1EC462C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xC0);
            L_1EC462C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EC4660;
            if (MEM64(unit + 0xC0) == 0) {
                x0 = MEM64(unit + 0xC0);
                goto L_1EC4670;
            }
            UnityEngine.Rigidbody.set_mass(MEM64(unit + 0xC0), 0); // tail call
            return;
            L_1EC4660:
            return;
            L_1EC4670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
