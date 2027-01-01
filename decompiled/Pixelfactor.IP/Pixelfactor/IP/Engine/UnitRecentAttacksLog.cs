// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1146
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitRecentAttacksLog : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail> attackedUnitsById; // 0x18

        // ---- Methods ----

        // RVA: 0x1F2FF9C Offset: 0x1F2FF9C
        public void Clear()
        {
            if ((*(0x3B0AC45) & 1) != 0) {
                x19 = this;
                goto L_1F2FFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.Clear()));
            *(0x3B0AC45) = 1;
            L_1F2FFC8:
            if (this.attackedUnitsById == 0) {
                x0 = this.attackedUnitsById;
                goto L_1F2FFE8;
            }
            System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.Clear(this.attackedUnitsById); // tail call
            return;
            L_1F2FFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2FFEC Offset: 0x1F2FFEC
        public void RemoveAttacksOnUnit(Unit unit)
        {
            if ((*(0x3B0AC46) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F3001C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.Remove()));
            *(0x3B0AC46) = 1;
            L_1F3001C:
            if (unit == 0) goto L_1F30044;
            if (this.attackedUnitsById == 0) {
                x0 = this.attackedUnitsById;
                goto L_1F30044;
            }
            return System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.Remove(this.attackedUnitsById, MEM32(unit + 0xD8)); // tail call
            L_1F30044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F30048 Offset: 0x1F30048
        public RecentAttackType LogAttack(Unit receiver, Unit inflictor, float damage)
        {
            if ((*(0x3B0AC47) & 1) != 0) {
                f8 = f0;
                x1 = receiver;
                x19 = receiver;
                x2 = inflictor;
                x20 = this;
                x21 = inflictor;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = damage;
                goto L_1F300EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Null receiver" /* string literal */);
            *(0x3B0AC47) = 1;
            f8 = f0;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F300EC:
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            local_68 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F30108;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F30108:
            t1 = UnityEngine.Object.op_Equality(receiver, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F3014C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Null receiver" /* string literal */);
                goto L_1F3013C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Null receiver" /* string literal */);
            L_1F3013C:
            UnityEngine.Debug.LogError(MEM64(x19));
            goto L_1F30178;
            L_1F3014C:
            if (x19 == 0) goto L_1F30314;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x19 + 0x88);
                goto L_1F30164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x19 + 0x88);
            L_1F30164:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F30180;
            L_1F30178:
            x22 = 0;
            goto L_1F302F4;
            L_1F30180:
            t3 = UnityEngine.Time.get_time();
            local_30 = 0;
            System.Nullable<float>.ctor((sp + 0x30), methodof(System.Nullable<float>..ctor()));
            if (MEM64(x19 + 0x88) == 0) goto L_1F30314;
            MEM64(MEM64(x19 + 0x88) + 0x20) = 0;
            if (this.attackedUnitsById == 0) {
                x0 = this.attackedUnitsById;
                goto L_1F30314;
            }
            t4 = System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue(this.attackedUnitsById, MEM32(x19 + 0xD8), (sp + 0x18));
            if ((t4 & 1) == 0) {
                f9 = t3;
                x0 = t4;
                goto L_1F301F4;
            }
            if ((t3 - 0) >= 0) {
                f9 = t3;
                goto L_1F30208;
            }
            f9 = t3;
            x22 = 0;
            goto L_1F3022C;
            L_1F301F4:
            Pixelfactor.IP.Engine.UnitRecentAttacksLog.RecentAttackDetail.ctor((sp + 0x18), x1);
            x22 = 0;
            goto L_1F30230;
            L_1F30208:
            if ((f9 - local_1c) <= ?) goto L_1F30228;
            local_1c = f9;
            x22 = 2;
            goto L_1F3022C;
            L_1F30228:
            x22 = 1;
            L_1F3022C:
            local_18 = f9;
            L_1F30230:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F30240;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F30240:
            t5 = UnityEngine.Object.op_Inequality(inflictor, 0);
            if ((t5 & 1) == 0) goto L_1F302B4;
            if (0 == 0) {
                x0 = 0;
                goto L_1F30314;
            }
            t6 = System.Collections.Generic.Dictionary<object, UnitRecentAttacksLog.RecentAttackDetailByUnit>.TryGetValue(0, inflictor, (sp + 0x68));
            if ((t6 & 1) == 0) goto L_1F30290;
            local_68 = (0 + f8);
            local_70 = f9;
            if (0 != 0) {
                f8 = (0 + f8);
                x0 = 0;
                goto L_1F30298;
            }
            x0 = 0;
            goto L_1F30314;
            L_1F30290:
            if (0 == 0) {
                x0 = 0;
                goto L_1F30314;
            }
            x0 = 0;
            L_1F30298:
            System.Collections.Generic.Dictionary<object, UnitRecentAttacksLog.RecentAttackDetailByUnit>.set_Item(x0, inflictor, methodof(System.Collections.Generic.Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.set_Item()));
            L_1F302B4:
            local_0 = f9;
            local_10 = 0;
            if (this.attackedUnitsById == 0) {
                x0 = this.attackedUnitsById;
                x1 = MEM32(x19 + 0xD8);
                goto L_1F30314;
            }
            local_30 = f9;
            local_40 = 0;
            System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.set_Item(this.attackedUnitsById, MEM32(x19 + 0xD8), (sp + 0x30));
            L_1F302F4:
            return x22;
            L_1F30314:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F303B8 Offset: 0x1F303B8
        public bool IsUnitAttackingUnit(Unit inflictor, Unit receiver, float maxTime = 30)
        {
            if ((*(0x3B0AC48) & 1) != 0) {
                f8 = f0;
                x19 = receiver;
                x20 = inflictor;
                x21 = this;
                x3 = maxTime;
                goto L_1F30414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0AC48) = 1;
            f8 = f0;
            L_1F30414:
            t1 = Pixelfactor.IP.Engine.UnitRecentAttacksLog.GetLastTimeOfAttackByInflictor(this, inflictor, receiver);
            if ((t1 & 0xff) == 0) goto L_1F30478;
            t2 = UnityEngine.Time.get_time();
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = ((local_c < 0 ? 1 : 0) & ((0 & 0xff) != 0 ? 1 : 0));
            goto L_1F3047C;
            L_1F30478:
            x0 = 0;
            L_1F3047C:
            return x0;
        }

        // RVA: 0x1F30580 Offset: 0x1F30580
        public Nullable<float> GetLastTimeOfAttack(Unit unit)
        {
            if ((*(0x3B0AC49) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F305C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0AC49) = 1;
            L_1F305C0:
            local_8 = 0;
            local_10 = 0;
            local_0 = 0;
            if (unit == 0) goto L_1F3062C;
            if (this.attackedUnitsById == 0) {
                x0 = this.attackedUnitsById;
                goto L_1F3062C;
            }
            t1 = System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue(this.attackedUnitsById, MEM32(unit + 0xD8), sp);
            if ((t1 & 1) == 0) goto L_1F30614;
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_1F3061C;
            L_1F30614:
            local_18 = 0;
            x0 = 0;
            L_1F3061C:
            return x0;
            L_1F3062C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F30494 Offset: 0x1F30494
        public Nullable<float> GetLastTimeOfAttackByInflictor(Unit inflictor, Unit receiver)
        {
            if ((*(0x3B0AC4A) & 1) != 0) {
                x0 = this;
                x1 = inflictor;
                x19 = inflictor;
                x2 = receiver;
                x20 = receiver;
                x21 = this;
                goto L_1F304E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0AC4A) = 1;
            L_1F304E8:
            local_10 = 0;
            local_18 = 0;
            local_0 = 0;
            local_8 = 0;
            if (receiver == 0) goto L_1F3057C;
            if (this.attackedUnitsById == 0) {
                x0 = this.attackedUnitsById;
                goto L_1F3057C;
            }
            t1 = System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue(this.attackedUnitsById, MEM32(receiver + 0xD8), (sp + 8));
            if ((t1 & 1) == 0) goto L_1F30560;
            if (0 == 0) {
                x0 = 0;
                goto L_1F3057C;
            }
            t2 = System.Collections.Generic.Dictionary<object, UnitRecentAttacksLog.RecentAttackDetailByUnit>.TryGetValue(0, inflictor, sp);
            if ((t2 & 1) == 0) goto L_1F30560;
            local_28 = 0;
            System.Nullable<float>.ctor((sp + 0x28), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_1F30568;
            L_1F30560:
            local_28 = 0;
            x0 = 0;
            L_1F30568:
            return x0;
            L_1F3057C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F30630 Offset: 0x1F30630
        public bool IsUnderAttack(Unit unit, float maxTime = 30)
        {
            if ((*(0x3B0AC4B) & 1) != 0) {
                f8 = f0;
                x19 = unit;
                x2 = maxTime;
                x20 = this;
                goto L_1F30680;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0AC4B) = 1;
            f8 = f0;
            L_1F30680:
            t1 = Pixelfactor.IP.Engine.UnitRecentAttacksLog.GetLastTimeOfAttack(this, unit);
            if ((t1 & 0xff) == 0) goto L_1F306E0;
            t2 = UnityEngine.Time.get_time();
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = ((local_c < 0 ? 1 : 0) & ((0 & 0xff) != 0 ? 1 : 0));
            goto L_1F306E4;
            L_1F306E0:
            x0 = 0;
            L_1F306E4:
            return x0;
        }

        // RVA: 0x1F306F4 Offset: 0x1F306F4
        public Nullable<UnitRecentAttacksLog.RecentAttackDetail> GetRecentAttackDetail(Unit unit)
        {
            if ((*(0x3B0AC4C) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = x8;
                x20 = unit;
                x21 = this;
                goto L_1F3073C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<UnitRecentAttacksLog.RecentAttackDetail>..ctor()));
            *(0x3B0AC4C) = 1;
            x19 = x8;
            L_1F3073C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1F307B0;
            if (this.attackedUnitsById == 0) {
                x0 = this.attackedUnitsById;
                goto L_1F307B0;
            }
            t1 = System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue(this.attackedUnitsById, MEM32(unit + 0xD8), (sp + 8));
            MEM64(x19) = f0;
            MEM64(x19 + 0x8) = f0;
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F3079C;
            }
            local_20 = 0;
            local_30 = 0;
            System.Nullable<UnitRecentAttacksLog.RecentAttackDetail>.ctor(x19, (sp + 0x20));
            L_1F3079C:
            return x0;
            L_1F307B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F307B4 Offset: 0x1F307B4
        public bool TryGetRecentAttackDetail(Unit unit, out UnitRecentAttacksLog.RecentAttackDetail recentAttackDetail)
        {
            if ((*(0x3B0AC4D) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = recentAttackDetail;
                x2 = recentAttackDetail;
                x20 = unit;
                x21 = this;
                goto L_1F307EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue()));
            *(0x3B0AC4D) = 1;
            L_1F307EC:
            if (unit == 0) goto L_1F3081C;
            if (this.attackedUnitsById == 0) {
                x0 = this.attackedUnitsById;
                goto L_1F3081C;
            }
            return System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue(this.attackedUnitsById, MEM32(unit + 0xD8), recentAttackDetail); // tail call
            L_1F3081C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F30820 Offset: 0x1F30820
        public Faction GetFactionWithMostDamageToUnit(Unit unit)
        {
            if ((*(0x3B0AC4E) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1F308B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC4E) = 1;
            L_1F308B8:
            local_60 = 0;
            local_68 = 0;
            local_50 = 0;
            local_58 = 0;
            local_30 = f0;
            local_38 = f0;
            if (unit == 0) goto L_1F30A4C;
            if (this.attackedUnitsById == 0) {
                x0 = this.attackedUnitsById;
                goto L_1F30A4C;
            }
            t1 = System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.TryGetValue(this.attackedUnitsById, MEM32(unit + 0xD8), (sp + 0x58));
            if ((t1 & 1) == 0) goto L_1F30A10;
            if (0 == 0) {
                x0 = 0;
                goto L_1F30A4C;
            }
            t2 = System.Collections.Generic.Dictionary<object, UnitRecentAttacksLog.RecentAttackDetailByUnit>.GetEnumerator(0);
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            f8 = 0;
            x0 = t2;
            x19 = 0;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F30940:
            t3 = System.Collections.Generic.Dictionary.Enumerator<object, UnitRecentAttacksLog.RecentAttackDetailByUnit>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F30A18;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = 0x3b0a000;
                goto L_1F30968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = 0x3b0a000;
            L_1F30968:
            t4 = UnityEngine.Object.op_Equality(x19, 0);
            if ((((f8 < 0 ? 1 : 0) | t4) & 1) == 0) {
                x0 = t4;
                goto L_1F30940;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1F30998;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1F30998:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F30940;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_1F30A48;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xA8);
                goto L_1F309C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x21 + 0xA8);
            L_1F309C4:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F30940;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xA8);
                x23 = MEM64(unit + 0xA8);
                goto L_1F309F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x21 + 0xA8);
            x23 = MEM64(unit + 0xA8);
            L_1F309F0:
            t7 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F30940;
            }
            f8 = f9;
            x0 = t7;
            x19 = MEM64(x21 + 0xA8);
            goto L_1F30940;
            L_1F30A10:
            x19 = 0;
            goto L_1F30A24;
            L_1F30A18:
            System.Collections.Generic.Dictionary.Enumerator<object, UnitRecentAttacksLog.RecentAttackDetailByUnit>.Dispose((sp + 0x30));
            L_1F30A24:
            return x19;
            L_1F30A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F30A4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F30A74;
            L_1F30A74:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F30AA8;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.Dictionary.Enumerator<object, UnitRecentAttacksLog.RecentAttackDetailByUnit>.Dispose((sp + 0x30));
            if (MEM64(t8) == 0) goto L_1F30A24;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_1F30AA8:
            x21 = 0;
            goto L_1F30AB4;
            L_1F30AB4:
            System.Collections.Generic.Dictionary.Enumerator<object, UnitRecentAttacksLog.RecentAttackDetailByUnit>.Dispose((sp + 0x30));
            if (x21 != 0) goto L_1F30ACC;
            _Unwind_Resume(x20);
            L_1F30ACC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F30AD8 Offset: 0x1F30AD8
        public void .ctor()
        {
            if ((*(0x3B0AC4F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>));
                goto L_1F30B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>));
            *(0x3B0AC4F) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>));
            L_1F30B18:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F30B60;
            System.Collections.Generic.Dictionary<int, UnitRecentAttacksLog.RecentAttackDetail>.ctor(x0, 0x40);
            this.attackedUnitsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F30B60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
