// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration
// TypeDefIndex: 1577
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration
{
    public class FindNearestSectorBlueprint
    {
        // ---- Fields ----
        private static Queue<FindNearestSectorBlueprint.SectorBlueprintNode> nodeQueue; // 0x0
        private static HashSet<int> visitedNodes; // 0x8

        // ---- Methods ----

        // RVA: 0x2017C3C Offset: 0x2017C3C
        public static Nullable<ValueTuple<SectorBlueprint, Nullable<int>>> Find(SectorBlueprint startSector, IEnumerable<SectorBlueprint> sectors, Func<SectorBlueprint, bool> predicate, int maxJumpDistance)
        {
            if ((*(0x3B0B4A2) & 1) != 0) {
                x0 = startSector;
                x1 = sectors;
                x19 = x8;
                x2 = predicate;
                x20 = maxJumpDistance;
                x21 = predicate;
                x22 = startSector;
                x3 = maxJumpDistance;
                goto L_2017D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<ValueTuple<SectorBlueprint, Nullable<int>>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<SectorBlueprint, Nullable<int>>..ctor()));
            *(0x3B0B4A2) = 1;
            x19 = x8;
            L_2017D30:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (predicate == 0) goto L_2018108;
            t1 = INDIRECT_CALL(MEM64(predicate + 0x18))(MEM64(predicate + 0x40), startSector, MEM64(predicate + 0x28), x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2017DA4;
            local_18 = 0;
            System.Nullable<int>.ctor((sp + 0x18), 0);
            local_0 = 0;
            local_8 = 0;
            System.ValueTuple<object, Nullable<int>>.ctor(sp, startSector, 0);
            x1 = 0;
            x2 = 0;
            x3 = methodof(System.Nullable<ValueTuple<SectorBlueprint, Nullable<int>>>..ctor());
            goto L_20180D8;
            L_2017DA4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint);
                x27 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint));
                goto L_2017DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint));
            x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint);
            x27 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint));
            L_2017DC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2018108;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (MEM64(MEM64(MEM64(x27) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x27) + 0xB8));
                goto L_2018108;
            }
            System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.Clear(MEM64(MEM64(MEM64(x27) + 0xB8)));
            local_0 = startSector;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, startSector);
            local_8 = 0;
            if (MEM64(MEM64(MEM64(x27) + 0xB8)) == 0) goto L_2018108;
            System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.Enqueue(MEM64(MEM64(MEM64(x27) + 0xB8)), startSector);
            x24 = &slot(methodof(System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.Dequeue()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            L_2017E58:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x8 = MEM64(x27);
                goto L_2017E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x8 = MEM64(x27);
            L_2017E70:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) goto L_2018108;
            if (MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x20) < 1) goto L_2018080;
            if (MEM32(x8 + 0xE0) != 0) {
                x9 = MEM64(MEM64(x8 + 0xB8));
                goto L_2017EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            if (MEM64(MEM64(MEM64(x27) + 0xB8)) == 0) goto L_2018108;
            x9 = MEM64(MEM64(MEM64(x27) + 0xB8));
            L_2017EA8:
            t2 = System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.Dequeue(x9);
            t3 = INDIRECT_CALL(MEM64(predicate + 0x18))(MEM64(predicate + 0x40), t2, MEM64(predicate + 0x28), x3, x4, x5, x6, x7);
            if ((t3 & 1) != 0) {
                x0 = t3;
                x22 = t2;
                x23 = x1;
                goto L_201808C;
            }
            if (x1 >= maxJumpDistance) {
                x0 = t3;
                x22 = t2;
                goto L_2017E58;
            }
            if (t2 == 0) {
                x0 = t3;
                x22 = t2;
                goto L_2018108;
            }
            if (MEM64(t2 + 0x28) == 0) {
                x0 = MEM64(t2 + 0x28);
                x22 = t2;
                goto L_2018108;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t2 + 0x28));
            local_20 = startSector;
            local_30 = local_10;
            x0 = t4;
            x22 = t2;
            x23 = (x1 + 1);
            L_2017F10:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2017FCC;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_2017F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_2017F38:
            if (x22 == 0) goto L_2017FE4;
            if (MEM64(x22 + 0x10) == 0) goto L_2017FEC;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2017FF4;
            }
            t6 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(MEM64(x22 + 0x10) + 0x10));
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_2017F10;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_2017F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_2017F74:
            if (MEM64(x22 + 0x10) == 0) goto L_2017FFC;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2018004;
            }
            System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(MEM64(x22 + 0x10) + 0x10));
            local_0 = MEM64(x22 + 0x10);
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, MEM64(x22 + 0x10));
            local_8 = x23;
            if (MEM64(MEM64(MEM64(x27) + 0xB8)) == 0) {
                x22 = MEM64(MEM64(MEM64(x27) + 0xB8));
                goto L_201800C;
            }
            System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.Enqueue(MEM64(MEM64(MEM64(x27) + 0xB8)), MEM64(x22 + 0x10));
            x22 = MEM64(MEM64(MEM64(x27) + 0xB8));
            goto L_2017F10;
            L_2017FCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_2017E58;
            L_2017FE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2018108;
            L_2017FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2018108;
            L_2017FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2018108;
            L_2017FFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2018108;
            L_2018004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2018108;
            L_201800C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2018108;
            L_2018080:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            goto L_20180E8;
            L_201808C:
            local_18 = 0;
            System.Nullable<int>.ctor((sp + 0x18), x23);
            local_0 = 0;
            local_8 = 0;
            System.ValueTuple<object, Nullable<int>>.ctor(sp, x22, 0);
            x1 = 0;
            x2 = 0;
            x3 = methodof(System.Nullable<ValueTuple<SectorBlueprint, Nullable<int>>>..ctor());
            L_20180D8:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            System.Nullable<ValueTuple<object, Nullable<int>>>.ctor(x19, x1);
            L_20180E8:
            return x0;
            L_2018108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x23 = 0;
            goto L_2018118;
            L_2018118:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x23 != 0) goto L_2018138;
            _Unwind_Resume(x22);
            L_2018138:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x201816C Offset: 0x201816C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x2018174 Offset: 0x2018174
        private static void .cctor()
        {
            if ((*(0x3B0B4A3) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>));
                goto L_20181D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>));
            *(0x3B0B4A3) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>));
            L_20181D4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2018264;
            System.Collections.Generic.Queue<FindNearestSectorBlueprint.SectorBlueprintNode>.ctor(x0, 0x3e8);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_2018264;
            System.Collections.Generic.HashSet<int>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint) + 0xB8) + 0x8), x0); // tail call
            return;
            L_2018264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
