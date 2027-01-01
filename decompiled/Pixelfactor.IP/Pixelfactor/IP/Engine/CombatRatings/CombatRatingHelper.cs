// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CombatRatings
// TypeDefIndex: 2255
// ============================================================================
namespace Pixelfactor.IP.Engine.CombatRatings
{
    public static class CombatRatingHelper
    {
        // ---- Methods ----

        // RVA: 0x213FCDC Offset: 0x213FCDC
        public static float CalculateCustomVariantCombatRating(CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0BECA) & 1) != 0) {
                x0 = customUnitVariant;
                x19 = customUnitVariant;
                goto L_213FD5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass));
            *(0x3B0BECA) = 1;
            L_213FD5C:
            if (customUnitVariant == 0) goto L_213FFC0;
            if (MEM64(customUnitVariant + 0x20) == 0) goto L_213FFC0;
            if (MEM64(MEM64(customUnitVariant + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(customUnitVariant + 0x20) + 0xC8);
                goto L_213FFC0;
            }
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(MEM64(MEM64(customUnitVariant + 0x20) + 0xC8));
            if (t1 == 0) {
                x0 = t1;
                goto L_213FFC0;
            }
            if (MEM64(t1 + 0x18) < 1) {
                x20 = 0;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_213FF30;
            }
            f10 = ?;
            f11 = ?;
            f8 = 0;
            f9 = 0;
            x0 = t1;
            x20 = 0;
            x21 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = 0;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass));
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_213FDD4:
            if (x25 >= x8) goto L_213FFBC;
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetBayComponentClass(customUnitVariant, MEM64(x29[x25]));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t2;
                x23 = MEM64(x29[x25]);
                goto L_213FE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t2;
            x23 = MEM64(x29[x25]);
            L_213FE08:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_213FF1C;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_213FF1C;
            }
            if (MEM8(MEM64(x22) + 0x12C) < MEM8(MEM64(x26) + 0x12C)) {
                x0 = t3;
                x8 = MEM64(x22);
                x9 = MEM8(MEM64(x22) + 0x12C);
                goto L_213FE4C;
            }
            if (MEM64((MEM64(MEM64(x22) + 0xC8) + MEM8(MEM64(x26) + 0x12C)) - 0x8) == MEM64(x26)) goto L_213FEC0;
            x0 = t3;
            x8 = MEM64(x22);
            x9 = MEM8(MEM64(x22) + 0x12C);
            L_213FE4C:
            if (x9 < MEM8(MEM64(x27) + 0x12C)) goto L_213FE70;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(MEM64(x27) + 0x12C)) - 0x8) == MEM64(x27)) goto L_213FF00;
            L_213FE70:
            if (x9 < MEM8(MEM64(x28) + 0x12C)) goto L_213FF1C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(MEM64(x28) + 0x12C)) - 0x8) != MEM64(x28)) goto L_213FF1C;
            if (MEM64(customUnitVariant + 0x20) == 0) goto L_213FFC0;
            if (MEM64(MEM64(customUnitVariant + 0x20) + 0xC8) == 0) goto L_213FFC0;
            t4 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.CalculateMaxSpeed(x22, 0, x2);
            f9 = t4;
            goto L_213FF1C;
            L_213FEC0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitComponentHolder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.UnitComponentHolder);
                goto L_213FED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            L_213FED8:
            if (x23 == 0) goto L_213FFC0;
            if (MEM32(x23 + 0x54) >= 0) {
                f0 = MEM32(x23 + 0x54);
                f8 = (f8 + MEM32(x22 + 0x98));
                goto L_213FF08;
            }
            f8 = ((f8 + MEM32(x22 + 0x98)) * f10);
            goto L_213FF1C;
            L_213FF00:
            x20 = x22;
            goto L_213FF1C;
            L_213FF08:
            if (f0 >= 0) goto L_213FF1C;
            f8 = (f8 * f11);
            L_213FF1C:
            if ((x25 + 1) < MEM32(x21 + 0x18)) {
                x25 = (x25 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_213FDD4;
            }
            goto L_213FF38;
            L_213FF30:
            f8 = 0;
            f9 = 0;
            L_213FF38:
            if (MEM64(customUnitVariant + 0x20) == 0) {
                x0 = MEM64(customUnitVariant + 0x20);
                goto L_213FFC0;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.GetMaxHealth(MEM64(customUnitVariant + 0x20));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f10 = t5;
                goto L_213FF5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f10 = t5;
            L_213FF5C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_213FF8C;
            if (x20 == 0) {
                x0 = t6;
                goto L_213FFC0;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t6;
                goto L_213FFC0;
            }
            if (MEM32(MEM64(x20 + 0x88) + 0x18) == 0) {
                x0 = t6;
                goto L_213FFBC;
            }
            L_213FF8C:
            return Pixelfactor.IP.Engine.CombatRatings.CombatRatingHelper.CalculateCombatRating(t6, x1, x2, x3); // tail call
            L_213FFBC:
            il2cpp_helper_0xB0EBC8(x0);
            L_213FFC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214008C Offset: 0x214008C
        public static float CalculateVanillaUnitClassCombatRating(UnitClass unitClass)
        {
            if ((*(0x3B0BECB) & 1) != 0) {
                x0 = unitClass;
                x19 = unitClass;
                goto L_214010C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass));
            *(0x3B0BECB) = 1;
            L_214010C:
            if (unitClass == 0) goto L_2140310;
            if (MEM64(unitClass + 0xC8) == 0) {
                x0 = MEM64(unitClass + 0xC8);
                goto L_2140310;
            }
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(MEM64(unitClass + 0xC8));
            if (t1 == 0) {
                x0 = t1;
                goto L_2140310;
            }
            if (MEM32(t1 + 0x18) < 1) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2140284;
            }
            f8 = 0;
            f9 = 0;
            x0 = t1;
            x20 = 0;
            x21 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = 0;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            x8 = MEM32(t1 + 0x18);
            L_2140174:
            if (x24 >= x8) goto L_2140314;
            if (x29 == 0) goto L_2140310;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = local_b30;
                goto L_214019C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = local_b30;
            L_214019C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2140270;
            }
            if (local_b30 == 0) {
                x0 = t2;
                goto L_2140270;
            }
            if (MEM8(MEM64(local_b30) + 0x12C) < MEM8(MEM64(x25) + 0x12C)) {
                x0 = t2;
                x22 = local_b30;
                x8 = MEM64(local_b30);
                x9 = MEM8(MEM64(local_b30) + 0x12C);
                goto L_21401E4;
            }
            if (MEM64((MEM64(MEM64(local_b30) + 0xC8) + MEM8(MEM64(x25) + 0x12C)) - 0x8) == MEM64(x25)) {
                x22 = local_b30;
                goto L_2140250;
            }
            x0 = t2;
            x22 = local_b30;
            x8 = MEM64(local_b30);
            x9 = MEM8(MEM64(local_b30) + 0x12C);
            L_21401E4:
            if (x9 < MEM8(MEM64(x26) + 0x12C)) goto L_2140208;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(MEM64(x26) + 0x12C)) - 0x8) == MEM64(x26)) goto L_214026C;
            L_2140208:
            if (x9 < MEM8(MEM64(x27) + 0x12C)) goto L_2140270;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(MEM64(x27) + 0x12C)) - 0x8) != MEM64(x27)) goto L_2140270;
            if (MEM64(unitClass + 0xC8) == 0) goto L_2140310;
            t3 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.CalculateMaxSpeed(x22, 0, x2);
            f9 = t3;
            goto L_2140270;
            L_2140250:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_2140260;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_2140260:
            f8 = (f8 + MEM32(x22 + 0x98));
            goto L_2140270;
            L_214026C:
            x20 = x22;
            L_2140270:
            if ((x24 + 1) < MEM32(x21 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_2140174;
            }
            goto L_2140290;
            L_2140284:
            f8 = 0;
            f9 = 0;
            x20 = 0;
            L_2140290:
            t4 = Pixelfactor.IP.Engine.UnitClass.GetMaxHealth(unitClass);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = t4;
                goto L_21402B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = t4;
            L_21402B0:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_21402E0;
            if (x20 == 0) {
                x0 = t5;
                goto L_2140310;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t5;
                goto L_2140310;
            }
            if (MEM32(MEM64(x20 + 0x88) + 0x18) == 0) {
                x0 = t5;
                goto L_2140314;
            }
            L_21402E0:
            return Pixelfactor.IP.Engine.CombatRatings.CombatRatingHelper.CalculateCombatRating(t5, x1, x2, x3); // tail call
            L_2140310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2140314:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x213FFC4 Offset: 0x213FFC4
        public static float CalculateCombatRating(float turretCombatRating, float maxHull, float maxShield, float maxSpeed)
        {
            if (f2 <= 0) {
                f1 = ?;
                f4 = ?;
                f5 = (max((((f1 + -0x3cb80000) / *(0x2B45060)) >= 0 ? min(((f1 + -0x3cb80000) / *(0x2B45060)), ?) : 0), 0) + max((((f1 + -0x3cb80000) / *(0x2B45060)) >= 0 ? min(((f1 + -0x3cb80000) / *(0x2B45060)), ?) : 0), 0));
                x0 = turretCombatRating;
                goto L_2140030;
            }
            f1 = (max((((f2 + ?) / *(0x2B45064)) >= 0 ? min(((f2 + ?) / *(0x2B45064)), f16) : 0), 0) + f16);
            f4 = ?;
            f5 = (max((((f1 + -0x3cb80000) / *(0x2B45060)) >= 0 ? min(((f1 + -0x3cb80000) / *(0x2B45060)), ?) : 0), 0) + max((((f1 + -0x3cb80000) / *(0x2B45060)) >= 0 ? min(((f1 + -0x3cb80000) / *(0x2B45060)), ?) : 0), 0));
            L_2140030:
            if (f3 <= 0) {
                f2 = (f5 + f4);
                goto L_2140070;
            }
            f2 = (f5 + f4);
            f4 = (((f3 + -0x3de00000) / 0x42dc0000) >= 0 ? ((min(((f3 + -0x3de00000) / 0x42dc0000), ?) * ?) + ?) : ?);
            L_2140070:
            return turretCombatRating;
        }
    }
}
