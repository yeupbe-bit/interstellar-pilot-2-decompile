// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveObjectives
// TypeDefIndex: 1849
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveObjectives
{
    public static class CollectCargoHelper
    {
        // ---- Methods ----

        // RVA: 0x2086DA8 Offset: 0x2086DA8
        public static bool CheckFullCargoBay(Fleet fleet, float carogFullThreshold)
        {
            if ((*(0x3B0B7F6) & 1) != 0) {
                f8 = f0;
                x0 = fleet;
                x1 = carogFullThreshold;
                x19 = fleet;
                goto L_2086E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B7F6) = 1;
            f8 = f0;
            L_2086E18:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_2086F70;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_2086F70;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            f10 = 0;
            f9 = 0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2086E70:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2086F34;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2086E94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2086E94:
            t3 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2086E70;
            }
            if (fleet == 0) {
                x0 = t3;
                goto L_2086F68;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x188);
                goto L_2086EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(fleet + 0x188);
            L_2086EC0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2086E70;
            }
            if (MEM64(fleet + 0x188) == 0) {
                x0 = t4;
                goto L_2086F6C;
            }
            if (MEM8(MEM64(fleet + 0x188) + 0x30) == 0) {
                x0 = t4;
                goto L_2086E70;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x160);
                goto L_2086EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(fleet + 0x160);
            L_2086EF8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2086E70;
            }
            if (MEM64(fleet + 0xC8) == 0) {
                x0 = MEM64(fleet + 0xC8);
                goto L_2086F74;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(MEM64(fleet + 0xC8));
            if (MEM64(fleet + 0xC8) == 0) {
                f10 = (f10 + t6);
                goto L_2086F78;
            }
            f10 = (f10 + t6);
            f9 = (f9 + MEM32(MEM64(fleet + 0xC8) + 0x30));
            goto L_2086E70;
            L_2086F34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2086F40:
            return ((f9 / f10) > f8 ? 1 : 0);
            L_2086F68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2086F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2086F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2086F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2086F78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2086FA8;
            L_2086FA8:
            if (x1 != 1) {
                x19 = x0;
                goto L_2086FDC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_2086F40;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_2086FDC:
            x20 = 0;
            goto L_2086FE8;
            L_2086FE8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2087000;
            _Unwind_Resume(x19);
            L_2087000:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208700C Offset: 0x208700C
        public static bool IsCargoOwnershipCompatible(CargoOwnership cargoOwnership, CollectCargoOwnerMode collectionMode)
        {
            if (collectionMode == 2) goto L_2087028;
            if (cargoOwnership == 2) goto L_2087028;
            if (cargoOwnership == 1) {
                x1 = collectionMode;
                goto L_2087030;
            }
            if (cargoOwnership != 0) goto L_208703C;
            L_2087028:
            return 1;
            L_2087030:
            return (collectionMode == 3 ? 1 : 0);
            L_208703C:
            return 0;
        }

        // RVA: 0x2087044 Offset: 0x2087044
        public static CargoOwnership CalculateCargoOwnership(Cargo cargo, Faction ourFaction)
        {
            if ((*(0x3B0B7F7) & 1) != 0) {
                x0 = cargo;
                x1 = ourFaction;
                x19 = ourFaction;
                x20 = cargo;
                goto L_2087074;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B7F7) = 1;
            L_2087074:
            if (cargo == 0) goto L_2087110;
            if (MEM64(cargo + 0x40) == 0) goto L_2087110;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(cargo + 0x40) + 0xA8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_208709C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(cargo + 0x40) + 0xA8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_208709C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20870B8;
            x0 = 0;
            goto L_2087104;
            L_20870B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20870C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20870C8:
            t2 = UnityEngine.Object.op_Equality(x20, ourFaction);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20870E4;
            }
            x0 = 2;
            goto L_2087104;
            L_20870E4:
            if (ourFaction == 0) goto L_2087110;
            t3 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(ourFaction, x20);
            x0 = ((t3 & 1) == 0 ? 3 : (0 + 1));
            L_2087104:
            return x0;
            L_2087110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
