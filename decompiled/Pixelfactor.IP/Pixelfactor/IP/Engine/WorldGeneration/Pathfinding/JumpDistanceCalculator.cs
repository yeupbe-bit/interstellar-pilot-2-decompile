// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration.Pathfinding
// TypeDefIndex: 1592
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration.Pathfinding
{
    public class JumpDistanceCalculator
    {
        // ---- Fields ----
        private static Dictionary<SectorBlueprint, int> connectingSectors; // 0x0
        private static Queue<JumpDistanceCalculator.ConnectingSceneNode> connectingSceneNodeQueue; // 0x8

        // ---- Methods ----

        // RVA: 0x201CF10 Offset: 0x201CF10
        public static int GetJumpDistance(SectorBlueprint sector, SectorBlueprint target)
        {
            if ((*(0x3B0B4CB) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = sector;
                x21 = 0x3b0b000;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Pathfinding.JumpDistanceCalculator));
                goto L_201CFE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, int>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Pathfinding.JumpDistanceCalculator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.get_Count()));
            *(0x3B0B4CB) = 1;
            x21 = 0x3b0b000;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Pathfinding.JumpDistanceCalculator));
            L_201CFE0:
            local_50 = 0;
            local_58 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_201D004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_201D004:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_201D2D8;
            }
            System.Collections.Generic.Dictionary<object, int>.Clear(MEM64(MEM64(x0 + 0xB8)));
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
                goto L_201D2D8;
            }
            System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.Clear(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8));
            local_58 = sector;
            IL2CPP_WRITE_BARRIER(((sp + 0x50) + 8), sector);
            local_50 = 0;
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
                goto L_201D2D8;
            }
            System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.Enqueue(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8), 0);
            x20 = ((sp + 0x20) + 8);
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.Enqueue()));
            x26 = &slot(methodof(System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.Dequeue()));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, int>.ContainsKey()));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, int>.Add()));
            L_201D0AC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_201D0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_201D0C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_201D2D8;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x20) < 1) goto L_201D2B0;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_201D0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) goto L_201D2D8;
            x8 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
            L_201D0F4:
            t1 = System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.Dequeue(x8);
            if (x1 == target) {
                x21 = t1;
                goto L_201D2B4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x21 = t1;
                x22 = x1;
                goto L_201D124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x21 = t1;
            x22 = x1;
            L_201D124:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_201D2D8;
            }
            t2 = System.Collections.Generic.Dictionary<object, int>.ContainsKey(MEM64(MEM64(x0 + 0xB8)), x22);
            if ((t2 & 1) != 0) goto L_201D0AC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_201D154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_201D154:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_201D2D8;
            }
            System.Collections.Generic.Dictionary<object, int>.Add(MEM64(MEM64(x0 + 0xB8)), x22, x21);
            if (x22 == 0) goto L_201D2D8;
            if (MEM64(x22 + 0x28) == 0) {
                x0 = MEM64(x22 + 0x28);
                goto L_201D2D8;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x22 + 0x28));
            local_30 = local_8;
            local_40 = local_18;
            x0 = t3;
            x21 = (x21 + 1);
            L_201D19C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_201D228;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_201D1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_201D1C4:
            if (x22 == 0) goto L_201D240;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_201D248;
            }
            t5 = System.Collections.Generic.Dictionary<object, int>.ContainsKey(MEM64(MEM64(x0 + 0xB8)), MEM64(x22 + 0x10));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_201D19C;
            }
            local_28 = MEM64(x22 + 0x10);
            IL2CPP_WRITE_BARRIER(x20, MEM64(x22 + 0x10));
            local_20 = x21;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_201D20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_201D20C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_201D250;
            }
            System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.Enqueue(MEM64(MEM64(x0 + 0xB8) + 0x8), x21);
            goto L_201D19C;
            L_201D228:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            goto L_201D0AC;
            L_201D240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_201D2D8;
            L_201D248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_201D2D8;
            L_201D250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_201D2D8;
            L_201D2B0:
            x21 = -1;
            L_201D2B4:
            return x21;
            L_201D2D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = 0;
            goto L_201D2E8;
            L_201D2E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x22 != 0) goto L_201D308;
            _Unwind_Resume(x21);
            L_201D308:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x201D33C Offset: 0x201D33C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x201D344 Offset: 0x201D344
        private static void .cctor()
        {
            if ((*(0x3B0B4CC) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.Dictionary<SectorBlueprint, int>));
                goto L_201D3A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<SectorBlueprint, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<SectorBlueprint, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Pathfinding.JumpDistanceCalculator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>));
            *(0x3B0B4CC) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Dictionary<SectorBlueprint, int>));
            L_201D3A4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_201D430;
            System.Collections.Generic.Dictionary<object, int>.ctor(x0, 0x64);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldGeneration.Pathfinding.JumpDistanceCalculator) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.WorldGeneration.Pathfinding.JumpDistanceCalculator) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>));
            if (x0 == 0) goto L_201D430;
            System.Collections.Generic.Queue<JumpDistanceCalculator.ConnectingSceneNode>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldGeneration.Pathfinding.JumpDistanceCalculator) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.WorldGeneration.Pathfinding.JumpDistanceCalculator) + 0xB8) + 0x8), x0); // tail call
            return;
            L_201D430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
