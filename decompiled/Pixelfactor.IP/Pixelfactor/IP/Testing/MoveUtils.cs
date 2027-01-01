// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing
// TypeDefIndex: 947
// ============================================================================
namespace Pixelfactor.IP.Testing
{
    public static class MoveUtils
    {
        // ---- Methods ----

        // RVA: 0x1EC0580 Offset: 0x1EC0580
        public static bool CanMoveUnitToSector(Unit targetUnit, Sector sector, out string errorMessage)
        {
            if ((*(0x3B0A823) & 1) != 0) {
                x1 = sector;
                x19 = errorMessage;
                x2 = errorMessage;
                x20 = targetUnit;
                x21 = sector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EC05E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("It is not possible to move the unit into a different sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Target unit is invalid" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("It is not possible to move the unit" /* string literal */);
            *(0x3B0A823) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EC05E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EC05F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EC05F4:
            t1 = UnityEngine.Object.op_Equality(targetUnit, 0);
            if ((t1 & 1) != 0) goto L_1EC066C;
            if (targetUnit == 0) {
                x0 = t1;
                goto L_1EC06B4;
            }
            if (MEM8(targetUnit + 0x30) == 0) goto L_1EC066C;
            t2 = Pixelfactor.IP.Testing.MoveUtils.CanMoveUnit(targetUnit);
            if ((t2 & 1) == 0) goto L_1EC069C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(targetUnit + 0x20);
                goto L_1EC0634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(targetUnit + 0x20);
            L_1EC0634:
            t3 = UnityEngine.Object.op_Inequality(sector, x22);
            if ((t3 & 1) == 0) goto L_1EC0654;
            t4 = Pixelfactor.IP.Testing.MoveUtils.CanChangeTargetSector(targetUnit);
            if ((t4 & 1) == 0) goto L_1EC06A8;
            L_1EC0654:
            MEM64(errorMessage) = 0;
            IL2CPP_WRITE_BARRIER(errorMessage, 0);
            x0 = 1;
            goto L_1EC068C;
            L_1EC066C:
            x8 = &slot("Target unit is invalid" /* string literal */);
            L_1EC0674:
            MEM64(errorMessage) = MEM64(x8);
            IL2CPP_WRITE_BARRIER(errorMessage, MEM64(x8));
            x0 = 0;
            L_1EC068C:
            return x0;
            L_1EC069C:
            x8 = &slot("It is not possible to move the unit" /* string literal */);
            goto L_1EC0674;
            L_1EC06A8:
            x8 = &slot("It is not possible to move the unit into a different sector" /* string literal */);
            goto L_1EC0674;
            L_1EC06B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC06B8 Offset: 0x1EC06B8
        public static bool CanMoveUnit(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1EC071C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 <= 4) {
                x0 = t1;
                goto L_1EC06F0;
            }
            if ((t1 - 8) >= 0x39) goto L_1EC0710;
            x0 = ((0x100 >> (t1 - 8)) & 1);
            goto L_1EC0714;
            L_1EC06F0:
            if ((x0 - 1) >= 4) goto L_1EC0710;
            x0 = ((11 >> ((x0 - 1) & 15)) & 1);
            goto L_1EC0714;
            L_1EC0710:
            x0 = 0;
            L_1EC0714:
            return x0;
            L_1EC071C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC0720 Offset: 0x1EC0720
        public static bool CanChangeTargetSector(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1EC078C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if ((t1 - 1) > 0x3f) goto L_1EC0784;
            if (((1 << (t1 - 1)) & 0x8000) == 0) {
                x0 = t1;
                x19 = unit;
                x8 = (t1 - 1);
                goto L_1EC0764;
            }
            x0 = 1;
            L_1EC075C:
            return x0;
            L_1EC0764:
            if (x8 != 1) goto L_1EC0784;
            if (MEM64(unit + 0xE0) == 0) goto L_1EC078C;
            x0 = (MEM32(MEM64(unit + 0xE0) + 0x38) != 0x400 ? 1 : 0);
            goto L_1EC075C;
            L_1EC0784:
            x0 = 0;
            goto L_1EC075C;
            L_1EC078C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC0790 Offset: 0x1EC0790
        public static void OnUnitMoved(Unit unit, Sector previousSector)
        {
            if ((*(0x3B0A824) & 1) != 0) {
                x0 = unit;
                x1 = previousSector;
                x19 = unit;
                x20 = previousSector;
                x21 = 0x3b0a000;
                goto L_1EC0864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A824) = 1;
            x21 = 0x3b0a000;
            L_1EC0864:
            local_b8 = 0;
            local_c0 = 0;
            local_b0 = 0;
            local_98 = 0;
            local_a0 = 0;
            local_90 = 0;
            local_80 = 0;
            local_60 = f0;
            local_68 = f0;
            local_50 = f0;
            if (unit == 0) goto L_1EC0CA8;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 2) {
                x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC08BC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 8) {
                x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC0920;
            }
            x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC08BC:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1EC08CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1EC08CC:
            if (local_b7fb != 0) goto L_1EC08E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_1EC08E8:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1EC08FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1EC08FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC0CA8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) == 0) goto L_1EC0CA8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) + 0x18);
                goto L_1EC0CA8;
            }
            Pixelfactor.IP.Engine.StationDistanceCache.Clear(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) + 0x18));
            L_1EC0920:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1EC0930;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1EC0930:
            if (1 != 0) goto L_1EC094C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_1EC094C:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1EC0960;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1EC0960:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC0CA8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2E0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2E0);
                goto L_1EC0CA8;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2E0));
            local_b0 = local_10;
            local_c0 = local_20;
            x0 = t3;
            x22 = &slot(methodof(System.Nullable<float>..ctor()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_1EC09C0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EC0A4C;
            }
            if (x26 == 0) {
                x0 = t4;
                goto L_1EC0CA0;
            }
            if (MEM64(x26 + 0x190) == 0) {
                x0 = t4;
                goto L_1EC0CA4;
            }
            if (MEM8(MEM64(x26 + 0x190) + 0x28) == 0) {
                x0 = t4;
                goto L_1EC09C0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x26 + 0x190) + 0x60);
                goto L_1EC09FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(x26 + 0x190) + 0x60);
            L_1EC09FC:
            t5 = UnityEngine.Object.op_Equality(x21, unit);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1EC09C0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x26 + 0x110);
                goto L_1EC0A24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x26 + 0x110);
            L_1EC0A24:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1EC09C0;
            }
            if (MEM64(x26 + 0x110) == 0) {
                x0 = MEM64(x26 + 0x110);
                goto L_1EC0CAC;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(MEM64(x26 + 0x110));
            goto L_1EC09C0;
            L_1EC0A4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            L_1EC0A58:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                goto L_1EC0A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(unit + 0x20);
            L_1EC0A6C:
            t7 = UnityEngine.Object.op_Inequality(previousSector, x21);
            if ((t7 & 1) == 0) goto L_1EC0C80;
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsStaticOrTreatAsStatic(unit);
            if ((t8 & 1) == 0) goto L_1EC0C80;
            t9 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
            if ((t9 & 1) == 0) goto L_1EC0C80;
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1EC0AB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1EC0AB0:
            if (1 != 0) goto L_1EC0ACC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_1EC0ACC:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1EC0AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1EC0AE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x23 = x22;
                goto L_1EC0CA8;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                x23 = x22;
                goto L_1EC0CA8;
            }
            t10 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_90 = local_10;
            local_a0 = local_20;
            x0 = t10;
            x22 = 0x7f7fffff;
            x23 = x22;
            L_1EC0B20:
            t11 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1EC0C6C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1EC0B44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1EC0B44:
            t12 = UnityEngine.Object.op_Inequality(previousSector, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1EC0B20;
            }
            if (previousSector == 0) {
                x0 = t12;
                goto L_1EC0CB0;
            }
            t13 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(previousSector);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1EC0B20;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(previousSector + 0xA0);
                goto L_1EC0B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(previousSector + 0xA0);
            L_1EC0B80:
            t14 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1EC0B20;
            }
            local_10 = 0;
            System.Nullable<float>.ctor((sp + 0x10), MEM64(x23));
            if (MEM64(previousSector + 0xA0) == 0) {
                x21 = MEM64(previousSector + 0xA0);
                goto L_1EC0CB4;
            }
            t15 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(previousSector + 0xA0), unit, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                x21 = MEM64(previousSector + 0xA0);
                goto L_1EC0B20;
            }
            local_48 = 0;
            System.Nullable<float>.ctor((sp + 0x48), MEM64(x23));
            if (MEM64(previousSector + 0xA0) == 0) {
                x21 = MEM64(previousSector + 0xA0);
                goto L_1EC0CB8;
            }
            t16 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(MEM64(previousSector + 0xA0), unit, 0);
            local_50 = 0;
            local_58 = local_18;
            local_70 = local_30;
            local_80 = local_40;
            if (0 == 0) {
                x0 = t16;
                x21 = MEM64(previousSector + 0xA0);
                goto L_1EC0B20;
            }
            if (MEM64(previousSector + 0xA0) == 0) {
                x0 = MEM64(previousSector + 0xA0);
                x21 = MEM64(previousSector + 0xA0);
                goto L_1EC0CBC;
            }
            t17 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(previousSector + 0xA0), unit, 1);
            t18 = System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((sp + 0x50));
            if (MEM64(previousSector + 0xA0) == 0) {
                x0 = t18;
                x20 = MEM64(previousSector + 0xA0);
                x21 = MEM64(previousSector + 0xA0);
                goto L_1EC0CC0;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.OverrideTimeOfDiscovery(MEM64(previousSector + 0xA0), unit, 0);
            x21 = MEM64(previousSector + 0xA0);
            goto L_1EC0B20;
            L_1EC0C6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            L_1EC0C80:
            return;
            L_1EC0CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC0CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC0CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC0CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC0CB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC0CB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC0CB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC0CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC0CC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EC0D1C;
            L_1EC0D1C:
            if (x1 != 1) {
                x26 = x0;
                goto L_1EC0D5C;
            }
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (MEM64(t19) == 0) goto L_1EC0C80;
            il2cpp_helper_0xAF5570(MEM64(t19));
            x26 = x0;
            L_1EC0D5C:
            x19 = 0;
            goto L_1EC0D68;
            L_1EC0D68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (x19 == 0) goto L_1EC0DE4;
            il2cpp_helper_0xAF5570(x19);
            goto L_1EC0D94;
            L_1EC0D94:
            if (x1 != 1) {
                x26 = x0;
                goto L_1EC0DC8;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            if (MEM64(t21) == 0) goto L_1EC0A58;
            il2cpp_helper_0xAF5570(MEM64(t21));
            x26 = x0;
            L_1EC0DC8:
            x21 = 0;
            goto L_1EC0DD4;
            L_1EC0DD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            if (x21 != 0) goto L_1EC0DEC;
            L_1EC0DE4:
            _Unwind_Resume(x26);
            L_1EC0DEC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
