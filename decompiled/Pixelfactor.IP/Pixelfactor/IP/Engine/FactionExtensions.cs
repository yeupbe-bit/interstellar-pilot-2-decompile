// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1279
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class FactionExtensions
    {
        // ---- Fields ----
        private static List<Faction> tempFactionCache; // 0x0

        // ---- Methods ----

        // RVA: 0x1F72398 Offset: 0x1F72398
        public static bool IsHostileToAll(Faction faction)
        {
            if ((*(0x3B0AF0B) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F723C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF0B) = 1;
            L_1F723C4:
            if (faction == 0) goto L_1F72428;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x1A0);
                goto L_1F723E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x1A0);
            L_1F723E4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F72418;
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = t1;
                goto L_1F72428;
            }
            if (MEM64(MEM64(faction + 0x1A0) + 0xE0) == 0) {
                x0 = t1;
                goto L_1F72428;
            }
            x0 = (MEM8(MEM64(MEM64(faction + 0x1A0) + 0xE0) + 0x4C) != 0 ? 1 : 0);
            goto L_1F7241C;
            L_1F72418:
            x0 = 0;
            L_1F7241C:
            return x0;
            L_1F72428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7242C Offset: 0x1F7242C
        public static void MakePeaceWithAllEnemiesOneWay(Faction faction)
        {
            if ((*(0x3B0AF0C) & 1) != 0) {
                x19 = faction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_1F724F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF0C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_1F724F8:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F72518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F72518:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F72718;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1F72548;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1F72548:
            if (faction == 0) goto L_1F72718;
            if (MEM64(faction + 0x170) == 0) {
                x0 = MEM64(faction + 0x170);
                goto L_1F72718;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x170));
            local_30 = local_0;
            local_40 = local_10;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<Faction>.Add()));
            L_1F725B0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F72678;
            }
            if (x29 == 0) {
                x0 = t2;
                goto L_1F72700;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = local_b28;
                goto L_1F725DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = local_b28;
            L_1F725DC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F725B0;
            }
            if (local_b18 != 1) {
                x0 = t3;
                goto L_1F725B0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F72610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F72610:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F72708;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x1 = local_b28;
                goto L_1F72710;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x1 = local_b28;
                x9 = MEM64(x28);
                goto L_1F72664;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = local_b28;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), local_b28);
            goto L_1F725B0;
            L_1F72664:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_1F725B0;
            L_1F72678:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1F72684:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F72698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F72698:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F72718;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x0 + 0xB8)));
            x0 = t4;
            L_1F726B0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F726D4;
            }
            Pixelfactor.IP.Engine.Factions.Faction.MakePeace(faction, 0);
            goto L_1F726B0;
            L_1F726D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_1F726E0:
            return;
            L_1F72700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F72708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F72710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x26 = x21;
            L_1F72718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7273C;
            L_1F7273C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F72770;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t6) == 0) goto L_1F72684;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F72770:
            x21 = 0;
            goto L_1F7277C;
            L_1F7277C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x21 == 0) goto L_1F727E4;
            il2cpp_helper_0xAF5570(x21);
            if (x1 != 1) {
                x20 = x0;
                goto L_1F727C8;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t8) == 0) goto L_1F726E0;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_1F727C8:
            x19 = 0;
            goto L_1F727D4;
            L_1F727D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x19 != 0) goto L_1F727EC;
            L_1F727E4:
            _Unwind_Resume(x20);
            L_1F727EC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F727F8 Offset: 0x1F727F8
        public static int GetCountOfStationPurpose(Faction faction, StationPurpose stationPurpose)
        {
            if ((*(0x3B0AF0D) & 1) != 0) {
                x0 = faction;
                x1 = stationPurpose;
                x19 = faction;
                x20 = stationPurpose;
                goto L_1F72864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF0D) = 1;
            L_1F72864:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1F72958;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t1 == 0) goto L_1F72930;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F728C4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F72920;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = 0x3b0a000;
                goto L_1F728E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = 0x3b0a000;
            L_1F728E8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F728C4;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_1F72950;
            }
            if (MEM8(x21 + 0x30) == 0) {
                x0 = t4;
                goto L_1F728C4;
            }
            if (MEM64(x21 + 0xE0) == 0) {
                x0 = t4;
                goto L_1F72954;
            }
            x0 = t4;
            x19 = (MEM32(MEM64(x21 + 0xE0) + 0x38) == stationPurpose ? (x19 + 1) : x19);
            goto L_1F728C4;
            L_1F72920:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1F72934;
            L_1F72930:
            x19 = 0;
            L_1F72934:
            return x19;
            L_1F72950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F72954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F72958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7296C;
            L_1F7296C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F729A0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F72934;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1F729A0:
            x21 = 0;
            goto L_1F729AC;
            L_1F729AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F729C4;
            _Unwind_Resume(x20);
            L_1F729C4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F729D0 Offset: 0x1F729D0
        public static Faction GetFirstAlliedFaction(Faction faction)
        {
            if ((*(0x3B0AF0E) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F72A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF0E) = 1;
            L_1F72A34:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (faction == 0) goto L_1F72B00;
            if (MEM64(faction + 0x170) == 0) {
                x0 = MEM64(faction + 0x170);
                goto L_1F72B00;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x170));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F72A74:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F72ACC;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1F72AFC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x28);
                goto L_1F72AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x28);
            L_1F72AA0:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F72A74;
            }
            if (MEM32(x23 + 0x18) != 1) {
                x0 = t3;
                goto L_1F72A74;
            }
            x0 = t3;
            x19 = MEM64(x23 + 0x28);
            x21 = 4;
            goto L_1F72AD4;
            L_1F72ACC:
            x19 = 0;
            x21 = 5;
            L_1F72AD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F72AE0:
            return (x21 == 4 ? x19 : 0);
            L_1F72AFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F72B00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F72B10;
            L_1F72B10:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F72B50;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F72B58;
            }
            x19 = 0;
            x21 = 0;
            goto L_1F72AE0;
            L_1F72B50:
            x20 = 0;
            goto L_1F72B64;
            L_1F72B58:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F72B64:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F72B84;
            _Unwind_Resume(x19);
            L_1F72B84:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F72B90 Offset: 0x1F72B90
        public static void LoseOwnershipOfAllCargo(Faction faction)
        {
            if ((*(0x3B0AF0F) & 1) != 0) {
                x19 = faction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_1F72BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0AF0F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_1F72BC4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F72BD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F72BD4:
        }

        // RVA: 0x1F72BE8 Offset: 0x1F72BE8
        public static void LoseOwnershipOfAllUnitsOfType(Faction faction, UnitType unitType)
        {
            if ((*(0x3B0AF10) & 1) != 0) {
                x0 = faction;
                x1 = unitType;
                x19 = unitType;
                x20 = faction;
                goto L_1F72C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF10) = 1;
            L_1F72C28:
            if (faction == 0) goto L_1F72CE8;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, unitType);
            if (t1 == 0) goto L_1F72CD4;
            t2 = System.Collections.Generic.List<object>.ToArray(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F72CE8;
            }
            if (MEM64(t2 + 0x18) < 1) goto L_1F72CD4;
            x0 = t2;
            x19 = t2;
            x21 = 0;
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = (t2 + 0x20);
            x8 = (MEM64(t2 + 0x18) & 0xffffffff);
            L_1F72C78:
            if (x21 >= x8) goto L_1F72CE4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x23[x21]);
                goto L_1F72C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x23[x21]);
            L_1F72C94:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F72CC4;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F72CE8;
            }
            if (MEM8(x20 + 0x30) == 0) {
                x0 = t3;
                goto L_1F72CC4;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(x20, 0);
            L_1F72CC4:
            if ((x21 + 1) < MEM32(x19 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1F72C78;
            }
            L_1F72CD4:
            return;
            L_1F72CE4:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F72CE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F72CEC Offset: 0x1F72CEC
        public static void DiscoverOwnUnits(Faction faction)
        {
            if ((*(0x3B0AF11) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F72D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF11) = 1;
            L_1F72D50:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1F72E30;
            if (MEM64(faction + 0x1F8) == 0) {
                x0 = MEM64(faction + 0x1F8);
                goto L_1F72E30;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(faction + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F72DA0:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F72E08;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                goto L_1F72DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0a000;
            L_1F72DC4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F72DA0;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F72E28;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F72DA0;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1F72E2C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(faction + 0xA0), x20, 1);
            x0 = t5;
            goto L_1F72DA0;
            L_1F72E08:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F72E14:
            return;
            L_1F72E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F72E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F72E30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F72E4C;
            L_1F72E4C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F72E80;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F72E14;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1F72E80:
            x20 = 0;
            goto L_1F72E8C;
            L_1F72E8C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F72EA4;
            _Unwind_Resume(x19);
            L_1F72EA4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F72EB0 Offset: 0x1F72EB0
        public static double GetTimeSinceSpawn(Faction faction)
        {
            if (faction == 0) {
                x0 = faction;
                goto L_1F72ED4;
            }
            if (MEM64(faction + 0x198) == 0) goto L_1F72ED4;
            return faction;
            L_1F72ED4:
            IL2CPP_THROW_NULL_REFERENCE(faction);
        }

        // RVA: 0x1F72ED8 Offset: 0x1F72ED8
        public static string GetPowerLevelDescription(Faction faction)
        {
            if ((*(0x3B0AF12) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F72F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF12) = 1;
            L_1F72F10:
            if (faction == 0) goto L_1F72FC4;
            if (MEM64(faction + 0x198) == 0) {
                x0 = MEM64(faction + 0x198);
                goto L_1F72FC4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(faction + 0x198));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F72FC4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(t1 + 0x2F8);
                goto L_1F72F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(t1 + 0x2F8);
            L_1F72F48:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F72FB4;
            if (MEM64(x20 + 0x2F8) == 0) {
                x0 = t2;
                goto L_1F72FC4;
            }
            if (MEM64(MEM64(x20 + 0x2F8) + 0x18) == 0) goto L_1F72FB4;
            if (MEM64(MEM64(MEM64(x20 + 0x2F8) + 0x18) + 0x18) == 0) goto L_1F72FB4;
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(faction);
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x19 = t3;
                x20 = MEM64(x20 + 0x2F8);
                goto L_1F72FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x19 = t3;
            x20 = MEM64(x20 + 0x2F8);
            L_1F72FA0:
            return Pixelfactor.IP.Engine.FactionExtensions.GetWealthDescription(x20, x19); // tail call
            L_1F72FB4:
            return 0;
            L_1F72FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73028 Offset: 0x1F73028
        public static string GetWealthLevelDescription(Faction faction)
        {
            if ((*(0x3B0AF13) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F73060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF13) = 1;
            L_1F73060:
            if (faction == 0) goto L_1F73104;
            if (MEM64(faction + 0x198) == 0) {
                x0 = MEM64(faction + 0x198);
                goto L_1F73104;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(faction + 0x198));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F73104;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(t1 + 0x2F0);
                goto L_1F73098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(t1 + 0x2F0);
            L_1F73098:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F730F4;
            if (MEM64(x20 + 0x2F0) == 0) {
                x0 = t2;
                goto L_1F73104;
            }
            if (MEM64(MEM64(x20 + 0x2F0) + 0x18) == 0) goto L_1F730F4;
            if (MEM64(MEM64(MEM64(x20 + 0x2F0) + 0x18) + 0x18) == 0) goto L_1F730F4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x19 = MEM64(faction + 0x160);
                x20 = MEM64(x20 + 0x2F0);
                goto L_1F730E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x19 = MEM64(faction + 0x160);
            x20 = MEM64(x20 + 0x2F0);
            L_1F730E0:
            return Pixelfactor.IP.Engine.FactionExtensions.GetWealthDescription(x20, x19); // tail call
            L_1F730F4:
            return 0;
            L_1F73104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F72FC8 Offset: 0x1F72FC8
        private static string GetWealthDescription(WealthLevels levels, long credits)
        {
            if (levels == 0) {
                x0 = levels;
                x1 = credits;
                goto L_1F73024;
            }
            if (MEM64(levels + 0x18) == 0) goto L_1F73024;
            if (MEM32(MEM64(levels + 0x18) + 0x18) == 0) goto L_1F73014;
            x10 = 0;
            x11 = (MEM32(MEM64(levels + 0x18) + 0x18) - 1);
            x8 = MEM64(levels + 0x18);
            x9 = MEM32(MEM64(levels + 0x18) + 0x18);
            L_1F72FE8:
            if (MEM64((x8 + x10) + 0x20) == 0) goto L_1F73024;
            if (x10 >= x11) {
                x12 = MEM64((x8 + x10) + 0x20);
                goto L_1F73018;
            }
            if (MEM64(MEM64((x8 + x10) + 0x20) + 0x18) >= credits) {
                x12 = MEM64((x8 + x10) + 0x20);
                goto L_1F73018;
            }
            if ((x10 + 1) < x9) {
                x10 = (x10 + 1);
                x12 = MEM64((x8 + x10) + 0x20);
                goto L_1F72FE8;
            }
            L_1F73014:
            il2cpp_helper_0xB0EBC8(levels);
            L_1F73018:
            return MEM64(x12 + 0x20);
            L_1F73024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73108 Offset: 0x1F73108
        public static void UndockAllUnits(Faction faction)
        {
            if ((*(0x3B0AF14) & 1) != 0) {
                x19 = faction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_1F7313C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0AF14) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_1F7313C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F7314C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F7314C:
            Pixelfactor.IP.Engine.FactionExtensions.UndockUnits(faction, 1);
        }

        // RVA: 0x1F7316C Offset: 0x1F7316C
        private static void UndockUnits(Faction faction, UnitType unitType)
        {
            if ((*(0x3B0AF15) & 1) != 0) {
                x0 = faction;
                x1 = unitType;
                x19 = unitType;
                x20 = faction;
                x21 = 0x3b0a000;
                goto L_1F731D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF15) = 1;
            x21 = 0x3b0a000;
            L_1F731D4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1F732D0;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, unitType);
            if (t1 == 0) goto L_1F732B4;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F73230:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F732A8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F73254;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F73254:
            t4 = UnityEngine.Object.op_Inequality(unitType, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F73230;
            }
            if (unitType == 0) {
                x0 = t4;
                goto L_1F732C8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(unitType + 0x88);
                goto L_1F73280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(unitType + 0x88);
            L_1F73280:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F73230;
            }
            if (MEM64(unitType + 0x88) == 0) {
                x0 = MEM64(unitType + 0x88);
                goto L_1F732CC;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.UndockAllDockedUnits(MEM64(unitType + 0x88));
            x0 = t6;
            goto L_1F73230;
            L_1F732A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F732B4:
            return;
            L_1F732C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F732CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F732D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F732F0;
            L_1F732F0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F73324;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1F732B4;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1F73324:
            x20 = 0;
            goto L_1F73330;
            L_1F73330:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F73348;
            _Unwind_Resume(x19);
            L_1F73348:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F73354 Offset: 0x1F73354
        public static void DestroyInvalidMissionSpecs(Faction faction)
        {
            if ((*(0x3B0AF16) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F73390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.get_Item()));
            *(0x3B0AF16) = 1;
            L_1F73390:
            if (faction == 0) goto L_1F733F0;
            if (MEM64(faction + 0x1B8) == 0) {
                x0 = MEM64(faction + 0x1B8);
                goto L_1F733F0;
            }
            x0 = MEM64(faction + 0x1B8);
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<MissionSpec>.get_Item()));
            L_1F733A8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F733F4;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F733F0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x178))(t1, MEM64(MEM64(t1) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) != 0) goto L_1F733E4;
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SafeDestroy(t1);
            L_1F733E4:
            if (MEM64(faction + 0x1B8) != 0) {
                x0 = MEM64(faction + 0x1B8);
                x20 = (x20 + 1);
                goto L_1F733A8;
            }
            x0 = MEM64(faction + 0x1B8);
            L_1F733F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F733F4:
            return;
        }

        // RVA: 0x1F73404 Offset: 0x1F73404
        public static int GetStationCountExcludingDefence(Faction faction)
        {
            if ((*(0x3B0AF17) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F73468;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF17) = 1;
            L_1F73468:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1F73558;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t1 == 0) goto L_1F73534;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F734C8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F73524;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                goto L_1F734EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0a000;
            L_1F734EC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F734C8;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1F73550;
            }
            if (MEM8(x20 + 0x30) == 0) {
                x0 = t4;
                goto L_1F734C8;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t4;
                goto L_1F73554;
            }
            x0 = t4;
            x19 = (MEM32(MEM64(x20 + 0xE0) + 0x38) != 0x40 ? (x19 + 1) : x19);
            goto L_1F734C8;
            L_1F73524:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1F73538;
            L_1F73534:
            x19 = 0;
            L_1F73538:
            return x19;
            L_1F73550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F73554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F73558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7356C;
            L_1F7356C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F735A8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F73538;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1F735A8:
            x21 = 0;
            goto L_1F735B4;
            L_1F735B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F735D4;
            _Unwind_Resume(x20);
            L_1F735D4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F735E0 Offset: 0x1F735E0
        public static void CopyPersonalityTo(Faction faction, Faction otherFaction)
        {
            if (faction == 0) {
                x0 = faction;
                x1 = otherFaction;
                goto L_1F73604;
            }
            if (otherFaction == 0) goto L_1F73604;
            MEM64((otherFaction + 0x14c)) = MEM64((faction + 0x14c));
            return;
            L_1F73604:
            IL2CPP_THROW_NULL_REFERENCE(faction);
        }

        // RVA: 0x1F73608 Offset: 0x1F73608
        public static bool IsHostileTo(Faction faction, Fleet fleet)
        {
            if ((*(0x3B0AF18) & 1) != 0) {
                x1 = fleet;
                x19 = faction;
                x20 = fleet;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F73644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF18) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F73644:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F73654;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F73654:
            t1 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t1 & 1) == 0) goto L_1F7368C;
            if (fleet == 0) {
                x0 = t1;
                goto L_1F736A0;
            }
            if (faction == 0) {
                x0 = t1;
                goto L_1F736A0;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(faction, MEM64(fleet + 0x148)); // tail call
            L_1F7368C:
            return 0;
            L_1F736A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F736A4 Offset: 0x1F736A4
        public static int GetCountOfDockedShips(Faction faction)
        {
            if ((*(0x3B0AF19) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F73708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF19) = 1;
            L_1F73708:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (faction == 0) goto L_1F737DC;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 1);
            if (t1 == 0) goto L_1F737BC;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            x0 = t2;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F73758:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F737AC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                goto L_1F7377C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0a000;
            L_1F7377C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F73758;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1F737D8;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x20);
            x0 = t5;
            x19 = (x19 + (t5 & 1));
            goto L_1F73758;
            L_1F737AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            goto L_1F737C0;
            L_1F737BC:
            x19 = 0;
            L_1F737C0:
            return x19;
            L_1F737D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F737DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F737F0;
            L_1F737F0:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F7382C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1F737C0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F7382C:
            x21 = 0;
            goto L_1F73838;
            L_1F73838:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F73858;
            _Unwind_Resume(x20);
            L_1F73858:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F73864 Offset: 0x1F73864
        public static string GetDescriptiveFactionName(Faction faction, bool shortName)
        {
            if ((*(0x3B0AF1A) & 1) != 0) {
                x0 = faction;
                x1 = shortName;
                x19 = faction;
                x20 = shortName;
                goto L_1F738B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            IL2CPP_RUNTIME_CLASS_INIT("Freelance " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Bandit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Outlaw" /* string literal */);
            *(0x3B0AF1A) = 1;
            L_1F738B8:
            if (faction == 0) goto L_1F73970;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            if ((t1 & 1) == 0) goto L_1F738EC;
            if (MEM32(faction + 0x1B4) == 0x40) goto L_1F73910;
            if (MEM32(faction + 0x1B4) != 0x800) goto L_1F73928;
            x8 = &slot("Outlaw" /* string literal */);
            goto L_1F73918;
            L_1F738EC:
            if ((shortName & 1) == 0) goto L_1F73904;
            return Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(faction); // tail call
            L_1F73904:
            return Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(faction); // tail call
            L_1F73910:
            x8 = &slot("Bandit" /* string literal */);
            L_1F73918:
            return MEM64(x8);
            L_1F73928:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.Faction) + 0xE0) != 0) {
                x20 = &slot("Freelance " /* string literal */);
                goto L_1F73948;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            x20 = &slot("Freelance " /* string literal */);
            L_1F73948:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetFactionTypeDescription(faction);
            return System.String.Concat(MEM64(x20), t2); // tail call
            L_1F73970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73974 Offset: 0x1F73974
        public static string GetDescriptiveFactionNameIncludingPilotName(Faction faction, bool shortName)
        {
            if ((*(0x3B0AF1B) & 1) != 0) {
                x0 = faction;
                x1 = shortName;
                x19 = shortName;
                x20 = faction;
                goto L_1F739FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            IL2CPP_RUNTIME_CLASS_INIT(" (Mercenary)" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (Bandit)" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (Freelance " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (Equip. Dealer)" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (Outlaw)" /* string literal */);
            *(0x3B0AF1B) = 1;
            L_1F739FC:
            if (faction == 0) goto L_1F73B24;
            if ((shortName & 1) == 0) {
                x0 = faction;
                x1 = 0;
                goto L_1F73A14;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(faction);
            x0 = t1;
            goto L_1F73A18;
            L_1F73A14:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x0);
            x0 = t2;
            L_1F73A18:
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            if ((t3 & 1) == 0) goto L_1F73A54;
            if (MEM32(faction + 0x1B4) <= 0x200) {
                x21 = x0;
                x8 = MEM32(faction + 0x1B4);
                goto L_1F73A70;
            }
            if (MEM32(faction + 0x1B4) == 0x400) {
                x21 = x0;
                goto L_1F73ACC;
            }
            if (MEM32(faction + 0x1B4) != 0x800) {
                x21 = x0;
                goto L_1F73A8C;
            }
            x21 = x0;
            x8 = &slot(" (Outlaw)" /* string literal */);
            goto L_1F73AE0;
            L_1F73A54:
            return Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(faction, (shortName & 1)); // tail call
            L_1F73A70:
            if (x8 == 0x40) goto L_1F73AD8;
            if (x8 != 0x200) goto L_1F73A8C;
            x8 = &slot(" (Equip. Dealer)" /* string literal */);
            goto L_1F73AE0;
            L_1F73A8C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.Faction) + 0xE0) != 0) goto L_1F73AA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            L_1F73AA4:
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetFactionTypeDescription(faction);
            if ((shortName & 1) == 0) {
                x22 = &slot(")" /* string literal */);
                goto L_1F73AFC;
            }
            x22 = &slot(")" /* string literal */);
            x8 = &slot(" (" /* string literal */);
            goto L_1F73B04;
            L_1F73ACC:
            x8 = &slot(" (Mercenary)" /* string literal */);
            goto L_1F73AE0;
            L_1F73AD8:
            x8 = &slot(" (Bandit)" /* string literal */);
            L_1F73AE0:
            return System.String.Concat(x21, MEM64(x8)); // tail call
            L_1F73AFC:
            x8 = &slot(" (Freelance " /* string literal */);
            L_1F73B04:
            return System.String.Concat(x21, MEM64(x8), 0, MEM64(x22)); // tail call
            L_1F73B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73B28 Offset: 0x1F73B28
        public static string GetHomeSectorNameForPlayer(Faction faction)
        {
            if ((*(0x3B0AF1C) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F73B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unknown sector" /* string literal */);
            *(0x3B0AF1C) = 1;
            L_1F73B6C:
            if (faction == 0) goto L_1F73BE4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x70);
                goto L_1F73B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x70);
            L_1F73B8C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F73BAC;
            x8 = &slot("-" /* string literal */);
            goto L_1F73BD4;
            L_1F73BAC:
            t2 = Pixelfactor.IP.Engine.SectorExtensions.IsDiscoveredByLocalFaction(MEM64(faction + 0x70));
            if ((t2 & 1) == 0) goto L_1F73BCC;
            if (MEM64(faction + 0x70) == 0) {
                x0 = t2;
                goto L_1F73BE4;
            }
            x8 = (MEM64(faction + 0x70) + 0xb0);
            goto L_1F73BD4;
            L_1F73BCC:
            x8 = &slot("Unknown sector" /* string literal */);
            L_1F73BD4:
            return MEM64(x8);
            L_1F73BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73BE8 Offset: 0x1F73BE8
        public static int GetMaxJumpDistanceFromHomeSector(Faction faction)
        {
            if ((*(0x3B0AF1D) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F73C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF1D) = 1;
            L_1F73C14:
            if (faction == 0) goto L_1F73C74;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x110);
                goto L_1F73C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x110);
            L_1F73C34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F73C64;
            if (MEM64(faction + 0x110) == 0) {
                x0 = t1;
                goto L_1F73C74;
            }
            x0 = (MEM32(MEM64(faction + 0x110) + 0x64) >= 0 ? MEM32(MEM64(faction + 0x110) + 0x64) : 0x63);
            goto L_1F73C68;
            L_1F73C64:
            x0 = 0x63;
            L_1F73C68:
            return x0;
            L_1F73C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73C78 Offset: 0x1F73C78
        public static bool IsBanditOrOutlaw(Faction faction)
        {
            if (faction == 0) {
                x0 = faction;
                goto L_1F73CA4;
            }
            if (MEM32(faction + 0x1B4) != 0x40) {
                x8 = MEM32(faction + 0x1B4);
                goto L_1F73C94;
            }
            x0 = 1;
            goto L_1F73C9C;
            L_1F73C94:
            x0 = (x8 == 0x800 ? 1 : 0);
            L_1F73C9C:
            return x0;
            L_1F73CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73CA8 Offset: 0x1F73CA8
        public static Color GetFactionHostilityColor(Faction faction1, Faction faction2)
        {
            if ((*(0x3B0AF1E) & 1) != 0) {
                x1 = faction2;
                x19 = faction2;
                x20 = faction1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F73CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AF1E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F73CE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F73CF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F73CF4:
            if (*(0x3B067FB) != 0) goto L_1F73D14;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F73D14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F73D28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F73D28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F73D50;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(MEM64(MEM64(x0 + 0xB8) + 0x10), faction1, faction2); // tail call
            L_1F73D50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73D54 Offset: 0x1F73D54
        public static bool IsCivilianOrVirtuous(Faction faction)
        {
            if (faction == 0) {
                x0 = faction;
                goto L_1F73D88;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(faction);
            if ((t1 & 1) == 0) {
                x19 = faction;
                goto L_1F73D74;
            }
            x0 = 1;
            goto L_1F73D80;
            L_1F73D74:
            x0 = (MEM32(faction + 0x150) >= 0 ? 1 : 0);
            L_1F73D80:
            return x0;
            L_1F73D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73D8C Offset: 0x1F73D8C
        public static bool IsNormallyOpposedTo(Faction faction, Faction otherFaction)
        {
            if ((*(0x3B0AF1F) & 1) != 0) {
                x1 = otherFaction;
                x19 = otherFaction;
                x20 = faction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_1F73DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0AF1F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_1F73DC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F73DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F73DD8:
            if (faction == 0) goto L_1F73EAC;
            if (MEM32(faction + 0x1B4) == 0x800) goto L_1F73DF0;
            if (MEM32(faction + 0x1B4) != 0x40) goto L_1F73E0C;
            L_1F73DF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F73E00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F73E00:
            t1 = Pixelfactor.IP.Engine.FactionExtensions.IsCivilianOrVirtuous(otherFaction);
            if ((t1 & 1) != 0) goto L_1F73E50;
            L_1F73E0C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F73E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F73E1C:
            if (otherFaction == 0) goto L_1F73EAC;
            if (MEM32(otherFaction + 0x1B4) == 0x800) goto L_1F73E34;
            if (MEM32(otherFaction + 0x1B4) != 0x40) goto L_1F73E58;
            L_1F73E34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F73E44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F73E44:
            t2 = Pixelfactor.IP.Engine.FactionExtensions.IsCivilianOrVirtuous(faction);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F73E58;
            }
            L_1F73E50:
            x0 = 1;
            goto L_1F73E9C;
            L_1F73E58:
            if (MEM32(faction + 0x150) >= *(0x2ADDD78)) {
                f1 = MEM32(otherFaction + 0x150);
                x8 = 0x2b42000;
                goto L_1F73E90;
            }
            x0 = ((MEM32(faction + 0x150) <= *(0x2B421DC) ? 1 : 0) & (MEM32(otherFaction + 0x150) >= *(0x2ADDD78) ? 1 : 0));
            goto L_1F73E9C;
            L_1F73E90:
            x0 = (f1 <= MEM32(x8 + 0x1DC) ? 1 : 0);
            L_1F73E9C:
            return x0;
            L_1F73EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F73EB0 Offset: 0x1F73EB0
        public static void RepairAllUnits(Faction faction)
        {
            if ((*(0x3B0AF20) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1F73F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            *(0x3B0AF20) = 1;
            L_1F73F0C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1F74000;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 1);
            if (t1 == 0) {
                x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
                x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
                x24 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
                goto L_1F73F8C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            L_1F73F60:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F73F80;
            }
            Pixelfactor.IP.Testing.DamageTestHelper.FullyRestoreUnitHealth(local_18);
            goto L_1F73F60;
            L_1F73F80:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F73F8C:
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t4 == 0) goto L_1F73FE8;
            t5 = System.Collections.Generic.List<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_1F73FBC:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F73FDC;
            }
            Pixelfactor.IP.Testing.DamageTestHelper.FullyRestoreUnitHealth(local_18);
            goto L_1F73FBC;
            L_1F73FDC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F73FE8:
            return;
            L_1F74000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7400C;
            L_1F7400C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F74040;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1F73FE8;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_1F74040:
            x19 = 0;
            goto L_1F7404C;
            L_1F7404C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_1F740B4;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x20 = x0;
                goto L_1F74098;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1F73F8C;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_1F74098:
            x21 = 0;
            goto L_1F740A4;
            L_1F740A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F740BC;
            L_1F740B4:
            _Unwind_Resume(x20);
            L_1F740BC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F740C8 Offset: 0x1F740C8
        private static void .cctor()
        {
            if ((*(0x3B0AF21) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_1F74110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0AF21) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_1F74110:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F7415C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xB8), x0); // tail call
            return;
            L_1F7415C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
