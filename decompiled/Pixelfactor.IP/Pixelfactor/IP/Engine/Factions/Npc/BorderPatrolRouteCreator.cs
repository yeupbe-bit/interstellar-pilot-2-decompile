// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.Npc
// TypeDefIndex: 2032
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.Npc
{
    public static class BorderPatrolRouteCreator
    {
        // ---- Methods ----

        // RVA: 0x210B5A0 Offset: 0x210B5A0
        public static PatrolOrder TryCreate(Faction faction, Sector startSector, int minPatrolScenesCount, int maxPatrolScenesCount, int minNodesInScene, int maxNodesInScene, int maxJumpDistFromStartScene, bool considerStationsAsNodes, Func<Unit, bool> stationNodeChecker)
        {
            local_44 = minNodesInScene;
            if ((*(0x3B0BCC4) & 1) != 0) {
                x1 = startSector;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c__DisplayClass0_0));
                x2 = minPatrolScenesCount;
                x23 = startSector;
                x24 = considerStationsAsNodes;
                x25 = maxPatrolScenesCount;
                x26 = minPatrolScenesCount;
                x27 = faction;
                x28 = maxNodesInScene;
                x3 = maxPatrolScenesCount;
                x4 = minNodesInScene;
                x5 = maxNodesInScene;
                x6 = maxJumpDistFromStartScene;
                x7 = considerStationsAsNodes;
                goto L_210B774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AIPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<BorderPatrolRouteCreator.BorderSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<BorderPatrolRouteCreator.BorderSector, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Sector, BorderPatrolRouteCreator.BorderSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<BorderPatrolRouteCreator.BorderSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<BorderPatrolRouteCreator.BorderSector, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, BorderPatrolRouteCreator.BorderSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BorderPatrolRouteCreator.BorderSector>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BorderPatrolRouteCreator.BorderSector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BorderPatrolRouteCreator.BorderSector>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c.<TryCreate>b__0_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c__DisplayClass0_0.<TryCreate>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c__DisplayClass0_0.<TryCreate>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c__DisplayClass0_0.<TryCreate>b__3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c__DisplayClass0_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PatrolOrder>()));
            *(0x3B0BCC4) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c__DisplayClass0_0));
            L_210B774:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_210BD50;
            System.Object.ctor(x0);
            MEM64(x29 + 0x10) = faction;
            IL2CPP_WRITE_BARRIER((x29 + 0x10), faction);
            MEM64(x29 + 0x18) = startSector;
            IL2CPP_WRITE_BARRIER((x29 + 0x18), startSector);
            local_38 = (x29 + 0x10);
            if (MEM64((x29 + 0x10)) == 0) goto L_210BD50;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, bool>));
            if (x0 == 0) goto L_210BD50;
            System.Func<object, bool>.ctor(x0, x29, methodof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c__DisplayClass0_0.<TryCreate>b__0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64((x29 + 0x10)) + 0xC0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, BorderPatrolRouteCreator.BorderSector>));
            if (x0 == 0) goto L_210BD50;
            System.Func<object, BorderPatrolRouteCreator.BorderSector>.ctor(x0, x29, methodof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c__DisplayClass0_0.<TryCreate>b__1()));
            t2 = System.Linq.Enumerable.Select<object, BorderPatrolRouteCreator.BorderSector>(t1, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c);
                goto L_210B884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c));
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c);
            L_210B884:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x19 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_210B8F0;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_210B8A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x21);
            L_210B8A4:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<BorderPatrolRouteCreator.BorderSector, int>));
            if (x0 == 0) goto L_210BD50;
            System.Func<BorderPatrolRouteCreator.BorderSector, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c.<TryCreate>b__0_2()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x8), x0);
            x19 = x0;
            L_210B8F0:
            t3 = System.Linq.Enumerable.OrderBy<BorderPatrolRouteCreator.BorderSector, int>(x20, x19);
            t4 = System.Linq.Enumerable.ToList<BorderPatrolRouteCreator.BorderSector>(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_210BD50;
            }
            if (MEM32(t4 + 0x18) == 0) goto L_210BD18;
            t5 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t5 == 0) {
                x0 = t5;
                goto L_210BD50;
            }
            local_8 = maxNodesInScene;
            local_c = considerStationsAsNodes;
            MEM8(t5 + 0x5C) = 0;
            MEM32(t5 + 0x38) = 1;
            MEM8(t5 + 0x54) = 1;
            MEM32(t5 + 0x30) = 0x44160000;
            t6 = UnityEngine.Random.Range((minPatrolScenesCount > 1 ? minPatrolScenesCount : (0 + 1)), ((MEM32(t4 + 0x18) < (minPatrolScenesCount > maxPatrolScenesCount ? minPatrolScenesCount : maxPatrolScenesCount) ? MEM32(t4 + 0x18) : (minPatrolScenesCount > maxPatrolScenesCount ? minPatrolScenesCount : maxPatrolScenesCount)) + 1));
            local_1c = t6;
            MEM64(x29 + 0x20) = local_b18;
            local_20 = (x29 + 0x20);
            IL2CPP_WRITE_BARRIER((x29 + 0x20), local_b18);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Sector>));
            if (x0 == 0) {
                x23 = t5;
                goto L_210BD50;
            }
            local_28 = local_e0;
            System.Collections.Generic.List<object>.ctor(x0);
            local_10 = x29;
            local_30 = (x29 + 0x28);
            x20 = &slot(methodof(System.Collections.Generic.List<Vector3>.RemoveAt()));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.AIPatrolPathNode));
            x23 = t5;
            x25 = &slot(methodof(System.Collections.Generic.List<Vector3>.get_Item()));
            x26 = x0;
            x27 = t4;
            x28 = &slot(typeof(UnityEngine.Object));
            L_210BA04:
            if (MEM64((x29 + 0x28)) != 0) {
                x19 = MEM64((x29 + 0x28));
                goto L_210BA54;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<BorderPatrolRouteCreator.BorderSector, int>));
            if (x0 == 0) goto L_210BD50;
            System.Func<BorderPatrolRouteCreator.BorderSector, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.<>c__DisplayClass0_0.<TryCreate>b__3()));
            MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((x29 + 0x28), x0);
            x19 = x0;
            L_210BA54:
            t7 = System.Linq.Enumerable.OrderBy<BorderPatrolRouteCreator.BorderSector, int>(x27, x19);
            t8 = System.Linq.Enumerable.First<BorderPatrolRouteCreator.BorderSector>(t7);
            MEM32(x26 + 0x1C) = (MEM32(x26 + 0x1C) + 1);
            if (MEM64(x26 + 0x10) == 0) {
                x0 = t8;
                goto L_210BD50;
            }
            if (MEM64(x26 + 0x18) >= MEM32(MEM64(x26 + 0x10) + 0x18)) {
                x22 = t8;
                x9 = methodof(System.Collections.Generic.List<Sector>.Add());
                goto L_210BACC;
            }
            MEM32(x26 + 0x18) = (MEM64(x26 + 0x18) + 1);
            MEM64((MEM64(x26 + 0x10) + MEM64(x26 + 0x18)) + 0x20) = t8;
            IL2CPP_WRITE_BARRIER(((MEM64(x26 + 0x10) + MEM64(x26 + 0x18)) + 0x20), t8);
            x22 = t8;
            goto L_210BAE4;
            L_210BACC:
            System.Collections.Generic.List<object>.AddWithResize(x26, x22);
            L_210BAE4:
            if (MEM32(x27 + 0x18) < 1) goto L_210BB64;
            x19 = 0;
            L_210BAF4:
            t9 = System.Collections.Generic.List<BorderPatrolRouteCreator.BorderSector>.get_Item(x27, x19);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t9;
                goto L_210BB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t9;
            L_210BB24:
            t10 = UnityEngine.Object.op_Equality(x24, x22);
            if ((t10 & 1) != 0) goto L_210BB4C;
            if ((x19 + 1) < MEM32(x27 + 0x18)) {
                x19 = (x19 + 1);
                goto L_210BAF4;
            }
            goto L_210BB64;
            L_210BB4C:
            System.Collections.Generic.List<BorderPatrolRouteCreator.BorderSector>.RemoveAt(x27, x19);
            L_210BB64:
            MEM64((x29 + 0x20)) = x22;
            IL2CPP_WRITE_BARRIER((x29 + 0x20), x22);
            if (MEM32(x27 + 0x18) < 1) goto L_210BB90;
            if (MEM32(x26 + 0x18) < t6) goto L_210BA04;
            L_210BB90:
            t11 = System.Collections.Generic.List<object>.GetEnumerator(x26);
            local_70 = local_58;
            local_30 = (maxNodesInScene + 1);
            local_60 = local_48;
            x0 = t11;
            x22 = (considerStationsAsNodes & 1);
            L_210BBCC:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_210BD00;
            }
            t13 = UnityEngine.Random.Range(minNodesInScene, (maxNodesInScene + 1));
            t14 = Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.GetPossibleSectorPosition(x24, MEM64((x29 + 0x10)), t13, x22, local_e0);
            if (t13 < 1) {
                x0 = t14;
                goto L_210BBCC;
            }
            x26 = t13;
            x27 = t14;
            L_210BC24:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_210BD40;
            Pixelfactor.IP.Engine.AIPatrolPathNode.ctor(x0);
            MEM64(x0 + 0x20) = x24;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x24);
            if (x27 == 0) goto L_210BD44;
            t15 = UnityEngine.Random.Range(0, MEM32(x27 + 0x18));
            System.Collections.Generic.List<Vector3>.get_Item(x27, t15);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            System.Collections.Generic.List<Vector3>.RemoveAt(x27, t15);
            if (MEM64(x23 + 0x60) == 0) {
                x0 = MEM64(x23 + 0x60);
                goto L_210BD48;
            }
            MEM32(MEM64(x23 + 0x60) + 0x1C) = (MEM32(MEM64(x23 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x23 + 0x60) + 0x10) == 0) {
                x0 = MEM64(x23 + 0x60);
                goto L_210BD4C;
            }
            if (MEM64(MEM64(x23 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x23 + 0x60) + 0x10) + 0x18)) {
                x0 = MEM64(x23 + 0x60);
                x28 = x0;
                x9 = local_b0;
                goto L_210BCE0;
            }
            MEM32(MEM64(x23 + 0x60) + 0x18) = (MEM64(MEM64(x23 + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(x23 + 0x60) + 0x10) + MEM64(MEM64(x23 + 0x60) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x23 + 0x60) + 0x10) + MEM64(MEM64(x23 + 0x60) + 0x18)) + 0x20), x0);
            goto L_210BCF4;
            L_210BCE0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x28);
            L_210BCF4:
            if (MEM64(MEM64(x23 + 0x60) + 0x18) != MEM32(MEM64(MEM64(x23 + 0x60) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_210BC24;
            }
            goto L_210BBCC;
            L_210BD00:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            goto L_210BD1C;
            L_210BD18:
            x23 = 0;
            L_210BD1C:
            return x23;
            L_210BD40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210BD44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210BD48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210BD4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210BD50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210BD80;
            L_210BD80:
            if (x1 != 1) {
                x19 = x0;
                goto L_210BDBC;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t16) == 0) goto L_210BD1C;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x19 = x0;
            L_210BDBC:
            x20 = 0;
            goto L_210BDC8;
            L_210BDC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x20 != 0) goto L_210BDE8;
            _Unwind_Resume(x19);
            L_210BDE8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
