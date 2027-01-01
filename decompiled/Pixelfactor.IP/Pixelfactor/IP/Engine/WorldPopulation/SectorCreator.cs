// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldPopulation
// TypeDefIndex: 1564
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldPopulation
{
    public static class SectorCreator
    {
        // ---- Methods ----

        // RVA: 0x2008140 Offset: 0x2008140
        public static void CreateSectorsAndWormholes(Transform root, IEnumerable<SectorBlueprint> nodes, EngineASX engine, IEnumerable<Sector> sectorPrefabs, Wormhole wormholePrefab, float sectorMapPositionScaleFudge, SectorLightingSettings sectorLightingSettings)
        {
            local_18 = sectorPrefabs;
            local_20 = sectorMapPositionScaleFudge;
            local_10 = engine;
            local_a8 = root;
            if ((*(0x3B0B476) & 1) != 0) {
                f8 = f0;
                x1 = nodes;
                x19 = &slot(typeof(System.Collections.Generic.Dictionary<SectorBlueprint, Sector>));
                x2 = engine;
                x20 = 0x3b0b000;
                x22 = nodes;
                x24 = wormholePrefab;
                x3 = sectorPrefabs;
                x4 = wormholePrefab;
                x5 = sectorMapPositionScaleFudge;
                x6 = sectorLightingSettings;
                goto L_20082CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorConnection, Wormhole>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, Sector>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorConnection, Wormhole>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, Sector>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<SectorBlueprint, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<SectorConnection, Wormhole>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Contains<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B476) = 1;
            f8 = f0;
            x19 = &slot(typeof(System.Collections.Generic.Dictionary<SectorBlueprint, Sector>));
            x20 = 0x3b0b000;
            L_20082CC:
            local_88 = 0;
            local_90 = 0;
            local_80 = 0;
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2008E44;
            System.Collections.Generic.Dictionary<object, object>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<SectorConnection, Wormhole>));
            if (x0 == 0) {
                x20 = x0;
                goto L_2008E44;
            }
            System.Collections.Generic.Dictionary<object, object>.ctor(x0);
            if (nodes == 0) {
                x20 = x0;
                x21 = x0;
                goto L_2008E44;
            }
            if (MEM16(MEM64(nodes) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
                x20 = x0;
                x21 = x0;
                goto L_2008368;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
            x10 = (MEM64(MEM64(nodes) + 0xB0) + 8);
            x20 = x0;
            x21 = x0;
            x8 = MEM64(nodes);
            x9 = MEM16(MEM64(nodes) + 0x12A);
            L_2008350:
            if (MEM64(x10 - 0x8) == x1) goto L_2008378;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2008350;
            }
            L_2008368:
            il2cpp_helper_0xB00148(nodes);
            goto L_2008384;
            L_2008378:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2008384:
            t1 = INDIRECT_CALL(MEM64(x0))(nodes, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x28 = t1;
                goto L_2008E50;
            }
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<SectorConnection>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.MoveNext()));
            x26 = &slot(methodof(System.Linq.Enumerable.Contains<SectorBlueprint>()));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = t1;
            L_20083B8:
            if (MEM16(MEM64(x28) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20083E8;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x28) + 0xB0) + 8);
            x8 = MEM64(x28);
            x9 = MEM16(MEM64(x28) + 0x12A);
            L_20083D0:
            if (MEM64(x10 - 0x8) == x1) goto L_20083F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20083D0;
            }
            L_20083E8:
            il2cpp_helper_0xB00148(x28);
            goto L_2008404;
            L_20083F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2008404:
            t2 = INDIRECT_CALL(MEM64(x0))(x28, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2008590;
            }
            if (MEM16(MEM64(x28) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>);
                goto L_200844C;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>);
            x10 = (MEM64(MEM64(x28) + 0xB0) + 8);
            x8 = MEM64(x28);
            x9 = MEM16(MEM64(x28) + 0x12A);
            L_2008434:
            if (MEM64(x10 - 0x8) == x1) goto L_200845C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2008434;
            }
            L_200844C:
            il2cpp_helper_0xB00148(x28);
            goto L_2008468;
            L_200845C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2008468:
            t3 = INDIRECT_CALL(MEM64(x0))(x28, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_2008E08;
            }
            if (local_b28 == 0) {
                x0 = local_b28;
                goto L_2008E0C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(local_b28);
            local_80 = local_28;
            local_90 = local_38;
            x0 = t4;
            L_20084A0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x80));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2008510;
            }
            if (&slot(typeof(System.Collections.Generic.Dictionary<SectorConnection, Wormhole>)) == 0) {
                x0 = t5;
                goto L_2008530;
            }
            t6 = System.Linq.Enumerable.Contains<object>(nodes, MEM64(&slot(typeof(System.Collections.Generic.Dictionary<SectorConnection, Wormhole>)) + 0x10));
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_20084A0;
            }
            il2cpp_helper_0xB0E95C("Node {0} has a connection pointing to a node that doesn't exist in the collection ({1})" /* string literal */);
            t7 = System.String.Format(x0, x29, MEM64(&slot(typeof(System.Collections.Generic.Dictionary<SectorConnection, Wormhole>)) + 0x10));
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x19 = t7;
                goto L_2008538;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2008E08;
            L_2008510:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (x29 == 0) goto L_20083B8;
            goto L_2008E10;
            L_2008530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2008E08;
            L_2008538:
            System.Exception.ctor(x29, x19);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.CreateSectorsAndWormholes()));
            il2cpp_helper_0xB0EA70(x29);
            goto L_2008E08;
            L_2008590:
            if (x28 == 0) {
                x19 = 0;
                goto L_20085F8;
            }
            if (MEM16(MEM64(x28) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x19 = 0;
                goto L_20085D0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x28) + 0xB0) + 8);
            x19 = 0;
            x8 = MEM64(x28);
            x9 = MEM16(MEM64(x28) + 0x12A);
            L_20085B8:
            if (MEM64(x10 - 0x8) == x1) goto L_20085E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20085B8;
            }
            L_20085D0:
            il2cpp_helper_0xB00148(x28);
            goto L_20085EC;
            L_20085E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20085EC:
            t8 = INDIRECT_CALL(MEM64(x0))(x28, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            L_20085F8:
            if (x19 != 0) goto L_2008F1C;
            if (MEM16(MEM64(nodes) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
                goto L_2008634;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
            x10 = (MEM64(MEM64(nodes) + 0xB0) + 8);
            x8 = MEM64(nodes);
            x9 = MEM16(MEM64(nodes) + 0x12A);
            L_200861C:
            if (MEM64(x10 - 0x8) == x1) goto L_2008644;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_200861C;
            }
            L_2008634:
            il2cpp_helper_0xB00148(nodes);
            goto L_2008650;
            L_2008644:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2008650:
            t9 = INDIRECT_CALL(MEM64(x0))(nodes, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t9 == 0) {
                x0 = t9;
                x28 = t9;
                goto L_2008E54;
            }
            x0 = t9;
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(methodof(System.Collections.Generic.List<SectorConnection>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.MoveNext()));
            x28 = t9;
            L_2008684:
            if (MEM16(MEM64(x28) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20086B4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x28) + 0xB0) + 8);
            x8 = MEM64(x28);
            x9 = MEM16(MEM64(x28) + 0x12A);
            L_200869C:
            if (MEM64(x10 - 0x8) == x1) goto L_20086C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_200869C;
            }
            L_20086B4:
            il2cpp_helper_0xB00148(x28);
            goto L_20086D0;
            L_20086C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20086D0:
            t10 = INDIRECT_CALL(MEM64(x0))(x28, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_200887C;
            }
            if (MEM16(MEM64(x28) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>);
                goto L_2008718;
            }
            x0 = t10;
            x1 = typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>);
            x10 = (MEM64(MEM64(x28) + 0xB0) + 8);
            x8 = MEM64(x28);
            x9 = MEM16(MEM64(x28) + 0x12A);
            L_2008700:
            if (MEM64(x10 - 0x8) == x1) goto L_2008728;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2008700;
            }
            L_2008718:
            il2cpp_helper_0xB00148(x28);
            goto L_2008734;
            L_2008728:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2008734:
            t11 = INDIRECT_CALL(MEM64(x0))(x28, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t12 = Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.CreateSector(t11, sectorPrefabs, sectorMapPositionScaleFudge, x3);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t12;
                x27 = t11;
                goto L_200876C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t12;
            x27 = t11;
            L_200876C:
            t13 = UnityEngine.Object.op_Inequality(root, 0);
            if ((t13 & 1) == 0) goto L_20087A4;
            if (x19 == 0) {
                x0 = t13;
                goto L_2008E3C;
            }
            t14 = UnityEngine.Component.get_transform(x19);
            if (t14 == 0) {
                x0 = t14;
                goto L_2008E40;
            }
            UnityEngine.Transform.SetParent(t14, root, 1);
            L_20087A4:
            System.Collections.Generic.Dictionary<object, object>.set_Item(x20, x27, x19);
            if (x27 == 0) goto L_2008E20;
            if (MEM64(x27 + 0x28) == 0) {
                x0 = MEM64(x27 + 0x28);
                goto L_2008E24;
            }
            t15 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x27 + 0x28));
            local_80 = local_28;
            local_90 = local_38;
            x0 = t15;
            L_20087E8:
            t16 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x80));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_2008820;
            }
            t17 = Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.CreateWormhole(wormholePrefab, x19);
            System.Collections.Generic.Dictionary<object, object>.set_Item(x21, x27, t17);
            goto L_20087E8;
            L_2008820:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (0 != 0) {
                x27 = 0;
                goto L_2008E18;
            }
            if (9 == 0) {
                x27 = 0;
                goto L_2008684;
            }
            if (9 == 9) {
                x27 = 0;
                goto L_2008684;
            }
            x19 = 9;
            x27 = 0;
            goto L_200888C;
            L_200887C:
            if (x28 != 0) {
                x19 = 14;
                x23 = 0;
                goto L_2008894;
            }
            x19 = 14;
            x23 = 0;
            goto L_20088F4;
            L_200888C:
            if (x28 == 0) {
                x23 = 0;
                goto L_20088F4;
            }
            x23 = 0;
            L_2008894:
            if (MEM16(MEM64(x28) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20088CC;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x28) + 0xB0) + 8);
            x8 = MEM64(x28);
            x9 = MEM16(MEM64(x28) + 0x12A);
            L_20088B4:
            if (MEM64(x10 - 0x8) == x1) goto L_20088DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20088B4;
            }
            L_20088CC:
            il2cpp_helper_0xB00148(x28);
            goto L_20088E8;
            L_20088DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20088E8:
            t18 = INDIRECT_CALL(MEM64(x0))(x28, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t18;
            L_20088F4:
            if (x23 != 0) goto L_2008E58;
            if (x19 == 14) goto L_2008904;
            if (x19 != 0) goto L_2008D44;
            L_2008904:
            if (engine == 0) goto L_2008E44;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(engine + 0x5A8);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2008928;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(engine + 0x5A8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2008928:
            if (*(0x3B07B16) != 0) goto L_2008948;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2008948:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_200895C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_200895C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2008E44;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2008E44;
            Pixelfactor.IP.Engine.SectorPositioner.PositionSectors(x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8));
            if (MEM16(MEM64(nodes) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
                goto L_20089B8;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
            x10 = (MEM64(MEM64(nodes) + 0xB0) + 8);
            x8 = MEM64(nodes);
            x9 = MEM16(MEM64(nodes) + 0x12A);
            L_20089A0:
            if (MEM64(x10 - 0x8) == x1) goto L_20089C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20089A0;
            }
            L_20089B8:
            il2cpp_helper_0xB00148(nodes);
            goto L_20089D4;
            L_20089C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20089D4:
            t19 = INDIRECT_CALL(MEM64(x0))(nodes, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t19 == 0) {
                x0 = t19;
                x22 = t19;
                goto L_2008E60;
            }
            x0 = t19;
            x22 = t19;
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, Sector>.get_Item()));
            x27 = &slot(methodof(System.Collections.Generic.List<SectorConnection>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.MoveNext()));
            L_2008A10:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2008A40;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_2008A28:
            if (MEM64(x10 - 0x8) == x1) goto L_2008A50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2008A28;
            }
            L_2008A40:
            il2cpp_helper_0xB00148(x22);
            goto L_2008A5C;
            L_2008A50:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2008A5C:
            t20 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_2008B7C;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2008A9C;
            }
            x0 = t20;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_2008A84:
            if (MEM64(x10 - 0x8) == x1) goto L_2008AAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2008A84;
            }
            L_2008A9C:
            il2cpp_helper_0xB00148(x22);
            goto L_2008AB8;
            L_2008AAC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2008AB8:
            t21 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t22 = System.Collections.Generic.Dictionary<object, object>.get_Item(x20, t21);
            if (t21 == 0) {
                x0 = t22;
                goto L_2008E28;
            }
            if (MEM64(t21 + 0x28) == 0) {
                x0 = MEM64(t21 + 0x28);
                goto L_2008E2C;
            }
            t23 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t21 + 0x28));
            local_80 = local_28;
            local_90 = local_38;
            x0 = t23;
            x19 = t21;
            L_2008B00:
            t24 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x80));
            if ((t24 & 1) == 0) {
                x0 = t24;
                goto L_2008B28;
            }
            Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.LinkWormhole(x20, x21, x19, local_38);
            goto L_2008B00;
            L_2008B28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (0 != 0) {
                x23 = 0;
                goto L_2008E30;
            }
            if (x29 == 0) {
                x23 = 0;
                goto L_2008A10;
            }
            if (x29 == 15) {
                x23 = 0;
                goto L_2008A10;
            }
            x23 = 0;
            goto L_2008B8C;
            L_2008B7C:
            if (x22 != 0) {
                x19 = 0;
                goto L_2008B94;
            }
            x19 = 0;
            goto L_2008BF4;
            L_2008B8C:
            if (x22 == 0) {
                x19 = 0;
                goto L_2008BF4;
            }
            x19 = 0;
            L_2008B94:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2008BCC;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_2008BB4:
            if (MEM64(x10 - 0x8) == x1) goto L_2008BDC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2008BB4;
            }
            L_2008BCC:
            il2cpp_helper_0xB00148(x22);
            goto L_2008BE8;
            L_2008BDC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2008BE8:
            t25 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2008BF4:
            if (x19 != 0) goto L_2008F1C;
            if (x29 == 0x13) goto L_2008C04;
            if (x29 != 0) goto L_2008D44;
            L_2008C04:
            if (MEM64(engine + 0x5A8) == 0) {
                x0 = MEM64(engine + 0x5A8);
                goto L_2008E44;
            }
            t26 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(engine + 0x5A8));
            local_60 = local_28;
            local_70 = local_38;
            x0 = t26;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_2008C5C:
            t27 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t27 & 1) == 0) {
                x0 = t27;
                goto L_2008D38;
            }
            if (local_38 == 0) {
                x0 = local_38;
                goto L_2008E38;
            }
            t28 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_38, 8);
            if (t28 == 0) {
                x0 = t28;
                goto L_2008C5C;
            }
            t29 = System.Collections.Generic.HashSet<object>.GetEnumerator(t28);
            local_40 = local_28;
            local_50 = local_38;
            x0 = t29;
            L_2008CA0:
            t30 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t30 & 1) == 0) {
                x0 = t30;
                goto L_2008CD4;
            }
            if (local_38 == 0) {
                x0 = t30;
                goto L_2008CFC;
            }
            if (MEM64(local_38 + 0xB8) == 0) {
                x0 = MEM64(local_38 + 0xB8);
                goto L_2008D04;
            }
            Pixelfactor.IP.Engine.Wormhole.AutoTransformGate(MEM64(local_38 + 0xB8), 1, 1);
            goto L_2008CA0;
            L_2008CD4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            if (0 != 0) {
                x20 = 0;
                goto L_2008E48;
            }
            if (0x14 == 0x14) {
                x20 = 0;
                goto L_2008C5C;
            }
            if (0x14 == 0) {
                x20 = 0;
                goto L_2008C5C;
            }
            goto L_2008D38;
            L_2008CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2008E08;
            L_2008D04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2008E08;
            L_2008D38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_2008D44:
            return;
            L_2008E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E10:
            il2cpp_helper_0xAF5570(x29);
            L_2008E18:
            il2cpp_helper_0xAF5570(x27);
            L_2008E20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E30:
            il2cpp_helper_0xAF5570(x23);
            L_2008E38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E48:
            il2cpp_helper_0xAF5570(x20);
            L_2008E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2008E58:
            il2cpp_helper_0xAF5570(x23);
            L_2008E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2008F6C;
            L_2008F1C:
            il2cpp_helper_0xAF5570(x19);
            x19 = 0;
            goto L_2008F30;
            L_2008F30:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 == 0) goto L_200915C;
            il2cpp_helper_0xAF5570(x19);
            goto L_2008F6C;
            L_2008F6C:
            if (x1 != 1) {
                x25 = x0;
                goto L_2008F98;
            }
            t31 = __cxa_begin_catch(x0);
            t32 = __cxa_end_catch(t31);
            if (x22 != 0) {
                x0 = t32;
                x19 = MEM64(t31);
                x25 = x0;
                goto L_2008B94;
            }
            x19 = MEM64(t31);
            x25 = x0;
            goto L_2008BF4;
            L_2008F98:
            if (x22 == 0) {
                x19 = 0;
                goto L_2009000;
            }
            x19 = 0;
            L_2008FA0:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2008FD8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_2008FC0:
            if (MEM64(x10 - 0x8) == x1) goto L_2008FE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2008FC0;
            }
            L_2008FD8:
            il2cpp_helper_0xB00148(x22);
            goto L_2008FF4;
            L_2008FE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2008FF4:
            t33 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2009000:
            if (x19 == 0) goto L_200915C;
            il2cpp_helper_0xAF5570(x19);
            if (x22 != 0) {
                x25 = x0;
                goto L_2008FA0;
            }
            x25 = x0;
            goto L_2009000;
            L_20090F8:
            if (MEM16(MEM64(x28) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2009130;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x28) + 0xB0) + 8);
            x8 = MEM64(x28);
            x9 = MEM16(MEM64(x28) + 0x12A);
            L_2009118:
            if (MEM64(x10 - 0x8) == x1) goto L_2009140;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2009118;
            }
            L_2009130:
            il2cpp_helper_0xB00148(x28);
            goto L_200914C;
            L_2009140:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_200914C:
            t34 = INDIRECT_CALL(MEM64(x0))(x28, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2009158:
            if (x19 != 0) goto L_2009164;
            L_200915C:
            _Unwind_Resume(x25);
            L_2009164:
            il2cpp_helper_0xAF5570(x19);
            if (x28 != 0) {
                x25 = x0;
                goto L_20090F8;
            }
            x25 = x0;
            goto L_2009158;
        }

        // RVA: 0x2012CB4 Offset: 0x2012CB4
        private static void LinkWormhole(Dictionary<SectorBlueprint, Sector> nodeSceneMap, Dictionary<SectorConnection, Wormhole> connectionWormholeMap, SectorBlueprint node, SectorConnection connection)
        {
            if ((*(0x3B0B477) & 1) != 0) {
                x1 = connectionWormholeMap;
                x19 = connectionWormholeMap;
                x2 = node;
                x20 = connection;
                x21 = nodeSceneMap;
                x23 = node;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.<>c__DisplayClass1_0));
                x3 = connection;
                goto L_2012D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorConnection, Wormhole>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, Sector>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<SectorConnection>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorConnection, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.<>c__DisplayClass1_0.<LinkWormhole>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.<>c__DisplayClass1_0));
            *(0x3B0B477) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.<>c__DisplayClass1_0));
            L_2012D38:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2012E4C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = node;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), node);
            if (connection == 0) goto L_2012E4C;
            if (nodeSceneMap == 0) goto L_2012E4C;
            t1 = System.Collections.Generic.Dictionary<object, object>.get_Item(nodeSceneMap, MEM64(connection + 0x10));
            if (connectionWormholeMap == 0) {
                x0 = t1;
                goto L_2012E4C;
            }
            t2 = System.Collections.Generic.Dictionary<object, object>.get_Item(connectionWormholeMap, connection);
            if (MEM64(connection + 0x10) == 0) {
                x0 = t2;
                goto L_2012E4C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorConnection, bool>));
            if (x0 == 0) goto L_2012E4C;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.<>c__DisplayClass1_0.<LinkWormhole>b__0()));
            t3 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(connection + 0x10) + 0x28), x0);
            if (t3 == 0) goto L_2012E38;
            t4 = System.Collections.Generic.Dictionary<object, object>.get_Item(connectionWormholeMap, t3);
            if (t2 == 0) {
                x0 = t4;
                goto L_2012E4C;
            }
            MEM64(t2 + 0x60) = t4;
            IL2CPP_WRITE_BARRIER((t2 + 0x60), t4);
            Pixelfactor.IP.Engine.Wormhole.UpdateActualTargetScene(t2); // tail call
            return;
            L_2012E38:
            return;
            L_2012E4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2012A18 Offset: 0x2012A18
        public static Sector CreateSector(SectorBlueprint node, IEnumerable<Sector> sectorPrefabs, float sectorMapPositionScaleFudge, SectorLightingSettings sectorLightingSettings)
        {
            local_0 = f0;
            if ((*(0x3B0B478) & 1) != 0) {
                x1 = sectorPrefabs;
                x19 = node;
                x2 = sectorMapPositionScaleFudge;
                x20 = sectorPrefabs;
                x21 = sectorMapPositionScaleFudge;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Sector>()));
                x3 = sectorLightingSettings;
                goto L_2012A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Sector>()));
            *(0x3B0B478) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Sector>()));
            L_2012A60:
            t1 = Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.GetSectorPrefab(sectorPrefabs);
            t2 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(t1, 0);
            if (t2 == 0) {
                x0 = t2;
                goto L_2012BE0;
            }
            Pixelfactor.IP.Engine.Sector.AssignRandomSeed(t2);
            Pixelfactor.IP.Engine.Sector.Init(t2);
            if (node == 0) goto L_2012BE0;
            MEM64(t2 + 0xA0) = (MEM64(node + 0x14) * f0);
            MEM32(t2 + 0xA8) = (MEM32(node + 0x1C) * f0);
            MEM64(t2 + 0x88) = 0;
            MEM32((t2 + 0x88) + 0x10) = MEM32(node + 0x20);
            IL2CPP_WRITE_BARRIER((t2 + 0x88), 0);
            if (*(0x3B06670) != 0) {
                x20 = t2;
                goto L_2012AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x20 = t2;
            L_2012AE8:
            MEM64(x20 + 0x4C) = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.SetSectorLightDirectionFromSeed(x20);
            MEM64(x20 + 0x74) = f0;
            MEM64(x20 + 0x7C) = f1;
            MEM64(x20 + 0x7C) = f2;
            MEM64(x20 + 0x84) = f3;
            t3 = UnityEngine.Random.get_value();
            MEM32(x20 + 0x30) = t3;
            MEM32(x20 + 0x5C) = MEM32(node + 0x30);
            MEM64(x20 + 0x108) = MEM64(node + 0x38);
            IL2CPP_WRITE_BARRIER((x20 + 0x108), MEM64(node + 0x38));
            if (sectorMapPositionScaleFudge == 0) goto L_2012BE0;
            t4 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            MEM32(x20 + 0xE0) = t4;
            UnityEngine.Random.ColorHSV(0, x1, x2, x3, x4, x5);
            MEM64(x20 + 0xD0) = f0;
            MEM64(x20 + 0xD8) = f1;
            MEM64(x20 + 0xD8) = f2;
            MEM64(x20 + 0xE0) = f3;
            t5 = UnityEngine.Random.get_value();
            MEM64(x20 + 0xE4) = ((*(0x2B43828) * (t5 >= 0 ? min(t5, ?) : 0)) + *(0x2B43830));
            t6 = System.String.IsNullOrWhiteSpace(MEM64(node + 0x40));
            if ((t6 & 1) != 0) goto L_2012BC8;
            MEM64(x20 + 0xB0) = MEM64(node + 0x40);
            IL2CPP_WRITE_BARRIER((x20 + 0xB0), MEM64(node + 0x40));
            L_2012BC8:
            return x20;
            L_2012BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2012EA0 Offset: 0x2012EA0
        public static Quaternion SetSectorLightDirectionFromSeed(Sector sector)
        {
            if ((*(0x3B0B479) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_2012ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            *(0x3B0B479) = 1;
            L_2012ECC:
            if (sector == 0) goto L_2012F5C;
            il2cpp_helper_0xB0EBB0(typeof(System.Random));
            if (x0 == 0) goto L_2012F5C;
            System.Random.ctor(x0, MEM32(sector + 0x60));
            t1 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1B8))(x0, MEM64(MEM64(x0) + 0x1C0), x2, x3, x4, x5, x6, x7);
            return UnityEngine.Quaternion.Internal_FromEulerRad(0); // tail call
            L_2012F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2012E58 Offset: 0x2012E58
        public static Sector GetSectorPrefab(IEnumerable<Sector> sectorPrefabs)
        {
            if ((*(0x3B0B47A) & 1) != 0) {
                x19 = sectorPrefabs;
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
                goto L_2012E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            *(0x3B0B47A) = 1;
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            L_2012E8C:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(sectorPrefabs); // tail call
        }

        // RVA: 0x2012BE4 Offset: 0x2012BE4
        private static Wormhole CreateWormhole(Wormhole wormholePrefab, Sector scene)
        {
            if ((*(0x3B0B47B) & 1) != 0) {
                x19 = wormholePrefab;
                x20 = scene;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Wormhole>()));
                goto L_2012C2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Wormhole>()));
            *(0x3B0B47B) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Wormhole>()));
            L_2012C2C:
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(wormholePrefab, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_2012CB0;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (scene == 0) {
                x0 = t2;
                goto L_2012CB0;
            }
            t3 = UnityEngine.Component.get_transform(scene);
            if (t2 == 0) {
                x0 = t3;
                goto L_2012CB0;
            }
            UnityEngine.Transform.SetParent(t2, t3, 1);
            t4 = UnityEngine.Component.GetComponent<object>(t1);
            if (t4 == 0) {
                x0 = t4;
                goto L_2012CB0;
            }
            Pixelfactor.IP.Engine.Unit.Init(t4, 1);
            return t1;
            L_2012CB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
