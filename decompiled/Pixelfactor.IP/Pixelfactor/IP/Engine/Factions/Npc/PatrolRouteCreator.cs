// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.Npc
// TypeDefIndex: 2035
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.Npc
{
    public static class PatrolRouteCreator
    {
        // ---- Methods ----

        // RVA: 0x210C494 Offset: 0x210C494
        public static PatrolOrder CreatePatrolObjective(Faction faction, Sector startSector, int minPatrolSectorsCount, int maxPatrolSectorsCount, int minNodesInScene, int maxNodesInScene, int maxJumpDistFromStartSector, bool considerStationsAsNodes, Func<Unit, bool> stationNodeChecker)
        {
            local_20 = maxJumpDistFromStartSector;
            local_24 = minNodesInScene;
            if ((*(0x3B0BCC6) & 1) != 0) {
                x1 = startSector;
                x19 = maxPatrolSectorsCount;
                x20 = minPatrolSectorsCount;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PatrolOrder>()));
                x22 = startSector;
                x23 = maxNodesInScene;
                x26 = faction;
                x3 = maxPatrolSectorsCount;
                x4 = minNodesInScene;
                x5 = maxNodesInScene;
                x6 = maxJumpDistFromStartSector;
                x7 = considerStationsAsNodes;
                goto L_210C560;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AIPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PatrolOrder>()));
            *(0x3B0BCC6) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PatrolOrder>()));
            L_210C560:
            t1 = UnityEngine.Random.Range((minPatrolSectorsCount > 1 ? minPatrolSectorsCount : (0 + 1)), ((minPatrolSectorsCount > maxPatrolSectorsCount ? minPatrolSectorsCount : maxPatrolSectorsCount) + 1));
            local_28 = t1;
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t2 == 0) {
                x0 = t2;
                goto L_210C7A0;
            }
            MEM32(t2 + 0x38) = 1;
            MEM8(t2 + 0x54) = 1;
            MEM8(t2 + 0x5C) = 0;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Sector>));
            if (x0 == 0) goto L_210C7A0;
            System.Collections.Generic.List<object>.ctor(x0);
            if (t1 < 1) {
                x24 = t2;
                goto L_210C77C;
            }
            local_2c = 0;
            local_18 = local_90;
            local_14 = (maxNodesInScene + 1);
            local_10 = (x29 & 1);
            local_0 = x0;
            local_8 = faction;
            x21 = &slot(methodof(System.Collections.Generic.List<Vector3>.RemoveAt()));
            x24 = t2;
            x25 = &slot(methodof(System.Collections.Generic.List<AIPatrolPathNode>.Add()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.AIPatrolPathNode));
            x28 = &slot(methodof(System.Collections.Generic.List<Vector3>.get_Item()));
            L_210C618:
            t3 = UnityEngine.Random.Range(minNodesInScene, (maxNodesInScene + 1));
            t4 = Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.GetPossibleSectorPosition(startSector, faction, x29, (x29 & 1), local_90);
            x19 = t4;
            x26 = 0;
            L_210C654:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_210C7A0;
            Pixelfactor.IP.Engine.AIPatrolPathNode.ctor(x0);
            MEM64(x0 + 0x20) = startSector;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), startSector);
            if (x19 == 0) goto L_210C7A0;
            t5 = UnityEngine.Random.Range(0, MEM32(x19 + 0x18));
            System.Collections.Generic.List<Vector3>.get_Item(x19, t5);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            System.Collections.Generic.List<Vector3>.RemoveAt(x19, t5);
            if (MEM64(x24 + 0x60) == 0) {
                x0 = MEM64(x24 + 0x60);
                goto L_210C7A0;
            }
            MEM32(MEM64(x24 + 0x60) + 0x1C) = (MEM32(MEM64(x24 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0x60) + 0x10) == 0) {
                x0 = MEM64(x24 + 0x60);
                goto L_210C7A0;
            }
            if (MEM64(MEM64(x24 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0x60) + 0x10) + 0x18)) {
                x0 = MEM64(x24 + 0x60);
                x20 = x0;
                x9 = MEM64(x25);
                goto L_210C70C;
            }
            MEM32(MEM64(x24 + 0x60) + 0x18) = (MEM64(MEM64(x24 + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0x60) + 0x10) + MEM64(MEM64(x24 + 0x60) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0x60) + 0x10) + MEM64(MEM64(x24 + 0x60) + 0x18)) + 0x20), x0);
            goto L_210C720;
            L_210C70C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            L_210C720:
            if ((x26 + 1) < x29) {
                x26 = (x26 + 1);
                goto L_210C654;
            }
            Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.PopulatePatrolNeighborCache((x26 + 1), startSector, x19, maxJumpDistFromStartSector);
            if (MEM32(x19 + 0x18) < 1) goto L_210C77C;
            t6 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x19);
            local_2c = 1;
            if (1 != t1) {
                x22 = t6;
                x26 = (x26 + 1);
                goto L_210C618;
            }
            L_210C77C:
            return x24;
            L_210C7A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210BDFC Offset: 0x210BDFC
        public static List<Vector3> GetPossibleSectorPosition(Sector sector, Faction faction, int count, bool considerStationsAsNodes, Func<Unit, bool> stationNodeChecker)
        {
            if ((*(0x3B0BCC7) & 1) != 0) {
                x1 = faction;
                x19 = count;
                x2 = count;
                x20 = sector;
                x21 = faction;
                x22 = stationNodeChecker;
                x23 = considerStationsAsNodes;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass1_0));
                x3 = considerStationsAsNodes;
                x4 = stationNodeChecker;
                goto L_210BEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Vector3>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass1_0.<GetPossibleSectorPosition>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass1_0));
            *(0x3B0BCC7) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass1_0));
            L_210BEEC:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_210C348;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), faction);
            if ((considerStationsAsNodes & 1) == 0) {
                x21 = 0;
                x24 = x0;
                goto L_210BF34;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.GetKnownFriendlyStationsInSector(sector, MEM64((x0 + 0x10)), stationNodeChecker);
            x0 = t1;
            x21 = t1;
            x24 = x0;
            L_210BF34:
            if (sector == 0) goto L_210C348;
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 8);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Vector3>));
            if (x0 == 0) goto L_210C348;
            System.Collections.Generic.List<Vector3>.ctor(x0);
            if (t2 == 0) {
                x22 = t2;
                x23 = x0;
                goto L_210BFDC;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_210C348;
            System.Func<object, bool>.ctor(x0, x24, methodof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass1_0.<GetPossibleSectorPosition>b__0()));
            t3 = System.Linq.Enumerable.Where<object>(t2, x0);
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            x22 = t2;
            x23 = x0;
            x24 = t4;
            goto L_210BFE0;
            L_210BFDC:
            x24 = 0;
            L_210BFE0:
            if (count < 1) goto L_210C31C;
            f12 = ?;
            f13 = *(0x2B42588);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x27 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            x28 = 0x3b07000;
            L_210C008:
            t5 = UnityEngine.Random.get_value();
            if (x21 == 0) goto L_210C0D8;
            if (t5 >= 0) goto L_210C0D8;
            if (MEM32(x21 + 0x18) < 1) {
                x1 = MEM32(x21 + 0x18);
                goto L_210C0D8;
            }
            t6 = UnityEngine.Random.Range(0, MEM32(x21 + 0x18));
            t7 = System.Collections.Generic.List<object>.get_Item(x21, t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_210C348;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(t7) + 0x1B8))(t7, MEM64(MEM64(t7) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t9 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            MEM32(x23 + 0x1C) = (MEM32(x23 + 0x1C) + 1);
            if (MEM64(x23 + 0x10) == 0) {
                x0 = t9;
                goto L_210C348;
            }
            if (MEM64(x23 + 0x18) >= MEM32(MEM64(x23 + 0x10) + 0x18)) {
                x26 = t6;
                x9 = methodof(System.Collections.Generic.List<Vector3>.Add());
                goto L_210C2E8;
            }
            MEM32(x23 + 0x18) = (MEM64(x23 + 0x18) + 1);
            MEM64((MEM64(x23 + 0x10) + (MEM64(x23 + 0x18) * 12)) + 0x20) = (f0 + (f0 * 0x43960000));
            MEM64((MEM64(x23 + 0x10) + (MEM64(x23 + 0x18) * 12)) + 0x28) = (f1 + (f1 * 0x43960000));
            MEM32((MEM64(x23 + 0x10) + (MEM64(x23 + 0x18) * 12)) + 0x28) = (f2 + (f2 * 0x43960000));
            x26 = t6;
            goto L_210C2FC;
            L_210C0D8:
            if (x22 == 0) goto L_210C1D0;
            if (x24 == 0) goto L_210C348;
            if (MEM32(x24 + 0x18) < 1) {
                x1 = MEM32(x24 + 0x18);
                goto L_210C1D0;
            }
            t10 = UnityEngine.Random.Range(0, MEM32(x24 + 0x18));
            t11 = System.Collections.Generic.List<object>.get_Item(x24, t10);
            System.Collections.Generic.List<object>.RemoveAt(x24, t10);
            if (t11 == 0) goto L_210C348;
            t12 = INDIRECT_CALL(MEM64(MEM64(t11) + 0x1B8))(t11, MEM64(MEM64(t11) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t13 = UnityEngine.Component.get_transform(t11);
            if (t13 == 0) {
                x0 = t13;
                goto L_210C348;
            }
            t14 = UnityEngine.Transform.get_forward(t13);
            MEM32(x23 + 0x1C) = (MEM32(x23 + 0x1C) + 1);
            if (MEM64(x23 + 0x10) == 0) {
                x0 = t14;
                goto L_210C348;
            }
            if (MEM64(x23 + 0x18) < MEM32(MEM64(x23 + 0x10) + 0x18)) {
                f0 = (f0 + (f0 * 0x43af0000));
                f1 = (f1 + (f1 * 0x43af0000));
                f2 = (f2 + (f2 * 0x43af0000));
                x10 = MEM64(x23 + 0x18);
                x27 = x29;
                x8 = MEM64(x23 + 0x10);
                x9 = methodof(System.Collections.Generic.List<Vector3>.Add());
                goto L_210C2CC;
            }
            x27 = x29;
            x9 = methodof(System.Collections.Generic.List<Vector3>.Add());
            L_210C1B8:
            System.Collections.Generic.List<Vector3>.AddWithResize(x23, MEM64(MEM64(MEM64(x9 + 0x20) + 0xC0) + 0x70));
            goto L_210C314;
            L_210C1D0:
            Pixelfactor.Maths.RandomXZDirection();
            t15 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(sector);
            t16 = UnityEngine.Random.Range(0, x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f10 = f2;
                f11 = t16;
                f8 = f0;
                f9 = f1;
                goto L_210C214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f10 = f2;
            f11 = t16;
            f8 = f0;
            f9 = f1;
            L_210C214:
            if (MEM8(x28 + 0xB16) != 0) goto L_210C22C;
            IL2CPP_RUNTIME_CLASS_INIT(x25);
            MEM8(x28 + 0xB16) = 1;
            L_210C22C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_210C240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_210C240:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_210C348;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 * f11);
                f8 = (f8 * f11);
                f9 = (f9 * f11);
                x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_210C274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 * f11);
            f8 = (f8 * f11);
            f9 = (f9 * f11);
            x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_210C274:
            t17 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(sector, x26, 4, 0, x4);
            MEM32(x23 + 0x1C) = (MEM32(x23 + 0x1C) + 1);
            if (MEM64(x23 + 0x10) == 0) {
                x0 = t17;
                goto L_210C348;
            }
            if (MEM64(x23 + 0x18) >= MEM32(MEM64(x23 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<Vector3>.Add());
                goto L_210C1B8;
            }
            x10 = MEM64(x23 + 0x18);
            x8 = MEM64(x23 + 0x10);
            x9 = methodof(System.Collections.Generic.List<Vector3>.Add());
            L_210C2CC:
            MEM32(x23 + 0x18) = (x10 + 1);
            MEM64((x8 + (x10 * 12)) + 0x20) = f0;
            MEM64((x8 + (x10 * 12)) + 0x28) = f1;
            MEM32((x8 + (x10 * 12)) + 0x28) = f2;
            goto L_210C314;
            L_210C2E8:
            System.Collections.Generic.List<Vector3>.AddWithResize(x23, MEM64(MEM64(MEM64(x9 + 0x20) + 0xC0) + 0x70));
            L_210C2FC:
            System.Collections.Generic.List<object>.RemoveAt(x21, x26);
            L_210C314:
            if (MEM64(x23 + 0x18) != MEM32(MEM64(x23 + 0x10) + 0x18)) {
                x19 = (count - 1);
                goto L_210C008;
            }
            L_210C31C:
            return x23;
            L_210C348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210C7A4 Offset: 0x210C7A4
        private static void PopulatePatrolNeighborCache(Faction faction, Sector sector, List<Sector> cache, int maxJumpDistFromStartScene)
        {
            if ((*(0x3B0BCC8) & 1) != 0) {
                x0 = faction;
                x1 = sector;
                x19 = maxJumpDistFromStartScene;
                x2 = cache;
                x20 = cache;
                x21 = sector;
                x22 = faction;
                x3 = maxJumpDistFromStartScene;
                goto L_210C828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            *(0x3B0BCC8) = 1;
            L_210C828:
            local_30 = f0;
            local_38 = f0;
            local_20 = 0;
            local_28 = 0;
            if (cache == 0) goto L_210C998;
            MEM32(cache + 0x18) = 0;
            MEM32(cache + 0x1C) = (MEM32(cache + 0x1C) + 1);
            if (MEM32(cache + 0x18) < 1) {
                x2 = MEM32(cache + 0x18);
                goto L_210C85C;
            }
            System.Array.Clear(MEM64(cache + 0x10), 0, MEM32(cache + 0x18));
            L_210C85C:
            if (sector == 0) goto L_210C998;
            if (MEM64(sector + 0xB8) == 0) {
                x0 = MEM64(sector + 0xB8);
                goto L_210C998;
            }
            t1 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(sector + 0xB8));
            local_30 = local_0;
            local_38 = local_8;
            x0 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<Sector>.Add()));
            L_210C89C:
            t2 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_210C964;
            }
            local_20 = local_40;
            t3 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_210C89C;
            }
            if (faction == 0) {
                x0 = t3;
                goto L_210C98C;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_210C990;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.CanTraverseIntoNeighbour(MEM64(faction + 0xA0), local_40, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_210C89C;
            }
            if (((maxJumpDistFromStartScene >> 31) & 1) != 0) {
                x0 = t4;
                x23 = local_40;
                goto L_210C904;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(sector, local_40);
            if (t5 > maxJumpDistFromStartScene) {
                x0 = t5;
                goto L_210C89C;
            }
            x0 = t5;
            x23 = local_40;
            L_210C904:
            MEM32(cache + 0x1C) = (MEM32(cache + 0x1C) + 1);
            if (MEM64(cache + 0x10) == 0) goto L_210C994;
            if (MEM64(cache + 0x18) >= MEM32(MEM64(cache + 0x10) + 0x18)) {
                x9 = MEM64(x26);
                goto L_210C948;
            }
            MEM32(cache + 0x18) = (MEM64(cache + 0x18) + 1);
            MEM64((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20), x23);
            goto L_210C89C;
            L_210C948:
            System.Collections.Generic.List<object>.AddWithResize(cache, x23);
            goto L_210C89C;
            L_210C964:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            L_210C970:
            return;
            L_210C98C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210C990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210C994:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210C998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210C9B8;
            L_210C9B8:
            if (x1 != 1) {
                x19 = x0;
                goto L_210C9EC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (MEM64(t6) == 0) goto L_210C970;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_210C9EC:
            x20 = 0;
            goto L_210C9F8;
            L_210C9F8:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_210CA10;
            _Unwind_Resume(x19);
            L_210CA10:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210CA24 Offset: 0x210CA24
        private static List<Unit> GetKnownFriendlyStationsInSector(Sector sector, Faction faction, Func<Unit, bool> stationNodeChecker)
        {
            if ((*(0x3B0BCC9) & 1) != 0) {
                x1 = faction;
                x19 = sector;
                x2 = stationNodeChecker;
                x20 = stationNodeChecker;
                x22 = faction;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass3_0));
                goto L_210CA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass3_0.<GetKnownFriendlyStationsInSector>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass3_0));
            *(0x3B0BCC9) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass3_0));
            L_210CA94:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_210CB5C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), faction);
            MEM64(x0 + 0x18) = stationNodeChecker;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), stationNodeChecker);
            if (sector == 0) goto L_210CB5C;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_210CB4C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_210CB5C;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.<>c__DisplayClass3_0.<GetKnownFriendlyStationsInSector>b__0()));
            System.Linq.Enumerable.Where<object>(t1, x0);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_210CB4C:
            return x0;
            L_210CB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
