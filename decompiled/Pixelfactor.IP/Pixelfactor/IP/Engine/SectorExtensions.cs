// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1131
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class SectorExtensions
    {
        // ---- Methods ----

        // RVA: 0x1F29600 Offset: 0x1F29600
        public static bool IsDiscoveredByLocalFaction(Sector sector)
        {
            if ((*(0x3B0ABFC) & 1) != 0) {
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F29640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABFC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F29640:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F29650;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F29650:
            if (*(0x3B067FB) != 0) goto L_1F29670;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F29670:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F29684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F29684:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F296FC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F296B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F296B8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F296EC;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F296FC;
            }
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1F296FC;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(x20 + 0xA0), sector); // tail call
            L_1F296EC:
            return 0;
            L_1F296FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F29700 Offset: 0x1F29700
        public static bool ContainsHostileStationsIgnoringIntel(Sector sector, Faction faction)
        {
            if ((*(0x3B0ABFD) & 1) != 0) {
                x0 = sector;
                x1 = faction;
                x19 = faction;
                x20 = sector;
                goto L_1F29758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0ABFD) = 1;
            L_1F29758:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_1F29800;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F297EC;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1F29798:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F297CC;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F297FC;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(0, faction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F29798;
            }
            x0 = t4;
            x19 = 1;
            x21 = 5;
            goto L_1F297D4;
            L_1F297CC:
            x19 = 0;
            x21 = 2;
            L_1F297D4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_1F297E0:
            x0 = ((x21 == 5 ? 1 : 0) & x19);
            L_1F297EC:
            return x0;
            L_1F297FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F29800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2980C;
            L_1F2980C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F2984C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F29854;
            }
            x19 = 0;
            x21 = 0;
            goto L_1F297E0;
            L_1F2984C:
            x20 = 0;
            goto L_1F29860;
            L_1F29854:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F29860:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F29880;
            _Unwind_Resume(x19);
            L_1F29880:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2988C Offset: 0x1F2988C
        public static bool ContainsPlayerProperty(Sector sector)
        {
            if ((*(0x3B0ABFE) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_1F298F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABFE) = 1;
            L_1F298F0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_1F29A14;
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_1F29A14;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F2992C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F2992C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F299D4;
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_1F29A14;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F29A14;
            }
            if (MEM64(t3 + 0x1F8) == 0) {
                x0 = MEM64(t3 + 0x1F8);
                goto L_1F29A14;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(t3 + 0x1F8));
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1F29980:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F299DC;
            }
            if (0 == 0) {
                x0 = t5;
                goto L_1F29A10;
            }
            if (*(0x30) == 0) {
                x0 = t5;
                goto L_1F29980;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = *(0x20);
                goto L_1F299B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = *(0x20);
            L_1F299B4:
            t6 = UnityEngine.Object.op_Equality(x20, sector);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F29980;
            }
            x0 = t6;
            x19 = 1;
            x20 = 5;
            goto L_1F299E4;
            L_1F299D4:
            x0 = 0;
            goto L_1F299FC;
            L_1F299DC:
            x19 = 0;
            x20 = 2;
            L_1F299E4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_1F299F0:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_1F299FC:
            return x0;
            L_1F29A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F29A14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F29A24;
            L_1F29A24:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F29A58;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) != 0) {
                x20 = MEM64(t7);
                goto L_1F29A60;
            }
            x19 = 0;
            x20 = MEM64(t7);
            goto L_1F299F0;
            L_1F29A58:
            x20 = 0;
            goto L_1F29A6C;
            L_1F29A60:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F29A6C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F29A84;
            _Unwind_Resume(x19);
            L_1F29A84:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F29A90 Offset: 0x1F29A90
        public static bool ContainsPlayerStations(Sector sector)
        {
            if ((*(0x3B0ABFF) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_1F29AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABFF) = 1;
            L_1F29AF4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_1F29C20;
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_1F29C20;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F29B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F29B30:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F29BE0;
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_1F29C20;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F29C20;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(t3, 2);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F29C08;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(t4);
            x0 = t5;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_1F29B8C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F29BE8;
            }
            if (0 == 0) {
                x0 = t6;
                goto L_1F29C1C;
            }
            if (*(0x30) == 0) {
                x0 = t6;
                goto L_1F29B8C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = *(0x20);
                goto L_1F29BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = *(0x20);
            L_1F29BC0:
            t7 = UnityEngine.Object.op_Equality(x20, sector);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F29B8C;
            }
            x0 = t7;
            x19 = 1;
            x20 = 5;
            goto L_1F29BF0;
            L_1F29BE0:
            x0 = 0;
            goto L_1F29C08;
            L_1F29BE8:
            x19 = 0;
            x20 = 2;
            L_1F29BF0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F29BFC:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_1F29C08:
            return x0;
            L_1F29C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F29C20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F29C30;
            L_1F29C30:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F29C64;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) != 0) {
                x20 = MEM64(t8);
                goto L_1F29C6C;
            }
            x19 = 0;
            x20 = MEM64(t8);
            goto L_1F29BFC;
            L_1F29C64:
            x20 = 0;
            goto L_1F29C78;
            L_1F29C6C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F29C78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F29C90;
            _Unwind_Resume(x19);
            L_1F29C90:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F29C9C Offset: 0x1F29C9C
        public static bool ContainsPlayerShips(Sector sector)
        {
            if ((*(0x3B0AC00) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_1F29D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC00) = 1;
            L_1F29D00:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_1F29E2C;
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_1F29E2C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F29D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F29D3C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F29DEC;
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_1F29E2C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F29E2C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(t3, 1);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F29E14;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(t4);
            x0 = t5;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_1F29D98:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F29DF4;
            }
            if (0 == 0) {
                x0 = t6;
                goto L_1F29E28;
            }
            if (*(0x30) == 0) {
                x0 = t6;
                goto L_1F29D98;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = *(0x20);
                goto L_1F29DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = *(0x20);
            L_1F29DCC:
            t7 = UnityEngine.Object.op_Equality(x20, sector);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F29D98;
            }
            x0 = t7;
            x19 = 1;
            x20 = 5;
            goto L_1F29DFC;
            L_1F29DEC:
            x0 = 0;
            goto L_1F29E14;
            L_1F29DF4:
            x19 = 0;
            x20 = 2;
            L_1F29DFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F29E08:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_1F29E14:
            return x0;
            L_1F29E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F29E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F29E3C;
            L_1F29E3C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F29E70;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) != 0) {
                x20 = MEM64(t8);
                goto L_1F29E78;
            }
            x19 = 0;
            x20 = MEM64(t8);
            goto L_1F29E08;
            L_1F29E70:
            x20 = 0;
            goto L_1F29E84;
            L_1F29E78:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F29E84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F29E9C;
            _Unwind_Resume(x19);
            L_1F29E9C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F29EA8 Offset: 0x1F29EA8
        public static bool ContainsPlayerFleets(Sector sector)
        {
            if ((*(0x3B0AC01) & 1) != 0) {
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F29F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC01) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F29F24:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F29F3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F29F3C:
            if (*(0x3B067FB) != 0) goto L_1F29F5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F29F5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F29F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F29F70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2A058;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F2A058;
            }
            if (MEM64(t1 + 0x1A8) == 0) {
                x0 = MEM64(t1 + 0x1A8);
                goto L_1F2A058;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t1 + 0x1A8));
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F29FBC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F2A01C;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F2A054;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                goto L_1F29FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x20);
            L_1F29FE8:
            t4 = UnityEngine.Object.op_Equality(x21, sector);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F29FBC;
            }
            t5 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.ShouldShowFleet(x20, 1);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F29FBC;
            }
            x0 = t5;
            x19 = 1;
            x20 = 4;
            goto L_1F2A024;
            L_1F2A01C:
            x19 = 0;
            x20 = 5;
            L_1F2A024:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F2A030:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_1F2A054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2A058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2A06C;
            L_1F2A06C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F2A0A0;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_1F2A0A8;
            }
            x19 = 0;
            x20 = MEM64(t6);
            goto L_1F2A030;
            L_1F2A0A0:
            x20 = 0;
            goto L_1F2A0B4;
            L_1F2A0A8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F2A0B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F2A0CC;
            _Unwind_Resume(x19);
            L_1F2A0CC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2A0D8 Offset: 0x1F2A0D8
        public static bool ContainsDiscoveredStationsHostileToPlayer(Sector sector)
        {
            if ((*(0x3B0AC02) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = sector;
                goto L_1F2A154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC02) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2A154:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F2A16C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F2A16C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1F2A18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1F2A18C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F2A1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F2A1A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2A364;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F2A1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F2A1D4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F2A320;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F2A364;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(x20 + 0xA0);
                goto L_1F2A200;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(x20 + 0xA0);
            L_1F2A200:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F2A320;
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1F2A364;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostileStations(MEM64(x20 + 0xA0), sector);
            if ((t4 & 1) == 0) goto L_1F2A320;
            if (sector == 0) {
                x0 = t4;
                goto L_1F2A364;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F2A324;
            }
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = 1;
            L_1F2A278:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F2A33C;
            }
            if (sector == 0) {
                x0 = t7;
                goto L_1F2A360;
            }
            if (MEM8(sector + 0x30) == 0) {
                x0 = t7;
                goto L_1F2A278;
            }
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1F2A368;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(x20 + 0xA0), sector, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F2A278;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F2A2C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F2A2C4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F2A2D8;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x25;
            L_1F2A2D8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F2A2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F2A2EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2A36C;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t10 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(sector, t9);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F2A278;
            }
            x0 = t10;
            x19 = 1;
            x20 = 6;
            goto L_1F2A344;
            L_1F2A320:
            x0 = 0;
            L_1F2A324:
            return x0;
            L_1F2A33C:
            x19 = 0;
            x20 = 2;
            L_1F2A344:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F2A350:
            x0 = ((x20 == 6 ? 1 : 0) & x19);
            goto L_1F2A324;
            L_1F2A360:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2A364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2A368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2A36C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2A390;
            L_1F2A390:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F2A3C4;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) != 0) {
                x20 = MEM64(t11);
                goto L_1F2A3CC;
            }
            x19 = 0;
            x20 = MEM64(t11);
            goto L_1F2A350;
            L_1F2A3C4:
            x20 = 0;
            goto L_1F2A3D8;
            L_1F2A3CC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F2A3D8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F2A3F0;
            _Unwind_Resume(x19);
            L_1F2A3F0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2A3FC Offset: 0x1F2A3FC
        public static bool ContainsDiscoveredShipsHostileToPlayer(Sector sector)
        {
            if ((*(0x3B0AC03) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = sector;
                goto L_1F2A478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC03) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2A478:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F2A490;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F2A490:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1F2A4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1F2A4B0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F2A4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F2A4C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2A690;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F2A4F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F2A4F8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F2A64C;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F2A690;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(x20 + 0xA0);
                goto L_1F2A524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(x20 + 0xA0);
            L_1F2A524:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F2A64C;
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1F2A690;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostileShips(MEM64(x20 + 0xA0), sector, 0);
            if ((t4 & 1) == 0) goto L_1F2A64C;
            if (sector == 0) {
                x0 = t4;
                goto L_1F2A690;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 1);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F2A650;
            }
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = 1;
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1F2A5A4:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F2A668;
            }
            if (sector == 0) {
                x0 = t7;
                goto L_1F2A68C;
            }
            if (MEM8(sector + 0x30) == 0) {
                x0 = t7;
                goto L_1F2A5A4;
            }
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1F2A694;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(x20 + 0xA0), sector, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F2A5A4;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F2A5F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F2A5F0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F2A604;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x24;
            L_1F2A604:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F2A618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F2A618:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2A698;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t10 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(sector, t9);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F2A5A4;
            }
            x0 = t10;
            x19 = 1;
            x20 = 6;
            goto L_1F2A670;
            L_1F2A64C:
            x0 = 0;
            L_1F2A650:
            return x0;
            L_1F2A668:
            x19 = 0;
            x20 = 2;
            L_1F2A670:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F2A67C:
            x0 = ((x20 == 6 ? 1 : 0) & x19);
            goto L_1F2A650;
            L_1F2A68C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2A690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2A694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2A698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2A6BC;
            L_1F2A6BC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F2A6F0;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) != 0) {
                x20 = MEM64(t11);
                goto L_1F2A6F8;
            }
            x19 = 0;
            x20 = MEM64(t11);
            goto L_1F2A67C;
            L_1F2A6F0:
            x20 = 0;
            goto L_1F2A704;
            L_1F2A6F8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F2A704:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F2A71C;
            _Unwind_Resume(x19);
            L_1F2A71C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2A728 Offset: 0x1F2A728
        public static bool ContainsRecentlyDiscoveredStationsHostileToPlayer(Sector sector, double maxAgeOfDiscovery = 30)
        {
            if ((*(0x3B0AC04) & 1) != 0) {
                x1 = maxAgeOfDiscovery;
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F2A768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC04) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2A768:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F2A778;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F2A778:
            if (*(0x3B067FB) != 0) goto L_1F2A798;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F2A798:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2A7AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2A7AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2A850;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F2A7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F2A7E0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F2A840;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F2A850;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA0);
                goto L_1F2A80C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0xA0);
            L_1F2A80C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F2A840;
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1F2A850;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostileStations(MEM64(x20 + 0xA0), sector);
            if ((t4 & 1) == 0) goto L_1F2A840;
            x0 = 1;
            goto L_1F2A844;
            L_1F2A840:
            x0 = 0;
            L_1F2A844:
            return x0;
            L_1F2A850:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2A854 Offset: 0x1F2A854
        public static bool ContainsRecentlyDiscoveredShipsHostileToPlayer(Sector sector, Nullable<double> maxAgeOfDiscovery)
        {
            if ((*(0x3B0AC05) & 1) != 0) {
                x1 = maxAgeOfDiscovery;
                x19 = sector;
                x20 = x2;
                x21 = maxAgeOfDiscovery;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F2A8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC05) = 1;
            x20 = x2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2A8C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F2A8D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F2A8D4:
            if (*(0x3B067FB) != 0) goto L_1F2A8F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F2A8F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F2A908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F2A908:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2AA38;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F2A93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F2A93C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F2AA24;
            if (x22 == 0) {
                x0 = t2;
                goto L_1F2AA38;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA0);
                goto L_1F2A968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = MEM64(x22 + 0xA0);
            L_1F2A968:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_1F2AA24;
            if ((maxAgeOfDiscovery & 0xff) == 0) {
                x22 = MEM64(x22 + 0xA0);
                goto L_1F2A994;
            }
            if (MEM64(x22 + 0xA0) != 0) {
                x22 = MEM64(x22 + 0xA0);
                goto L_1F2AA08;
            }
            x0 = t3;
            goto L_1F2AA38;
            L_1F2A994:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F2A9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F2A9AC:
            if (*(0x3B07B16) != 0) goto L_1F2A9CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F2A9CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2A9E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2A9E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F2AA38;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F2AA38;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_1F2AA38;
            if (x22 == 0) goto L_1F2AA38;
            L_1F2AA08:
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostileShips(x22, sector, 0);
            if ((t4 & 1) == 0) goto L_1F2AA24;
            x0 = 1;
            goto L_1F2AA28;
            L_1F2AA24:
            x0 = 0;
            L_1F2AA28:
            return x0;
            L_1F2AA38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2AA3C Offset: 0x1F2AA3C
        public static bool ContainsPlayerWaypointTarget(Sector sector)
        {
            t1 = Pixelfactor.IP.Engine.SectorExtensions.ContainsPlayerCustomWaypointTarget(sector);
            if ((t1 & 1) == 0) {
                x19 = sector;
                goto L_1F2AA58;
            }
            return 1;
            L_1F2AA58:
            return Pixelfactor.IP.Engine.SectorExtensions.ContainsPlayerMissionWaypointTarget(sector); // tail call
        }

        // RVA: 0x1F2AB18 Offset: 0x1F2AB18
        public static bool ContainsPlayerMissionWaypointTarget(Sector sector)
        {
            if ((*(0x3B0AC06) & 1) != 0) {
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F2AB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            *(0x3B0AC06) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2AB80:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F2AB98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F2AB98:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F2ABB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F2ABB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2ABCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2ABCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F2AC78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1F2AC78;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) == 0) goto L_1F2AC78;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) + 0x658) == 0) goto L_1F2AC78;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) + 0x658) + 0x30) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) + 0x658) + 0x30);
                goto L_1F2AC78;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) + 0x658) + 0x30));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            L_1F2AC1C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F2AC48;
            }
            t3 = Pixelfactor.IP.Engine.SectorExtensions.ContainsPlayerWaypointTarget(sector, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F2AC1C;
            }
            x0 = t3;
            x19 = 1;
            x20 = 4;
            goto L_1F2AC50;
            L_1F2AC48:
            x19 = 0;
            x20 = 5;
            L_1F2AC50:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F2AC5C:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_1F2AC78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2AC80:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F2ACB4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x19 = MEM64(t4);
                goto L_1F2ACBC;
            }
            x19 = MEM64(t4);
            x20 = 0;
            goto L_1F2AC5C;
            L_1F2ACB4:
            x19 = 0;
            goto L_1F2ACC8;
            L_1F2ACBC:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_1F2ACC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1F2ACE0;
            _Unwind_Resume(x20);
            L_1F2ACE0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2AA64 Offset: 0x1F2AA64
        public static bool ContainsPlayerCustomWaypointTarget(Sector sector)
        {
            if ((*(0x3B0AC07) & 1) != 0) {
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F2AA98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AC07) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2AA98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F2AAA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F2AAA8:
            if (*(0x3B067FB) != 0) goto L_1F2AAC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F2AAC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2AADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2AADC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F2AB14;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1F2AB14;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) == 0) goto L_1F2AB14;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) + 0x658) == 0) goto L_1F2AB14;
            return Pixelfactor.IP.Engine.SectorExtensions.ContainsPlayerWaypointTarget(sector, MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) + 0x658) + 0x18)); // tail call
            L_1F2AB14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2ACEC Offset: 0x1F2ACEC
        public static bool ContainsPlayerWaypointTarget(Sector sector, PlayerWaypointPath path)
        {
            if ((*(0x3B0AC08) & 1) != 0) {
                x0 = sector;
                x1 = path;
                x19 = sector;
                x20 = path;
                goto L_1F2AD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC08) = 1;
            L_1F2AD2C:
            local_50 = 0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            local_30 = f0;
            local_38 = f0;
            if (path == 0) goto L_1F2ADEC;
            t1 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasWaypoint(path);
            if ((t1 & 1) == 0) goto L_1F2ADD4;
            local_70 = MEM64(path + 0x38);
            local_78 = MEM64(path + 0x48);
            local_60 = MEM64(path + 0x28);
            t2 = System.Nullable<PlayerWaypoint>.get_Value((sp + 0x60));
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            t3 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSector((sp + 0x30));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F2ADC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            L_1F2ADC0:
            t4 = UnityEngine.Object.op_Equality(x20, sector);
            x0 = t4;
            goto L_1F2ADD8;
            L_1F2ADD4:
            x0 = 0;
            L_1F2ADD8:
            return (x0 & 1);
            L_1F2ADEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2ADF0 Offset: 0x1F2ADF0
        public static bool IsOnPlayerWaypointPath(Sector sector)
        {
            if ((*(0x3B0AC09) & 1) != 0) {
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F2AE58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            *(0x3B0AC09) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2AE58:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F2AE70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F2AE70:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F2AE90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F2AE90:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2AEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2AEA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F2AF78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1F2AF78;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) == 0) goto L_1F2AF78;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) + 0x658) == 0) goto L_1F2AF78;
            t1 = Pixelfactor.IP.Engine.SectorExtensions.IsOnPlayerWaypointPath(sector, MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x30) + 0x658) + 0x18));
            if ((t1 & 1) == 0) {
                x0 = t1;
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1F2AEE0;
            }
            x0 = 1;
            goto L_1F2AF68;
            L_1F2AEE0:
            if (MEM64(x20 + 0x30) == 0) goto L_1F2AF78;
            if (MEM64(MEM64(x20 + 0x30) + 0x658) == 0) goto L_1F2AF78;
            if (MEM64(MEM64(MEM64(x20 + 0x30) + 0x658) + 0x30) == 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x30) + 0x658) + 0x30);
                goto L_1F2AF78;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x20 + 0x30) + 0x658) + 0x30));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            L_1F2AF1C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F2AF48;
            }
            t4 = Pixelfactor.IP.Engine.SectorExtensions.IsOnPlayerWaypointPath(sector, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2AF1C;
            }
            x0 = t4;
            x19 = 1;
            x20 = 5;
            goto L_1F2AF50;
            L_1F2AF48:
            x19 = 0;
            x20 = 6;
            L_1F2AF50:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F2AF5C:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_1F2AF68:
            return x0;
            L_1F2AF78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2AF80:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F2AFB4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x19 = MEM64(t5);
                goto L_1F2AFBC;
            }
            x19 = MEM64(t5);
            x20 = 0;
            goto L_1F2AF5C;
            L_1F2AFB4:
            x19 = 0;
            goto L_1F2AFC8;
            L_1F2AFBC:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_1F2AFC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1F2AFE0;
            _Unwind_Resume(x20);
            L_1F2AFE0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2AFEC Offset: 0x1F2AFEC
        public static bool IsOnPlayerWaypointPath(Sector sector, PlayerWaypointPath path)
        {
            if ((*(0x3B0AC0A) & 1) != 0) {
                x0 = sector;
                x1 = path;
                x19 = sector;
                x20 = path;
                goto L_1F2B040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC0A) = 1;
            L_1F2B040:
            if (path == 0) goto L_1F2B0EC;
            t1 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasValidPath(path);
            if ((t1 & 1) == 0) goto L_1F2B0C8;
            if (MEM64(path + 0x68) == 0) {
                x0 = t1;
                goto L_1F2B0EC;
            }
            if (MEM32(MEM64(path + 0x68) + 0x18) < 1) goto L_1F2B0C8;
            x20 = MEM64(path + 0x68);
            x21 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            x8 = MEM32(MEM64(path + 0x68) + 0x18);
            L_1F2B07C:
            System.Collections.Generic.List<WorldNavpoint>.get_Item(x20, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F2B0A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F2B0A4:
            t2 = UnityEngine.Object.op_Equality(x22, sector);
            if ((t2 & 1) != 0) goto L_1F2B0E4;
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F2B07C;
            }
            L_1F2B0C8:
            x0 = 0;
            L_1F2B0CC:
            return x0;
            L_1F2B0E4:
            x0 = 1;
            goto L_1F2B0CC;
            L_1F2B0EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B0F0 Offset: 0x1F2B0F0
        public static Vector3 GetRandomSafeDeploymentSectorPosition(Sector sector, float minGateDistanceMultiplier, float maxGateDistanceMultiplier, float objectRadius, LayerMask layerMask)
        {
            if ((*(0x3B0AC0B) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = sector;
                x1 = minGateDistanceMultiplier;
                x19 = sector;
                x2 = maxGateDistanceMultiplier;
                x20 = minGateDistanceMultiplier;
                x3 = objectRadius;
                x4 = layerMask;
                goto L_1F2B134;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0AC0B) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F2B134:
            if (sector == 0) goto L_1F2B1B8;
            t1 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(sector);
            t2 = UnityEngine.Random.Range(0, x1);
            Pixelfactor.Maths.RandomXZDirection();
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (t2 * f1);
                f11 = (t2 * f2);
                f9 = (t2 * f0);
                goto L_1F2B184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (t2 * f1);
            f11 = (t2 * f2);
            f9 = (t2 * f0);
            L_1F2B184:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(sector, (minGateDistanceMultiplier & 0xffffffff), 4, 0, x4); // tail call
            L_1F2B1B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B1BC Offset: 0x1F2B1BC
        public static Vector3 GetRandomSafeDeploymentSectorPosition(Sector sector, float gateDistanceMultiplier, float objectRadius, Nullable<LayerMask> mask)
        {
            local_8 = gateDistanceMultiplier;
            if ((*(0x3B0AC0C) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = sector;
                x1 = gateDistanceMultiplier;
                x19 = sector;
                x2 = objectRadius;
                x20 = gateDistanceMultiplier;
                x3 = mask;
                goto L_1F2B234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0AC0C) = 1;
            f8 = f1;
            f9 = f0;
            L_1F2B234:
            if ((gateDistanceMultiplier & 0xff) != 0) goto L_1F2B2AC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F2B254;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F2B254:
            if (*(0x3B07B16) != 0) goto L_1F2B274;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F2B274:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2B288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2B288:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F2B340;
            System.Nullable<LayerMask>.ctor((sp + 8), MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4));
            L_1F2B2AC:
            if (sector == 0) goto L_1F2B340;
            t1 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(sector);
            t2 = Pixelfactor.Maths.RandomXZDirection();
            t3 = System.Nullable<LayerMask>.get_Value((sp + 8));
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = ((t1 * f9) * f1);
                f11 = ((t1 * f9) * f2);
                f9 = ((t1 * f9) * f0);
                x20 = (t3 & 0xffffffff);
                goto L_1F2B304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = ((t1 * f9) * f1);
            f11 = ((t1 * f9) * f2);
            f9 = ((t1 * f9) * f0);
            x20 = (t3 & 0xffffffff);
            L_1F2B304:
            t4 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(sector, x20, 4, 0, x4);
            return t4;
            L_1F2B340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B344 Offset: 0x1F2B344
        public static Nullable<Vector3> GetRandomSafeDeploymentSectorPositionOrNull(Sector sector, float gateDistanceMultiplier, float objectRadius, Nullable<LayerMask> layerMask)
        {
            if ((*(0x3B0AC0D) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = sector;
                x1 = gateDistanceMultiplier;
                x19 = sector;
                x2 = objectRadius;
                x20 = gateDistanceMultiplier;
                x3 = layerMask;
                goto L_1F2B3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0AC0D) = 1;
            f8 = f1;
            f9 = f0;
            L_1F2B3AC:
            if (sector == 0) goto L_1F2B49C;
            t1 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(sector);
            Pixelfactor.Maths.RandomXZDirection();
            if ((gateDistanceMultiplier & 0xff) == 0) {
                f10 = t1;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1F2B3E0;
            }
            f10 = t1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            x20 = (gateDistanceMultiplier >> 32);
            goto L_1F2B43C;
            L_1F2B3E0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F2B3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F2B3F8:
            if (*(0x3B07B16) != 0) goto L_1F2B418;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F2B418:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2B42C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2B42C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F2B49C;
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_1F2B43C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = ((f10 * f9) * f12);
                f11 = ((f10 * f9) * f13);
                f9 = ((f10 * f9) * f11);
                goto L_1F2B464;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = ((f10 * f9) * f12);
            f11 = ((f10 * f9) * f13);
            f9 = ((f10 * f9) * f11);
            L_1F2B464:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(sector, x20, 4, 0, x4); // tail call
            L_1F2B49C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B4A0 Offset: 0x1F2B4A0
        public static Nullable<Vector3> GetRandomSafeDeploymentSectorPositionFromDistanceOrNull(Sector sector, float gateDistance, float objectRadius, Nullable<LayerMask> layerMask)
        {
            if ((*(0x3B0AC0E) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = gateDistance;
                x19 = sector;
                x2 = objectRadius;
                x20 = gateDistance;
                x3 = layerMask;
                goto L_1F2B508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0AC0E) = 1;
            f8 = f1;
            f9 = f0;
            L_1F2B508:
            Pixelfactor.Maths.RandomXZDirection();
            if ((gateDistance & 0xff) == 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                goto L_1F2B52C;
            }
            f10 = f0;
            f11 = f1;
            f12 = f2;
            x20 = (gateDistance >> 32);
            goto L_1F2B588;
            L_1F2B52C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F2B544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F2B544:
            if (*(0x3B07B16) != 0) goto L_1F2B564;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F2B564:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2B578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2B578:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F2B5E4;
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_1F2B588:
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 * f9);
                f11 = (f11 * f9);
                f9 = (f12 * f9);
                goto L_1F2B5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 * f9);
            f11 = (f11 * f9);
            f9 = (f12 * f9);
            L_1F2B5AC:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(sector, x20, 4, 0, x4); // tail call
            L_1F2B5E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B5E8 Offset: 0x1F2B5E8
        public static Vector3 GetRandomSectorPositionWithinGateDistance(Sector sector)
        {
            if (sector == 0) {
                x0 = sector;
                goto L_1F2B634;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(sector);
            t2 = UnityEngine.Random.get_value();
            t3 = Pixelfactor.Maths.RandomXZDirection();
            return t3;
            L_1F2B634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B638 Offset: 0x1F2B638
        public static Vector3 GetRandomSectorPositionWithinGateDistance(Sector sector, float gateDistanceMultiplier)
        {
            if (sector == 0) {
                x0 = sector;
                x1 = gateDistanceMultiplier;
                goto L_1F2B680;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(sector);
            t2 = UnityEngine.Random.get_value();
            t3 = Pixelfactor.Maths.RandomXZDirection();
            return t3;
            L_1F2B680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B684 Offset: 0x1F2B684
        public static Vector3 GetRandomSectorPositionWithinBounds(Sector sector, float distanceMultiplier)
        {
            if ((*(0x3B0AC0F) & 1) != 0) {
                f8 = f0;
                x1 = distanceMultiplier;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F2B6BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC0F) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F2B6BC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F2B6CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F2B6CC:
            if (*(0x3B07B16) != 0) goto L_1F2B6EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F2B6EC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F2B700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F2B700:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F2B754;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F2B754;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_1F2B754;
            t1 = UnityEngine.Random.get_value();
            t2 = Pixelfactor.Maths.RandomXZDirection();
            return t2;
            L_1F2B754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B758 Offset: 0x1F2B758
        public static Vector3 GetRandomSectorPositionOutsideGateDistance(Sector sector, float minGateDistanceMultiplier = 1.1)
        {
            if ((*(0x3B0AC10) & 1) != 0) {
                f8 = f0;
                x0 = sector;
                x1 = minGateDistanceMultiplier;
                x19 = sector;
                goto L_1F2B790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC10) = 1;
            f8 = f0;
            L_1F2B790:
            if (sector == 0) goto L_1F2B860;
            t1 = UnityEngine.Random.Range(0, x1);
            Pixelfactor.Maths.RandomXZDirection();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f8 = t1;
                f9 = f0;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F2B7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f1;
            f11 = f2;
            f8 = t1;
            f9 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F2B7E0:
            if (*(0x3B07B16) != 0) goto L_1F2B800;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F2B800:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F2B814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F2B814:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F2B860;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F2B860;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_1F2B860;
            return x0;
            L_1F2B860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B864 Offset: 0x1F2B864
        public static Vector3 GetRandomSectorPositionAtBoundary(Sector sector, float minMultiplier = 0.85, float maxMultiplier = 0.95)
        {
            if ((*(0x3B0AC11) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = minMultiplier;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x2 = maxMultiplier;
                goto L_1F2B8A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC11) = 1;
            f8 = f1;
            f9 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F2B8A4:
            t1 = UnityEngine.Random.Range(0, x1);
            Pixelfactor.Maths.RandomXZDirection();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f8 = t1;
                f9 = f0;
                goto L_1F2B8DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f10 = f1;
            f11 = f2;
            f8 = t1;
            f9 = f0;
            L_1F2B8DC:
            if (*(0x3B07B16) != 0) goto L_1F2B8FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F2B8FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F2B910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F2B910:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F2B95C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F2B95C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_1F2B95C;
            return x0;
            L_1F2B95C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2B960 Offset: 0x1F2B960
        public static Vector3 GetRandomFringeSectorPosition(Sector sector)
        {
            if ((*(0x3B0AC12) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_1F2B990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC12) = 1;
            L_1F2B990:
            if (sector == 0) goto L_1F2BA50;
            t1 = UnityEngine.Random.Range(0, x1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t1;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F2B9D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F2B9D4:
            if (*(0x3B07B16) != 0) goto L_1F2B9F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F2B9F4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F2BA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F2BA08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F2BA50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F2BA50;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_1F2BA50;
            t2 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            return t2;
            L_1F2BA50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2BA54 Offset: 0x1F2BA54
        public static Vector3 GetRandomSafeDeploymentSectorPosition(Sector sector, float gateDistanceMultiplier, float objectRadius, LayerMask layerMask)
        {
            if ((*(0x3B0AC13) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = sector;
                x1 = gateDistanceMultiplier;
                x19 = sector;
                x2 = objectRadius;
                x20 = gateDistanceMultiplier;
                x3 = layerMask;
                goto L_1F2BA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0AC13) = 1;
            f8 = f1;
            f9 = f0;
            L_1F2BA94:
            if (sector == 0) goto L_1F2BB04;
            t1 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(sector);
            Pixelfactor.Maths.RandomXZDirection();
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = ((t1 * f9) * f1);
                f11 = ((t1 * f9) * f2);
                f9 = ((t1 * f9) * f0);
                goto L_1F2BAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = ((t1 * f9) * f1);
            f11 = ((t1 * f9) * f2);
            f9 = ((t1 * f9) * f0);
            L_1F2BAD0:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(sector, (gateDistanceMultiplier & 0xffffffff), 4, 0, x4); // tail call
            L_1F2BB04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2BB08 Offset: 0x1F2BB08
        public static Vector3 GetRandomSafeDeploymentSectorPositionFromGateDistance(Sector sector, float gateDistance, float objectRadius, LayerMask layerMask)
        {
            if ((*(0x3B0AC14) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = gateDistance;
                x19 = sector;
                x2 = objectRadius;
                x20 = gateDistance;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
                x3 = layerMask;
                goto L_1F2BB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0AC14) = 1;
            f8 = f1;
            f9 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            L_1F2BB54:
            Pixelfactor.Maths.RandomXZDirection();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = (f0 * f9);
                f11 = (f1 * f9);
                f9 = (f2 * f9);
                goto L_1F2BB78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = (f0 * f9);
            f11 = (f1 * f9);
            f9 = (f2 * f9);
            L_1F2BB78:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(sector, (gateDistance & 0xffffffff), 4, 0, x4); // tail call
        }

        // RVA: 0x1F2BBB0 Offset: 0x1F2BBB0
        public static bool HasStationsHostileToFaction(Sector sector, Faction faction)
        {
            if ((*(0x3B0AC15) & 1) != 0) {
                x0 = sector;
                x1 = faction;
                x19 = faction;
                x20 = sector;
                goto L_1F2BC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC15) = 1;
            L_1F2BC1C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_1F2BD3C;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F2BD1C;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F2BC74:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F2BCFC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F2BC98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F2BC98:
            t4 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2BC74;
            }
            if (sector == 0) {
                x0 = t4;
                goto L_1F2BD34;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(sector + 0xA8);
                goto L_1F2BCC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(sector + 0xA8);
            L_1F2BCC4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F2BC74;
            }
            if (MEM64(sector + 0xA8) == 0) {
                x0 = MEM64(sector + 0xA8);
                goto L_1F2BD38;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(MEM64(sector + 0xA8), faction);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F2BC74;
            }
            x0 = t6;
            x19 = 1;
            x20 = 5;
            goto L_1F2BD04;
            L_1F2BCFC:
            x19 = 0;
            x20 = 2;
            L_1F2BD04:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F2BD10:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_1F2BD1C:
            return x0;
            L_1F2BD34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2BD38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2BD3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2BD5C;
            L_1F2BD5C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F2BD90;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) != 0) {
                x20 = MEM64(t7);
                goto L_1F2BD98;
            }
            x19 = 0;
            x20 = MEM64(t7);
            goto L_1F2BD10;
            L_1F2BD90:
            x20 = 0;
            goto L_1F2BDA4;
            L_1F2BD98:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F2BDA4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F2BDBC;
            _Unwind_Resume(x19);
            L_1F2BDBC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2BDC8 Offset: 0x1F2BDC8
        public static int GetValidShipCount(Sector sector)
        {
            if ((*(0x3B0AC16) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_1F2BDF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            *(0x3B0AC16) = 1;
            L_1F2BDF4:
            if (sector == 0) goto L_1F2BE18;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F2BE0C;
            }
            x0 = MEM32(t1 + 0x20);
            L_1F2BE0C:
            return x0;
            L_1F2BE18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2BE1C Offset: 0x1F2BE1C
        public static bool HasBandits(Sector sector)
        {
            if ((*(0x3B0AC17) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_1F2BE84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC17) = 1;
            L_1F2BE84:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_1F2C00C;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 1);
            if (t1 == 0) {
                x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x24 = &slot(typeof(UnityEngine.Object));
                x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                goto L_1F2BF40;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            L_1F2BEDC:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F2BF34;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1F2BFFC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(x21 + 0xA8);
                goto L_1F2BF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(x21 + 0xA8);
            L_1F2BF08:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2BEDC;
            }
            if (MEM64(x21 + 0xA8) == 0) {
                x0 = t4;
                goto L_1F2C004;
            }
            if (MEM32(MEM64(x21 + 0xA8) + 0x1B4) != 0x40) {
                x0 = t4;
                goto L_1F2BEDC;
            }
            x0 = t4;
            goto L_1F2BFC0;
            L_1F2BF34:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F2BF40:
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F2BFE4;
            }
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1F2BF6C:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F2BFD4;
            }
            if (x20 == 0) {
                x0 = t7;
                goto L_1F2C000;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0xA8);
                goto L_1F2BF98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(x20 + 0xA8);
            L_1F2BF98:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F2BF6C;
            }
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = t8;
                goto L_1F2C008;
            }
            if (MEM32(MEM64(x20 + 0xA8) + 0x1B4) != 0x40) {
                x0 = t8;
                goto L_1F2BF6C;
            }
            x0 = t8;
            L_1F2BFC0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            x0 = 1;
            goto L_1F2BFE4;
            L_1F2BFD4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F2BFE0:
            x0 = 0;
            L_1F2BFE4:
            return x0;
            L_1F2BFFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2C000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2C004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2C008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2C00C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2C02C;
            L_1F2C02C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F2C060;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1F2BFE0;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_1F2C060:
            x19 = 0;
            goto L_1F2C06C;
            L_1F2C06C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_1F2C0D8;
            il2cpp_helper_0xAF5570(x19);
            L_1F2C088:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F2C0BC;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) {
                x21 = MEM64(t11);
                goto L_1F2BF40;
            }
            il2cpp_helper_0xAF5570(MEM64(t11));
            x20 = x0;
            L_1F2C0BC:
            x21 = 0;
            goto L_1F2C0C8;
            L_1F2C0C8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F2C0E0;
            L_1F2C0D8:
            _Unwind_Resume(x20);
            L_1F2C0E0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2C0EC Offset: 0x1F2C0EC
        public static int GetUnstableWormholeCount(Sector sector)
        {
            if ((*(0x3B0AC18) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_1F2C150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC18) = 1;
            L_1F2C150:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_1F2C230;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 8);
            if (t1 == 0) goto L_1F2C20C;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F2C1AC:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F2C1FC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                goto L_1F2C1D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0a000;
            L_1F2C1D0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2C1AC;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1F2C228;
            }
            if (MEM64(x20 + 0xB8) == 0) {
                x0 = t4;
                goto L_1F2C22C;
            }
            x0 = t4;
            x19 = (x19 + MEM8(MEM64(x20 + 0xB8) + 0x30));
            goto L_1F2C1AC;
            L_1F2C1FC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1F2C210;
            L_1F2C20C:
            x19 = 0;
            L_1F2C210:
            return x19;
            L_1F2C228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2C22C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2C230:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2C244;
            L_1F2C244:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F2C280;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F2C210;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1F2C280:
            x21 = 0;
            goto L_1F2C28C;
            L_1F2C28C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F2C2AC;
            _Unwind_Resume(x20);
            L_1F2C2AC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2C2B8 Offset: 0x1F2C2B8
        public static bool IsControlledByPlayer(Sector sector)
        {
            if ((*(0x3B0AC19) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_1F2C2E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC19) = 1;
            L_1F2C2E4:
            if (sector == 0) goto L_1F2C340;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(sector + 0x110);
                goto L_1F2C304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(sector + 0x110);
            L_1F2C304:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F2C330;
            if (MEM64(sector + 0x110) == 0) {
                x0 = MEM64(sector + 0x110);
                goto L_1F2C340;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(sector + 0x110)); // tail call
            L_1F2C330:
            return 0;
            L_1F2C340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2C344 Offset: 0x1F2C344
        public static bool IsExcludedFromPlayerNavigation(Sector sector)
        {
            if ((*(0x3B0AC1A) & 1) != 0) {
                x19 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F2C394;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC1A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2C394:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F2C3A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F2C3A4:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F2C3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F2C3C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F2C3D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F2C3D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2C4B8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F2C40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F2C40C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F2C4A4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F2C430;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F2C430:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1F2C44C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1F2C44C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F2C460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F2C460:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2C4B8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F2C4B8;
            }
            if (sector == 0) {
                x0 = t3;
                goto L_1F2C4B8;
            }
            if (MEM64(t3 + 0xF0) == 0) {
                x0 = MEM64(t3 + 0xF0);
                goto L_1F2C4B8;
            }
            return System.Collections.Generic.HashSet<int>.Contains(MEM64(t3 + 0xF0), MEM32(sector + 0x70)); // tail call
            L_1F2C4A4:
            return 0;
            L_1F2C4B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2C4BC Offset: 0x1F2C4BC
        public static IEnumerable<Unit> GetMajorBanditStations(Sector sector)
        {
            if ((*(0x3B0AC1B) & 1) != 0) {
                x19 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34));
                goto L_1F2C4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34));
            *(0x3B0AC1B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorExtensions.<GetMajorBanditStations>d__34));
            L_1F2C4F0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F2C53C;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x30) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), sector);
            return x0;
            L_1F2C53C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2C574 Offset: 0x1F2C574
        public static Unit GetSectorHQ(Sector sector)
        {
            if ((*(0x3B0AC1C) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_1F2C5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC1C) = 1;
            L_1F2C5D8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_1F2C6C0;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F2C6A4;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F2C630:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F2C688;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F2C654;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F2C654:
            t4 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2C630;
            }
            if (sector == 0) {
                x0 = t4;
                goto L_1F2C6B8;
            }
            if (MEM64(sector + 0xE0) == 0) {
                x0 = t4;
                goto L_1F2C6BC;
            }
            if (MEM32(MEM64(sector + 0xE0) + 0x38) != 0x400) {
                x0 = t4;
                goto L_1F2C630;
            }
            x0 = t4;
            x21 = 5;
            goto L_1F2C690;
            L_1F2C688:
            x19 = 0;
            x21 = 2;
            L_1F2C690:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F2C69C:
            x0 = (x21 == 5 ? x19 : 0);
            L_1F2C6A4:
            return x0;
            L_1F2C6B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2C6BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2C6C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2C6D4;
            L_1F2C6D4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F2C714;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F2C71C;
            }
            x19 = 0;
            x21 = 0;
            goto L_1F2C69C;
            L_1F2C714:
            x20 = 0;
            goto L_1F2C728;
            L_1F2C71C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F2C728:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F2C748;
            _Unwind_Resume(x19);
            L_1F2C748:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
