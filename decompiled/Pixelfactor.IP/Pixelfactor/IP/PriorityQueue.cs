// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 37
// ============================================================================
namespace Pixelfactor.IP
{
    public class PriorityQueue<TValue, TPriority> : ICollection, IEnumerable, IEnumerable<PriorityQueueItem<TValue, TPriority>>
    {
        // ---- Fields ----
        private const int DefaultCapacity = 16;
        private int capacity; // 0x0
        private Comparison<TPriority> compareFunc; // 0x0
        private PriorityQueueItem<TValue, TPriority>[] items; // 0x0
        private int numItems; // 0x0

        // ---- Methods ----

        public void .ctor() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>..ctor
        // RVA: 0x1798FF8 Offset: 0x1798FF8
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, int>..ctor
        // RVA: 0x179A260 Offset: 0x179A260
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<int>.get_Default();
            Pixelfactor.IP.PriorityQueue<object, int>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, float>..ctor
        // RVA: 0x179B1FC Offset: 0x179B1FC
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>..ctor
        // RVA: 0x179C1B8 Offset: 0x179C1B8
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>..ctor
        // RVA: 0x179D3E8 Offset: 0x179D3E8
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>..ctor
        // RVA: 0x179E650 Offset: 0x179E650
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
        // RVA: 0x179F880 Offset: 0x179F880
        public void .ctor()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)) + 0x10))(MEM64(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0))), MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)), 0, 0, sp, x5, x6, x7);
            local_1c = 0x10;
            local_0 = (sp + 0x1c);
            local_8 = local_0;
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x10))(MEM64(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18)), MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18), this, sp, local_0, x5, x6, x7);
            return;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A209C Offset: 0x17A209C
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>..ctor
        // RVA: 0x17A32A8 Offset: 0x17A32A8
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A4514 Offset: 0x17A4514
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>..ctor
        // RVA: 0x17A56A0 Offset: 0x17A56A0
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>..ctor
        // RVA: 0x17A6A08 Offset: 0x17A6A08
        public void .ctor()
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.ctor(this, 0x10, t1); // tail call
            return;
        }

        public void .ctor(int initialCapacity) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>..ctor
        // RVA: 0x1799040 Offset: 0x1799040
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, int>..ctor
        // RVA: 0x179A2A8 Offset: 0x179A2A8
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<int>.get_Default();
            Pixelfactor.IP.PriorityQueue<object, int>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, float>..ctor
        // RVA: 0x179B244 Offset: 0x179B244
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>..ctor
        // RVA: 0x179C200 Offset: 0x179C200
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>..ctor
        // RVA: 0x179D430 Offset: 0x179D430
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>..ctor
        // RVA: 0x179E698 Offset: 0x179E698
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
        // RVA: 0x179F900 Offset: 0x179F900
        public void .ctor(int initialCapacity)
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0)) + 0x10))(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0))), MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0)), 0, 0, (sp + 8), x5, x6, x7);
            local_1c = initialCapacity;
            local_8 = (sp + 0x1c);
            local_10 = local_8;
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x18) + 0x10))(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x18)), MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x18), this, (sp + 8), local_8, x5, x6, x7);
            return;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A20E4 Offset: 0x17A20E4
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>..ctor
        // RVA: 0x17A32F0 Offset: 0x17A32F0
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A455C Offset: 0x17A455C
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>..ctor
        // RVA: 0x17A56E8 Offset: 0x17A56E8
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>..ctor
        // RVA: 0x17A6A50 Offset: 0x17A6A50
        public void .ctor(int initialCapacity)
        {
            t1 = System.Collections.Generic.Comparer<float>.get_Default();
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.ctor(this, initialCapacity, t1); // tail call
            return;
        }

        public void .ctor(IComparer<TPriority> comparer) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>..ctor
        // RVA: 0x179908C Offset: 0x179908C
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<object, int>..ctor
        // RVA: 0x179A2F4 Offset: 0x179A2F4
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<object, float>..ctor
        // RVA: 0x179B290 Offset: 0x179B290
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>..ctor
        // RVA: 0x179C24C Offset: 0x179C24C
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>..ctor
        // RVA: 0x179D47C Offset: 0x179D47C
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>..ctor
        // RVA: 0x179E6E4 Offset: 0x179E6E4
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
        // RVA: 0x179F980 Offset: 0x179F980
        public void .ctor(IComparer<TPriority> comparer)
        {
            local_1c = 0x10;
            local_8 = comparer;
            local_10 = x30;
            local_0 = (sp + 0x1c);
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x18) + 0x10))(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x18)), MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x18), this, sp, comparer, x5, x6, x7);
            return;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A2130 Offset: 0x17A2130
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>..ctor
        // RVA: 0x17A333C Offset: 0x17A333C
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A45A8 Offset: 0x17A45A8
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>..ctor
        // RVA: 0x17A5734 Offset: 0x17A5734
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>..ctor
        // RVA: 0x17A6A9C Offset: 0x17A6A9C
        public void .ctor(IComparer<TPriority> comparer)
        {
        }

        public void .ctor(int initialCapacity, IComparer<TPriority> comparer) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>..ctor
        // RVA: 0x17990A4 Offset: 0x17990A4
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_17990E0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_17990E0:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_17991B8;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_179910C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_179910C:
            if (comparer == 0) goto L_17991B8;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_179913C;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_1799124:
            if (MEM64(x10 - 0x8) == x1) goto L_179914C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1799124;
            }
            L_179913C:
            il2cpp_helper_0xB00148(comparer);
            goto L_1799158;
            L_179914C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1799158:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_17991B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>..ctor
        // RVA: 0x179A30C Offset: 0x179A30C
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_179A348;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_179A348:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_179A420;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_179A374;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_179A374:
            if (comparer == 0) goto L_179A420;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_179A3A4;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_179A38C:
            if (MEM64(x10 - 0x8) == x1) goto L_179A3B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179A38C;
            }
            L_179A3A4:
            il2cpp_helper_0xB00148(comparer);
            goto L_179A3C0;
            L_179A3B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179A3C0:
            System.Comparison<int>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<object, int>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_179A420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>..ctor
        // RVA: 0x179B2A8 Offset: 0x179B2A8
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_179B2E4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_179B2E4:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_179B3BC;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_179B310;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_179B310:
            if (comparer == 0) goto L_179B3BC;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_179B340;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_179B328:
            if (MEM64(x10 - 0x8) == x1) goto L_179B350;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179B328;
            }
            L_179B340:
            il2cpp_helper_0xB00148(comparer);
            goto L_179B35C;
            L_179B350:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179B35C:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<object, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_179B3BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>..ctor
        // RVA: 0x179C264 Offset: 0x179C264
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_179C2A0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_179C2A0:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_179C378;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_179C2CC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_179C2CC:
            if (comparer == 0) goto L_179C378;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_179C2FC;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_179C2E4:
            if (MEM64(x10 - 0x8) == x1) goto L_179C30C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179C2E4;
            }
            L_179C2FC:
            il2cpp_helper_0xB00148(comparer);
            goto L_179C318;
            L_179C30C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179C318:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_179C378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>..ctor
        // RVA: 0x179D494 Offset: 0x179D494
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_179D4D0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_179D4D0:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_179D5A8;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_179D4FC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_179D4FC:
            if (comparer == 0) goto L_179D5A8;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_179D52C;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_179D514:
            if (MEM64(x10 - 0x8) == x1) goto L_179D53C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179D514;
            }
            L_179D52C:
            il2cpp_helper_0xB00148(comparer);
            goto L_179D548;
            L_179D53C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179D548:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_179D5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>..ctor
        // RVA: 0x179E6FC Offset: 0x179E6FC
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_179E738;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_179E738:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_179E810;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_179E764;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_179E764:
            if (comparer == 0) goto L_179E810;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_179E794;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_179E77C:
            if (MEM64(x10 - 0x8) == x1) goto L_179E7A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179E77C;
            }
            L_179E794:
            il2cpp_helper_0xB00148(comparer);
            goto L_179E7B0;
            L_179E7A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179E7B0:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_179E810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
        // RVA: 0x179F9CC Offset: 0x179F9CC
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = this;
                x20 = initialCapacity;
                x21 = x3;
                x22 = comparer;
                goto L_179FA14;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_179FA14:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_179FB08;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                x24 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x38);
                x25 = MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x38));
                goto L_179FA48;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            x24 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x38);
            x25 = MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x38));
            L_179FA48:
            if (comparer == 0) goto L_179FB08;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_179FA78;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_179FA60:
            if (MEM64(x10 - 0x8) == x1) goto L_179FA88;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179FA60;
            }
            L_179FA78:
            il2cpp_helper_0xB00148(comparer);
            goto L_179FA94;
            L_179FA88:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179FA94:
            local_0 = comparer;
            local_8 = (sp + 0x18);
            local_18 = MEM64(x0 + 0x8);
            t1 = INDIRECT_CALL(MEM64(x24 + 0x10))(x25, x24, x23, sp, (sp + 0x18), x5, x6, x7);
            local_18 = initialCapacity;
            local_0 = (sp + 0x18);
            local_8 = x23;
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x40) + 0x10))(MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x40)), MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x40), this, sp, x23, x5, x6, x7);
            return;
            L_179FB08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A2148 Offset: 0x17A2148
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_17A2184;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_17A2184:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_17A225C;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_17A21B0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_17A21B0:
            if (comparer == 0) goto L_17A225C;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_17A21E0;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A21C8:
            if (MEM64(x10 - 0x8) == x1) goto L_17A21F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A21C8;
            }
            L_17A21E0:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A21FC;
            L_17A21F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A21FC:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_17A225C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>..ctor
        // RVA: 0x17A3354 Offset: 0x17A3354
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_17A3390;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_17A3390:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_17A3468;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_17A33BC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_17A33BC:
            if (comparer == 0) goto L_17A3468;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_17A33EC;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A33D4:
            if (MEM64(x10 - 0x8) == x1) goto L_17A33FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A33D4;
            }
            L_17A33EC:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A3408;
            L_17A33FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A3408:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_17A3468:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A45C0 Offset: 0x17A45C0
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_17A45FC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_17A45FC:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_17A46D4;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_17A4628;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_17A4628:
            if (comparer == 0) goto L_17A46D4;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_17A4658;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A4640:
            if (MEM64(x10 - 0x8) == x1) goto L_17A4668;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A4640;
            }
            L_17A4658:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A4674;
            L_17A4668:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A4674:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_17A46D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>..ctor
        // RVA: 0x17A574C Offset: 0x17A574C
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_17A5788;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_17A5788:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_17A5860;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_17A57B4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_17A57B4:
            if (comparer == 0) goto L_17A5860;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_17A57E4;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A57CC:
            if (MEM64(x10 - 0x8) == x1) goto L_17A57F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A57CC;
            }
            L_17A57E4:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A5800;
            L_17A57F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A5800:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_17A5860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>..ctor
        // RVA: 0x17A6AB4 Offset: 0x17A6AB4
        public void .ctor(int initialCapacity, IComparer<TPriority> comparer)
        {
            System.Object.ctor(this);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30);
                x19 = initialCapacity;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                goto L_17A6AF0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x30));
            x21 = x3;
            L_17A6AF0:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_17A6BC8;
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20);
                x23 = x0;
                goto L_17A6B1C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x20));
            x1 = x0;
            x23 = x0;
            L_17A6B1C:
            if (comparer == 0) goto L_17A6BC8;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) goto L_17A6B4C;
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A6B34:
            if (MEM64(x10 - 0x8) == x1) goto L_17A6B5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A6B34;
            }
            L_17A6B4C:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A6B68;
            L_17A6B5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A6B68:
            System.Comparison<float>.ctor(x23, comparer, MEM64(x0 + 0x8));
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((this + 0x18), x23);
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.SetCapacity(this, initialCapacity); // tail call
            return;
            L_17A6BC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void .ctor(Comparison<TPriority> comparison) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>..ctor
        // RVA: 0x17991BC Offset: 0x17991BC
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<object, int>..ctor
        // RVA: 0x179A424 Offset: 0x179A424
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<object, float>..ctor
        // RVA: 0x179B3C0 Offset: 0x179B3C0
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>..ctor
        // RVA: 0x179C37C Offset: 0x179C37C
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>..ctor
        // RVA: 0x179D5AC Offset: 0x179D5AC
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>..ctor
        // RVA: 0x179E814 Offset: 0x179E814
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
        // RVA: 0x179FB0C Offset: 0x179FB0C
        public void .ctor(Comparison<TPriority> comparison)
        {
            local_1c = 0x10;
            local_8 = comparison;
            local_10 = x30;
            local_0 = (sp + 0x1c);
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x48) + 0x10))(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x48)), MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x48), this, sp, comparison, x5, x6, x7);
            return;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A2260 Offset: 0x17A2260
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>..ctor
        // RVA: 0x17A346C Offset: 0x17A346C
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A46D8 Offset: 0x17A46D8
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>..ctor
        // RVA: 0x17A5864 Offset: 0x17A5864
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>..ctor
        // RVA: 0x17A6BCC Offset: 0x17A6BCC
        public void .ctor(Comparison<TPriority> comparison)
        {
        }

        public void .ctor(int initialCapacity, Comparison<TPriority> comparison) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>..ctor
        // RVA: 0x17991D4 Offset: 0x17991D4
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, int>..ctor
        // RVA: 0x179A43C Offset: 0x179A43C
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<object, int>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, float>..ctor
        // RVA: 0x179B3D8 Offset: 0x179B3D8
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<object, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>..ctor
        // RVA: 0x179C394 Offset: 0x179C394
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>..ctor
        // RVA: 0x179D5C4 Offset: 0x179D5C4
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>..ctor
        // RVA: 0x179E82C Offset: 0x179E82C
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
        // RVA: 0x179FB58 Offset: 0x179FB58
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            local_1c = initialCapacity;
            local_0 = (sp + 0x1c);
            local_8 = comparison;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x40) + 0x10))(MEM64(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x40)), MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x40), this, sp, comparison, x5, x6, x7);
            return;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A2278 Offset: 0x17A2278
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>..ctor
        // RVA: 0x17A3484 Offset: 0x17A3484
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x17A46F0 Offset: 0x17A46F0
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>..ctor
        // RVA: 0x17A587C Offset: 0x17A587C
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>..ctor
        // RVA: 0x17A6BE4 Offset: 0x17A6BE4
        public void .ctor(int initialCapacity, Comparison<TPriority> comparison)
        {
            System.Object.ctor(this);
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.SetCapacity(this, initialCapacity); // tail call
            return;
        }

        public int get_Count() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.get_Count
        // RVA: 0x179923C Offset: 0x179923C
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<object, int>.get_Count
        // RVA: 0x179A4A4 Offset: 0x179A4A4
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<object, float>.get_Count
        // RVA: 0x179B440 Offset: 0x179B440
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.get_Count
        // RVA: 0x179C3FC Offset: 0x179C3FC
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.get_Count
        // RVA: 0x179D62C Offset: 0x179D62C
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.get_Count
        // RVA: 0x179E894 Offset: 0x179E894
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
        // RVA: 0x179FBC4 Offset: 0x179FBC4
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.get_Count
        // RVA: 0x17A22E0 Offset: 0x17A22E0
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.get_Count
        // RVA: 0x17A34EC Offset: 0x17A34EC
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.get_Count
        // RVA: 0x17A4758 Offset: 0x17A4758
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.get_Count
        // RVA: 0x17A58E4 Offset: 0x17A58E4
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.get_Count
        // RVA: 0x17A6C4C Offset: 0x17A6C4C
        public int get_Count()
        {
            return MEM32(this + 0x28);
        }

        public int get_Capacity() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.get_Capacity
        // RVA: 0x1799244 Offset: 0x1799244
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179925C;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_179925C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.get_Capacity
        // RVA: 0x179A4AC Offset: 0x179A4AC
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179A4C4;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_179A4C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.get_Capacity
        // RVA: 0x179B448 Offset: 0x179B448
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179B460;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_179B460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.get_Capacity
        // RVA: 0x179C404 Offset: 0x179C404
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179C41C;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_179C41C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.get_Capacity
        // RVA: 0x179D634 Offset: 0x179D634
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179D64C;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_179D64C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.get_Capacity
        // RVA: 0x179E89C Offset: 0x179E89C
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179E8B4;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_179E8B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Capacity
        // RVA: 0x179FBCC Offset: 0x179FBCC
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179FBE4;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_179FBE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.get_Capacity
        // RVA: 0x17A22E8 Offset: 0x17A22E8
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A2300;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_17A2300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.get_Capacity
        // RVA: 0x17A34F4 Offset: 0x17A34F4
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A350C;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_17A350C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.get_Capacity
        // RVA: 0x17A4760 Offset: 0x17A4760
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A4778;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_17A4778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.get_Capacity
        // RVA: 0x17A58EC Offset: 0x17A58EC
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A5904;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_17A5904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.get_Capacity
        // RVA: 0x17A6C54 Offset: 0x17A6C54
        public int get_Capacity()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A6C6C;
            }
            return MEM32(MEM64(this + 0x20) + 0x18);
            L_17A6C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void set_Capacity(int value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.set_Capacity
        // RVA: 0x1799260 Offset: 0x1799260
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, int>.set_Capacity
        // RVA: 0x179A4C8 Offset: 0x179A4C8
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<object, int>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, float>.set_Capacity
        // RVA: 0x179B464 Offset: 0x179B464
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<object, float>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.set_Capacity
        // RVA: 0x179C420 Offset: 0x179C420
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.set_Capacity
        // RVA: 0x179D650 Offset: 0x179D650
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.set_Capacity
        // RVA: 0x179E8B8 Offset: 0x179E8B8
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Capacity
        // RVA: 0x179FBE8 Offset: 0x179FBE8
        public void set_Capacity(int value)
        {
            local_1c = value;
            local_8 = (sp + 0x1c);
            local_10 = x30;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x60) + 0x10))(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x60)), MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x60), this, (sp + 8), (sp + 0x1c), x5, x6, x7);
            return;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.set_Capacity
        // RVA: 0x17A2304 Offset: 0x17A2304
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.set_Capacity
        // RVA: 0x17A3510 Offset: 0x17A3510
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.set_Capacity
        // RVA: 0x17A477C Offset: 0x17A477C
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.set_Capacity
        // RVA: 0x17A5908 Offset: 0x17A5908
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.SetCapacity(this, value); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.set_Capacity
        // RVA: 0x17A6C70 Offset: 0x17A6C70
        public void set_Capacity(int value)
        {
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.SetCapacity(this, value); // tail call
            return;
        }

        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.Enqueue
        // RVA: 0x1799270 Offset: 0x1799270
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = this;
                x20 = newItem;
                x21 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_17992D0;
            }
            if (MEM64(this + 0x20) == 0) goto L_179940C;
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x21 = MEM32(this + 0x28);
            L_17992D0:
            MEM32(this + 0x28) = (x21 + 1);
            if (x21 < 1) goto L_1799398;
            x23 = 0x28;
            L_17992E4:
            if (MEM64(this + 0x20) == 0) goto L_179940C;
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_1799410;
            if (MEM64(this + 0x18) == 0) goto L_179940C;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_1799398;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179940C;
            }
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_1799410;
            }
            local_80 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x40);
            local_60 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            local_68 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x28);
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_1799410;
            }
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x40) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x40);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x28) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20), 0);
            if (x21 >= 3) {
                x21 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
                goto L_17992E4;
            }
            x22 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
            goto L_179939C;
            L_1799398:
            x22 = x21;
            L_179939C:
            local_50 = MEM64(newItem + 0x20);
            local_30 = MEM64(newItem);
            local_38 = MEM64(newItem + 0x8);
            if (MEM64(this + 0x20) == 0) goto L_179940C;
            local_0 = MEM64(newItem);
            local_8 = MEM64(newItem + 0x8);
            local_20 = MEM64(newItem + 0x20);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_1799410;
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x40) = MEM64(newItem + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x20) = MEM64(newItem);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x28) = MEM64(newItem + 0x8);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x20), 0); // tail call
            return;
            L_179940C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1799410:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.Enqueue
        // RVA: 0x179A4D8 Offset: 0x179A4D8
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = x2;
                x20 = newItem;
                x21 = this;
                x22 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_179A538;
            }
            if (MEM64(this + 0x20) == 0) goto L_179A620;
            Pixelfactor.IP.PriorityQueue<object, int>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x19 = x2;
            x22 = MEM32(this + 0x28);
            L_179A538:
            MEM32(this + 0x28) = (x22 + 1);
            if (x22 < 1) goto L_179A5E0;
            L_179A548:
            if (MEM64(this + 0x20) == 0) goto L_179A620;
            if ((((x22 - 1) < 0 ? x22 : (x22 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A624;
            if (MEM64(this + 0x18) == 0) goto L_179A620;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM32((MEM64(this + 0x20) + ((((x22 - 1) < 0 ? x22 : (x22 - 1)) >> 1) & 0x7FFFFFFF)) + 0x28), x19, MEM64(MEM64(this + 0x18) + 0x28), x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_179A5E0;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179A620;
            }
            if ((((x22 - 1) < 0 ? x22 : (x22 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179A624;
            }
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179A624;
            }
            MEM64(((MEM64(this + 0x20) + 0x20) + (int)(x22))) = MEM64((MEM64(this + 0x20) + 0x20)[((((x22 - 1) < 0 ? x22 : (x22 - 1)) >> 1) & 0x7FFFFFFF)]);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + 0x20) + (int)(x22)), 0);
            if (x22 >= 3) {
                x22 = (((x22 - 1) < 0 ? x22 : (x22 - 1)) >>s 1);
                goto L_179A548;
            }
            x23 = (((x22 - 1) < 0 ? x22 : (x22 - 1)) >>s 1);
            goto L_179A5E4;
            L_179A5E0:
            x23 = x22;
            L_179A5E4:
            if (MEM64(this + 0x20) == 0) goto L_179A620;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A624;
            MEM64((MEM64(this + 0x20) + (int)(x23)) + 0x20) = newItem;
            MEM64(((MEM64(this + 0x20) + (int)(x23)) + 0x20) + 0x8) = x19;
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + (int)(x23)) + 0x20), 0); // tail call
            return;
            L_179A620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179A624:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.Enqueue
        // RVA: 0x179B474 Offset: 0x179B474
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = x2;
                x20 = newItem;
                x21 = this;
                x22 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_179B4D8;
            }
            if (MEM64(this + 0x20) == 0) goto L_179B5C8;
            Pixelfactor.IP.PriorityQueue<object, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x19 = x2;
            x22 = MEM32(this + 0x28);
            L_179B4D8:
            MEM32(this + 0x28) = (x22 + 1);
            if (x22 < 1) goto L_179B584;
            f8 = x19;
            L_179B4EC:
            if (MEM64(this + 0x20) == 0) goto L_179B5C8;
            if ((((x22 - 1) < 0 ? x22 : (x22 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B5CC;
            if (MEM64(this + 0x18) == 0) goto L_179B5C8;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_179B584;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179B5C8;
            }
            if ((((x22 - 1) < 0 ? x22 : (x22 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179B5CC;
            }
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179B5CC;
            }
            MEM64(((MEM64(this + 0x20) + 0x20) + (int)(x22))) = MEM64((MEM64(this + 0x20) + 0x20)[((((x22 - 1) < 0 ? x22 : (x22 - 1)) >> 1) & 0x7FFFFFFF)]);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + 0x20) + (int)(x22)), 0);
            if (x22 >= 3) {
                x22 = (((x22 - 1) < 0 ? x22 : (x22 - 1)) >>s 1);
                goto L_179B4EC;
            }
            x23 = (((x22 - 1) < 0 ? x22 : (x22 - 1)) >>s 1);
            goto L_179B588;
            L_179B584:
            x23 = x22;
            L_179B588:
            if (MEM64(this + 0x20) == 0) goto L_179B5C8;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B5CC;
            MEM64((MEM64(this + 0x20) + (int)(x23)) + 0x20) = newItem;
            MEM64(((MEM64(this + 0x20) + (int)(x23)) + 0x20) + 0x8) = x19;
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + (int)(x23)) + 0x20), 0); // tail call
            return;
            L_179B5C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179B5CC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.Enqueue
        // RVA: 0x179C430 Offset: 0x179C430
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = this;
                x20 = newItem;
                x21 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_179C490;
            }
            if (MEM64(this + 0x20) == 0) goto L_179C5CC;
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x21 = MEM32(this + 0x28);
            L_179C490:
            MEM32(this + 0x28) = (x21 + 1);
            if (x21 < 1) goto L_179C558;
            x23 = 0x18;
            L_179C4A4:
            if (MEM64(this + 0x20) == 0) goto L_179C5CC;
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C5D0;
            if (MEM64(this + 0x18) == 0) goto L_179C5CC;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_179C558;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179C5CC;
            }
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179C5D0;
            }
            local_50 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            local_40 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179C5D0;
            }
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x30) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20), 0);
            if (x21 >= 3) {
                x21 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
                goto L_179C4A4;
            }
            x22 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
            goto L_179C55C;
            L_179C558:
            x22 = x21;
            L_179C55C:
            local_30 = MEM64(newItem + 0x10);
            local_20 = MEM64(newItem);
            if (MEM64(this + 0x20) == 0) goto L_179C5CC;
            local_0 = MEM64(newItem);
            local_10 = MEM64(newItem + 0x10);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C5D0;
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x18)) + 0x30) = MEM64(newItem + 0x10);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x18)) + 0x20) = MEM64(newItem);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x22) * 0x18)) + 0x20), 0); // tail call
            return;
            L_179C5CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179C5D0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.Enqueue
        // RVA: 0x179D660 Offset: 0x179D660
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = this;
                x20 = newItem;
                x21 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_179D6C0;
            }
            if (MEM64(this + 0x20) == 0) goto L_179D7FC;
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x21 = MEM32(this + 0x28);
            L_179D6C0:
            MEM32(this + 0x28) = (x21 + 1);
            if (x21 < 1) goto L_179D788;
            x23 = 0x28;
            L_179D6D4:
            if (MEM64(this + 0x20) == 0) goto L_179D7FC;
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179D800;
            if (MEM64(this + 0x18) == 0) goto L_179D7FC;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_179D788;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179D7FC;
            }
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179D800;
            }
            local_80 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x40);
            local_60 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            local_68 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x28);
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179D800;
            }
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x40) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x40);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x28) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20), 0);
            if (x21 >= 3) {
                x21 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
                goto L_179D6D4;
            }
            x22 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
            goto L_179D78C;
            L_179D788:
            x22 = x21;
            L_179D78C:
            local_50 = MEM64(newItem + 0x20);
            local_30 = MEM64(newItem);
            local_38 = MEM64(newItem + 0x8);
            if (MEM64(this + 0x20) == 0) goto L_179D7FC;
            local_0 = MEM64(newItem);
            local_8 = MEM64(newItem + 0x8);
            local_20 = MEM64(newItem + 0x20);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179D800;
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x40) = MEM64(newItem + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x20) = MEM64(newItem);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x28) = MEM64(newItem + 0x8);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x20), 0); // tail call
            return;
            L_179D7FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179D800:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Enqueue
        // RVA: 0x179E8C8 Offset: 0x179E8C8
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = this;
                x20 = newItem;
                x21 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_179E928;
            }
            if (MEM64(this + 0x20) == 0) goto L_179EA64;
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x21 = MEM32(this + 0x28);
            L_179E928:
            MEM32(this + 0x28) = (x21 + 1);
            if (x21 < 1) goto L_179E9F0;
            x23 = 0x18;
            L_179E93C:
            if (MEM64(this + 0x20) == 0) goto L_179EA64;
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179EA68;
            if (MEM64(this + 0x18) == 0) goto L_179EA64;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_179E9F0;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179EA64;
            }
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179EA68;
            }
            local_50 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            local_40 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179EA68;
            }
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x30) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20), 0);
            if (x21 >= 3) {
                x21 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
                goto L_179E93C;
            }
            x22 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
            goto L_179E9F4;
            L_179E9F0:
            x22 = x21;
            L_179E9F4:
            local_30 = MEM64(newItem + 0x10);
            local_20 = MEM64(newItem);
            if (MEM64(this + 0x20) == 0) goto L_179EA64;
            local_0 = MEM64(newItem);
            local_10 = MEM64(newItem + 0x10);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179EA68;
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x18)) + 0x30) = MEM64(newItem + 0x10);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x18)) + 0x20) = MEM64(newItem);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x22) * 0x18)) + 0x20), 0); // tail call
            return;
            L_179EA64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179EA68:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Enqueue
        // RVA: 0x179FC30 Offset: 0x179FC30
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            local_b80 = newItem;
            local_b58 = MEM64(x20 + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x1 = newItem;
                x19 = x2;
                x27 = this;
                x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70);
                goto L_179FC88;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70));
            x19 = x2;
            x8 = x0;
            L_179FC88:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_179FC98;
            x24 = 8;
            goto L_179FCA4;
            L_179FC98:
            il2cpp_helper_0xB0EEE8(x8);
            x24 = (x0 - 0x10);
            L_179FCA4:
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80);
                goto L_179FCBC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80));
            L_179FCBC:
            local_b98 = x20;
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_179FCD0;
            x8 = 8;
            goto L_179FCD8;
            L_179FCD0:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_179FCD8:
            local_b88 = (sp - ((x8 + 15) & 0x1fffffff0));
            local_b78 = (sp - ((x8 + 15) & 0x1fffffff0));
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x20 = MEM32(this + 0x28);
                x25 = (sp - ((x24 + 15) & 0x1fffffff0));
                x8 = MEM32(this + 0x10);
                x9 = ((x24 + 15) & 0x1fffffff0);
                goto L_179FD90;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x68) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x68)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x68), this, 0, (x29 - 0x70), x5, x6, x7);
            local_b5c = (((local_b70 + local_b70) < 0 ? ((local_b70 + local_b70) + 1) : (local_b70 + local_b70)) >>s 1);
            local_b70 = (x29 - 0x5c);
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x60) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x60)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x60), this, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
            x0 = t2;
            x20 = MEM32(this + 0x28);
            x25 = (sp - ((x24 + 15) & 0x1fffffff0));
            L_179FD90:
            MEM32(this + 0x28) = (x20 + 1);
            if (x20 < 1) goto L_179FF74;
            local_b90 = x24;
            L_179FDA4:
            if (MEM64(this + 0x20) == 0) goto L_17A0048;
            if ((((x20 - 1) < 0 ? x20 : (x20 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A0044;
            local_b70 = (sp - ((x8 + 15) & 0x1fffffff0));
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * ((((x20 - 1) < 0 ? x20 : (x20 - 1)) >> 1) & 0x7FFFFFFF))) + 0x20), (x29 - 0x70), (sp - ((x8 + 15) & 0x1fffffff0)), x5, x6, x7);
            local_b70 = (sp - ((x8 + 15) & 0x1fffffff0));
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78), newItem, (x29 - 0x70), (sp - ((x8 + 15) & 0x1fffffff0)), x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_17A0048;
            }
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80);
                x21 = (((x20 - 1) < 0 ? x20 : (x20 - 1)) >>s 1);
                x22 = ((((x20 - 1) < 0 ? x20 : (x20 - 1)) >> 1) & 0x7FFFFFFF);
                x23 = this;
                x24 = (sp - ((x8 + 15) & 0x1fffffff0));
                x26 = MEM64(this + 0x18);
                x27 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88);
                x28 = MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88));
                goto L_179FE54;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80));
            x21 = (((x20 - 1) < 0 ? x20 : (x20 - 1)) >>s 1);
            x22 = ((((x20 - 1) < 0 ? x20 : (x20 - 1)) >> 1) & 0x7FFFFFFF);
            x24 = (sp - ((x8 + 15) & 0x1fffffff0));
            x26 = MEM64(this + 0x18);
            x27 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88);
            x28 = MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88));
            L_179FE54:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_179FE64;
            x24 = MEM64(x24);
            L_179FE64:
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80);
                goto L_179FE7C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80));
            L_179FE7C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x8 = (sp - ((x8 + 15) & 0x1fffffff0));
                goto L_179FE90;
            }
            x8 = MEM64((sp - ((x8 + 15) & 0x1fffffff0)));
            L_179FE90:
            local_b70 = x24;
            local_b68 = x8;
            t5 = INDIRECT_CALL(MEM64(x27 + 0x10))(x28, x27, x26, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
            if ((((((local_b70 + local_b70) < 0 ? ((local_b70 + local_b70) + 1) : (local_b70 + local_b70)) >>s 1) >> 31) & 1) == 0) goto L_179FF7C;
            if (MEM64(this + 0x20) == 0) {
                x0 = t5;
                goto L_17A0048;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t5;
                goto L_17A0044;
            }
            memcpy(x25, ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * x22)) + 0x20), x24);
            if (x20 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A0044;
            memcpy(((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)(x20))) + 0x20), x25, x24);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70);
                x22 = (int)(x20);
                x26 = MEM64(this + 0x20);
                x27 = this;
                goto L_179FF3C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70));
            x22 = (int)(x20);
            x26 = MEM64(this + 0x20);
            L_179FF3C:
            if (x20 >= MEM32(x26 + 0x18)) goto L_17A0044;
            il2cpp_helper_0xB0E908(x0);
            if (x20 >= 3) {
                x20 = x21;
                goto L_179FDA4;
            }
            goto L_179FF88;
            L_179FF74:
            x21 = x20;
            goto L_179FF88;
            L_179FF7C:
            x21 = x20;
            L_179FF88:
            memcpy(x25, newItem, x24);
            if (MEM64(this + 0x20) == 0) goto L_17A0048;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A0044;
            memcpy(((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)(x21))) + 0x20), x25, x24);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70);
                x20 = MEM64(this + 0x20);
                x22 = (int)(x21);
                goto L_179FFE8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70));
            x20 = MEM64(this + 0x20);
            x22 = (int)(x21);
            L_179FFE8:
            if (x21 >= MEM32(x20 + 0x18)) goto L_17A0044;
            il2cpp_helper_0xB0E908(x0);
            if (MEM64(x20 + 0x28) != MEM64(x20 + 0x28)) goto L_17A004C;
            return;
            L_17A0044:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A0048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A004C:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.Enqueue
        // RVA: 0x17A2314 Offset: 0x17A2314
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = this;
                x20 = newItem;
                x21 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_17A2374;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A2498;
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x21 = MEM32(this + 0x28);
            L_17A2374:
            MEM32(this + 0x28) = (x21 + 1);
            if (x21 < 1) goto L_17A2430;
            x23 = 0x18;
            L_17A2388:
            if (MEM64(this + 0x20) == 0) goto L_17A2498;
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A249C;
            if (MEM64(this + 0x18) == 0) goto L_17A2498;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_17A2430;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A2498;
            }
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A249C;
            }
            local_50 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            local_40 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A249C;
            }
            MEM64(MEM64(this + 0x20) + 0x30) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            MEM64(MEM64(this + 0x20) + 0x20) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            if (x21 >= 3) {
                x0 = t1;
                x21 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
                x9 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
                goto L_17A2388;
            }
            x0 = t1;
            x22 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
            goto L_17A2434;
            L_17A2430:
            x22 = x21;
            L_17A2434:
            local_30 = MEM64(newItem + 0x10);
            local_20 = MEM64(newItem);
            if (MEM64(this + 0x20) == 0) goto L_17A2498;
            local_0 = MEM64(newItem);
            local_10 = MEM64(newItem + 0x10);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A249C;
            MEM64(MEM64(this + 0x20) + 0x30) = MEM64(newItem + 0x10);
            MEM64(MEM64(this + 0x20) + 0x20) = MEM64(newItem);
            return;
            L_17A2498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A249C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Enqueue
        // RVA: 0x17A3520 Offset: 0x17A3520
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = this;
                x20 = newItem;
                x21 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_17A3580;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A36BC;
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x21 = MEM32(this + 0x28);
            L_17A3580:
            MEM32(this + 0x28) = (x21 + 1);
            if (x21 < 1) goto L_17A3648;
            x23 = 0x28;
            L_17A3594:
            if (MEM64(this + 0x20) == 0) goto L_17A36BC;
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A36C0;
            if (MEM64(this + 0x18) == 0) goto L_17A36BC;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_17A3648;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A36BC;
            }
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A36C0;
            }
            local_80 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x40);
            local_60 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            local_68 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x28);
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A36C0;
            }
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x40) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x40);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x28) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x28), 0);
            if (x21 >= 3) {
                x21 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
                goto L_17A3594;
            }
            x22 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
            goto L_17A364C;
            L_17A3648:
            x22 = x21;
            L_17A364C:
            local_50 = MEM64(newItem + 0x20);
            local_30 = MEM64(newItem);
            local_38 = MEM64(newItem + 0x8);
            if (MEM64(this + 0x20) == 0) goto L_17A36BC;
            local_0 = MEM64(newItem);
            local_8 = MEM64(newItem + 0x8);
            local_20 = MEM64(newItem + 0x20);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A36C0;
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x40) = MEM64(newItem + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x20) = MEM64(newItem);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x28) = MEM64(newItem + 0x8);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x22) * 0x28)) + 0x28), 0); // tail call
            return;
            L_17A36BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A36C0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.Enqueue
        // RVA: 0x17A478C Offset: 0x17A478C
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = this;
                x20 = newItem;
                x21 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_17A47E8;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A48DC;
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x21 = MEM32(this + 0x28);
            L_17A47E8:
            MEM32(this + 0x28) = (x21 + 1);
            if (x21 < 1) goto L_17A4890;
            L_17A47F8:
            if (MEM64(this + 0x20) == 0) goto L_17A48DC;
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A48E0;
            if (MEM64(this + 0x18) == 0) goto L_17A48DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_17A4890;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A48DC;
            }
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A48E0;
            }
            local_40 = MEM64((MEM64(this + 0x20) + ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF)) + 0x20);
            local_48 = MEM64((MEM64(this + 0x20) + ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF)) + 0x28);
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A48E0;
            }
            MEM64((MEM64(this + 0x20) + (int)(x21)) + 0x20) = MEM64((MEM64(this + 0x20) + ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF)) + 0x20);
            MEM64((MEM64(this + 0x20) + (int)(x21)) + 0x28) = MEM64((MEM64(this + 0x20) + ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF)) + 0x28);
            if (x21 >= 3) {
                x0 = t1;
                x21 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
                x9 = (int)(x21);
                goto L_17A47F8;
            }
            x0 = t1;
            x22 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
            goto L_17A4894;
            L_17A4890:
            x22 = x21;
            L_17A4894:
            local_20 = MEM64(newItem);
            local_28 = MEM64(newItem + 0x8);
            if (MEM64(this + 0x20) == 0) goto L_17A48DC;
            local_0 = MEM64(newItem);
            local_8 = MEM64(newItem + 0x8);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A48E0;
            MEM64((MEM64(this + 0x20) + (int)(x22)) + 0x20) = MEM64(newItem);
            MEM64((MEM64(this + 0x20) + (int)(x22)) + 0x28) = MEM64(newItem + 0x8);
            return;
            L_17A48DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A48E0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.Enqueue
        // RVA: 0x17A5918 Offset: 0x17A5918
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = this;
                x20 = newItem;
                x21 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_17A5978;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A5ADC;
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x21 = MEM32(this + 0x28);
            L_17A5978:
            MEM32(this + 0x28) = (x21 + 1);
            if (x21 < 1) goto L_17A5A50;
            x23 = 0x38;
            L_17A598C:
            if (MEM64(this + 0x20) == 0) goto L_17A5ADC;
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A5AE0;
            if (MEM64(this + 0x18) == 0) goto L_17A5ADC;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_17A5A50;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A5ADC;
            }
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A5AE0;
            }
            local_90 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            local_98 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x38);
            local_b0 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x50);
            local_80 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A5AE0;
            }
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x50) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x50);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x30) = local_88;
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x38) = local_a0;
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x28), 0);
            if (x21 >= 3) {
                x21 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
                goto L_17A598C;
            }
            x22 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
            goto L_17A5A54;
            L_17A5A50:
            x22 = x21;
            L_17A5A54:
            local_50 = MEM64(newItem + 0x10);
            local_58 = MEM64(newItem + 0x18);
            local_70 = MEM64(newItem + 0x30);
            local_40 = MEM64(newItem);
            if (MEM64(this + 0x20) == 0) goto L_17A5ADC;
            local_0 = MEM64(newItem);
            local_8 = local_48;
            local_20 = local_60;
            local_30 = MEM64(newItem + 0x30);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A5AE0;
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x38)) + 0x50) = MEM64(newItem + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x38)) + 0x30) = local_48;
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x38)) + 0x38) = local_60;
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x38)) + 0x20) = MEM64(newItem);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x22) * 0x38)) + 0x28), 0); // tail call
            return;
            L_17A5ADC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A5AE0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Enqueue
        // RVA: 0x17A6C80 Offset: 0x17A6C80
        public void Enqueue(PriorityQueueItem<TValue, TPriority> newItem)
        {
            if (MEM32(this + 0x28) != MEM32(this + 0x10)) {
                x0 = this;
                x1 = newItem;
                x19 = this;
                x20 = newItem;
                x21 = MEM32(this + 0x28);
                x8 = MEM32(this + 0x10);
                goto L_17A6CE0;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A6E1C;
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.SetCapacity(this, (((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) < 0 ? ((MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18)) + 1) : (MEM32(MEM64(this + 0x20) + 0x18) + MEM32(MEM64(this + 0x20) + 0x18))) >>s 1));
            x21 = MEM32(this + 0x28);
            L_17A6CE0:
            MEM32(this + 0x28) = (x21 + 1);
            if (x21 < 1) goto L_17A6DA8;
            x23 = 0x18;
            L_17A6CF4:
            if (MEM64(this + 0x20) == 0) goto L_17A6E1C;
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6E20;
            if (MEM64(this + 0x18) == 0) goto L_17A6E1C;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) == 0) {
                x0 = t1;
                goto L_17A6DA8;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A6E1C;
            }
            if ((((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A6E20;
            }
            local_50 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            local_40 = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A6E20;
            }
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x30) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((x21 - 1) < 0 ? x21 : (x21 - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x21) * x23)) + 0x20), 0);
            if (x21 >= 3) {
                x21 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
                goto L_17A6CF4;
            }
            x22 = (((x21 - 1) < 0 ? x21 : (x21 - 1)) >>s 1);
            goto L_17A6DAC;
            L_17A6DA8:
            x22 = x21;
            L_17A6DAC:
            local_30 = MEM64(newItem + 0x10);
            local_20 = MEM64(newItem);
            if (MEM64(this + 0x20) == 0) goto L_17A6E1C;
            local_0 = MEM64(newItem);
            local_10 = MEM64(newItem + 0x10);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6E20;
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x18)) + 0x30) = MEM64(newItem + 0x10);
            MEM64((MEM64(this + 0x20) + ((int)(x22) * 0x18)) + 0x20) = MEM64(newItem);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x22) * 0x18)) + 0x20), 0); // tail call
            return;
            L_17A6E1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A6E20:
            il2cpp_helper_0xB0EBC8(x0);
        }

        public PriorityQueueItem<TValue, TPriority> GetItem(int index) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.GetItem
        // RVA: 0x1799414 Offset: 0x1799414
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179944C;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_1799450;
            MEM64(x8 + 0x20) = MEM64(MEM64(this + 0x20) + 0x40);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            MEM64(x8 + 0x8) = MEM64(MEM64(this + 0x20) + 0x28);
            return this;
            L_179944C:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_1799450:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.GetItem
        // RVA: 0x179A628 Offset: 0x179A628
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179A654;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179A658;
            return MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
            L_179A654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179A658:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.GetItem
        // RVA: 0x179B5D0 Offset: 0x179B5D0
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179B5FC;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179B600;
            return MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
            L_179B5FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179B600:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.GetItem
        // RVA: 0x179C5D4 Offset: 0x179C5D4
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179C60C;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179C610;
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_179C60C:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_179C610:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.GetItem
        // RVA: 0x179D804 Offset: 0x179D804
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179D83C;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179D840;
            MEM64(x8 + 0x20) = MEM64(MEM64(this + 0x20) + 0x40);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            MEM64(x8 + 0x8) = MEM64(MEM64(this + 0x20) + 0x28);
            return this;
            L_179D83C:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_179D840:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.GetItem
        // RVA: 0x179EA6C Offset: 0x179EA6C
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179EAA4;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179EAA8;
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_179EAA4:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_179EAA8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetItem
        // RVA: 0x17A0050 Offset: 0x17A0050
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            local_b38 = MEM64(x24 + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = this;
                x1 = index;
                x19 = x2;
                x20 = index;
                x22 = this;
                x8 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x70);
                goto L_17A00A0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x70));
            x19 = x2;
            x8 = x0;
            L_17A00A0:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A00B0;
            x21 = 8;
            x9 = MEM32(x8 + 0x28);
            goto L_17A00BC;
            L_17A00B0:
            il2cpp_helper_0xB0EEE8(x8);
            x21 = (x0 - 0x10);
            L_17A00BC:
            if (MEM64(this + 0x20) == 0) goto L_17A0140;
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A0144;
            memcpy((sp - ((x21 + 15) & 0x1fffffff0)), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)(index))) + 0x20), x21);
            memcpy(x19, (sp - ((x21 + 15) & 0x1fffffff0)), x21);
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_17A0148;
            return x0;
            L_17A0140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A0144:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A0148:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.GetItem
        // RVA: 0x17A24A0 Offset: 0x17A24A0
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A24D8;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A24DC;
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_17A24D8:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A24DC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.GetItem
        // RVA: 0x17A36C4 Offset: 0x17A36C4
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A36FC;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A3700;
            MEM64(x8 + 0x20) = MEM64(MEM64(this + 0x20) + 0x40);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            MEM64(x8 + 0x8) = MEM64(MEM64(this + 0x20) + 0x28);
            return this;
            L_17A36FC:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A3700:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.GetItem
        // RVA: 0x17A48E4 Offset: 0x17A48E4
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A4914;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A4918;
            MEM64(x8) = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
            MEM64(x8 + 0x8) = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28);
            return this;
            L_17A4914:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A4918:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.GetItem
        // RVA: 0x17A5AE4 Offset: 0x17A5AE4
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A5B24;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A5B28;
            MEM64(x8 + 0x30) = MEM64(MEM64(this + 0x20) + 0x50);
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8 + 0x18) = MEM64(MEM64(this + 0x20) + 0x38);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_17A5B24:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A5B28:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.GetItem
        // RVA: 0x17A6E24 Offset: 0x17A6E24
        public PriorityQueueItem<TValue, TPriority> GetItem(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A6E5C;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A6E60;
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_17A6E5C:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A6E60:
            il2cpp_helper_0xB0EBC8(x0);
        }

        public void Enqueue(TValue value, TPriority priority) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.Enqueue
        // RVA: 0x1799454 Offset: 0x1799454
        public void Enqueue(TValue value, TPriority priority)
        {
            local_50 = 0;
            local_30 = MEM64(value);
            local_38 = MEM64(value + 0x8);
            IL2CPP_WRITE_BARRIER((sp + 0x30), 0);
            local_50 = f0;
            local_0 = MEM64(value);
            local_8 = MEM64(value + 0x8);
            local_20 = f0;
            local_60 = MEM64(value);
            local_68 = MEM64(value + 0x8);
            local_80 = f0;
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.Enqueue(this, (sp + 0x60));
            return;
        }

        // GenericInstMethod: PriorityQueue<object, int>.Enqueue
        // RVA: 0x179A65C Offset: 0x179A65C
        public void Enqueue(TValue value, TPriority priority)
        {
            local_0 = value;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, value);
            local_8 = priority;
            Pixelfactor.IP.PriorityQueue<object, int>.Enqueue(this, value);
            return;
        }

        // GenericInstMethod: PriorityQueue<object, float>.Enqueue
        // RVA: 0x179B604 Offset: 0x179B604
        public void Enqueue(TValue value, TPriority priority)
        {
            local_0 = value;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, value);
            local_8 = f0;
            Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(this, value);
            return;
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.Enqueue
        // RVA: 0x179C614 Offset: 0x179C614
        public void Enqueue(TValue value, TPriority priority)
        {
            local_18 = value;
            local_20 = priority;
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x18), 0);
            local_28 = f0;
            local_0 = value;
            local_10 = f0;
            local_30 = value;
            local_40 = f0;
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.Enqueue(this, (sp + 0x30));
            return;
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.Enqueue
        // RVA: 0x179D844 Offset: 0x179D844
        public void Enqueue(TValue value, TPriority priority)
        {
            local_50 = 0;
            local_30 = MEM64(value);
            local_38 = MEM64(value + 0x8);
            IL2CPP_WRITE_BARRIER((sp + 0x30), 0);
            local_50 = f0;
            local_0 = MEM64(value);
            local_8 = MEM64(value + 0x8);
            local_20 = f0;
            local_60 = MEM64(value);
            local_68 = MEM64(value + 0x8);
            local_80 = f0;
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.Enqueue(this, (sp + 0x60));
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Enqueue
        // RVA: 0x179EAAC Offset: 0x179EAAC
        public void Enqueue(TValue value, TPriority priority)
        {
            local_18 = value;
            local_20 = priority;
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x18), 0);
            local_28 = f0;
            local_0 = value;
            local_10 = f0;
            local_30 = value;
            local_40 = f0;
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Enqueue(this, (sp + 0x30));
            return;
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Enqueue
        // RVA: 0x17A014C Offset: 0x17A014C
        public void Enqueue(TValue value, TPriority priority)
        {
            local_b80 = x8;
            local_b58 = MEM64(x8 + 0x28);
            local_b98 = value;
            local_b90 = priority;
            local_b70 = priority;
            local_b68 = value;
            local_b88 = this;
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x1 = value;
                x19 = x3;
                x2 = priority;
                x8 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x90);
                goto L_17A01AC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x90));
            x19 = x3;
            x8 = x0;
            L_17A01AC:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A01BC;
            x8 = 8;
            goto L_17A01C8;
            L_17A01BC:
            il2cpp_helper_0xB0EEE8(x8);
            x8 = (x0 - 0x10);
            L_17A01C8:
            local_b78 = x8;
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80);
                goto L_17A01E4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80));
            L_17A01E4:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A01F4;
            x21 = 8;
            goto L_17A01FC;
            L_17A01F4:
            il2cpp_helper_0xB0EEE8(x0);
            x21 = (x0 - 0x10);
            L_17A01FC:
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70);
                goto L_17A0214;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70));
            L_17A0214:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A0224;
            x23 = 8;
            goto L_17A022C;
            L_17A0224:
            il2cpp_helper_0xB0EEE8(x0);
            x23 = (x0 - 0x10);
            L_17A022C:
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                x20 = (sp - ((x8 + 15) & 0x1fffffff0));
                x21 = MEM64(x19 + 0x20);
                x22 = MEM64(MEM64(x19 + 0x20) + 0xC0);
                x24 = x21;
                x25 = (sp - ((x23 + 15) & 0x1fffffff0));
                x26 = (sp - ((x8 + 15) & 0x1fffffff0));
                x27 = (sp - ((x21 + 15) & 0x1fffffff0));
                x28 = (sp - ((x21 + 15) & 0x1fffffff0));
                goto L_17A02A8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x20 = (sp - ((x8 + 15) & 0x1fffffff0));
            x21 = MEM64(x19 + 0x20);
            x22 = MEM64(MEM64(x19 + 0x20) + 0xC0);
            x24 = x21;
            x25 = (sp - ((x23 + 15) & 0x1fffffff0));
            x26 = (sp - ((x8 + 15) & 0x1fffffff0));
            x27 = (sp - ((x21 + 15) & 0x1fffffff0));
            x28 = (sp - ((x21 + 15) & 0x1fffffff0));
            L_17A02A8:
            memcpy(x20, (MEM32(x0 + 0x28) < 0 ? value : (x29 - 0x68)), x8);
            if ((MEM8(MEM64(x22 + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(x22 + 0x80);
                goto L_17A02DC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x22 + 0x80));
            x21 = MEM64(x19 + 0x20);
            L_17A02DC:
            memcpy(x28, (MEM32(x0 + 0x28) < 0 ? priority : (x29 - 0x70)), x24);
            memset(x25, 0, x23);
            if ((MEM8(MEM64(MEM64(x21 + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0xC0) + 0x90);
                goto L_17A0320;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0xC0) + 0x90));
            L_17A0320:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A0330;
            x26 = MEM64(x20);
            goto L_17A0340;
            L_17A0330:
            memcpy(x26, x20, x8);
            L_17A0340:
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80);
                goto L_17A0358;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80));
            L_17A0358:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A0368;
            x27 = MEM64(x28);
            goto L_17A0378;
            L_17A0368:
            memcpy(x27, x28, x24);
            L_17A0378:
            Pixelfactor.IP.PriorityQueueItem<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ctor(x25, x26, x27);
            local_b60 = x25;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0xA0) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0xA0)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0xA0), this, (x29 - 0x60), x25, x5, x6, x7);
            if (MEM64(x8 + 0x28) != MEM64(x8 + 0x28)) {
                x0 = t1;
                goto L_17A03F0;
            }
            return;
            L_17A03F0:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.Enqueue
        // RVA: 0x17A24E0 Offset: 0x17A24E0
        public void Enqueue(TValue value, TPriority priority)
        {
            local_10 = MEM32(value + 0x10);
            local_0 = MEM64(value);
            local_20 = MEM64(value);
            local_30 = MEM32(value + 0x10);
            local_34 = f0;
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Enqueue(this, (sp + 0x20));
            return;
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Enqueue
        // RVA: 0x17A3704 Offset: 0x17A3704
        public void Enqueue(TValue value, TPriority priority)
        {
            local_50 = 0;
            local_30 = MEM64(value);
            local_38 = MEM64(value + 0x8);
            IL2CPP_WRITE_BARRIER(((sp + 0x30) | 8), 0);
            local_50 = f0;
            local_0 = MEM64(value);
            local_8 = MEM64(value + 0x8);
            local_20 = f0;
            local_60 = MEM64(value);
            local_68 = MEM64(value + 0x8);
            local_80 = f0;
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Enqueue(this, (sp + 0x60));
            return;
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.Enqueue
        // RVA: 0x17A491C Offset: 0x17A491C
        public void Enqueue(TValue value, TPriority priority)
        {
            local_c = MEM64(value + 0xC);
            local_0 = MEM64(value);
            local_20 = MEM64(value);
            local_2c = MEM64(value + 0xC);
            local_3c = f0;
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Enqueue(this, (sp + 0x20));
            return;
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.Enqueue
        // RVA: 0x17A5B2C Offset: 0x17A5B2C
        public void Enqueue(TValue value, TPriority priority)
        {
            local_70 = 0;
            local_50 = MEM64(value + 0x10);
            local_58 = MEM64(value + 0x18);
            local_40 = MEM64(value);
            IL2CPP_WRITE_BARRIER(((sp + 0x40) | 8), 0);
            local_70 = f0;
            local_10 = MEM64(value + 0x10);
            local_18 = MEM64(value + 0x18);
            local_0 = MEM64(value);
            local_30 = f0;
            local_80 = MEM64(value);
            local_88 = MEM64(value + 0x10);
            local_a0 = MEM64(value + 0x18);
            local_b0 = f0;
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Enqueue(this, (sp + 0x80));
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Enqueue
        // RVA: 0x17A6E64 Offset: 0x17A6E64
        public void Enqueue(TValue value, TPriority priority)
        {
            local_18 = value;
            local_20 = priority;
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x18), 0);
            local_28 = f0;
            local_0 = value;
            local_10 = f0;
            local_30 = value;
            local_40 = f0;
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Enqueue(this, (sp + 0x30));
            return;
        }

        public bool VerifyQueue() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.VerifyQueue
        // RVA: 0x17994D0 Offset: 0x17994D0
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_17995BC;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x40;
            x23 = 2;
            L_17994FC:
            if (MEM64(this + 0x20) == 0) goto L_17995DC;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17995D8;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17995D8;
            if (MEM64(this + 0x18) == 0) goto L_17995DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_17995C4;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_1799598;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17995DC;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17995D8;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17995D8;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_17995DC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_17995C4;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_1799598:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x50);
                x21 = (x21 + 1);
                x22 = (x22 + 0x28);
                x23 = (x23 + 2);
                goto L_17994FC;
            }
            L_17995BC:
            x0 = 1;
            goto L_17995C8;
            L_17995C4:
            x0 = 0;
            L_17995C8:
            return x0;
            L_17995D8:
            il2cpp_helper_0xB0EBC8(x0);
            L_17995DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.VerifyQueue
        // RVA: 0x179A6AC Offset: 0x179A6AC
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_179A798;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x28;
            x23 = 2;
            L_179A6D8:
            if (MEM64(this + 0x20) == 0) goto L_179A7B8;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A7B4;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A7B4;
            if (MEM64(this + 0x18) == 0) goto L_179A7B8;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM32(MEM64(this + 0x20)[x22]), MEM32((MEM64(this + 0x20) + x20) + 0x38), MEM64(MEM64(this + 0x18) + 0x28), x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_179A7A0;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_179A774;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179A7B8;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179A7B4;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179A7B4;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_179A7B8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM32(MEM64(this + 0x20)[x22]), MEM32((MEM64(this + 0x20) + x20) + 0x48), MEM64(MEM64(this + 0x18) + 0x28), x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_179A7A0;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_179A774:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x20);
                x21 = (x21 + 1);
                x22 = (x22 + 0x10);
                x23 = (x23 + 2);
                goto L_179A6D8;
            }
            L_179A798:
            x0 = 1;
            goto L_179A7A4;
            L_179A7A0:
            x0 = 0;
            L_179A7A4:
            return x0;
            L_179A7B4:
            il2cpp_helper_0xB0EBC8(x0);
            L_179A7B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.VerifyQueue
        // RVA: 0x179B65C Offset: 0x179B65C
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_179B748;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x28;
            x23 = 2;
            L_179B688:
            if (MEM64(this + 0x20) == 0) goto L_179B768;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B764;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B764;
            if (MEM64(this + 0x18) == 0) goto L_179B768;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_179B750;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_179B724;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179B768;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179B764;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179B764;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_179B768;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_179B750;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_179B724:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x20);
                x21 = (x21 + 1);
                x22 = (x22 + 0x10);
                x23 = (x23 + 2);
                goto L_179B688;
            }
            L_179B748:
            x0 = 1;
            goto L_179B754;
            L_179B750:
            x0 = 0;
            L_179B754:
            return x0;
            L_179B764:
            il2cpp_helper_0xB0EBC8(x0);
            L_179B768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.VerifyQueue
        // RVA: 0x179C68C Offset: 0x179C68C
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_179C778;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x30;
            x23 = 2;
            L_179C6B8:
            if (MEM64(this + 0x20) == 0) goto L_179C798;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C794;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C794;
            if (MEM64(this + 0x18) == 0) goto L_179C798;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_179C780;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_179C754;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179C798;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179C794;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179C794;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_179C798;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_179C780;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_179C754:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x30);
                x21 = (x21 + 1);
                x22 = (x22 + 0x18);
                x23 = (x23 + 2);
                goto L_179C6B8;
            }
            L_179C778:
            x0 = 1;
            goto L_179C784;
            L_179C780:
            x0 = 0;
            L_179C784:
            return x0;
            L_179C794:
            il2cpp_helper_0xB0EBC8(x0);
            L_179C798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.VerifyQueue
        // RVA: 0x179D8C0 Offset: 0x179D8C0
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_179D9AC;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x40;
            x23 = 2;
            L_179D8EC:
            if (MEM64(this + 0x20) == 0) goto L_179D9CC;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179D9C8;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179D9C8;
            if (MEM64(this + 0x18) == 0) goto L_179D9CC;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_179D9B4;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_179D988;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179D9CC;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179D9C8;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179D9C8;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_179D9CC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_179D9B4;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_179D988:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x50);
                x21 = (x21 + 1);
                x22 = (x22 + 0x28);
                x23 = (x23 + 2);
                goto L_179D8EC;
            }
            L_179D9AC:
            x0 = 1;
            goto L_179D9B8;
            L_179D9B4:
            x0 = 0;
            L_179D9B8:
            return x0;
            L_179D9C8:
            il2cpp_helper_0xB0EBC8(x0);
            L_179D9CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.VerifyQueue
        // RVA: 0x179EB24 Offset: 0x179EB24
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_179EC10;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x30;
            x23 = 2;
            L_179EB50:
            if (MEM64(this + 0x20) == 0) goto L_179EC30;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179EC2C;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179EC2C;
            if (MEM64(this + 0x18) == 0) goto L_179EC30;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_179EC18;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_179EBEC;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179EC30;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179EC2C;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179EC2C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_179EC30;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_179EC18;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_179EBEC:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x30);
                x21 = (x21 + 1);
                x22 = (x22 + 0x18);
                x23 = (x23 + 2);
                goto L_179EB50;
            }
            L_179EC10:
            x0 = 1;
            goto L_179EC1C;
            L_179EC18:
            x0 = 0;
            L_179EC1C:
            return x0;
            L_179EC2C:
            il2cpp_helper_0xB0EBC8(x0);
            L_179EC30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.VerifyQueue
        // RVA: 0x17A03F4 Offset: 0x17A03F4
        public bool VerifyQueue()
        {
            local_b58 = MEM64(x21 + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = this;
                x19 = x1;
                x20 = this;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x80);
                goto L_17A0448;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x80));
            x19 = x1;
            x8 = x0;
            L_17A0448:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A0458;
            x8 = 8;
            goto L_17A0464;
            L_17A0458:
            il2cpp_helper_0xB0EEE8(x8);
            x8 = (x0 - 0x10);
            L_17A0464:
            if (MEM32(this + 0x28) < 2) goto L_17A070C;
            local_b78 = x21;
            x22 = (sp - ((x8 + 15) & 0x1fffffff0));
            x26 = (sp - ((x8 + 15) & 0x1fffffff0));
            x27 = 0;
            x28 = 1;
            L_17A049C:
            if (MEM64(this + 0x20) == 0) goto L_17A074C;
            if (x27 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A0750;
            local_b70 = x26;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78), ((MEM64(this + 0x20) + (x27 * MEM32(MEM64(MEM64(this + 0x20)) + 0x100))) + 0x20), (x29 - 0x70), x26, x5, x6, x7);
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A074C;
            }
            if (x28 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A0750;
            }
            local_b70 = x22;
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78), ((MEM64(this + 0x20) + (x28 * MEM32(MEM64(MEM64(this + 0x20)) + 0x100))) + 0x20), (x29 - 0x70), x22, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_17A074C;
            }
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80);
                x23 = MEM64(this + 0x18);
                x24 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88);
                x25 = MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88));
                goto L_17A0558;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80));
            x23 = MEM64(this + 0x18);
            x24 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88);
            x25 = MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88));
            L_17A0558:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x21 = x26;
                goto L_17A0568;
            }
            x21 = MEM64(x26);
            L_17A0568:
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80);
                goto L_17A0580;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80));
            L_17A0580:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x8 = x22;
                goto L_17A0590;
            }
            x8 = MEM64(x22);
            L_17A0590:
            local_b70 = x21;
            local_b68 = x8;
            t3 = INDIRECT_CALL(MEM64(x24 + 0x10))(x25, x24, x23, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
            if (((local_b5c >> 31) & 1) != 0) goto L_17A0714;
            if ((x28 + 1) >= MEM64(this + 0x28)) {
                x0 = t3;
                x8 = MEM64(this + 0x28);
                goto L_17A06E8;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_17A074C;
            }
            if (x27 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A0750;
            }
            local_b70 = x26;
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78), ((MEM64(this + 0x20) + (x27 * MEM32(MEM64(MEM64(this + 0x20)) + 0x100))) + 0x20), (x29 - 0x70), x26, x5, x6, x7);
            if (MEM64(this + 0x20) == 0) {
                x0 = t4;
                goto L_17A074C;
            }
            if ((x28 + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t4;
                goto L_17A0750;
            }
            local_b70 = x22;
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x78), ((MEM64(this + 0x20) + ((x28 + 1) * MEM32(MEM64(MEM64(this + 0x20)) + 0x100))) + 0x20), (x29 - 0x70), x22, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t5;
                goto L_17A074C;
            }
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80);
                x23 = MEM64(this + 0x18);
                x24 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88);
                x25 = MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88));
                goto L_17A0684;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80));
            x23 = MEM64(this + 0x18);
            x24 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88);
            x25 = MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x88));
            L_17A0684:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x21 = x26;
                goto L_17A0694;
            }
            x21 = MEM64(x26);
            L_17A0694:
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80);
                goto L_17A06AC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x80));
            L_17A06AC:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x8 = x22;
                goto L_17A06BC;
            }
            x8 = MEM64(x22);
            L_17A06BC:
            local_b70 = x21;
            local_b68 = x8;
            t6 = INDIRECT_CALL(MEM64(x24 + 0x10))(x25, x24, x23, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
            if (((local_b5c >> 31) & 1) != 0) goto L_17A0714;
            x0 = t6;
            x8 = MEM32(this + 0x28);
            L_17A06E8:
            if ((x27 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x27 = (x27 + 1);
                x28 = (x28 + 2);
                goto L_17A049C;
            }
            x0 = 1;
            goto L_17A0718;
            L_17A070C:
            x0 = 1;
            goto L_17A071C;
            L_17A0714:
            x0 = 0;
            L_17A0718:
            L_17A071C:
            if (MEM64(x21 + 0x28) != MEM64(x21 + 0x28)) goto L_17A0754;
            return x0;
            L_17A074C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A0750:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A0754:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.VerifyQueue
        // RVA: 0x17A2524 Offset: 0x17A2524
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_17A2610;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x34;
            x23 = 2;
            L_17A2550:
            if (MEM64(this + 0x20) == 0) goto L_17A2630;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A262C;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A262C;
            if (MEM64(this + 0x18) == 0) goto L_17A2630;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_17A2618;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_17A25EC;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A2630;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A262C;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A262C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_17A2630;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_17A2618;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_17A25EC:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x30);
                x21 = (x21 + 1);
                x22 = (x22 + 0x18);
                x23 = (x23 + 2);
                goto L_17A2550;
            }
            L_17A2610:
            x0 = 1;
            goto L_17A261C;
            L_17A2618:
            x0 = 0;
            L_17A261C:
            return x0;
            L_17A262C:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A2630:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.VerifyQueue
        // RVA: 0x17A3784 Offset: 0x17A3784
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_17A3870;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x40;
            x23 = 2;
            L_17A37B0:
            if (MEM64(this + 0x20) == 0) goto L_17A3890;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A388C;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A388C;
            if (MEM64(this + 0x18) == 0) goto L_17A3890;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_17A3878;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_17A384C;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A3890;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A388C;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A388C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_17A3890;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_17A3878;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_17A384C:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x50);
                x21 = (x21 + 1);
                x22 = (x22 + 0x28);
                x23 = (x23 + 2);
                goto L_17A37B0;
            }
            L_17A3870:
            x0 = 1;
            goto L_17A387C;
            L_17A3878:
            x0 = 0;
            L_17A387C:
            return x0;
            L_17A388C:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A3890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.VerifyQueue
        // RVA: 0x17A4968 Offset: 0x17A4968
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_17A4A54;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x3c;
            x23 = 2;
            L_17A4994:
            if (MEM64(this + 0x20) == 0) goto L_17A4A74;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A4A70;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A4A70;
            if (MEM64(this + 0x18) == 0) goto L_17A4A74;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_17A4A5C;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_17A4A30;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A4A74;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A4A70;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A4A70;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_17A4A74;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_17A4A5C;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_17A4A30:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x40);
                x21 = (x21 + 1);
                x22 = (x22 + 0x20);
                x23 = (x23 + 2);
                goto L_17A4994;
            }
            L_17A4A54:
            x0 = 1;
            goto L_17A4A60;
            L_17A4A5C:
            x0 = 0;
            L_17A4A60:
            return x0;
            L_17A4A70:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A4A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.VerifyQueue
        // RVA: 0x17A5BC0 Offset: 0x17A5BC0
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_17A5CAC;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x50;
            x23 = 2;
            L_17A5BEC:
            if (MEM64(this + 0x20) == 0) goto L_17A5CCC;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A5CC8;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A5CC8;
            if (MEM64(this + 0x18) == 0) goto L_17A5CCC;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_17A5CB4;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_17A5C88;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A5CCC;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A5CC8;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A5CC8;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_17A5CCC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_17A5CB4;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_17A5C88:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x70);
                x21 = (x21 + 1);
                x22 = (x22 + 0x38);
                x23 = (x23 + 2);
                goto L_17A5BEC;
            }
            L_17A5CAC:
            x0 = 1;
            goto L_17A5CB8;
            L_17A5CB4:
            x0 = 0;
            L_17A5CB8:
            return x0;
            L_17A5CC8:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A5CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.VerifyQueue
        // RVA: 0x17A6EDC Offset: 0x17A6EDC
        public bool VerifyQueue()
        {
            if (MEM32(this + 0x28) < 2) goto L_17A6FC8;
            x0 = this;
            x19 = this;
            x20 = 0;
            x21 = 0;
            x22 = 0x30;
            x23 = 2;
            L_17A6F08:
            if (MEM64(this + 0x20) == 0) goto L_17A6FE8;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6FE4;
            if ((x23 - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6FE4;
            if (MEM64(this + 0x18) == 0) goto L_17A6FE8;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_17A6FD0;
            if (x23 >= MEM64(this + 0x28)) {
                x0 = t1;
                x8 = MEM64(this + 0x28);
                goto L_17A6FA4;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A6FE8;
            }
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A6FE4;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A6FE4;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_17A6FE8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (((t2 >> 31) & 1) != 0) goto L_17A6FD0;
            x0 = t2;
            x8 = MEM32(this + 0x28);
            L_17A6FA4:
            if ((x21 + 1) < ((x8 < 0 ? (x8 + 1) : x8) >>s 1)) {
                x20 = (x20 + 0x30);
                x21 = (x21 + 1);
                x22 = (x22 + 0x18);
                x23 = (x23 + 2);
                goto L_17A6F08;
            }
            L_17A6FC8:
            x0 = 1;
            goto L_17A6FD4;
            L_17A6FD0:
            x0 = 0;
            L_17A6FD4:
            return x0;
            L_17A6FE4:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A6FE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public PriorityQueueItem<TValue, TPriority> Dequeue() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.Dequeue
        // RVA: 0x17995E0 Offset: 0x17995E0
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_179962C;
            t1 = Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.RemoveAt(this, 0);
            MEM64(x8 + 0x20) = local_28;
            MEM64(x8) = local_8;
            MEM64(x8 + 0x8) = local_18;
            return t1;
            L_179962C:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.Dequeue
        // RVA: 0x179A7BC Offset: 0x179A7BC
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_179A7E0;
            return Pixelfactor.IP.PriorityQueue<object, int>.RemoveAt(this, 0); // tail call
            L_179A7E0:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<object, int>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.Dequeue
        // RVA: 0x179B76C Offset: 0x179B76C
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_179B790;
            return Pixelfactor.IP.PriorityQueue<object, float>.RemoveAt(this, 0); // tail call
            L_179B790:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<object, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.Dequeue
        // RVA: 0x179C79C Offset: 0x179C79C
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_179C7E4;
            t1 = Pixelfactor.IP.PriorityQueue<RearmItem, float>.RemoveAt(this, 0);
            MEM64(x8 + 0x10) = local_18;
            MEM64(x8) = local_8;
            return t1;
            L_179C7E4:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.Dequeue
        // RVA: 0x179D9D0 Offset: 0x179D9D0
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_179DA1C;
            t1 = Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.RemoveAt(this, 0);
            MEM64(x8 + 0x20) = local_28;
            MEM64(x8) = local_8;
            MEM64(x8 + 0x8) = local_18;
            return t1;
            L_179DA1C:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Dequeue
        // RVA: 0x179EC34 Offset: 0x179EC34
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_179EC7C;
            t1 = Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.RemoveAt(this, 0);
            MEM64(x8 + 0x10) = local_18;
            MEM64(x8) = local_8;
            return t1;
            L_179EC7C:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dequeue
        // RVA: 0x17A0758 Offset: 0x17A0758
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            local_b38 = MEM64(x24 + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x19 = x1;
                x20 = this;
                x21 = x2;
                x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70);
                goto L_17A07A8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70));
            x19 = x1;
            x21 = x2;
            x8 = x0;
            L_17A07A8:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A07B8;
            x22 = 8;
            x9 = MEM32(x8 + 0x28);
            goto L_17A07C4;
            L_17A07B8:
            il2cpp_helper_0xB0EEE8(x8);
            x22 = (x0 - 0x10);
            L_17A07C4:
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xA8) + 0x10))(MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xA8)), MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xA8), this, 0, (x29 - 0x50), x5, x6, x7);
            if (local_b50 == 0) goto L_17A086C;
            local_b3c = 0;
            local_b50 = (x29 - 0x3c);
            local_b48 = (sp - ((x22 + 15) & 0x1fffffff0));
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xB0) + 0x10))(MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xB0)), MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xB0), this, (x29 - 0x50), (sp - ((x22 + 15) & 0x1fffffff0)), x5, x6, x7);
            memcpy(x19, (sp - ((x22 + 15) & 0x1fffffff0)), x22);
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_17A08B8;
            return x0;
            L_17A086C:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
            L_17A08B8:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue
        // RVA: 0x17A2634 Offset: 0x17A2634
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A267C;
            t1 = Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.RemoveAt(this, 0);
            MEM64(x8 + 0x10) = local_18;
            MEM64(x8) = local_8;
            return t1;
            L_17A267C:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Dequeue
        // RVA: 0x17A3894 Offset: 0x17A3894
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A38E0;
            t1 = Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.RemoveAt(this, 0);
            MEM64(x8 + 0x20) = local_28;
            MEM64(x8) = local_8;
            MEM64(x8 + 0x8) = local_18;
            return t1;
            L_17A38E0:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.Dequeue
        // RVA: 0x17A4A78 Offset: 0x17A4A78
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A4AB8;
            t1 = Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.RemoveAt(this, 0);
            MEM64(x8) = local_0;
            MEM64(x8 + 0x8) = local_8;
            return t1;
            L_17A4AB8:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.Dequeue
        // RVA: 0x17A5CD0 Offset: 0x17A5CD0
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A5D24;
            t1 = Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.RemoveAt(this, 0);
            MEM64(x8 + 0x30) = local_38;
            MEM64(x8) = local_8;
            MEM64(x8 + 0x10) = local_18;
            MEM64(x8 + 0x18) = local_28;
            return t1;
            L_17A5D24:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Dequeue
        // RVA: 0x17A6FEC Offset: 0x17A6FEC
        public PriorityQueueItem<TValue, TPriority> Dequeue()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A7034;
            t1 = Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.RemoveAt(this, 0);
            MEM64(x8 + 0x10) = local_18;
            MEM64(x8) = local_8;
            return t1;
            L_17A7034:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Dequeue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        public void Remove(TValue item, IEqualityComparer comparer) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.Remove
        // RVA: 0x1799678 Offset: 0x1799678
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B0785D) & 1) != 0) {
                x1 = item;
                x19 = this;
                x2 = comparer;
                x20 = x3;
                x21 = comparer;
                x22 = item;
                goto L_17996C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B0785D) = 1;
            x20 = x3;
            L_17996C0:
            if (MEM32(this + 0x28) < 1) goto L_17997E4;
            x23 = 0;
            x26 = &slot(typeof(System.Collections.IEqualityComparer));
            x27 = 0x28;
            L_17996DC:
            local_0 = MEM64(item);
            local_8 = MEM64(item + 0x8);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                goto L_17996FC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            L_17996FC:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_1799800;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_1799804;
            local_30 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x20);
            local_38 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x24 = x0;
                goto L_1799740;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x24 = x0;
            L_1799740:
            il2cpp_helper_0xB0EA88(x0);
            if (comparer == 0) goto L_1799800;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x25 = x0;
                goto L_1799780;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x25 = x0;
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_1799768:
            if (MEM64(x10 - 0x8) == x1) goto L_1799790;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1799768;
            }
            L_1799780:
            il2cpp_helper_0xB00148(comparer);
            goto L_179979C;
            L_1799790:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179979C:
            t1 = INDIRECT_CALL(MEM64(x0))(comparer, x24, x25, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_17997C8;
            if ((x23 + 1) < MEM64(this + 0x28)) {
                x23 = (x23 + 1);
                goto L_17996DC;
            }
            goto L_17997E4;
            L_17997C8:
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.RemoveAt(this, x23);
            L_17997E4:
            return;
            L_1799800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1799804:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.Remove
        // RVA: 0x179A82C Offset: 0x179A82C
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B0785E) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = x3;
                x2 = comparer;
                x20 = this;
                x21 = comparer;
                x22 = item;
                goto L_179A86C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B0785E) = 1;
            x19 = x3;
            L_179A86C:
            if (MEM32(this + 0x28) < 1) goto L_179A918;
            x23 = 0;
            x25 = &slot(typeof(System.Collections.IEqualityComparer));
            L_179A884:
            if (MEM64(this + 0x20) == 0) goto L_179A954;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A958;
            if (comparer == 0) goto L_179A954;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x24 = MEM64((MEM64(this + 0x20) + x23) + 0x20);
                goto L_179A8D4;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x24 = MEM64((MEM64(this + 0x20) + x23) + 0x20);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_179A8BC:
            if (MEM64(x10 - 0x8) == x1) goto L_179A8E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179A8BC;
            }
            L_179A8D4:
            il2cpp_helper_0xB00148(comparer);
            goto L_179A8F0;
            L_179A8E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179A8F0:
            t1 = INDIRECT_CALL(MEM64(x0))(comparer, item, x24, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_179A92C;
            if ((x23 + 1) < MEM64(this + 0x28)) {
                x0 = t1;
                x23 = (x23 + 1);
                goto L_179A884;
            }
            L_179A918:
            return;
            L_179A92C:
            return Pixelfactor.IP.PriorityQueue<object, int>.RemoveAt(this, x23); // tail call
            L_179A954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179A958:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.Remove
        // RVA: 0x179B7DC Offset: 0x179B7DC
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B0785F) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = x3;
                x2 = comparer;
                x20 = this;
                x21 = comparer;
                x22 = item;
                goto L_179B81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B0785F) = 1;
            x19 = x3;
            L_179B81C:
            if (MEM32(this + 0x28) < 1) goto L_179B8C8;
            x23 = 0;
            x25 = &slot(typeof(System.Collections.IEqualityComparer));
            L_179B834:
            if (MEM64(this + 0x20) == 0) goto L_179B904;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B908;
            if (comparer == 0) goto L_179B904;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x24 = MEM64((MEM64(this + 0x20) + x23) + 0x20);
                goto L_179B884;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x24 = MEM64((MEM64(this + 0x20) + x23) + 0x20);
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_179B86C:
            if (MEM64(x10 - 0x8) == x1) goto L_179B894;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179B86C;
            }
            L_179B884:
            il2cpp_helper_0xB00148(comparer);
            goto L_179B8A0;
            L_179B894:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179B8A0:
            t1 = INDIRECT_CALL(MEM64(x0))(comparer, item, x24, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_179B8DC;
            if ((x23 + 1) < MEM64(this + 0x28)) {
                x0 = t1;
                x23 = (x23 + 1);
                goto L_179B834;
            }
            L_179B8C8:
            return;
            L_179B8DC:
            return Pixelfactor.IP.PriorityQueue<object, float>.RemoveAt(this, x23); // tail call
            L_179B904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179B908:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.Remove
        // RVA: 0x179C830 Offset: 0x179C830
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B07860) & 1) != 0) {
                x1 = item;
                x19 = x4;
                x2 = comparer;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                x23 = item;
                goto L_179C880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B07860) = 1;
            x19 = x4;
            x21 = x3;
            L_179C880:
            if (MEM32(this + 0x28) < 1) goto L_179C9A0;
            x24 = 0;
            x27 = &slot(typeof(System.Collections.IEqualityComparer));
            x28 = 0x18;
            L_179C89C:
            local_8 = item;
            local_10 = comparer;
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_179C8B8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_179C8B8:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_179C9C0;
            if (x24 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C9C4;
            local_20 = MEM64((MEM64(this + 0x20) + (x24 * x28)) + 0x20);
            local_28 = MEM64((MEM64(this + 0x20) + (x24 * x28)) + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                x25 = x0;
                goto L_179C8FC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x25 = x0;
            L_179C8FC:
            il2cpp_helper_0xB0EA88(x0);
            if (x21 == 0) goto L_179C9C0;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x27);
                x26 = x0;
                goto L_179C93C;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x26 = x0;
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_179C924:
            if (MEM64(x10 - 0x8) == x1) goto L_179C94C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179C924;
            }
            L_179C93C:
            il2cpp_helper_0xB00148(x21);
            goto L_179C958;
            L_179C94C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179C958:
            t1 = INDIRECT_CALL(MEM64(x0))(x21, x25, x26, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_179C984;
            if ((x24 + 1) < MEM64(this + 0x28)) {
                x24 = (x24 + 1);
                goto L_179C89C;
            }
            goto L_179C9A0;
            L_179C984:
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.RemoveAt(this, x24);
            L_179C9A0:
            return;
            L_179C9C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179C9C4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.Remove
        // RVA: 0x179DA68 Offset: 0x179DA68
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B07861) & 1) != 0) {
                x1 = item;
                x19 = this;
                x2 = comparer;
                x20 = x3;
                x21 = comparer;
                x22 = item;
                goto L_179DAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B07861) = 1;
            x20 = x3;
            L_179DAB0:
            if (MEM32(this + 0x28) < 1) goto L_179DBD4;
            x23 = 0;
            x26 = &slot(typeof(System.Collections.IEqualityComparer));
            x27 = 0x28;
            L_179DACC:
            local_0 = MEM64(item);
            local_8 = MEM64(item + 0x8);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                goto L_179DAEC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            L_179DAEC:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_179DBF0;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179DBF4;
            local_30 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x20);
            local_38 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x24 = x0;
                goto L_179DB30;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x24 = x0;
            L_179DB30:
            il2cpp_helper_0xB0EA88(x0);
            if (comparer == 0) goto L_179DBF0;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x25 = x0;
                goto L_179DB70;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x25 = x0;
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_179DB58:
            if (MEM64(x10 - 0x8) == x1) goto L_179DB80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179DB58;
            }
            L_179DB70:
            il2cpp_helper_0xB00148(comparer);
            goto L_179DB8C;
            L_179DB80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179DB8C:
            t1 = INDIRECT_CALL(MEM64(x0))(comparer, x24, x25, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_179DBB8;
            if ((x23 + 1) < MEM64(this + 0x28)) {
                x23 = (x23 + 1);
                goto L_179DACC;
            }
            goto L_179DBD4;
            L_179DBB8:
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.RemoveAt(this, x23);
            L_179DBD4:
            return;
            L_179DBF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179DBF4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Remove
        // RVA: 0x179ECC8 Offset: 0x179ECC8
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B07862) & 1) != 0) {
                x1 = item;
                x19 = x4;
                x2 = comparer;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                x23 = item;
                goto L_179ED18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B07862) = 1;
            x19 = x4;
            x21 = x3;
            L_179ED18:
            if (MEM32(this + 0x28) < 1) goto L_179EE38;
            x24 = 0;
            x27 = &slot(typeof(System.Collections.IEqualityComparer));
            x28 = 0x18;
            L_179ED34:
            local_8 = item;
            local_10 = comparer;
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_179ED50;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_179ED50:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_179EE58;
            if (x24 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179EE5C;
            local_20 = MEM64((MEM64(this + 0x20) + (x24 * x28)) + 0x20);
            local_28 = MEM64((MEM64(this + 0x20) + (x24 * x28)) + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                x25 = x0;
                goto L_179ED94;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x25 = x0;
            L_179ED94:
            il2cpp_helper_0xB0EA88(x0);
            if (x21 == 0) goto L_179EE58;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x27);
                x26 = x0;
                goto L_179EDD4;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x26 = x0;
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_179EDBC:
            if (MEM64(x10 - 0x8) == x1) goto L_179EDE4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_179EDBC;
            }
            L_179EDD4:
            il2cpp_helper_0xB00148(x21);
            goto L_179EDF0;
            L_179EDE4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_179EDF0:
            t1 = INDIRECT_CALL(MEM64(x0))(x21, x25, x26, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_179EE1C;
            if ((x24 + 1) < MEM64(this + 0x28)) {
                x24 = (x24 + 1);
                goto L_179ED34;
            }
            goto L_179EE38;
            L_179EE1C:
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.RemoveAt(this, x24);
            L_179EE38:
            return;
            L_179EE58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179EE5C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
        // RVA: 0x17A08BC Offset: 0x17A08BC
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            local_b58 = MEM64(x24 + 0x28);
            local_b78 = item;
            if ((*(0x3B07863) & 1) != 0) {
                x1 = item;
                x19 = this;
                x2 = comparer;
                x20 = x3;
                x21 = comparer;
                x22 = item;
                x23 = 0x3b07000;
                goto L_17A091C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B07863) = 1;
            x20 = x3;
            x23 = 0x3b07000;
            L_17A091C:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                goto L_17A0934;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            L_17A0934:
            local_b80 = x24;
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A0948;
            x23 = 8;
            goto L_17A0950;
            L_17A0948:
            il2cpp_helper_0xB0EEE8(x0);
            x23 = (x0 - 0x10);
            L_17A0950:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70);
                x24 = (sp - ((x23 + 15) & 0x1fffffff0));
                x25 = (sp - ((x23 + 15) & 0x1fffffff0));
                goto L_17A0988;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70));
            x24 = (sp - ((x23 + 15) & 0x1fffffff0));
            x25 = (sp - ((x23 + 15) & 0x1fffffff0));
            L_17A0988:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A0998;
            x8 = 8;
            goto L_17A09A0;
            L_17A0998:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_17A09A0:
            local_b88 = (sp - ((x8 + 15) & 0x1fffffff0));
            if (MEM32(this + 0x28) < 1) goto L_17A0B44;
            x26 = 0;
            L_17A09C8:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x27 = MEM64(x20 + 0x20);
                goto L_17A09E4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x27 = MEM64(x20 + 0x20);
            L_17A09E4:
            memcpy(x24, (MEM32(x0 + 0x28) < 0 ? item : (x29 - 0x78)), x23);
            if ((MEM8(MEM64(MEM64(x27 + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x27 + 0xC0) + 0x90);
                goto L_17A0A14;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x27 + 0xC0) + 0x90));
            L_17A0A14:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_17A0B78;
            if (x26 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A0B7C;
            local_b70 = x25;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xB8) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xB8)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xB8), ((MEM64(this + 0x20) + (x26 * MEM32(MEM64(MEM64(this + 0x20)) + 0x100))) + 0x20), (x29 - 0x70), x25, x5, x6, x7);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x27 = x0;
                goto L_17A0A84;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x27 = x0;
            L_17A0A84:
            il2cpp_helper_0xB0EA88(x0);
            if (comparer == 0) goto L_17A0B78;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) {
                x1 = typeof(System.Collections.IEqualityComparer);
                x28 = x0;
                goto L_17A0ACC;
            }
            x1 = typeof(System.Collections.IEqualityComparer);
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x28 = x0;
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A0AB4:
            if (MEM64(x10 - 0x8) == x1) goto L_17A0ADC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A0AB4;
            }
            L_17A0ACC:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A0AE8;
            L_17A0ADC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A0AE8:
            t2 = INDIRECT_CALL(MEM64(x0))(comparer, x27, x28, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t2 & 1) != 0) goto L_17A0B14;
            if ((x26 + 1) < MEM64(this + 0x28)) {
                x26 = (x26 + 1);
                goto L_17A09C8;
            }
            x0 = t2;
            goto L_17A0B44;
            L_17A0B14:
            local_b5c = x26;
            local_b70 = (x29 - 0x5c);
            local_b68 = (sp - ((x8 + 15) & 0x1fffffff0));
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xB0) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xB0)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xB0), this, (x29 - 0x70), (sp - ((x8 + 15) & 0x1fffffff0)), x5, x6, x7);
            x0 = t3;
            L_17A0B44:
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_17A0B80;
            return;
            L_17A0B78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A0B7C:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A0B80:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.Remove
        // RVA: 0x17A26C8 Offset: 0x17A26C8
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B07864) & 1) != 0) {
                x1 = item;
                x19 = this;
                x2 = comparer;
                x20 = x3;
                x21 = comparer;
                x22 = item;
                goto L_17A2710;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B07864) = 1;
            x20 = x3;
            L_17A2710:
            if (MEM32(this + 0x28) < 1) goto L_17A2844;
            x23 = 0;
            x26 = &slot(typeof(System.Collections.IEqualityComparer));
            x27 = 0x18;
            L_17A272C:
            local_10 = MEM32(item + 0x10);
            local_0 = MEM64(item);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                goto L_17A2754;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            L_17A2754:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_17A2860;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A2864;
            local_30 = MEM32((MEM64(this + 0x20) + (x23 * x27)) + 0x30);
            local_20 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x20);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x24 = x0;
                goto L_17A27A0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x24 = x0;
            L_17A27A0:
            il2cpp_helper_0xB0EA88(x0);
            if (comparer == 0) goto L_17A2860;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x25 = x0;
                goto L_17A27E0;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x25 = x0;
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A27C8:
            if (MEM64(x10 - 0x8) == x1) goto L_17A27F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A27C8;
            }
            L_17A27E0:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A27FC;
            L_17A27F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A27FC:
            t1 = INDIRECT_CALL(MEM64(x0))(comparer, x24, x25, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_17A2828;
            if ((x23 + 1) < MEM64(this + 0x28)) {
                x23 = (x23 + 1);
                goto L_17A272C;
            }
            goto L_17A2844;
            L_17A2828:
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.RemoveAt(this, x23);
            L_17A2844:
            return;
            L_17A2860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A2864:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Remove
        // RVA: 0x17A392C Offset: 0x17A392C
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B07865) & 1) != 0) {
                x1 = item;
                x19 = this;
                x2 = comparer;
                x20 = x3;
                x21 = comparer;
                x22 = item;
                goto L_17A3974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B07865) = 1;
            x20 = x3;
            L_17A3974:
            if (MEM32(this + 0x28) < 1) goto L_17A3A98;
            x23 = 0;
            x26 = &slot(typeof(System.Collections.IEqualityComparer));
            x27 = 0x28;
            L_17A3990:
            local_0 = MEM64(item);
            local_8 = MEM64(item + 0x8);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                goto L_17A39B0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            L_17A39B0:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_17A3AB4;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A3AB8;
            local_30 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x20);
            local_38 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x24 = x0;
                goto L_17A39F4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x24 = x0;
            L_17A39F4:
            il2cpp_helper_0xB0EA88(x0);
            if (comparer == 0) goto L_17A3AB4;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x25 = x0;
                goto L_17A3A34;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x25 = x0;
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A3A1C:
            if (MEM64(x10 - 0x8) == x1) goto L_17A3A44;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A3A1C;
            }
            L_17A3A34:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A3A50;
            L_17A3A44:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A3A50:
            t1 = INDIRECT_CALL(MEM64(x0))(comparer, x24, x25, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_17A3A7C;
            if ((x23 + 1) < MEM64(this + 0x28)) {
                x23 = (x23 + 1);
                goto L_17A3990;
            }
            goto L_17A3A98;
            L_17A3A7C:
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.RemoveAt(this, x23);
            L_17A3A98:
            return;
            L_17A3AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A3AB8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.Remove
        // RVA: 0x17A4B04 Offset: 0x17A4B04
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B07866) & 1) != 0) {
                x1 = item;
                x19 = this;
                x2 = comparer;
                x20 = x3;
                x21 = comparer;
                x22 = item;
                goto L_17A4B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B07866) = 1;
            x20 = x3;
            L_17A4B4C:
            if (MEM32(this + 0x28) < 1) goto L_17A4C84;
            x23 = 0;
            x26 = &slot(typeof(System.Collections.IEqualityComparer));
            L_17A4B64:
            local_c = MEM64(item + 0xC);
            local_0 = MEM64(item);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                goto L_17A4B8C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            L_17A4B8C:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_17A4CA0;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A4CA4;
            local_38 = MEM32((MEM64(this + 0x20) + x23) + 0x38);
            local_30 = MEM64((MEM64(this + 0x20) + x23) + 0x30);
            local_20 = MEM64((MEM64(this + 0x20) + x23) + 0x20);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x24 = x0;
                goto L_17A4BE0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x24 = x0;
            L_17A4BE0:
            il2cpp_helper_0xB0EA88(x0);
            if (comparer == 0) goto L_17A4CA0;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x25 = x0;
                goto L_17A4C20;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x25 = x0;
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A4C08:
            if (MEM64(x10 - 0x8) == x1) goto L_17A4C30;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A4C08;
            }
            L_17A4C20:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A4C3C;
            L_17A4C30:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A4C3C:
            t1 = INDIRECT_CALL(MEM64(x0))(comparer, x24, x25, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_17A4C68;
            if ((x23 + 1) < MEM64(this + 0x28)) {
                x23 = (x23 + 1);
                goto L_17A4B64;
            }
            goto L_17A4C84;
            L_17A4C68:
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.RemoveAt(this, x23);
            L_17A4C84:
            return;
            L_17A4CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A4CA4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.Remove
        // RVA: 0x17A5D70 Offset: 0x17A5D70
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B07867) & 1) != 0) {
                x1 = item;
                x19 = this;
                x2 = comparer;
                x20 = x3;
                x21 = comparer;
                x22 = item;
                goto L_17A5DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B07867) = 1;
            x20 = x3;
            L_17A5DB8:
            if (MEM32(this + 0x28) < 1) goto L_17A5EEC;
            x23 = 0;
            x26 = &slot(typeof(System.Collections.IEqualityComparer));
            x27 = 0x38;
            L_17A5DD4:
            local_10 = MEM64(item + 0x10);
            local_18 = MEM64(item + 0x18);
            local_0 = MEM64(item);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                goto L_17A5DFC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            L_17A5DFC:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_17A5F08;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A5F0C;
            local_50 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x30);
            local_58 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x38);
            local_40 = MEM64((MEM64(this + 0x20) + (x23 * x27)) + 0x20);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x24 = x0;
                goto L_17A5E48;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x24 = x0;
            L_17A5E48:
            il2cpp_helper_0xB0EA88(x0);
            if (comparer == 0) goto L_17A5F08;
            if (MEM16(MEM64(comparer) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x25 = x0;
                goto L_17A5E88;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(comparer) + 0xB0) + 8);
            x25 = x0;
            x8 = MEM64(comparer);
            x9 = MEM16(MEM64(comparer) + 0x12A);
            L_17A5E70:
            if (MEM64(x10 - 0x8) == x1) goto L_17A5E98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A5E70;
            }
            L_17A5E88:
            il2cpp_helper_0xB00148(comparer);
            goto L_17A5EA4;
            L_17A5E98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A5EA4:
            t1 = INDIRECT_CALL(MEM64(x0))(comparer, x24, x25, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_17A5ED0;
            if ((x23 + 1) < MEM64(this + 0x28)) {
                x23 = (x23 + 1);
                goto L_17A5DD4;
            }
            goto L_17A5EEC;
            L_17A5ED0:
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.RemoveAt(this, x23);
            L_17A5EEC:
            return;
            L_17A5F08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A5F0C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Remove
        // RVA: 0x17A7080 Offset: 0x17A7080
        public void Remove(TValue item, IEqualityComparer comparer)
        {
            if ((*(0x3B07868) & 1) != 0) {
                x1 = item;
                x19 = x4;
                x2 = comparer;
                x20 = this;
                x21 = x3;
                x22 = comparer;
                x23 = item;
                goto L_17A70D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEqualityComparer));
            *(0x3B07868) = 1;
            x19 = x4;
            x21 = x3;
            L_17A70D0:
            if (MEM32(this + 0x28) < 1) goto L_17A71F0;
            x24 = 0;
            x27 = &slot(typeof(System.Collections.IEqualityComparer));
            x28 = 0x18;
            L_17A70EC:
            local_8 = item;
            local_10 = comparer;
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A7108;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_17A7108:
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(this + 0x20) == 0) goto L_17A7210;
            if (x24 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A7214;
            local_20 = MEM64((MEM64(this + 0x20) + (x24 * x28)) + 0x20);
            local_28 = MEM64((MEM64(this + 0x20) + (x24 * x28)) + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                x25 = x0;
                goto L_17A714C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x25 = x0;
            L_17A714C:
            il2cpp_helper_0xB0EA88(x0);
            if (x21 == 0) goto L_17A7210;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x27);
                x26 = x0;
                goto L_17A718C;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x26 = x0;
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_17A7174:
            if (MEM64(x10 - 0x8) == x1) goto L_17A719C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_17A7174;
            }
            L_17A718C:
            il2cpp_helper_0xB00148(x21);
            goto L_17A71A8;
            L_17A719C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_17A71A8:
            t1 = INDIRECT_CALL(MEM64(x0))(x21, x25, x26, MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_17A71D4;
            if ((x24 + 1) < MEM64(this + 0x28)) {
                x24 = (x24 + 1);
                goto L_17A70EC;
            }
            goto L_17A71F0;
            L_17A71D4:
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.RemoveAt(this, x24);
            L_17A71F0:
            return;
            L_17A7210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A7214:
            il2cpp_helper_0xB0EBC8(x0);
        }

        public void Remove(TValue item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.Remove
        // RVA: 0x1799808 Offset: 0x1799808
        public void Remove(TValue item)
        {
            local_0 = MEM64(item);
            local_8 = MEM64(item + 0x8);
            il2cpp_helper_0x9286B0(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0xC0));
            local_20 = MEM64(item);
            local_28 = MEM64(item + 0x8);
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.Remove(this, (sp + 0x20), x0);
            return;
        }

        // GenericInstMethod: PriorityQueue<object, int>.Remove
        // RVA: 0x179A95C Offset: 0x179A95C
        public void Remove(TValue item)
        {
            il2cpp_helper_0x8B3EF4(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0xC0));
            Pixelfactor.IP.PriorityQueue<object, int>.Remove(this, item, x0); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, float>.Remove
        // RVA: 0x179B90C Offset: 0x179B90C
        public void Remove(TValue item)
        {
            il2cpp_helper_0x8B3EF4(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0xC0));
            Pixelfactor.IP.PriorityQueue<object, float>.Remove(this, item, x0); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.Remove
        // RVA: 0x179C9C8 Offset: 0x179C9C8
        public void Remove(TValue item)
        {
            il2cpp_helper_0x928780(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0xC0));
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.Remove(this, item, x2); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.Remove
        // RVA: 0x179DBF8 Offset: 0x179DBF8
        public void Remove(TValue item)
        {
            local_0 = MEM64(item);
            local_8 = MEM64(item + 0x8);
            il2cpp_helper_0x928850(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0xC0));
            local_20 = MEM64(item);
            local_28 = MEM64(item + 0x8);
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.Remove(this, (sp + 0x20), x0);
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Remove
        // RVA: 0x179EE60 Offset: 0x179EE60
        public void Remove(TValue item)
        {
            il2cpp_helper_0x8BE9A0(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0xC0));
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Remove(this, item, x2); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
        // RVA: 0x17A0B84 Offset: 0x17A0B84
        public void Remove(TValue item)
        {
            local_b48 = MEM64(x24 + 0x28);
            local_b60 = item;
            if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x1 = item;
                x19 = this;
                x20 = x2;
                x22 = item;
                x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x90);
                goto L_17A0BDC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x90));
            x20 = x2;
            x8 = x0;
            L_17A0BDC:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A0BEC;
            x23 = 8;
            x9 = MEM32(x8 + 0x28);
            goto L_17A0BF8;
            L_17A0BEC:
            il2cpp_helper_0xB0EEE8(x8);
            x23 = (x0 - 0x10);
            L_17A0BF8:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x21 = (sp - ((x23 + 15) & 0x1fffffff0));
                x25 = MEM64(x20 + 0x20);
                goto L_17A0C28;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x21 = (sp - ((x23 + 15) & 0x1fffffff0));
            x25 = MEM64(x20 + 0x20);
            L_17A0C28:
            memcpy(x21, (MEM32(x0 + 0x28) < 0 ? item : (x29 - 0x60)), x23);
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(x25 + 0xC0) + 0xC0) + 0x10))(MEM64(MEM64(MEM64(x25 + 0xC0) + 0xC0)), MEM64(MEM64(x25 + 0xC0) + 0xC0), 0, 0, (x29 - 0x58), x5, x6, x7);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90);
                x20 = local_b58;
                x22 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xD8);
                x23 = MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xD8));
                goto L_17A0C88;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x90));
            x20 = local_b58;
            x22 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xD8);
            x23 = MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0xD8));
            L_17A0C88:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A0C94;
            x21 = MEM64(x21);
            L_17A0C94:
            local_b58 = x21;
            local_b50 = x20;
            t2 = INDIRECT_CALL(MEM64(x22 + 0x10))(x23, x22, this, (x29 - 0x58), x20, x5, x6, x7);
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) {
                x0 = t2;
                goto L_17A0CE0;
            }
            return;
            L_17A0CE0:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.Remove
        // RVA: 0x17A2868 Offset: 0x17A2868
        public void Remove(TValue item)
        {
            local_10 = MEM32(item + 0x10);
            local_0 = MEM64(item);
            il2cpp_helper_0x8BEDB0(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0xC0));
            local_20 = MEM64(item);
            local_30 = MEM32(item + 0x10);
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Remove(this, (sp + 0x20), x0);
            return;
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Remove
        // RVA: 0x17A3ABC Offset: 0x17A3ABC
        public void Remove(TValue item)
        {
            local_0 = MEM64(item);
            local_8 = MEM64(item + 0x8);
            il2cpp_helper_0x8C07B0(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0xC0));
            local_20 = MEM64(item);
            local_28 = MEM64(item + 0x8);
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Remove(this, (sp + 0x20), x0);
            return;
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.Remove
        // RVA: 0x17A4CA8 Offset: 0x17A4CA8
        public void Remove(TValue item)
        {
            local_c = MEM64(item + 0xC);
            local_0 = MEM64(item);
            il2cpp_helper_0x8C0950(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0xC0));
            local_20 = MEM64(item);
            local_2c = MEM64(item + 0xC);
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Remove(this, (sp + 0x20), x0);
            return;
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.Remove
        // RVA: 0x17A5F10 Offset: 0x17A5F10
        public void Remove(TValue item)
        {
            local_10 = MEM64(item + 0x10);
            local_18 = MEM64(item + 0x18);
            local_0 = MEM64(item);
            il2cpp_helper_0x8C0BC0(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0xC0));
            local_30 = MEM64(item);
            local_38 = local_8;
            local_50 = local_20;
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Remove(this, (sp + 0x30), x0);
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Remove
        // RVA: 0x17A7218 Offset: 0x17A7218
        public void Remove(TValue item)
        {
            il2cpp_helper_0x928968(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0xC0));
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Remove(this, item, x2); // tail call
            return;
        }

        public PriorityQueueItem<TValue, TPriority> Peek() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.Peek
        // RVA: 0x179986C Offset: 0x179986C
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_17998A0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17998EC;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_17998F0;
            MEM64(x8 + 0x20) = MEM64(MEM64(this + 0x20) + 0x40);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            MEM64(x8 + 0x8) = MEM64(MEM64(this + 0x20) + 0x28);
            return this;
            L_17998A0:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_17998EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17998F0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.Peek
        // RVA: 0x179A9A8 Offset: 0x179A9A8
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_179A9D0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179AA1C;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_179AA20;
            return MEM64(MEM64(this + 0x20) + 0x20);
            L_179A9D0:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<object, int>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_179AA1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179AA20:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.Peek
        // RVA: 0x179B958 Offset: 0x179B958
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_179B980;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179B9CC;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_179B9D0;
            return MEM64(MEM64(this + 0x20) + 0x20);
            L_179B980:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<object, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_179B9CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179B9D0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.Peek
        // RVA: 0x179CA24 Offset: 0x179CA24
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_179CA58;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179CAA4;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_179CAA8;
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_179CA58:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_179CAA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179CAA8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.Peek
        // RVA: 0x179DC5C Offset: 0x179DC5C
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_179DC90;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179DCDC;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_179DCE0;
            MEM64(x8 + 0x20) = MEM64(MEM64(this + 0x20) + 0x40);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            MEM64(x8 + 0x8) = MEM64(MEM64(this + 0x20) + 0x28);
            return this;
            L_179DC90:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_179DCDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179DCE0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Peek
        // RVA: 0x179EEBC Offset: 0x179EEBC
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_179EEF0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_179EF3C;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_179EF40;
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_179EEF0:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_179EF3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179EF40:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Peek
        // RVA: 0x17A0CE4 Offset: 0x17A0CE4
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            local_b38 = MEM64(x24 + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x19 = x1;
                x20 = this;
                x22 = x2;
                x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70);
                goto L_17A0D34;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70));
            x19 = x1;
            x22 = x2;
            x8 = x0;
            L_17A0D34:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A0D44;
            x21 = 8;
            x9 = MEM32(x8 + 0x28);
            goto L_17A0D50;
            L_17A0D44:
            il2cpp_helper_0xB0EEE8(x8);
            x21 = (x0 - 0x10);
            L_17A0D50:
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0) + 0xA8) + 0x10))(MEM64(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0) + 0xA8)), MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0) + 0xA8), this, 0, (x29 - 0x3c), x5, x6, x7);
            if (local_b3c == 0) goto L_17A0DE8;
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A0E34;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) {
                x0 = t1;
                goto L_17A0E38;
            }
            memcpy((sp - ((x21 + 15) & 0x1fffffff0)), (MEM64(this + 0x20) + 0x20), x21);
            memcpy(x19, (sp - ((x21 + 15) & 0x1fffffff0)), x21);
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_17A0E3C;
            return x0;
            L_17A0DE8:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_17A0E34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A0E38:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A0E3C:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.Peek
        // RVA: 0x17A28DC Offset: 0x17A28DC
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A2910;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A295C;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_17A2960;
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_17A2910:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_17A295C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A2960:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Peek
        // RVA: 0x17A3B20 Offset: 0x17A3B20
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A3B54;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A3BA0;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_17A3BA4;
            MEM64(x8 + 0x20) = MEM64(MEM64(this + 0x20) + 0x40);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            MEM64(x8 + 0x8) = MEM64(MEM64(this + 0x20) + 0x28);
            return this;
            L_17A3B54:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_17A3BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A3BA4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.Peek
        // RVA: 0x17A4D1C Offset: 0x17A4D1C
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A4D48;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A4D94;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_17A4D98;
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            MEM64(x8 + 0x8) = MEM64(MEM64(this + 0x20) + 0x28);
            return this;
            L_17A4D48:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_17A4D94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A4D98:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.Peek
        // RVA: 0x17A5F84 Offset: 0x17A5F84
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A5FC0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A600C;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_17A6010;
            MEM64(x8 + 0x30) = MEM64(MEM64(this + 0x20) + 0x50);
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8 + 0x18) = MEM64(MEM64(this + 0x20) + 0x38);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_17A5FC0:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_17A600C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A6010:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Peek
        // RVA: 0x17A7274 Offset: 0x17A7274
        public PriorityQueueItem<TValue, TPriority> Peek()
        {
            if (MEM32(this + 0x28) == 0) goto L_17A72A8;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                goto L_17A72F4;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) == 0) goto L_17A72F8;
            MEM64(x8 + 0x10) = MEM64(MEM64(this + 0x20) + 0x30);
            MEM64(x8) = MEM64(MEM64(this + 0x20) + 0x20);
            return this;
            L_17A72A8:
            il2cpp_helper_0xB0E95C(typeof(System.InvalidOperationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("The queue is empty" /* string literal */);
            System.InvalidOperationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Peek()));
            il2cpp_helper_0xB0EA70(x0);
            L_17A72F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A72F8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        public void Clear() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.Clear
        // RVA: 0x17998F4 Offset: 0x17998F4
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_1799944;
            }
            x8 = 0;
            x9 = 0x20;
            L_1799910:
            if (MEM64(this + 0x20) == 0) goto L_1799950;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_1799954;
            MEM64((MEM64(this + 0x20) + x9) + 0x20) = 0;
            MEM64((MEM64(this + 0x20) + x9)) = f0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = f0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x28);
                goto L_1799910;
            }
            L_1799944:
            MEM32(this + 0x28) = 0;
            return;
            L_1799950:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_1799954:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.Clear
        // RVA: 0x179AA24 Offset: 0x179AA24
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_179AA6C;
            }
            x8 = 0;
            x9 = 0x20;
            L_179AA3C:
            if (MEM64(this + 0x20) == 0) goto L_179AA78;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179AA7C;
            MEM64((MEM64(this + 0x20) + x9)) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = 0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x10);
                goto L_179AA3C;
            }
            L_179AA6C:
            MEM32(this + 0x28) = 0;
            return;
            L_179AA78:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_179AA7C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.Clear
        // RVA: 0x179B9D4 Offset: 0x179B9D4
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_179BA1C;
            }
            x8 = 0;
            x9 = 0x20;
            L_179B9EC:
            if (MEM64(this + 0x20) == 0) goto L_179BA28;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179BA2C;
            MEM64((MEM64(this + 0x20) + x9)) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = 0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x10);
                goto L_179B9EC;
            }
            L_179BA1C:
            MEM32(this + 0x28) = 0;
            return;
            L_179BA28:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_179BA2C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.Clear
        // RVA: 0x179CAAC Offset: 0x179CAAC
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_179CAF8;
            }
            x8 = 0;
            x9 = 0x20;
            L_179CAC4:
            if (MEM64(this + 0x20) == 0) goto L_179CB04;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179CB08;
            MEM64((MEM64(this + 0x20) + x9)) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x10) = 0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x18);
                goto L_179CAC4;
            }
            L_179CAF8:
            MEM32(this + 0x28) = 0;
            return;
            L_179CB04:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_179CB08:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.Clear
        // RVA: 0x179DCE4 Offset: 0x179DCE4
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_179DD34;
            }
            x8 = 0;
            x9 = 0x20;
            L_179DD00:
            if (MEM64(this + 0x20) == 0) goto L_179DD40;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179DD44;
            MEM64((MEM64(this + 0x20) + x9) + 0x20) = 0;
            MEM64((MEM64(this + 0x20) + x9)) = f0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = f0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x28);
                goto L_179DD00;
            }
            L_179DD34:
            MEM32(this + 0x28) = 0;
            return;
            L_179DD40:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_179DD44:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Clear
        // RVA: 0x179EF44 Offset: 0x179EF44
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_179EF90;
            }
            x8 = 0;
            x9 = 0x20;
            L_179EF5C:
            if (MEM64(this + 0x20) == 0) goto L_179EF9C;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179EFA0;
            MEM64((MEM64(this + 0x20) + x9)) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x10) = 0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x18);
                goto L_179EF5C;
            }
            L_179EF90:
            MEM32(this + 0x28) = 0;
            return;
            L_179EF9C:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_179EFA0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
        // RVA: 0x17A0E40 Offset: 0x17A0E40
        public void Clear()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = this;
                x19 = this;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x70);
                goto L_17A0E6C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x70));
            x8 = x0;
            L_17A0E6C:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A0E7C;
            x20 = 8;
            goto L_17A0E88;
            L_17A0E7C:
            il2cpp_helper_0xB0EEE8(x8);
            x20 = (x0 - 0x10);
            L_17A0E88:
            if (MEM32(this + 0x28) < 1) goto L_17A0EDC;
            x21 = 0;
            L_17A0E98:
            if (MEM64(this + 0x20) == 0) goto L_17A0EEC;
            if (x21 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A0EF0;
            memset(((MEM64(this + 0x20) + (x21 * MEM32(MEM64(MEM64(this + 0x20)) + 0x100))) + 0x20), 0, x20);
            if ((x21 + 1) < MEM64(this + 0x28)) {
                x21 = (x21 + 1);
                goto L_17A0E98;
            }
            L_17A0EDC:
            MEM32(this + 0x28) = 0;
            return;
            L_17A0EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A0EF0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.Clear
        // RVA: 0x17A2964 Offset: 0x17A2964
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_17A29B0;
            }
            x8 = 0;
            x9 = 0x20;
            L_17A297C:
            if (MEM64(this + 0x20) == 0) goto L_17A29BC;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A29C0;
            MEM64((MEM64(this + 0x20) + x9)) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x10) = 0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x18);
                goto L_17A297C;
            }
            L_17A29B0:
            MEM32(this + 0x28) = 0;
            return;
            L_17A29BC:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A29C0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Clear
        // RVA: 0x17A3BA8 Offset: 0x17A3BA8
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_17A3BF8;
            }
            x8 = 0;
            x9 = 0x20;
            L_17A3BC4:
            if (MEM64(this + 0x20) == 0) goto L_17A3C04;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A3C08;
            MEM64((MEM64(this + 0x20) + x9) + 0x20) = 0;
            MEM64((MEM64(this + 0x20) + x9)) = f0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = f0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x28);
                goto L_17A3BC4;
            }
            L_17A3BF8:
            MEM32(this + 0x28) = 0;
            return;
            L_17A3C04:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A3C08:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.Clear
        // RVA: 0x17A4D9C Offset: 0x17A4D9C
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_17A4DE8;
            }
            x8 = 0;
            x9 = 0x20;
            L_17A4DB8:
            if (MEM64(this + 0x20) == 0) goto L_17A4DF4;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A4DF8;
            MEM64((MEM64(this + 0x20) + x9)) = f0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = f0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x20);
                goto L_17A4DB8;
            }
            L_17A4DE8:
            MEM32(this + 0x28) = 0;
            return;
            L_17A4DF4:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A4DF8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.Clear
        // RVA: 0x17A6014 Offset: 0x17A6014
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_17A6068;
            }
            x8 = 0;
            x9 = 0x20;
            L_17A6030:
            if (MEM64(this + 0x20) == 0) goto L_17A6074;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6078;
            MEM64((MEM64(this + 0x20) + x9) + 0x30) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x10) = f0;
            MEM64((MEM64(this + 0x20) + x9) + 0x18) = f0;
            MEM64((MEM64(this + 0x20) + x9)) = f0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x38);
                goto L_17A6030;
            }
            L_17A6068:
            MEM32(this + 0x28) = 0;
            return;
            L_17A6074:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A6078:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Clear
        // RVA: 0x17A72FC Offset: 0x17A72FC
        public void Clear()
        {
            if (MEM32(this + 0x28) < 1) {
                x0 = this;
                goto L_17A7348;
            }
            x8 = 0;
            x9 = 0x20;
            L_17A7314:
            if (MEM64(this + 0x20) == 0) goto L_17A7354;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A7358;
            MEM64((MEM64(this + 0x20) + x9)) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x8) = 0;
            MEM64((MEM64(this + 0x20) + x9) + 0x10) = 0;
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x8 = (x8 + 1);
                x9 = (x9 + 0x18);
                goto L_17A7314;
            }
            L_17A7348:
            MEM32(this + 0x28) = 0;
            return;
            L_17A7354:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_17A7358:
            il2cpp_helper_0xB0EBC8(x0);
        }

        public void TrimExcess() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.TrimExcess
        // RVA: 0x1799958 Offset: 0x1799958
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_1799990;
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_1799990:
            return;
        }

        // GenericInstMethod: PriorityQueue<object, int>.TrimExcess
        // RVA: 0x179AA80 Offset: 0x179AA80
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_179AAB8;
            Pixelfactor.IP.PriorityQueue<object, int>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_179AAB8:
            return;
        }

        // GenericInstMethod: PriorityQueue<object, float>.TrimExcess
        // RVA: 0x179BA30 Offset: 0x179BA30
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_179BA68;
            Pixelfactor.IP.PriorityQueue<object, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_179BA68:
            return;
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.TrimExcess
        // RVA: 0x179CB0C Offset: 0x179CB0C
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_179CB44;
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_179CB44:
            return;
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.TrimExcess
        // RVA: 0x179DD48 Offset: 0x179DD48
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_179DD80;
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_179DD80:
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.TrimExcess
        // RVA: 0x179EFA4 Offset: 0x179EFA4
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_179EFDC;
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_179EFDC:
            return;
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TrimExcess
        // RVA: 0x17A0EF4 Offset: 0x17A0EF4
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_17A0F50;
            local_1c = MEM32(this + 0x28);
            local_8 = (sp + 0x1c);
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x60) + 0x10))(MEM64(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x60)), MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x60), this, (sp + 8), (sp + 0x1c), x5, x6, x7);
            L_17A0F50:
            return;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.TrimExcess
        // RVA: 0x17A29C4 Offset: 0x17A29C4
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_17A29FC;
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_17A29FC:
            return;
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.TrimExcess
        // RVA: 0x17A3C0C Offset: 0x17A3C0C
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_17A3C44;
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_17A3C44:
            return;
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.TrimExcess
        // RVA: 0x17A4DFC Offset: 0x17A4DFC
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_17A4E34;
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_17A4E34:
            return;
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.TrimExcess
        // RVA: 0x17A607C Offset: 0x17A607C
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_17A60B4;
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_17A60B4:
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.TrimExcess
        // RVA: 0x17A735C Offset: 0x17A735C
        public void TrimExcess()
        {
            if (((float)(MEM32(this + 0x10)) * *(0x2ADE7A0)) <= (float)(MEM32(this + 0x28))) goto L_17A7394;
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.SetCapacity(this, MEM32(this + 0x28)); // tail call
            return;
            L_17A7394:
            return;
        }

        public bool Contains(TValue o) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.Contains
        // RVA: 0x1799994 Offset: 0x1799994
        public bool Contains(TValue o)
        {
            local_90 = 0;
            local_70 = f0;
            local_78 = f0;
            local_50 = f0;
            local_58 = f0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_1799AB8;
            }
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_1799A8C;
            x19 = x2;
            x20 = o;
            x22 = MEM64(this + 0x20);
            x23 = 0;
            x24 = (MEM64(this + 0x20) + 0x20);
            x25 = (sp + 0x10);
            x26 = -1;
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_17999F0:
            if (x23 >= x8) goto L_1799AB4;
            local_90 = MEM64(x24 + 0x20);
            local_70 = MEM64(x24);
            local_78 = MEM64(x24 + 0x8);
            local_50 = MEM64(x24);
            local_58 = MEM64(x24 + 0x8);
            local_30 = MEM64(o);
            local_38 = MEM64(o + 0x8);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_1799A2C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_1799A2C:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x21 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_1799A58;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x21 = x0;
            x8 = x0;
            L_1799A58:
            local_0 = x8;
            local_8 = x26;
            MEM64(x25) = MEM64(x24);
            MEM64(x25 + 0x8) = MEM64(x24 + 0x8);
            t1 = System.ValueType.Equals(sp, x21);
            if ((t1 & 1) != 0) goto L_1799A94;
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x0 = t1;
                x23 = (x23 + 1);
                x24 = (x24 + 0x28);
                x8 = MEM32(x22 + 0x18);
                goto L_17999F0;
            }
            L_1799A8C:
            x0 = 0;
            goto L_1799A98;
            L_1799A94:
            x0 = 1;
            L_1799A98:
            return x0;
            L_1799AB4:
            il2cpp_helper_0xB0EBC8(x0);
            L_1799AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.Contains
        // RVA: 0x179AABC Offset: 0x179AABC
        public bool Contains(TValue o)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_179AB34;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) < 1) goto L_179AB18;
            x19 = o;
            x20 = MEM64(this + 0x20);
            x21 = 0;
            x8 = MEM32(MEM64(this + 0x20) + 0x18);
            L_179AAE0:
            if (x21 >= x8) goto L_179AB30;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x0 = MEM64((x20 + x21) + 0x20);
                goto L_179AB34;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64((x20 + x21) + 0x20)) + 0x138))(MEM64((x20 + x21) + 0x20), o, MEM64(MEM64(MEM64((x20 + x21) + 0x20)) + 0x140), x3, x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_179AB20;
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x0 = t1;
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_179AAE0;
            }
            L_179AB18:
            x0 = 0;
            goto L_179AB24;
            L_179AB20:
            x0 = 1;
            L_179AB24:
            return x0;
            L_179AB30:
            il2cpp_helper_0xB0EBC8(x0);
            L_179AB34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.Contains
        // RVA: 0x179BA6C Offset: 0x179BA6C
        public bool Contains(TValue o)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_179BAE4;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) < 1) goto L_179BAC8;
            x19 = o;
            x20 = MEM64(this + 0x20);
            x21 = 0;
            x8 = MEM32(MEM64(this + 0x20) + 0x18);
            L_179BA90:
            if (x21 >= x8) goto L_179BAE0;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x0 = MEM64((x20 + x21) + 0x20);
                goto L_179BAE4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64((x20 + x21) + 0x20)) + 0x138))(MEM64((x20 + x21) + 0x20), o, MEM64(MEM64(MEM64((x20 + x21) + 0x20)) + 0x140), x3, x4, x5, x6, x7);
            if ((t1 & 1) != 0) goto L_179BAD0;
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x0 = t1;
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_179BA90;
            }
            L_179BAC8:
            x0 = 0;
            goto L_179BAD4;
            L_179BAD0:
            x0 = 1;
            L_179BAD4:
            return x0;
            L_179BAE0:
            il2cpp_helper_0xB0EBC8(x0);
            L_179BAE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.Contains
        // RVA: 0x179CB48 Offset: 0x179CB48
        public bool Contains(TValue o)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_179CC48;
            }
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_179CC18;
            x19 = x3;
            x20 = x2;
            x21 = o;
            x23 = MEM64(this + 0x20);
            x24 = 0;
            x25 = (MEM64(this + 0x20) + 0x28);
            x26 = -1;
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_179CB94:
            if (x24 >= x8) goto L_179CC44;
            local_20 = o;
            local_28 = x20;
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                x27 = MEM64(x25 - 0x8);
                x28 = MEM64(x25);
                goto L_179CBBC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x27 = MEM64(x25 - 0x8);
            x28 = MEM64(x25);
            L_179CBBC:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x22 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_179CBE8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x22 = x0;
            x8 = x0;
            L_179CBE8:
            local_0 = x8;
            local_8 = x26;
            local_10 = x27;
            local_18 = x28;
            t1 = System.ValueType.Equals(sp, x22);
            if ((t1 & 1) != 0) goto L_179CC20;
            if ((x24 + 1) < MEM32(x23 + 0x18)) {
                x0 = t1;
                x24 = (x24 + 1);
                x25 = (x25 + 0x18);
                x8 = MEM32(x23 + 0x18);
                goto L_179CB94;
            }
            L_179CC18:
            x0 = 0;
            goto L_179CC24;
            L_179CC20:
            x0 = 1;
            L_179CC24:
            return x0;
            L_179CC44:
            il2cpp_helper_0xB0EBC8(x0);
            L_179CC48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.Contains
        // RVA: 0x179DD84 Offset: 0x179DD84
        public bool Contains(TValue o)
        {
            local_90 = 0;
            local_70 = f0;
            local_78 = f0;
            local_50 = f0;
            local_58 = f0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_179DEA8;
            }
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_179DE7C;
            x19 = x2;
            x20 = o;
            x22 = MEM64(this + 0x20);
            x23 = 0;
            x24 = (MEM64(this + 0x20) + 0x20);
            x25 = (sp + 0x10);
            x26 = -1;
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_179DDE0:
            if (x23 >= x8) goto L_179DEA4;
            local_90 = MEM64(x24 + 0x20);
            local_70 = MEM64(x24);
            local_78 = MEM64(x24 + 0x8);
            local_50 = MEM64(x24);
            local_58 = MEM64(x24 + 0x8);
            local_30 = MEM64(o);
            local_38 = MEM64(o + 0x8);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_179DE1C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_179DE1C:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x21 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_179DE48;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x21 = x0;
            x8 = x0;
            L_179DE48:
            local_0 = x8;
            local_8 = x26;
            MEM64(x25) = MEM64(x24);
            MEM64(x25 + 0x8) = MEM64(x24 + 0x8);
            t1 = System.ValueType.Equals(sp, x21);
            if ((t1 & 1) != 0) goto L_179DE84;
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x0 = t1;
                x23 = (x23 + 1);
                x24 = (x24 + 0x28);
                x8 = MEM32(x22 + 0x18);
                goto L_179DDE0;
            }
            L_179DE7C:
            x0 = 0;
            goto L_179DE88;
            L_179DE84:
            x0 = 1;
            L_179DE88:
            return x0;
            L_179DEA4:
            il2cpp_helper_0xB0EBC8(x0);
            L_179DEA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Contains
        // RVA: 0x179EFE0 Offset: 0x179EFE0
        public bool Contains(TValue o)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_179F0E0;
            }
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_179F0B0;
            x19 = x3;
            x20 = x2;
            x21 = o;
            x23 = MEM64(this + 0x20);
            x24 = 0;
            x25 = (MEM64(this + 0x20) + 0x28);
            x26 = -1;
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_179F02C:
            if (x24 >= x8) goto L_179F0DC;
            local_20 = o;
            local_28 = x20;
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                x27 = MEM64(x25 - 0x8);
                x28 = MEM64(x25);
                goto L_179F054;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x27 = MEM64(x25 - 0x8);
            x28 = MEM64(x25);
            L_179F054:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x22 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_179F080;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x22 = x0;
            x8 = x0;
            L_179F080:
            local_0 = x8;
            local_8 = x26;
            local_10 = x27;
            local_18 = x28;
            t1 = System.ValueType.Equals(sp, x22);
            if ((t1 & 1) != 0) goto L_179F0B8;
            if ((x24 + 1) < MEM32(x23 + 0x18)) {
                x0 = t1;
                x24 = (x24 + 1);
                x25 = (x25 + 0x18);
                x8 = MEM32(x23 + 0x18);
                goto L_179F02C;
            }
            L_179F0B0:
            x0 = 0;
            goto L_179F0BC;
            L_179F0B8:
            x0 = 1;
            L_179F0BC:
            return x0;
            L_179F0DC:
            il2cpp_helper_0xB0EBC8(x0);
            L_179F0E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Contains
        // RVA: 0x17A0F5C Offset: 0x17A0F5C
        public bool Contains(TValue o)
        {
            local_b58 = MEM64(x21 + 0x28);
            local_b70 = o;
            local_b80 = o;
            if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x1 = o;
                x19 = x2;
                x23 = this;
                x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70);
                goto L_17A0FB8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x70));
            x19 = x2;
            x8 = x0;
            L_17A0FB8:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A0FC8;
            x8 = 8;
            goto L_17A0FD4;
            L_17A0FC8:
            il2cpp_helper_0xB0EEE8(x8);
            x8 = (x0 - 0x10);
            L_17A0FD4:
            local_b78 = x8;
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A0FF0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_17A0FF0:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A1000;
            x22 = 8;
            goto L_17A1008;
            L_17A1000:
            il2cpp_helper_0xB0EEE8(x0);
            x22 = (x0 - 0x10);
            L_17A1008:
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A1020;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_17A1020:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A1030;
            x8 = 0x18;
            goto L_17A1038;
            L_17A1030:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = x0;
            L_17A1038:
            local_b88 = (sp - ((x8 + 15) & 0x1fffffff0));
            memset((sp - ((x8 + 15) & 0x1fffffff0)), 0, x8);
            memset((sp - ((x22 + 15) & 0x1fffffff0)), 0, x22);
            if (MEM64(this + 0x20) == 0) goto L_17A1254;
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_17A1210;
            local_b90 = x21;
            x21 = 0;
            x23 = MEM64(this + 0x20);
            x24 = (sp - ((x22 + 15) & 0x1fffffff0));
            x25 = (sp - ((x22 + 15) & 0x1fffffff0));
            x26 = (sp - ((x8 + 15) & 0x1fffffff0));
            x27 = (sp - ((x8 + 15) & 0x1fffffff0));
            x28 = (sp - ((x22 + 15) & 0x1fffffff0));
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_17A10DC:
            if (x21 >= x8) goto L_17A1250;
            memcpy(x26, ((x23 + (x21 * MEM32(MEM64(x23) + 0x100))) + 0x20), x8);
            memcpy(x27, x26, x8);
            local_b68 = x24;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0xB8) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0xB8)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0xB8), x27, (x29 - 0x68), x24, x5, x6, x7);
            memcpy(x28, x24, x22);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                x20 = MEM64(x19 + 0x20);
                goto L_17A1168;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x20 = MEM64(x19 + 0x20);
            L_17A1168:
            memcpy(x25, (MEM32(x0 + 0x28) < 0 ? o : (x29 - 0x70)), x22);
            if ((MEM8(MEM64(MEM64(x20 + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x20 + 0xC0) + 0x90);
                goto L_17A119C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0xC0) + 0x90));
            L_17A119C:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x20 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                x9 = MEM64(MEM64(x19 + 0x20) + 0xC0);
                goto L_17A11D0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x20 = x0;
            x8 = x0;
            x9 = MEM64(MEM64(x19 + 0x20) + 0xC0);
            L_17A11D0:
            local_b68 = x20;
            il2cpp_helper_0xB0F3D4(x8);
            if (local_b5c != 0) goto L_17A1218;
            if ((x21 + 1) < MEM32(x23 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x23 + 0x18);
                goto L_17A10DC;
            }
            x0 = 0;
            goto L_17A121C;
            L_17A1210:
            x0 = 0;
            goto L_17A1220;
            L_17A1218:
            x0 = 1;
            L_17A121C:
            L_17A1220:
            if (MEM64(x21 + 0x28) != MEM64(x21 + 0x28)) goto L_17A1258;
            return x0;
            L_17A1250:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A1254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A1258:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.Contains
        // RVA: 0x17A2A00 Offset: 0x17A2A00
        public bool Contains(TValue o)
        {
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_50 = 0;
            local_58 = 0;
            local_60 = 0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_17A2B38;
            }
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_17A2B0C;
            x19 = x2;
            x20 = o;
            x22 = MEM64(this + 0x20);
            x23 = 0;
            x24 = (MEM64(this + 0x20) + 0x20);
            x25 = ((sp + 8) + 0x10);
            x26 = -1;
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_17A2A5C:
            if (x23 >= x8) goto L_17A2B34;
            local_80 = MEM64(x24 + 0x10);
            local_70 = MEM64(x24);
            local_50 = MEM64(x24);
            local_60 = MEM64(x24 + 0x10);
            local_40 = MEM32(o + 0x10);
            local_30 = MEM64(o);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A2AA4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_17A2AA4:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x21 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A2AD0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x21 = x0;
            x8 = x0;
            L_17A2AD0:
            local_8 = x8;
            local_10 = x26;
            MEM32(x25 + 0x10) = MEM64(x24 + 0x10);
            MEM64(x25) = MEM64(x24);
            t1 = System.ValueType.Equals((sp + 8), x21);
            if ((t1 & 1) != 0) goto L_17A2B14;
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x0 = t1;
                x23 = (x23 + 1);
                x24 = (x24 + 0x18);
                x8 = MEM32(x22 + 0x18);
                goto L_17A2A5C;
            }
            L_17A2B0C:
            x0 = 0;
            goto L_17A2B18;
            L_17A2B14:
            x0 = 1;
            L_17A2B18:
            return x0;
            L_17A2B34:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A2B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Contains
        // RVA: 0x17A3C48 Offset: 0x17A3C48
        public bool Contains(TValue o)
        {
            local_90 = 0;
            local_70 = f0;
            local_78 = f0;
            local_50 = f0;
            local_58 = f0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_17A3D6C;
            }
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_17A3D40;
            x19 = x2;
            x20 = o;
            x22 = MEM64(this + 0x20);
            x23 = 0;
            x24 = (MEM64(this + 0x20) + 0x20);
            x25 = (sp + 0x10);
            x26 = -1;
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_17A3CA4:
            if (x23 >= x8) goto L_17A3D68;
            local_90 = MEM64(x24 + 0x20);
            local_70 = MEM64(x24);
            local_78 = MEM64(x24 + 0x8);
            local_50 = MEM64(x24);
            local_58 = MEM64(x24 + 0x8);
            local_30 = MEM64(o);
            local_38 = MEM64(o + 0x8);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A3CE0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_17A3CE0:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x21 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A3D0C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x21 = x0;
            x8 = x0;
            L_17A3D0C:
            local_0 = x8;
            local_8 = x26;
            MEM64(x25) = MEM64(x24);
            MEM64(x25 + 0x8) = MEM64(x24 + 0x8);
            t1 = System.ValueType.Equals(sp, x21);
            if ((t1 & 1) != 0) goto L_17A3D48;
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x0 = t1;
                x23 = (x23 + 1);
                x24 = (x24 + 0x28);
                x8 = MEM32(x22 + 0x18);
                goto L_17A3CA4;
            }
            L_17A3D40:
            x0 = 0;
            goto L_17A3D4C;
            L_17A3D48:
            x0 = 1;
            L_17A3D4C:
            return x0;
            L_17A3D68:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A3D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.Contains
        // RVA: 0x17A4E38 Offset: 0x17A4E38
        public bool Contains(TValue o)
        {
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_70 = f0;
            local_78 = f0;
            local_68 = 0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_17A4F70;
            }
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_17A4F44;
            x19 = x2;
            x20 = o;
            x22 = MEM64(this + 0x20);
            x23 = 0;
            x24 = (MEM64(this + 0x20) + 0x20);
            x25 = (sp + 0x10);
            x26 = -1;
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_17A4E98:
            if (x23 >= x8) goto L_17A4F6C;
            local_70 = MEM64(x24);
            local_78 = MEM64(x24 + 0x8);
            local_5c = local_7c;
            local_50 = MEM64(x24);
            local_3c = MEM64(o + 0xC);
            local_30 = MEM64(o);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A4EDC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_17A4EDC:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x21 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A4F08;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x21 = x0;
            x8 = x0;
            L_17A4F08:
            local_0 = x8;
            local_8 = x26;
            MEM64(x25 + 0xC) = local_7c;
            MEM64(x25) = MEM64(x24);
            t1 = System.ValueType.Equals(sp, x21);
            if ((t1 & 1) != 0) goto L_17A4F4C;
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x0 = t1;
                x23 = (x23 + 1);
                x24 = (x24 + 0x20);
                x8 = MEM32(x22 + 0x18);
                goto L_17A4E98;
            }
            L_17A4F44:
            x0 = 0;
            goto L_17A4F50;
            L_17A4F4C:
            x0 = 1;
            L_17A4F50:
            return x0;
            L_17A4F6C:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A4F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.Contains
        // RVA: 0x17A60B8 Offset: 0x17A60B8
        public bool Contains(TValue o)
        {
            local_d0 = 0;
            local_b0 = f0;
            local_b8 = f0;
            local_90 = f0;
            local_98 = f0;
            local_70 = f0;
            local_78 = f0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_17A61F8;
            }
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_17A61CC;
            x19 = x2;
            x20 = o;
            x22 = MEM64(this + 0x20);
            x23 = 0;
            x24 = (MEM64(this + 0x20) + 0x20);
            x25 = (sp + 0x10);
            x26 = -1;
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_17A6118:
            if (x23 >= x8) goto L_17A61F4;
            local_d0 = MEM64(x24 + 0x30);
            local_b0 = MEM64(x24 + 0x10);
            local_b8 = MEM64(x24 + 0x18);
            local_90 = MEM64(x24 + 0x18);
            local_98 = MEM64(x24);
            local_70 = MEM64(x24);
            local_78 = MEM64(x24 + 0x10);
            local_50 = MEM64(o + 0x10);
            local_58 = MEM64(o + 0x18);
            local_40 = MEM64(o);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A6164;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            L_17A6164:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x21 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A6190;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x21 = x0;
            x8 = x0;
            L_17A6190:
            local_0 = x8;
            local_8 = x26;
            MEM64(x25 + 0x10) = MEM64(x24 + 0x10);
            MEM64(x25 + 0x18) = MEM64(x24 + 0x18);
            MEM64(x25) = MEM64(x24);
            t1 = System.ValueType.Equals(sp, x21);
            if ((t1 & 1) != 0) goto L_17A61D4;
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x0 = t1;
                x23 = (x23 + 1);
                x24 = (x24 + 0x38);
                x8 = MEM32(x22 + 0x18);
                goto L_17A6118;
            }
            L_17A61CC:
            x0 = 0;
            goto L_17A61D8;
            L_17A61D4:
            x0 = 1;
            L_17A61D8:
            return x0;
            L_17A61F4:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A61F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Contains
        // RVA: 0x17A7398 Offset: 0x17A7398
        public bool Contains(TValue o)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = o;
                goto L_17A7498;
            }
            if (MEM64(MEM64(this + 0x20) + 0x18) < 1) goto L_17A7468;
            x19 = x3;
            x20 = x2;
            x21 = o;
            x23 = MEM64(this + 0x20);
            x24 = 0;
            x25 = (MEM64(this + 0x20) + 0x28);
            x26 = -1;
            x8 = (MEM64(MEM64(this + 0x20) + 0x18) & 0xffffffff);
            L_17A73E4:
            if (x24 >= x8) goto L_17A7494;
            local_20 = o;
            local_28 = x20;
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                x27 = MEM64(x25 - 0x8);
                x28 = MEM64(x25);
                goto L_17A740C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x27 = MEM64(x25 - 0x8);
            x28 = MEM64(x25);
            L_17A740C:
            il2cpp_helper_0xB0EA88(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90) + 0x132) & 1) != 0) {
                x22 = x0;
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90);
                goto L_17A7438;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x90));
            x22 = x0;
            x8 = x0;
            L_17A7438:
            local_0 = x8;
            local_8 = x26;
            local_10 = x27;
            local_18 = x28;
            t1 = System.ValueType.Equals(sp, x22);
            if ((t1 & 1) != 0) goto L_17A7470;
            if ((x24 + 1) < MEM32(x23 + 0x18)) {
                x0 = t1;
                x24 = (x24 + 1);
                x25 = (x25 + 0x18);
                x8 = MEM32(x23 + 0x18);
                goto L_17A73E4;
            }
            L_17A7468:
            x0 = 0;
            goto L_17A7474;
            L_17A7470:
            x0 = 1;
            L_17A7474:
            return x0;
            L_17A7494:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A7498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.CopyTo
        // RVA: 0x1799ABC Offset: 0x1799ABC
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_1799BD0;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_1799C08;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_1799C54;
            if (MEM32(this + 0x28) == 0) goto L_1799BAC;
            if (t1 <= 2) goto L_1799C78;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_1799C9C;
            if (MEM32(this + 0x28) < 1) goto L_1799BAC;
            x0 = t1;
            x19 = array;
            x20 = this;
            x21 = arrayIndex;
            x22 = 0;
            x23 = 0x20;
            x24 = 0x28;
            x25 = (arrayIndex << 32);
            x26 = 0x100000000;
            L_1799B38:
            if (MEM64(this + 0x20) == 0) goto L_1799BCC;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_1799BC8;
            local_20 = MEM64((MEM64(this + 0x20) + x23) + 0x20);
            local_0 = MEM64((MEM64(this + 0x20) + x23));
            local_8 = MEM64((MEM64(this + 0x20) + x23) + 0x8);
            if ((arrayIndex + x22) >= MEM32(array + 0x18)) goto L_1799BC8;
            MEM64((array + ((x25 >>s 32) * x24)) + 0x40) = MEM64((MEM64(this + 0x20) + x23) + 0x20);
            MEM64((array + ((x25 >>s 32) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + x23));
            MEM64((array + ((x25 >>s 32) * x24)) + 0x28) = MEM64((MEM64(this + 0x20) + x23) + 0x8);
            IL2CPP_WRITE_BARRIER(((array + ((x25 >>s 32) * x24)) + 0x20), 0);
            if ((x22 + 1) < MEM64(this + 0x28)) {
                x22 = (x22 + 1);
                x23 = (x23 + 0x28);
                x25 = (x25 + x26);
                goto L_1799B38;
            }
            L_1799BAC:
            return;
            L_1799BC8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1799BCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1799BD0:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_1799CD0;
            L_1799C08:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_1799CD0;
            L_1799C54:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_1799CBC;
            L_1799C78:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_1799CBC;
            L_1799C9C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_1799CBC:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_1799CD0:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<object, int>.CopyTo
        // RVA: 0x179AB38 Offset: 0x179AB38
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_179AC14;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_179AC4C;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_179AC98;
            if (MEM32(this + 0x28) == 0) goto L_179ABF8;
            if (t1 <= 2) goto L_179ACBC;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_179ACE0;
            if (MEM32(this + 0x28) < 1) goto L_179ABF8;
            x0 = t1;
            x19 = array;
            x20 = this;
            x21 = arrayIndex;
            x22 = 0;
            x23 = (arrayIndex << 32);
            x24 = 0x100000000;
            L_179ABA4:
            if (MEM64(this + 0x20) == 0) goto L_179AC10;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179AC0C;
            if ((arrayIndex + x22) >= MEM32(array + 0x18)) goto L_179AC0C;
            MEM64((array + (x23 >>s 32)) + 0x20) = MEM64((MEM64(this + 0x20) + x22) + 0x20);
            IL2CPP_WRITE_BARRIER(((array + (x23 >>s 32)) + 0x20), 0);
            if ((x22 + 1) < MEM64(this + 0x28)) {
                x22 = (x22 + 1);
                x23 = (x23 + x24);
                goto L_179ABA4;
            }
            L_179ABF8:
            return;
            L_179AC0C:
            il2cpp_helper_0xB0EBC8(x0);
            L_179AC10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179AC14:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_179AD14;
            L_179AC4C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_179AD14;
            L_179AC98:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_179AD00;
            L_179ACBC:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_179AD00;
            L_179ACE0:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_179AD00:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_179AD14:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<object, int>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<object, float>.CopyTo
        // RVA: 0x179BAE8 Offset: 0x179BAE8
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_179BBC4;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_179BBFC;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_179BC48;
            if (MEM32(this + 0x28) == 0) goto L_179BBA8;
            if (t1 <= 2) goto L_179BC6C;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_179BC90;
            if (MEM32(this + 0x28) < 1) goto L_179BBA8;
            x0 = t1;
            x19 = array;
            x20 = this;
            x21 = arrayIndex;
            x22 = 0;
            x23 = (arrayIndex << 32);
            x24 = 0x100000000;
            L_179BB54:
            if (MEM64(this + 0x20) == 0) goto L_179BBC0;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179BBBC;
            if ((arrayIndex + x22) >= MEM32(array + 0x18)) goto L_179BBBC;
            MEM64((array + (x23 >>s 32)) + 0x20) = MEM64((MEM64(this + 0x20) + x22) + 0x20);
            IL2CPP_WRITE_BARRIER(((array + (x23 >>s 32)) + 0x20), 0);
            if ((x22 + 1) < MEM64(this + 0x28)) {
                x22 = (x22 + 1);
                x23 = (x23 + x24);
                goto L_179BB54;
            }
            L_179BBA8:
            return;
            L_179BBBC:
            il2cpp_helper_0xB0EBC8(x0);
            L_179BBC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179BBC4:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_179BCC4;
            L_179BBFC:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_179BCC4;
            L_179BC48:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_179BCB0;
            L_179BC6C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_179BCB0;
            L_179BC90:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_179BCB0:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_179BCC4:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<object, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.CopyTo
        // RVA: 0x179CC4C Offset: 0x179CC4C
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_179CD60;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_179CD98;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_179CDE4;
            if (MEM32(this + 0x28) == 0) goto L_179CD3C;
            if (t1 <= 2) goto L_179CE08;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_179CE2C;
            if (MEM32(this + 0x28) < 1) goto L_179CD3C;
            x0 = t1;
            x19 = array;
            x20 = this;
            x21 = arrayIndex;
            x22 = 0;
            x23 = 0x20;
            x24 = 0x18;
            x25 = (arrayIndex << 32);
            x26 = 0x100000000;
            L_179CCC8:
            if (MEM64(this + 0x20) == 0) goto L_179CD5C;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179CD58;
            local_10 = MEM64((MEM64(this + 0x20) + x23) + 0x10);
            local_0 = MEM64((MEM64(this + 0x20) + x23));
            if ((arrayIndex + x22) >= MEM32(array + 0x18)) goto L_179CD58;
            MEM64((array + ((x25 >>s 32) * x24)) + 0x30) = MEM64((MEM64(this + 0x20) + x23) + 0x10);
            MEM64((array + ((x25 >>s 32) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + x23));
            IL2CPP_WRITE_BARRIER(((array + ((x25 >>s 32) * x24)) + 0x20), 0);
            if ((x22 + 1) < MEM64(this + 0x28)) {
                x22 = (x22 + 1);
                x23 = (x23 + 0x18);
                x25 = (x25 + x26);
                goto L_179CCC8;
            }
            L_179CD3C:
            return;
            L_179CD58:
            il2cpp_helper_0xB0EBC8(x0);
            L_179CD5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179CD60:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_179CE60;
            L_179CD98:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_179CE60;
            L_179CDE4:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_179CE4C;
            L_179CE08:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_179CE4C;
            L_179CE2C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_179CE4C:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_179CE60:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.CopyTo
        // RVA: 0x179DEAC Offset: 0x179DEAC
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_179DFC0;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_179DFF8;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_179E044;
            if (MEM32(this + 0x28) == 0) goto L_179DF9C;
            if (t1 <= 2) goto L_179E068;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_179E08C;
            if (MEM32(this + 0x28) < 1) goto L_179DF9C;
            x0 = t1;
            x19 = array;
            x20 = this;
            x21 = arrayIndex;
            x22 = 0;
            x23 = 0x20;
            x24 = 0x28;
            x25 = (arrayIndex << 32);
            x26 = 0x100000000;
            L_179DF28:
            if (MEM64(this + 0x20) == 0) goto L_179DFBC;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179DFB8;
            local_20 = MEM64((MEM64(this + 0x20) + x23) + 0x20);
            local_0 = MEM64((MEM64(this + 0x20) + x23));
            local_8 = MEM64((MEM64(this + 0x20) + x23) + 0x8);
            if ((arrayIndex + x22) >= MEM32(array + 0x18)) goto L_179DFB8;
            MEM64((array + ((x25 >>s 32) * x24)) + 0x40) = MEM64((MEM64(this + 0x20) + x23) + 0x20);
            MEM64((array + ((x25 >>s 32) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + x23));
            MEM64((array + ((x25 >>s 32) * x24)) + 0x28) = MEM64((MEM64(this + 0x20) + x23) + 0x8);
            IL2CPP_WRITE_BARRIER(((array + ((x25 >>s 32) * x24)) + 0x20), 0);
            if ((x22 + 1) < MEM64(this + 0x28)) {
                x22 = (x22 + 1);
                x23 = (x23 + 0x28);
                x25 = (x25 + x26);
                goto L_179DF28;
            }
            L_179DF9C:
            return;
            L_179DFB8:
            il2cpp_helper_0xB0EBC8(x0);
            L_179DFBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179DFC0:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_179E0C0;
            L_179DFF8:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_179E0C0;
            L_179E044:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_179E0AC;
            L_179E068:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_179E0AC;
            L_179E08C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_179E0AC:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_179E0C0:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.CopyTo
        // RVA: 0x179F0E4 Offset: 0x179F0E4
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_179F1F8;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_179F230;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_179F27C;
            if (MEM32(this + 0x28) == 0) goto L_179F1D4;
            if (t1 <= 2) goto L_179F2A0;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_179F2C4;
            if (MEM32(this + 0x28) < 1) goto L_179F1D4;
            x0 = t1;
            x19 = array;
            x20 = this;
            x21 = arrayIndex;
            x22 = 0;
            x23 = 0x20;
            x24 = 0x18;
            x25 = (arrayIndex << 32);
            x26 = 0x100000000;
            L_179F160:
            if (MEM64(this + 0x20) == 0) goto L_179F1F4;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179F1F0;
            local_10 = MEM64((MEM64(this + 0x20) + x23) + 0x10);
            local_0 = MEM64((MEM64(this + 0x20) + x23));
            if ((arrayIndex + x22) >= MEM32(array + 0x18)) goto L_179F1F0;
            MEM64((array + ((x25 >>s 32) * x24)) + 0x30) = MEM64((MEM64(this + 0x20) + x23) + 0x10);
            MEM64((array + ((x25 >>s 32) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + x23));
            IL2CPP_WRITE_BARRIER(((array + ((x25 >>s 32) * x24)) + 0x20), 0);
            if ((x22 + 1) < MEM64(this + 0x28)) {
                x22 = (x22 + 1);
                x23 = (x23 + 0x18);
                x25 = (x25 + x26);
                goto L_179F160;
            }
            L_179F1D4:
            return;
            L_179F1F0:
            il2cpp_helper_0xB0EBC8(x0);
            L_179F1F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_179F1F8:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_179F2F8;
            L_179F230:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_179F2F8;
            L_179F27C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_179F2E4;
            L_179F2A0:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_179F2E4;
            L_179F2C4:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_179F2E4:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_179F2F8:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
        // RVA: 0x17A125C Offset: 0x17A125C
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            local_b58 = MEM64(x25 + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x1 = array;
                x19 = x3;
                x2 = arrayIndex;
                x20 = array;
                x21 = this;
                x24 = arrayIndex;
                x8 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x70);
                goto L_17A12B8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x70));
            x19 = x3;
            x8 = x0;
            L_17A12B8:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A12C8;
            x22 = 8;
            x9 = MEM32(x8 + 0x28);
            goto L_17A12D4;
            L_17A12C8:
            il2cpp_helper_0xB0EEE8(x8);
            x22 = (x0 - 0x10);
            L_17A12D4:
            if (array == 0) goto L_17A1434;
            local_b60 = x25;
            if (((arrayIndex >> 31) & 1) != 0) goto L_17A146C;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_17A14B8;
            if (MEM32(this + 0x28) == 0) {
                x0 = t1;
                goto L_17A13F8;
            }
            if (t1 <= 2) goto L_17A14E0;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_17A1504;
            if (MEM32(this + 0x28) < 1) {
                x0 = t1;
                goto L_17A13F8;
            }
            L_17A1338:
            if (MEM64(this + 0x20) == 0) goto L_17A1430;
            if (x26 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A142C;
            memcpy(x23, ((MEM64(this + 0x20) + (x26 * MEM32(MEM64(MEM64(this + 0x20)) + 0x100))) + 0x20), x22);
            if ((arrayIndex + x26) >= MEM32(array + 0x18)) goto L_17A142C;
            memcpy(((array + ((x27 >>s 32) * MEM32(MEM64(array) + 0x100))) + 0x20), x23, x22);
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70);
                x25 = (arrayIndex + x26);
                x28 = (x27 >>s 32);
                goto L_17A13B8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x70));
            x25 = (arrayIndex + x26);
            x28 = (x27 >>s 32);
            L_17A13B8:
            if (x25 >= MEM32(array + 0x18)) goto L_17A142C;
            il2cpp_helper_0xB0E908(x0);
            if ((x26 + 1) < MEM64(this + 0x28)) {
                x26 = (x26 + 1);
                x27 = (x27 + 0x100000000);
                goto L_17A1338;
            }
            L_17A13F8:
            if (MEM64(x25 + 0x28) != MEM64(x25 + 0x28)) goto L_17A14DC;
            return;
            L_17A142C:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A1430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A1434:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_17A1538;
            L_17A146C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_17A1538;
            L_17A14B8:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_17A1524;
            L_17A14DC:
            __stack_chk_fail(x0);
            L_17A14E0:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_17A1524;
            L_17A1504:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_17A1524:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_17A1538:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.CopyTo
        // RVA: 0x17A2B3C Offset: 0x17A2B3C
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_17A2C2C;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_17A2C64;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_17A2CB0;
            if (MEM32(this + 0x28) == 0) goto L_17A2C14;
            if (t1 <= 2) goto L_17A2CD4;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_17A2CF8;
            if (MEM32(this + 0x28) < 1) goto L_17A2C14;
            x0 = t1;
            x10 = 0x20;
            x11 = 0x18;
            x12 = (arrayIndex << 32);
            x13 = 0x100000000;
            x19 = array;
            x20 = this;
            x8 = 0;
            x9 = arrayIndex;
            L_17A2BAC:
            if (MEM64(this + 0x20) == 0) goto L_17A2C28;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A2C24;
            local_10 = MEM64((MEM64(this + 0x20) + x10) + 0x10);
            local_0 = MEM64((MEM64(this + 0x20) + x10));
            if ((arrayIndex + x8) >= MEM32(array + 0x18)) goto L_17A2C24;
            MEM64((array + ((x12 >>s 32) * x11)) + 0x30) = MEM64((MEM64(this + 0x20) + x10) + 0x10);
            MEM64((array + ((x12 >>s 32) * x11)) + 0x20) = MEM64((MEM64(this + 0x20) + x10));
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x10 = (x10 + 0x18);
                x12 = (x12 + x13);
                x8 = (x8 + 1);
                goto L_17A2BAC;
            }
            L_17A2C14:
            return;
            L_17A2C24:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A2C28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A2C2C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_17A2D2C;
            L_17A2C64:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_17A2D2C;
            L_17A2CB0:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_17A2D18;
            L_17A2CD4:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_17A2D18;
            L_17A2CF8:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_17A2D18:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_17A2D2C:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.CopyTo
        // RVA: 0x17A3D70 Offset: 0x17A3D70
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_17A3E84;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_17A3EBC;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_17A3F08;
            if (MEM32(this + 0x28) == 0) goto L_17A3E60;
            if (t1 <= 2) goto L_17A3F2C;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_17A3F50;
            if (MEM32(this + 0x28) < 1) goto L_17A3E60;
            x0 = t1;
            x19 = array;
            x20 = this;
            x21 = arrayIndex;
            x22 = 0;
            x23 = 0x20;
            x24 = 0x28;
            x25 = (arrayIndex << 32);
            x26 = 0x100000000;
            L_17A3DEC:
            if (MEM64(this + 0x20) == 0) goto L_17A3E80;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A3E7C;
            local_20 = MEM64((MEM64(this + 0x20) + x23) + 0x20);
            local_0 = MEM64((MEM64(this + 0x20) + x23));
            local_8 = MEM64((MEM64(this + 0x20) + x23) + 0x8);
            if ((arrayIndex + x22) >= MEM32(array + 0x18)) goto L_17A3E7C;
            MEM64((array + ((x25 >>s 32) * x24)) + 0x40) = MEM64((MEM64(this + 0x20) + x23) + 0x20);
            MEM64((array + ((x25 >>s 32) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + x23));
            MEM64((array + ((x25 >>s 32) * x24)) + 0x28) = MEM64((MEM64(this + 0x20) + x23) + 0x8);
            IL2CPP_WRITE_BARRIER(((array + ((x25 >>s 32) * x24)) + 0x28), 0);
            if ((x22 + 1) < MEM64(this + 0x28)) {
                x22 = (x22 + 1);
                x23 = (x23 + 0x28);
                x25 = (x25 + x26);
                goto L_17A3DEC;
            }
            L_17A3E60:
            return;
            L_17A3E7C:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A3E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A3E84:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_17A3F84;
            L_17A3EBC:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_17A3F84;
            L_17A3F08:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_17A3F70;
            L_17A3F2C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_17A3F70;
            L_17A3F50:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_17A3F70:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_17A3F84:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.CopyTo
        // RVA: 0x17A4F74 Offset: 0x17A4F74
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_17A504C;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_17A5084;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_17A50D0;
            if (MEM32(this + 0x28) == 0) goto L_17A5034;
            if (t1 <= 2) goto L_17A50F4;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_17A5118;
            if (MEM32(this + 0x28) < 1) goto L_17A5034;
            x0 = t1;
            x10 = 0x20;
            x11 = (arrayIndex << 32);
            x12 = 0x100000000;
            x19 = array;
            x20 = this;
            x8 = 0;
            x9 = arrayIndex;
            L_17A4FE0:
            if (MEM64(this + 0x20) == 0) goto L_17A5048;
            if (x8 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A5044;
            local_0 = MEM64((MEM64(this + 0x20) + x10));
            local_8 = MEM64((MEM64(this + 0x20) + x10) + 0x8);
            if ((arrayIndex + x8) >= MEM32(array + 0x18)) goto L_17A5044;
            MEM64((array + x11) + 0x20) = MEM64((MEM64(this + 0x20) + x10));
            MEM64((array + x11) + 0x28) = MEM64((MEM64(this + 0x20) + x10) + 0x8);
            if ((x8 + 1) < MEM64(this + 0x28)) {
                x10 = (x10 + 0x20);
                x11 = (x11 + x12);
                x8 = (x8 + 1);
                goto L_17A4FE0;
            }
            L_17A5034:
            return;
            L_17A5044:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A5048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A504C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_17A514C;
            L_17A5084:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_17A514C;
            L_17A50D0:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_17A5138;
            L_17A50F4:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_17A5138;
            L_17A5118:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_17A5138:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_17A514C:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.CopyTo
        // RVA: 0x17A61FC Offset: 0x17A61FC
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_17A6320;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_17A6358;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_17A63A4;
            if (MEM32(this + 0x28) == 0) goto L_17A62FC;
            if (t1 <= 2) goto L_17A63C8;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_17A63EC;
            if (MEM32(this + 0x28) < 1) goto L_17A62FC;
            x0 = t1;
            x19 = array;
            x20 = this;
            x21 = arrayIndex;
            x22 = 0;
            x23 = 0x20;
            x24 = 0x38;
            x25 = (arrayIndex << 32);
            x26 = 0x100000000;
            L_17A6278:
            if (MEM64(this + 0x20) == 0) goto L_17A631C;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6318;
            local_30 = MEM64((MEM64(this + 0x20) + x23) + 0x30);
            local_10 = MEM64((MEM64(this + 0x20) + x23) + 0x10);
            local_18 = MEM64((MEM64(this + 0x20) + x23) + 0x18);
            local_0 = MEM64((MEM64(this + 0x20) + x23));
            if ((arrayIndex + x22) >= MEM32(array + 0x18)) goto L_17A6318;
            MEM64((array + ((x25 >>s 32) * x24)) + 0x50) = MEM64((MEM64(this + 0x20) + x23) + 0x30);
            MEM64((array + ((x25 >>s 32) * x24)) + 0x30) = local_8;
            MEM64((array + ((x25 >>s 32) * x24)) + 0x38) = local_20;
            MEM64((array + ((x25 >>s 32) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + x23));
            IL2CPP_WRITE_BARRIER(((array + ((x25 >>s 32) * x24)) + 0x28), 0);
            if ((x22 + 1) < MEM64(this + 0x28)) {
                x22 = (x22 + 1);
                x23 = (x23 + 0x38);
                x25 = (x25 + x26);
                goto L_17A6278;
            }
            L_17A62FC:
            return;
            L_17A6318:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A631C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A6320:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_17A6420;
            L_17A6358:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_17A6420;
            L_17A63A4:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_17A640C;
            L_17A63C8:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_17A640C;
            L_17A63EC:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_17A640C:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_17A6420:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.CopyTo
        // RVA: 0x17A749C Offset: 0x17A749C
        public void CopyTo(PriorityQueueItem<TValue, TPriority>[] array, int arrayIndex)
        {
            if (array == 0) {
                x1 = array;
                x2 = arrayIndex;
                goto L_17A75B0;
            }
            if (((arrayIndex >> 31) & 1) != 0) goto L_17A75E8;
            t1 = System.Array.get_Rank(array);
            if (t1 >= 2) goto L_17A7634;
            if (MEM32(this + 0x28) == 0) goto L_17A758C;
            if (t1 <= 2) goto L_17A7658;
            if (MEM32(this + 0x28) > (MEM32(array + 0x18) - arrayIndex)) goto L_17A767C;
            if (MEM32(this + 0x28) < 1) goto L_17A758C;
            x0 = t1;
            x19 = array;
            x20 = this;
            x21 = arrayIndex;
            x22 = 0;
            x23 = 0x20;
            x24 = 0x18;
            x25 = (arrayIndex << 32);
            x26 = 0x100000000;
            L_17A7518:
            if (MEM64(this + 0x20) == 0) goto L_17A75AC;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A75A8;
            local_10 = MEM64((MEM64(this + 0x20) + x23) + 0x10);
            local_0 = MEM64((MEM64(this + 0x20) + x23));
            if ((arrayIndex + x22) >= MEM32(array + 0x18)) goto L_17A75A8;
            MEM64((array + ((x25 >>s 32) * x24)) + 0x30) = MEM64((MEM64(this + 0x20) + x23) + 0x10);
            MEM64((array + ((x25 >>s 32) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + x23));
            IL2CPP_WRITE_BARRIER(((array + ((x25 >>s 32) * x24)) + 0x20), 0);
            if ((x22 + 1) < MEM64(this + 0x28)) {
                x22 = (x22 + 1);
                x23 = (x23 + 0x18);
                x25 = (x25 + x26);
                goto L_17A7518;
            }
            L_17A758C:
            return;
            L_17A75A8:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A75AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A75B0:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("array" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            x19 = x0;
            goto L_17A76B0;
            L_17A75E8:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("arrayIndex" /* string literal */);
            il2cpp_helper_0xB0E95C("arrayIndex is less than 0." /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            x19 = x0;
            goto L_17A76B0;
            L_17A7634:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("array is multidimensional." /* string literal */);
            x19 = x0;
            goto L_17A769C;
            L_17A7658:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("arrayIndex is equal to or greater than the length of the array." /* string literal */);
            x19 = x0;
            goto L_17A769C;
            L_17A767C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("The number of elements in the source ICollection is greater than the available space from arrayIndex to the end of the destination array." /* string literal */);
            x19 = x0;
            L_17A769C:
            il2cpp_helper_0xB0E95C(x0);
            System.ArgumentException.ctor(x19, x0);
            L_17A76B0:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.CopyTo()));
            il2cpp_helper_0xB0EA70(x19);
        }

        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.GetEnumerator
        // RVA: 0x1799CE8 Offset: 0x1799CE8
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_1799D18;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_1799D18:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_1799D5C;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<MineSearchSectorItem, float>.ctor(x0, 0);
            MEM64(x0 + 0x40) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), this);
            return x0;
            L_1799D5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.GetEnumerator
        // RVA: 0x179AD2C Offset: 0x179AD2C
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_179AD5C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_179AD5C:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_179ADA0;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<object, int>.ctor(x0, 0);
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            return x0;
            L_179ADA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.GetEnumerator
        // RVA: 0x179BCDC Offset: 0x179BCDC
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_179BD0C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_179BD0C:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_179BD50;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<object, float>.ctor(x0, 0);
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            return x0;
            L_179BD50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.GetEnumerator
        // RVA: 0x179CE78 Offset: 0x179CE78
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_179CEA8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_179CEA8:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_179CEEC;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<RearmItem, float>.ctor(x0, 0);
            MEM64(x0 + 0x30) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this);
            return x0;
            L_179CEEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.GetEnumerator
        // RVA: 0x179E0D8 Offset: 0x179E0D8
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_179E108;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_179E108:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_179E14C;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<UnitSearchSectorItem, float>.ctor(x0, 0);
            MEM64(x0 + 0x40) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), this);
            return x0;
            L_179E14C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.GetEnumerator
        // RVA: 0x179F310 Offset: 0x179F310
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_179F340;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_179F340:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_179F384;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<WorldSeederUnitDiscoverySectorNode, float>.ctor(x0, 0);
            MEM64(x0 + 0x30) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this);
            return x0;
            L_179F384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
        // RVA: 0x17A1550 Offset: 0x17A1550
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x21 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_17A1584;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x21 = x1;
            x8 = x0;
            L_17A1584:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_17A1604;
            local_c = 0;
            local_0 = (sp + 12);
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xF0) + 0x10))(MEM64(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xF0)), MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xF0), x0, sp, (sp + 12), x5, x6, x7);
            if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xE8);
                x20 = x0;
                goto L_17A15DC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0xE8));
            x20 = x0;
            L_17A15DC:
            il2cpp_helper_0x928920(x20);
            return x20;
            L_17A1604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.GetEnumerator
        // RVA: 0x17A2D44 Offset: 0x17A2D44
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_17A2D74;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_17A2D74:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_17A2DB8;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<AdvPathfinder.SectorPathNode, float>.ctor(x0, 0);
            MEM64(x0 + 0x30) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this);
            return x0;
            L_17A2DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.GetEnumerator
        // RVA: 0x17A3F9C Offset: 0x17A3F9C
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_17A3FCC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_17A3FCC:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_17A4010;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<IntelUniversePathCalculator.UniversePathCalcNode, float>.ctor(x0, 0);
            MEM64(x0 + 0x40) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), this);
            return x0;
            L_17A4010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.GetEnumerator
        // RVA: 0x17A5164 Offset: 0x17A5164
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_17A5194;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_17A5194:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_17A51D8;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<NpcPathfinder.SectorPathNode, float>.ctor(x0, 0);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            return x0;
            L_17A51D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.GetEnumerator
        // RVA: 0x17A6438 Offset: 0x17A6438
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_17A6468;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_17A6468:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_17A64AC;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<PathFinder.SectorPathNode, float>.ctor(x0, 0);
            MEM64(x0 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), this);
            return x0;
            L_17A64AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.GetEnumerator
        // RVA: 0x17A76C8 Offset: 0x17A76C8
        public IEnumerator<PriorityQueueItem<TValue, TPriority>> GetEnumerator()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8);
                goto L_17A76F8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0xE8));
            x20 = x1;
            x8 = x0;
            L_17A76F8:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_17A773C;
            Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<WorldStationSeeder.StationSpawnSector, float>.ctor(x0, 0);
            MEM64(x0 + 0x30) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this);
            return x0;
            L_17A773C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private void Init(int initialCapacity, Comparison<TPriority> comparison) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.Init
        // RVA: 0x1799D60 Offset: 0x1799D60
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<object, int>.Init
        // RVA: 0x179ADA4 Offset: 0x179ADA4
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<object, float>.Init
        // RVA: 0x179BD54 Offset: 0x179BD54
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.Init
        // RVA: 0x179CEF0 Offset: 0x179CEF0
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.Init
        // RVA: 0x179E150 Offset: 0x179E150
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Init
        // RVA: 0x179F388 Offset: 0x179F388
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Init
        // RVA: 0x17A1608 Offset: 0x17A1608
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
            local_c = initialCapacity;
            local_0 = (sp + 12);
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x60) + 0x10))(MEM64(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x60)), MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x60), this, sp, (sp + 12), x5, x6, x7);
            return;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.Init
        // RVA: 0x17A2DBC Offset: 0x17A2DBC
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Init
        // RVA: 0x17A4014 Offset: 0x17A4014
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.Init
        // RVA: 0x17A51DC Offset: 0x17A51DC
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.Init
        // RVA: 0x17A64B0 Offset: 0x17A64B0
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Init
        // RVA: 0x17A7740 Offset: 0x17A7740
        private void Init(int initialCapacity, Comparison<TPriority> comparison)
        {
            MEM32(this + 0x28) = 0;
            MEM64(this + 0x18) = comparison;
            IL2CPP_WRITE_BARRIER((this + 0x18), comparison);
        }

        private void SetCapacity(int newCapacity) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.SetCapacity
        // RVA: 0x1799DA4 Offset: 0x1799DA4
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_1799E24;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_1799DF4;
            }
            System.Array.Resize<PriorityQueueItem<MineSearchSectorItem, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_1799DF4:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_1799E04;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_1799E04:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_1799E24:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.SetCapacity
        // RVA: 0x179ADE8 Offset: 0x179ADE8
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_179AE68;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_179AE38;
            }
            System.Array.Resize<PriorityQueueItem<object, int>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_179AE38:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_179AE48;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_179AE48:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_179AE68:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<object, int>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.SetCapacity
        // RVA: 0x179BD98 Offset: 0x179BD98
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_179BE18;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_179BDE8;
            }
            System.Array.Resize<PriorityQueueItem<object, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_179BDE8:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_179BDF8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_179BDF8:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_179BE18:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<object, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.SetCapacity
        // RVA: 0x179CF34 Offset: 0x179CF34
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_179CFB4;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_179CF84;
            }
            System.Array.Resize<PriorityQueueItem<RearmItem, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_179CF84:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_179CF94;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_179CF94:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_179CFB4:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.SetCapacity
        // RVA: 0x179E194 Offset: 0x179E194
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_179E214;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_179E1E4;
            }
            System.Array.Resize<PriorityQueueItem<UnitSearchSectorItem, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_179E1E4:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_179E1F4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_179E1F4:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_179E214:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.SetCapacity
        // RVA: 0x179F3CC Offset: 0x179F3CC
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_179F44C;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_179F41C;
            }
            System.Array.Resize<PriorityQueueItem<WorldSeederUnitDiscoverySectorNode, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_179F41C:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_179F42C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_179F42C:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_179F44C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SetCapacity
        // RVA: 0x17A1670 Offset: 0x17A1670
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_17A1718;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_17A16E4;
            }
            local_1c = (newCapacity > 0x10 ? newCapacity : 0x10);
            local_0 = (this + 0x20);
            local_8 = (sp + 0x1c);
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x108) + 0x10))(MEM64(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x108)), MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x108), 0, sp, (sp + 0x1c), x5, x6, x7);
            return;
            L_17A16E4:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_17A16F4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_17A16F4:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_17A1718:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.SetCapacity
        // RVA: 0x17A2E00 Offset: 0x17A2E00
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_17A2E80;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_17A2E50;
            }
            System.Array.Resize<PriorityQueueItem<AdvPathfinder.SectorPathNode, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_17A2E50:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_17A2E60;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_17A2E60:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_17A2E80:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.SetCapacity
        // RVA: 0x17A4058 Offset: 0x17A4058
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_17A40D8;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_17A40A8;
            }
            System.Array.Resize<PriorityQueueItem<IntelUniversePathCalculator.UniversePathCalcNode, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_17A40A8:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_17A40B8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_17A40B8:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_17A40D8:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.SetCapacity
        // RVA: 0x17A5220 Offset: 0x17A5220
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_17A52A0;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_17A5270;
            }
            System.Array.Resize<PriorityQueueItem<NpcPathfinder.SectorPathNode, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_17A5270:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_17A5280;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_17A5280:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_17A52A0:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.SetCapacity
        // RVA: 0x17A64F4 Offset: 0x17A64F4
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_17A6574;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_17A6544;
            }
            System.Array.Resize<PriorityQueueItem<PathFinder.SectorPathNode, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_17A6544:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_17A6554;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_17A6554:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_17A6574:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.SetCapacity
        // RVA: 0x17A7784 Offset: 0x17A7784
        private void SetCapacity(int newCapacity)
        {
            if ((newCapacity > 0x10 ? newCapacity : 0x10) < MEM32(this + 0x28)) {
                x1 = newCapacity;
                goto L_17A7804;
            }
            MEM32((this + 0x20) - 0x10) = (newCapacity > 0x10 ? newCapacity : 0x10);
            if (MEM64(this + 0x20) == 0) {
                x19 = (this + 0x20);
                x20 = (newCapacity > 0x10 ? newCapacity : 0x10);
                x8 = MEM64(MEM64(x2 + 0x20) + 0xC0);
                goto L_17A77D4;
            }
            System.Array.Resize<PriorityQueueItem<WorldStationSeeder.StationSpawnSector, float>>((this + 0x20), (newCapacity > 0x10 ? newCapacity : 0x10)); // tail call
            return;
            L_17A77D4:
            if ((MEM8(MEM64(x8 + 0x100) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x100);
                goto L_17A77E4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x100));
            L_17A77E4:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(x19) = x0;
            IL2CPP_WRITE_BARRIER(x19, x0); // tail call
            return;
            L_17A7804:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("newCapacity" /* string literal */);
            il2cpp_helper_0xB0E95C("New capacity is less than Count" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.SetCapacity()));
            il2cpp_helper_0xB0EA70(x0);
        }

        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.RemoveAt
        // RVA: 0x1799E84 Offset: 0x1799E84
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_e0 = 0;
            local_c0 = f0;
            local_c8 = f0;
            local_a0 = f0;
            local_a8 = f0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179A1B0;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179A1AC;
            local_e0 = MEM64(x11 + 0x40);
            local_c0 = MEM64(x11 + 0x20);
            local_c8 = MEM64(x11 + 0x28);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A1AC;
            local_a0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_a8 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20) = f2;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28) = f2;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x40) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = x8;
                goto L_179A17C;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = x8;
                goto L_179A17C;
            }
            if (MEM64(this + 0x20) == 0) goto L_179A1B0;
            f8 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x40);
            x19 = x8;
            x20 = this;
            x21 = index;
            x22 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x44);
            x23 = index;
            x24 = 0x28;
            x8 = MEM64(this + 0x20);
            x9 = MEM64(this + 0x20);
            L_1799F40:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_179A1AC;
            if (MEM64(this + 0x18) == 0) goto L_179A1B0;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x25 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_1799FF0;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179A1B0;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179A1AC;
            }
            local_90 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x40);
            local_70 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            local_78 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x28);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179A1AC;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x40) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x40);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (MEM64(this + 0x20) != 0) {
                x23 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                goto L_1799F40;
            }
            goto L_179A1B0;
            L_1799FF0:
            if (x23 != index) goto L_179A130;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_179A12C;
            x24 = 0x28;
            x8 = MEM32(this + 0x28);
            L_179A010:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x23 = ((int)((index << 1)) | 1);
                goto L_179A078;
            }
            if (MEM64(this + 0x20) == 0) goto L_179A1B0;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A1AC;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A1AC;
            if (MEM64(this + 0x18) == 0) goto L_179A1B0;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x23 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_179A078:
            if (MEM64(this + 0x20) == 0) goto L_179A1B0;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A1AC;
            if (MEM64(this + 0x18) == 0) goto L_179A1B0;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_179A12C;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_179A1B0;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179A1AC;
            }
            local_60 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x40);
            local_40 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            local_48 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x28);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179A1AC;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x40) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x40);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (x23 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x21 = x23;
                x25 = (int)(x23);
                x8 = MEM32(this + 0x28);
                goto L_179A010;
            }
            goto L_179A130;
            L_179A12C:
            x23 = x21;
            L_179A130:
            local_20 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_28 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            if (MEM64(this + 0x20) == 0) goto L_179A1B0;
            local_0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_8 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179A1AC;
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x40) = f8;
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x20) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x28) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x44) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x20), 0);
            L_179A17C:
            MEM64(x19 + 0x20) = MEM64(x11 + 0x40);
            MEM64(x19) = MEM64(x11 + 0x20);
            MEM64(x19 + 0x8) = MEM64(x11 + 0x28);
            return x0;
            L_179A1AC:
            il2cpp_helper_0xB0EBC8(x0);
            L_179A1B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.RemoveAt
        // RVA: 0x179AEC8 Offset: 0x179AEC8
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179B14C;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179B148;
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B148;
            MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x20) = 0;
            MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x28) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28);
                x20 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
                goto L_179B128;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28);
                x20 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
                goto L_179B128;
            }
            if (MEM64(this + 0x20) == 0) goto L_179B14C;
            x19 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28);
            x20 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
            x21 = this;
            x22 = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x28);
            x23 = index;
            x24 = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x20);
            x25 = index;
            x8 = MEM64(this + 0x20);
            x9 = (int)((MEM32(this + 0x28) - 1));
            L_179AF48:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_179B148;
            if (MEM64(this + 0x18) == 0) goto L_179B14C;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), x22, MEM32((x8 + ((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF)) + 0x28), MEM64(MEM64(this + 0x18) + 0x28), x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x26 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_179AFDC;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179B14C;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179B148;
            }
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179B148;
            }
            MEM64(((MEM64(this + 0x20) + 0x20) + (int)(index))) = MEM64((MEM64(this + 0x20) + 0x20)[((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF)]);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + 0x20) + (int)(index)), 0);
            if (MEM64(this + 0x20) != 0) {
                x25 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                goto L_179AF48;
            }
            goto L_179B14C;
            L_179AFDC:
            if (x25 != index) goto L_179B0FC;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_179B0F8;
            x8 = MEM32(this + 0x28);
            L_179AFF8:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x25 = ((int)((index << 1)) | 1);
                goto L_179B060;
            }
            if (MEM64(this + 0x20) == 0) goto L_179B14C;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B148;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B148;
            if (MEM64(this + 0x18) == 0) goto L_179B14C;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM32((MEM64(this + 0x20) + ((int)((index << 1)) | 1)) + 0x28), MEM32((MEM64(this + 0x20) + (((int)((index << 1)) | 1) + 1)) + 0x28), MEM64(MEM64(this + 0x18) + 0x28), x4, x5, x6, x7);
            x0 = t2;
            x25 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_179B060:
            if (MEM64(this + 0x20) == 0) goto L_179B14C;
            if (x25 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B148;
            if (MEM64(this + 0x18) == 0) goto L_179B14C;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM32((MEM64(this + 0x20) + (int)(x25)) + 0x28), x22, MEM64(MEM64(this + 0x18) + 0x28), x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_179B0F8;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_179B14C;
            }
            if (x25 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179B148;
            }
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179B148;
            }
            MEM64(((MEM64(this + 0x20) + 0x20) + (int)(index))) = MEM64((MEM64(this + 0x20) + 0x20)[(int)(x25)]);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + 0x20) + (int)(index)), 0);
            if (x25 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x23 = x25;
                x26 = (int)(x25);
                x8 = MEM32(this + 0x28);
                goto L_179AFF8;
            }
            goto L_179B0FC;
            L_179B0F8:
            x25 = x23;
            L_179B0FC:
            if (MEM64(this + 0x20) == 0) goto L_179B14C;
            if (x25 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179B148;
            MEM64((MEM64(this + 0x20) + (int)(x25)) + 0x20) = x24;
            MEM64(((MEM64(this + 0x20) + (int)(x25)) + 0x20) + 0x8) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + (int)(x25)) + 0x20), 0);
            L_179B128:
            return x20;
            L_179B148:
            il2cpp_helper_0xB0EBC8(x0);
            L_179B14C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.RemoveAt
        // RVA: 0x179BE78 Offset: 0x179BE78
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179C108;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179C104;
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C104;
            MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x20) = 0;
            MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x28) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28);
                x20 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
                goto L_179C0E0;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28);
                x20 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
                goto L_179C0E0;
            }
            if (MEM64(this + 0x20) == 0) goto L_179C108;
            f8 = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x28);
            x19 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28);
            x20 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
            x21 = this;
            x22 = index;
            x23 = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x28);
            x24 = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x20);
            x25 = index;
            x8 = MEM64(this + 0x20);
            x9 = (int)((MEM32(this + 0x28) - 1));
            L_179BF00:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_179C104;
            if (MEM64(this + 0x18) == 0) goto L_179C108;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x26 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_179BF94;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179C108;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179C104;
            }
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179C104;
            }
            MEM64(((MEM64(this + 0x20) + 0x20) + (int)(index))) = MEM64((MEM64(this + 0x20) + 0x20)[((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF)]);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + 0x20) + (int)(index)), 0);
            if (MEM64(this + 0x20) != 0) {
                x25 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                goto L_179BF00;
            }
            goto L_179C108;
            L_179BF94:
            if (x25 != index) goto L_179C0B4;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_179C0B0;
            x8 = MEM32(this + 0x28);
            L_179BFB0:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x25 = ((int)((index << 1)) | 1);
                goto L_179C018;
            }
            if (MEM64(this + 0x20) == 0) goto L_179C108;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C104;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C104;
            if (MEM64(this + 0x18) == 0) goto L_179C108;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x25 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_179C018:
            if (MEM64(this + 0x20) == 0) goto L_179C108;
            if (x25 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C104;
            if (MEM64(this + 0x18) == 0) goto L_179C108;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_179C0B0;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_179C108;
            }
            if (x25 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179C104;
            }
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179C104;
            }
            MEM64(((MEM64(this + 0x20) + 0x20) + (int)(index))) = MEM64((MEM64(this + 0x20) + 0x20)[(int)(x25)]);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + 0x20) + (int)(index)), 0);
            if (x25 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x22 = x25;
                x26 = (int)(x25);
                x8 = MEM32(this + 0x28);
                goto L_179BFB0;
            }
            goto L_179C0B4;
            L_179C0B0:
            x25 = x22;
            L_179C0B4:
            if (MEM64(this + 0x20) == 0) goto L_179C108;
            if (x25 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179C104;
            MEM64((MEM64(this + 0x20) + (int)(x25)) + 0x20) = x24;
            MEM64(((MEM64(this + 0x20) + (int)(x25)) + 0x20) + 0x8) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + (int)(x25)) + 0x20), 0);
            L_179C0E0:
            return x20;
            L_179C104:
            il2cpp_helper_0xB0EBC8(x0);
            L_179C108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.RemoveAt
        // RVA: 0x179D014 Offset: 0x179D014
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_78 = 0;
            local_80 = 0;
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179D338;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179D334;
            local_80 = MEM64(x11 + 0x30);
            local_70 = MEM64(x11 + 0x20);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179D334;
            local_60 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20) = 0;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28) = 0;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x30) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = x8;
                goto L_179D304;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = x8;
                goto L_179D304;
            }
            if (MEM64(this + 0x20) == 0) goto L_179D338;
            f8 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x30);
            x19 = x8;
            x20 = this;
            x21 = index;
            x22 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x34);
            x23 = index;
            x24 = 0x18;
            x8 = MEM64(this + 0x20);
            x9 = MEM64(this + 0x20);
            L_179D0C8:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_179D334;
            if (MEM64(this + 0x18) == 0) goto L_179D338;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x25 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_179D178;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179D338;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179D334;
            }
            local_50 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x30);
            local_40 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179D334;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x30) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (MEM64(this + 0x20) != 0) {
                x23 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                goto L_179D0C8;
            }
            goto L_179D338;
            L_179D178:
            if (x23 != index) goto L_179D2B8;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_179D2B4;
            x24 = 0x18;
            x8 = MEM32(this + 0x28);
            L_179D198:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x23 = ((int)((index << 1)) | 1);
                goto L_179D200;
            }
            if (MEM64(this + 0x20) == 0) goto L_179D338;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179D334;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179D334;
            if (MEM64(this + 0x18) == 0) goto L_179D338;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x23 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_179D200:
            if (MEM64(this + 0x20) == 0) goto L_179D338;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179D334;
            if (MEM64(this + 0x18) == 0) goto L_179D338;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_179D2B4;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_179D338;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179D334;
            }
            local_30 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x30);
            local_20 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179D334;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x30) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (x23 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x21 = x23;
                x25 = (int)(x23);
                x8 = MEM32(this + 0x28);
                goto L_179D198;
            }
            goto L_179D2B8;
            L_179D2B4:
            x23 = x21;
            L_179D2B8:
            local_10 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            if (MEM64(this + 0x20) == 0) goto L_179D338;
            local_0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179D334;
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x30) = f8;
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x20) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x34) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x20), 0);
            L_179D304:
            MEM64(x19 + 0x10) = MEM64(x11 + 0x30);
            MEM64(x19) = MEM64(x11 + 0x20);
            return x0;
            L_179D334:
            il2cpp_helper_0xB0EBC8(x0);
            L_179D338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.RemoveAt
        // RVA: 0x179E274 Offset: 0x179E274
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_e0 = 0;
            local_c0 = f0;
            local_c8 = f0;
            local_a0 = f0;
            local_a8 = f0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179E5A0;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179E59C;
            local_e0 = MEM64(x11 + 0x40);
            local_c0 = MEM64(x11 + 0x20);
            local_c8 = MEM64(x11 + 0x28);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179E59C;
            local_a0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_a8 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20) = f2;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28) = f2;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x40) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = x8;
                goto L_179E56C;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = x8;
                goto L_179E56C;
            }
            if (MEM64(this + 0x20) == 0) goto L_179E5A0;
            f8 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x40);
            x19 = x8;
            x20 = this;
            x21 = index;
            x22 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x44);
            x23 = index;
            x24 = 0x28;
            x8 = MEM64(this + 0x20);
            x9 = MEM64(this + 0x20);
            L_179E330:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_179E59C;
            if (MEM64(this + 0x18) == 0) goto L_179E5A0;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x25 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_179E3E0;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179E5A0;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179E59C;
            }
            local_90 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x40);
            local_70 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            local_78 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x28);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179E59C;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x40) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x40);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (MEM64(this + 0x20) != 0) {
                x23 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                goto L_179E330;
            }
            goto L_179E5A0;
            L_179E3E0:
            if (x23 != index) goto L_179E520;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_179E51C;
            x24 = 0x28;
            x8 = MEM32(this + 0x28);
            L_179E400:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x23 = ((int)((index << 1)) | 1);
                goto L_179E468;
            }
            if (MEM64(this + 0x20) == 0) goto L_179E5A0;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179E59C;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179E59C;
            if (MEM64(this + 0x18) == 0) goto L_179E5A0;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x23 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_179E468:
            if (MEM64(this + 0x20) == 0) goto L_179E5A0;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179E59C;
            if (MEM64(this + 0x18) == 0) goto L_179E5A0;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_179E51C;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_179E5A0;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179E59C;
            }
            local_60 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x40);
            local_40 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            local_48 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x28);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179E59C;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x40) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x40);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (x23 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x21 = x23;
                x25 = (int)(x23);
                x8 = MEM32(this + 0x28);
                goto L_179E400;
            }
            goto L_179E520;
            L_179E51C:
            x23 = x21;
            L_179E520:
            local_20 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_28 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            if (MEM64(this + 0x20) == 0) goto L_179E5A0;
            local_0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_8 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179E59C;
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x40) = f8;
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x20) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x28) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x44) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x20), 0);
            L_179E56C:
            MEM64(x19 + 0x20) = MEM64(x11 + 0x40);
            MEM64(x19) = MEM64(x11 + 0x20);
            MEM64(x19 + 0x8) = MEM64(x11 + 0x28);
            return x0;
            L_179E59C:
            il2cpp_helper_0xB0EBC8(x0);
            L_179E5A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.RemoveAt
        // RVA: 0x179F4AC Offset: 0x179F4AC
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_78 = 0;
            local_80 = 0;
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_179F7D0;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_179F7CC;
            local_80 = MEM64(x11 + 0x30);
            local_70 = MEM64(x11 + 0x20);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179F7CC;
            local_60 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20) = 0;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28) = 0;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x30) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = x8;
                goto L_179F79C;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = x8;
                goto L_179F79C;
            }
            if (MEM64(this + 0x20) == 0) goto L_179F7D0;
            f8 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x30);
            x19 = x8;
            x20 = this;
            x21 = index;
            x22 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x34);
            x23 = index;
            x24 = 0x18;
            x8 = MEM64(this + 0x20);
            x9 = MEM64(this + 0x20);
            L_179F560:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_179F7CC;
            if (MEM64(this + 0x18) == 0) goto L_179F7D0;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x25 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_179F610;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_179F7D0;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179F7CC;
            }
            local_50 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x30);
            local_40 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_179F7CC;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x30) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (MEM64(this + 0x20) != 0) {
                x23 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                goto L_179F560;
            }
            goto L_179F7D0;
            L_179F610:
            if (x23 != index) goto L_179F750;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_179F74C;
            x24 = 0x18;
            x8 = MEM32(this + 0x28);
            L_179F630:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x23 = ((int)((index << 1)) | 1);
                goto L_179F698;
            }
            if (MEM64(this + 0x20) == 0) goto L_179F7D0;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179F7CC;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179F7CC;
            if (MEM64(this + 0x18) == 0) goto L_179F7D0;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x23 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_179F698:
            if (MEM64(this + 0x20) == 0) goto L_179F7D0;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179F7CC;
            if (MEM64(this + 0x18) == 0) goto L_179F7D0;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_179F74C;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_179F7D0;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179F7CC;
            }
            local_30 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x30);
            local_20 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_179F7CC;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x30) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (x23 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x21 = x23;
                x25 = (int)(x23);
                x8 = MEM32(this + 0x28);
                goto L_179F630;
            }
            goto L_179F750;
            L_179F74C:
            x23 = x21;
            L_179F750:
            local_10 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            if (MEM64(this + 0x20) == 0) goto L_179F7D0;
            local_0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_179F7CC;
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x30) = f8;
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x20) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x34) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x20), 0);
            L_179F79C:
            MEM64(x19 + 0x10) = MEM64(x11 + 0x30);
            MEM64(x19) = MEM64(x11 + 0x20);
            return x0;
            L_179F7CC:
            il2cpp_helper_0xB0EBC8(x0);
            L_179F7D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveAt
        // RVA: 0x17A1778 Offset: 0x17A1778
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_ba8 = x2;
            local_ba0 = x8;
            local_b58 = MEM64(x8 + 0x28);
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x1 = index;
                x20 = x3;
                x21 = index;
                x24 = this;
                x8 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x70);
                goto L_17A17D4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x70));
            x20 = x3;
            x8 = x0;
            L_17A17D4:
            if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_17A17E4;
            x19 = 8;
            goto L_17A17F0;
            L_17A17E4:
            il2cpp_helper_0xB0EEE8(x8);
            x19 = (x0 - 0x10);
            L_17A17F0:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80);
                goto L_17A1808;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80));
            L_17A1808:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A1818;
            x8 = 8;
            goto L_17A1820;
            L_17A1818:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_17A1820:
            local_b78 = (sp - ((x8 + 15) & 0x1fffffff0));
            local_b98 = (sp - ((x19 + 15) & 0x1fffffff0));
            memset((sp - ((x19 + 15) & 0x1fffffff0)), 0, x19);
            local_b88 = (sp - ((x19 + 15) & 0x1fffffff0));
            memset((sp - ((x19 + 15) & 0x1fffffff0)), 0, x19);
            if (MEM64(this + 0x20) == 0) goto L_17A1F8C;
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A1F88;
            memcpy((sp - ((x19 + 15) & 0x1fffffff0)), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)(index))) + 0x20), x19);
            memcpy((sp - ((x19 + 15) & 0x1fffffff0)), (sp - ((x19 + 15) & 0x1fffffff0)), x19);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A1F88;
            memcpy((sp - ((x19 + 15) & 0x1fffffff0)), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)((MEM32(this + 0x28) - 1)))) + 0x20), x19);
            memcpy((sp - ((x19 + 15) & 0x1fffffff0)), (sp - ((x19 + 15) & 0x1fffffff0)), x19);
            if ((int)((MEM32(this + 0x28) - 1)) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A1F88;
            memset(((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)((MEM32(this + 0x28) - 1)))) + 0x20), 0, x19);
            if (MEM32(this + 0x28) < 1) {
                x25 = x19;
                x26 = (sp - ((x19 + 15) & 0x1fffffff0));
                goto L_17A1F34;
            }
            if (MEM32(this + 0x28) == index) {
                x25 = x19;
                x26 = (sp - ((x19 + 15) & 0x1fffffff0));
                goto L_17A1F34;
            }
            local_b90 = (sp - ((x19 + 15) & 0x1fffffff0));
            local_bb0 = index;
            local_b80 = this;
            x22 = index;
            x25 = x19;
            x26 = (sp - ((x8 + 15) & 0x1fffffff0));
            x27 = (sp - ((x8 + 15) & 0x1fffffff0));
            L_17A198C:
            local_b70 = x26;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78), (sp - ((x19 + 15) & 0x1fffffff0)), (x29 - 0x70), x26, x5, x6, x7);
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A1F8C;
            }
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A1F88;
            }
            local_b70 = x27;
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)((((index - 1) < 0 ? index : (index - 1)) >>s 1)))) + 0x20), (x29 - 0x70), x27, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_17A1F8C;
            }
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80);
                x19 = MEM64(this + 0x18);
                x21 = x25;
                x23 = (int)((((index - 1) < 0 ? index : (index - 1)) >>s 1));
                x24 = MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88));
                x25 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88);
                x28 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_17A1A3C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80));
            x19 = MEM64(this + 0x18);
            x21 = x25;
            x23 = (int)((((index - 1) < 0 ? index : (index - 1)) >>s 1));
            x24 = MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88));
            x25 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88);
            x28 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
            L_17A1A3C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_17A1A4C;
            x26 = MEM64(x26);
            L_17A1A4C:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80);
                goto L_17A1A64;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80));
            L_17A1A64:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x8 = x27;
                goto L_17A1A74;
            }
            x8 = MEM64(x27);
            L_17A1A74:
            local_b70 = x26;
            local_b68 = x8;
            t3 = INDIRECT_CALL(MEM64(x25 + 0x10))(x24, x25, x19, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
            if (local_b5c <= 0) {
                x0 = t3;
                goto L_17A1B58;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_17A1F8C;
            }
            if (x28 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A1F88;
            }
            memcpy((sp - ((x19 + 15) & 0x1fffffff0)), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * x23)) + 0x20), x21);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A1F88;
            memcpy(((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)(index))) + 0x20), (sp - ((x19 + 15) & 0x1fffffff0)), x21);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70);
                x19 = MEM64(this + 0x20);
                x21 = (sp - ((x19 + 15) & 0x1fffffff0));
                x23 = (int)(index);
                x24 = this;
                x25 = x21;
                x26 = (sp - ((x8 + 15) & 0x1fffffff0));
                goto L_17A1B28;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70));
            x19 = MEM64(this + 0x20);
            x21 = (sp - ((x19 + 15) & 0x1fffffff0));
            x23 = (int)(index);
            x25 = x21;
            x26 = (sp - ((x8 + 15) & 0x1fffffff0));
            L_17A1B28:
            if (index >= MEM32(x19 + 0x18)) goto L_17A1F88;
            il2cpp_helper_0xB0E908(x0);
            x22 = x28;
            goto L_17A198C;
            L_17A1B58:
            if (x22 != index) {
                x23 = this;
                x25 = x21;
                goto L_17A1EAC;
            }
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x25 = x21;
                x26 = index;
                goto L_17A1E98;
            }
            x8 = MEM32(this + 0x28);
            L_17A1B80:
            if (1 >= (x8 - 1)) {
                x22 = 1;
                goto L_17A1CC8;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A1F8C;
            if (1 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A1F88;
            local_b70 = (sp - ((x8 + 15) & 0x1fffffff0));
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * 1)) + 0x20), (x29 - 0x70), (sp - ((x8 + 15) & 0x1fffffff0)), x5, x6, x7);
            if (MEM64(this + 0x20) == 0) {
                x0 = t4;
                goto L_17A1F8C;
            }
            if (2 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t4;
                goto L_17A1F88;
            }
            local_b70 = x27;
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * 2)) + 0x20), (x29 - 0x70), x27, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t5;
                goto L_17A1F8C;
            }
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80);
                x19 = MEM64(this + 0x18);
                x22 = 1;
                x24 = MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88));
                x25 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88);
                x28 = 2;
                goto L_17A1C5C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80));
            x19 = MEM64(this + 0x18);
            x22 = 1;
            x24 = MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88));
            x25 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88);
            x28 = 2;
            L_17A1C5C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x23 = (sp - ((x8 + 15) & 0x1fffffff0));
                goto L_17A1C70;
            }
            x23 = MEM64((sp - ((x8 + 15) & 0x1fffffff0)));
            L_17A1C70:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80);
                goto L_17A1C88;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80));
            L_17A1C88:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x8 = x27;
                goto L_17A1C98;
            }
            x8 = MEM64(x27);
            L_17A1C98:
            local_b70 = x23;
            local_b68 = x8;
            t6 = INDIRECT_CALL(MEM64(x25 + 0x10))(x24, x25, x19, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
            x0 = t6;
            x22 = (local_b5c >= 0 ? x22 : x28);
            x23 = this;
            L_17A1CC8:
            if (MEM64(this + 0x20) == 0) goto L_17A1F8C;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A1F88;
            local_b70 = (sp - ((x8 + 15) & 0x1fffffff0));
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)(x22))) + 0x20), (x29 - 0x70), (sp - ((x8 + 15) & 0x1fffffff0)), x5, x6, x7);
            local_b70 = x27;
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x78), (sp - ((x19 + 15) & 0x1fffffff0)), (x29 - 0x70), x27, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t8;
                goto L_17A1F8C;
            }
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80);
                x19 = MEM64(this + 0x18);
                x24 = MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88));
                x25 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88);
                x28 = (int)(x22);
                goto L_17A1D64;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80));
            x19 = MEM64(this + 0x18);
            x24 = MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88));
            x25 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x88);
            x28 = (int)(x22);
            L_17A1D64:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x23 = (sp - ((x8 + 15) & 0x1fffffff0));
                goto L_17A1D78;
            }
            x23 = MEM64((sp - ((x8 + 15) & 0x1fffffff0)));
            L_17A1D78:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80);
                goto L_17A1D90;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x80));
            L_17A1D90:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
                x8 = x27;
                goto L_17A1DA0;
            }
            x8 = MEM64(x27);
            L_17A1DA0:
            local_b70 = x23;
            local_b68 = x8;
            t9 = INDIRECT_CALL(MEM64(x25 + 0x10))(x24, x25, x19, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
            if (local_b5c < 1) goto L_17A1EA0;
            if (MEM64(this + 0x20) == 0) {
                x0 = t9;
                goto L_17A1F8C;
            }
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t9;
                goto L_17A1F88;
            }
            memcpy((sp - ((x19 + 15) & 0x1fffffff0)), ((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * x28)) + 0x20), x21);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A1F88;
            memcpy(((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)(index))) + 0x20), (sp - ((x19 + 15) & 0x1fffffff0)), x21);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70);
                x19 = MEM64(this + 0x20);
                x23 = (int)(index);
                x25 = x21;
                goto L_17A1E50;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70));
            x19 = MEM64(this + 0x20);
            x23 = (int)(index);
            x25 = x21;
            L_17A1E50:
            if (index >= MEM32(x19 + 0x18)) goto L_17A1F88;
            il2cpp_helper_0xB0E908(x0);
            if (x22 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x23 = this;
                x26 = x22;
                x8 = MEM32(this + 0x28);
                goto L_17A1B80;
            }
            goto L_17A1EAC;
            L_17A1E98:
            x22 = x26;
            goto L_17A1EAC;
            L_17A1EA0:
            x22 = x26;
            x25 = x21;
            L_17A1EAC:
            memcpy((sp - ((x19 + 15) & 0x1fffffff0)), (sp - ((x19 + 15) & 0x1fffffff0)), x25);
            if (MEM64(this + 0x20) == 0) goto L_17A1F8C;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A1F88;
            memcpy(((MEM64(this + 0x20) + (MEM32(MEM64(MEM64(this + 0x20)) + 0x100) * (int)(x22))) + 0x20), (sp - ((x19 + 15) & 0x1fffffff0)), x25);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70);
                x19 = MEM64(this + 0x20);
                x21 = (int)(x22);
                x26 = (sp - ((x19 + 15) & 0x1fffffff0));
                goto L_17A1F0C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x70));
            x19 = MEM64(this + 0x20);
            x21 = (int)(x22);
            x26 = (sp - ((x19 + 15) & 0x1fffffff0));
            L_17A1F0C:
            if (x22 >= MEM32(x19 + 0x18)) goto L_17A1F88;
            il2cpp_helper_0xB0E908(x0);
            L_17A1F34:
            memcpy(x26, (sp - ((x19 + 15) & 0x1fffffff0)), x25);
            memcpy(x2, x26, x25);
            if (MEM64(x8 + 0x28) != MEM64(x8 + 0x28)) goto L_17A1F90;
            return x0;
            L_17A1F88:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A1F8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_17A1F90:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.RemoveAt
        // RVA: 0x17A2EE0 Offset: 0x17A2EE0
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_a8 = 0;
            local_b0 = 0;
            local_a0 = 0;
            local_80 = 0;
            local_88 = 0;
            local_90 = 0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A31F8;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A31F4;
            local_b0 = MEM64(x11 + 0x30);
            local_a0 = MEM64(x11 + 0x20);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A31F4;
            local_90 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x30);
            local_80 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20) = 0;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28) = 0;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x30) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = x8;
                goto L_17A31C4;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = x8;
                goto L_17A31C4;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A31F8;
            f8 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x34);
            x19 = x8;
            x20 = this;
            x21 = index;
            x22 = index;
            x23 = 0x18;
            x8 = MEM64(this + 0x20);
            x9 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x30);
            L_17A2F9C:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_17A31F4;
            if (MEM64(this + 0x18) == 0) goto L_17A31F8;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x24 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_17A3040;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A31F8;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A31F4;
            }
            local_70 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            local_60 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A31F4;
            }
            MEM64(MEM64(this + 0x20) + 0x30) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
            MEM64(MEM64(this + 0x20) + 0x20) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x20);
            if (MEM64(this + 0x20) != 0) {
                x0 = t1;
                x22 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                x9 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x23)) + 0x30);
                goto L_17A2F9C;
            }
            x0 = t1;
            goto L_17A31F8;
            L_17A3040:
            if (x22 != index) goto L_17A3174;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_17A3170;
            x23 = 0x18;
            x8 = MEM32(this + 0x28);
            L_17A3060:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x22 = ((int)((index << 1)) | 1);
                goto L_17A30C8;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A31F8;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A31F4;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A31F4;
            if (MEM64(this + 0x18) == 0) goto L_17A31F8;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x22 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_17A30C8:
            if (MEM64(this + 0x20) == 0) goto L_17A31F8;
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A31F4;
            if (MEM64(this + 0x18) == 0) goto L_17A31F8;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_17A3170;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_17A31F8;
            }
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A31F4;
            }
            local_50 = MEM64((MEM64(this + 0x20) + ((int)(x22) * x23)) + 0x30);
            local_40 = MEM64((MEM64(this + 0x20) + ((int)(x22) * x23)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A31F4;
            }
            MEM64(MEM64(this + 0x20) + 0x30) = MEM64((MEM64(this + 0x20) + ((int)(x22) * x23)) + 0x30);
            MEM64(MEM64(this + 0x20) + 0x20) = MEM64((MEM64(this + 0x20) + ((int)(x22) * x23)) + 0x20);
            if (x22 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x0 = t3;
                x21 = x22;
                x24 = (int)(x22);
                x8 = MEM32(this + 0x28);
                goto L_17A3060;
            }
            x0 = t3;
            goto L_17A3174;
            L_17A3170:
            x22 = x21;
            L_17A3174:
            local_20 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_30 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x30);
            if (MEM64(this + 0x20) == 0) goto L_17A31F8;
            local_0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_10 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x30);
            if (x22 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A31F4;
            MEM32(MEM64(this + 0x20) + 0x30) = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x30);
            MEM64(MEM64(this + 0x20) + 0x20) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM32(MEM64(this + 0x20) + 0x34) = f8;
            L_17A31C4:
            MEM64(x19 + 0x10) = MEM64(x11 + 0x30);
            MEM64(x19) = MEM64(x11 + 0x20);
            return x0;
            L_17A31F4:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A31F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.RemoveAt
        // RVA: 0x17A4138 Offset: 0x17A4138
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_e0 = 0;
            local_c0 = f0;
            local_c8 = f0;
            local_a0 = f0;
            local_a8 = f0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A4464;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A4460;
            local_e0 = MEM64(x11 + 0x40);
            local_c0 = MEM64(x11 + 0x20);
            local_c8 = MEM64(x11 + 0x28);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A4460;
            local_a0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_a8 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20) = f2;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28) = f2;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x40) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = x8;
                goto L_17A4430;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = x8;
                goto L_17A4430;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A4464;
            f8 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x40);
            x19 = x8;
            x20 = this;
            x21 = index;
            x22 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x44);
            x23 = index;
            x24 = 0x28;
            x8 = MEM64(this + 0x20);
            x9 = MEM64(this + 0x20);
            L_17A41F4:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_17A4460;
            if (MEM64(this + 0x18) == 0) goto L_17A4464;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x25 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_17A42A4;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A4464;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A4460;
            }
            local_90 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x40);
            local_70 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            local_78 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x28);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A4460;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x40) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x40);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28), 0);
            if (MEM64(this + 0x20) != 0) {
                x23 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                goto L_17A41F4;
            }
            goto L_17A4464;
            L_17A42A4:
            if (x23 != index) goto L_17A43E4;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_17A43E0;
            x24 = 0x28;
            x8 = MEM32(this + 0x28);
            L_17A42C4:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x23 = ((int)((index << 1)) | 1);
                goto L_17A432C;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A4464;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A4460;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A4460;
            if (MEM64(this + 0x18) == 0) goto L_17A4464;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x23 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_17A432C:
            if (MEM64(this + 0x20) == 0) goto L_17A4464;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A4460;
            if (MEM64(this + 0x18) == 0) goto L_17A4464;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_17A43E0;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_17A4464;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A4460;
            }
            local_60 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x40);
            local_40 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            local_48 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x28);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A4460;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x40) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x40);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28), 0);
            if (x23 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x21 = x23;
                x25 = (int)(x23);
                x8 = MEM32(this + 0x28);
                goto L_17A42C4;
            }
            goto L_17A43E4;
            L_17A43E0:
            x23 = x21;
            L_17A43E4:
            local_20 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_28 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            if (MEM64(this + 0x20) == 0) goto L_17A4464;
            local_0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_8 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A4460;
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x40) = f8;
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x44) = x22;
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x20) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x28) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x23) * 0x28)) + 0x28), 0);
            L_17A4430:
            MEM64(x19 + 0x20) = MEM64(x11 + 0x40);
            MEM64(x19) = MEM64(x11 + 0x20);
            MEM64(x19 + 0x8) = MEM64(x11 + 0x28);
            return x0;
            L_17A4460:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A4464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.RemoveAt
        // RVA: 0x17A5300 Offset: 0x17A5300
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_88 = 0;
            local_90 = 0;
            local_80 = 0;
            local_a0 = f0;
            local_a8 = f0;
            local_98 = 0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A55F0;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A55EC;
            local_a0 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
            local_a8 = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A55EC;
            MEM64((sp + 0x80) + 0xC) = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x2C);
            local_80 = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x20);
            MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x20) = f2;
            MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x28) = f2;
            if (MEM32(this + 0x28) < 1) {
                x19 = x8;
                goto L_17A55C4;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = x8;
                goto L_17A55C4;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A55F0;
            f8 = MEM32((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x3C);
            x19 = x8;
            x20 = this;
            x21 = index;
            x22 = (sp + 0x80);
            x23 = index;
            x8 = MEM64(this + 0x20);
            x9 = MEM64(this + 0x20);
            L_17A53BC:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_17A55EC;
            if (MEM64(this + 0x18) == 0) goto L_17A55F0;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x24 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_17A5450;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A55F0;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A55EC;
            }
            local_60 = MEM64((MEM64(this + 0x20) + ((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF)) + 0x20);
            local_68 = MEM64((MEM64(this + 0x20) + ((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF)) + 0x28);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A55EC;
            }
            MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20) = MEM64((MEM64(this + 0x20) + ((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF)) + 0x20);
            MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28) = MEM64((MEM64(this + 0x20) + ((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF)) + 0x28);
            if (MEM64(this + 0x20) != 0) {
                x0 = t1;
                x23 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                x9 = (int)(index);
                goto L_17A53BC;
            }
            x0 = t1;
            goto L_17A55F0;
            L_17A5450:
            if (x23 != index) goto L_17A5574;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_17A5570;
            x8 = MEM32(this + 0x28);
            L_17A546C:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x23 = ((int)((index << 1)) | 1);
                goto L_17A54D8;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A55F0;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A55EC;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A55EC;
            if (MEM64(this + 0x18) == 0) goto L_17A55F0;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x23 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_17A54D8:
            if (MEM64(this + 0x20) == 0) goto L_17A55F0;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A55EC;
            if (MEM64(this + 0x18) == 0) goto L_17A55F0;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_17A5570;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_17A55F0;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A55EC;
            }
            local_40 = MEM64((MEM64(this + 0x20) + (int)(x23)) + 0x20);
            local_48 = MEM64((MEM64(this + 0x20) + (int)(x23)) + 0x28);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A55EC;
            }
            MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20) = MEM64((MEM64(this + 0x20) + (int)(x23)) + 0x20);
            MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28) = MEM64((MEM64(this + 0x20) + (int)(x23)) + 0x28);
            if (x23 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x0 = t3;
                x10 = (MEM64(this + 0x20) + (int)(x23));
                x21 = x23;
                x24 = (int)(x23);
                x8 = MEM32(this + 0x28);
                goto L_17A546C;
            }
            x0 = t3;
            goto L_17A5574;
            L_17A5570:
            x23 = x21;
            L_17A5574:
            local_20 = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x20);
            local_2c = MEM64(x22 + 0xC);
            if (MEM64(this + 0x20) == 0) goto L_17A55F0;
            local_0 = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x20);
            local_c = MEM64(x22 + 0xC);
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A55EC;
            MEM64((MEM64(this + 0x20) + (int)(x23)) + 0x2C) = MEM64(x22 + 0xC);
            MEM64((MEM64(this + 0x20) + (int)(x23)) + 0x20) = MEM64((MEM64(this + 0x20) + (int)((MEM32(this + 0x28) - 1))) + 0x20);
            MEM32((MEM64(this + 0x20) + (int)(x23)) + 0x3C) = f8;
            L_17A55C4:
            MEM64(x19) = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x20);
            MEM64(x19 + 0x8) = MEM64((MEM64(this + 0x20) + (int)(index)) + 0x28);
            return x0;
            L_17A55EC:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A55F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.RemoveAt
        // RVA: 0x17A65D4 Offset: 0x17A65D4
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_140 = 0;
            local_120 = f0;
            local_128 = f0;
            local_100 = f0;
            local_108 = f0;
            local_e0 = f0;
            local_e8 = f0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A6958;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A6954;
            local_140 = MEM64(x11 + 0x50);
            local_120 = MEM64(x11 + 0x30);
            local_128 = MEM64(x11 + 0x38);
            local_110 = MEM64(x11 + 0x20);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6954;
            local_f0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x30);
            local_f8 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x38);
            local_e0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20) = f3;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28) = f3;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x40) = f3;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x50) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = x8;
                goto L_17A691C;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = x8;
                goto L_17A691C;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A6958;
            f8 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x50);
            x19 = x8;
            x20 = this;
            x21 = index;
            x22 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x54);
            x23 = index;
            x24 = 0x38;
            x8 = MEM64(this + 0x20);
            x9 = MEM64(this + 0x20);
            L_17A66A8:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_17A6954;
            if (MEM64(this + 0x18) == 0) goto L_17A6958;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x25 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_17A6768;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A6958;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A6954;
            }
            local_b0 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x30);
            local_b8 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x38);
            local_d0 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x50);
            local_a0 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A6954;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x50) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x50);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x30) = local_a8;
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x38) = local_c0;
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28), 0);
            if (MEM64(this + 0x20) != 0) {
                x23 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                goto L_17A66A8;
            }
            goto L_17A6958;
            L_17A6768:
            if (x23 != index) goto L_17A68B8;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_17A68B4;
            x24 = 0x38;
            x8 = MEM32(this + 0x28);
            L_17A6788:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x23 = ((int)((index << 1)) | 1);
                goto L_17A67F0;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A6958;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6954;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6954;
            if (MEM64(this + 0x18) == 0) goto L_17A6958;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x23 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_17A67F0:
            if (MEM64(this + 0x20) == 0) goto L_17A6958;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6954;
            if (MEM64(this + 0x18) == 0) goto L_17A6958;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_17A68B4;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_17A6958;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A6954;
            }
            local_70 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x30);
            local_78 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x38);
            local_90 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x50);
            local_60 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A6954;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x50) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x50);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x30) = local_68;
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x38) = local_80;
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x28), 0);
            if (x23 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x21 = x23;
                x25 = (int)(x23);
                x8 = MEM32(this + 0x28);
                goto L_17A6788;
            }
            goto L_17A68B8;
            L_17A68B4:
            x23 = x21;
            L_17A68B8:
            local_30 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_38 = f0;
            local_50 = f0;
            if (MEM64(this + 0x20) == 0) goto L_17A6958;
            local_0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            local_8 = f0;
            local_20 = f0;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A6954;
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x38)) + 0x50) = f8;
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x38)) + 0x54) = x22;
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x38)) + 0x30) = f0;
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x38)) + 0x38) = f0;
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x38)) + 0x20) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x23) * 0x38)) + 0x28), 0);
            L_17A691C:
            MEM64(x19 + 0x30) = MEM64(x11 + 0x50);
            MEM64(x19 + 0x10) = MEM64(x11 + 0x30);
            MEM64(x19 + 0x18) = MEM64(x11 + 0x38);
            MEM64(x19) = MEM64(x11 + 0x20);
            return x0;
            L_17A6954:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A6958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.RemoveAt
        // RVA: 0x17A7864 Offset: 0x17A7864
        private PriorityQueueItem<TValue, TPriority> RemoveAt(int index)
        {
            local_78 = 0;
            local_80 = 0;
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            if (MEM64(this + 0x20) == 0) {
                x0 = this;
                x1 = index;
                goto L_17A7B88;
            }
            if (MEM32(MEM64(this + 0x20) + 0x18) <= index) goto L_17A7B84;
            local_80 = MEM64(x11 + 0x30);
            local_70 = MEM64(x11 + 0x20);
            MEM32(this + 0x28) = (MEM32(this + 0x28) - 1);
            if ((MEM32(this + 0x28) - 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A7B84;
            local_60 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20) = 0;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x28) = 0;
            MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x30) = 0;
            if (MEM32(this + 0x28) < 1) {
                x19 = x8;
                goto L_17A7B54;
            }
            if (MEM32(this + 0x28) == index) {
                x19 = x8;
                goto L_17A7B54;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A7B88;
            f8 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x30);
            x19 = x8;
            x20 = this;
            x21 = index;
            x22 = MEM32(MEM32(MEM64(this + 0x20) + 0x18) + 0x34);
            x23 = index;
            x24 = 0x18;
            x8 = MEM64(this + 0x20);
            x9 = MEM64(this + 0x20);
            L_17A7918:
            if ((((index - 1) < 0 ? index : (index - 1)) >>s 1) >= MEM32(x8 + 0x18)) goto L_17A7B84;
            if (MEM64(this + 0x18) == 0) goto L_17A7B88;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t1 <= 0) {
                x0 = t1;
                x25 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                goto L_17A79C8;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_17A7B88;
            }
            if (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A7B84;
            }
            local_50 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x30);
            local_40 = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t1;
                goto L_17A7B84;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x30) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + (((((index - 1) < 0 ? index : (index - 1)) >> 1) & 0x7FFFFFFF) * x24)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (MEM64(this + 0x20) != 0) {
                x23 = (((index - 1) < 0 ? index : (index - 1)) >>s 1);
                x8 = MEM64(this + 0x20);
                goto L_17A7918;
            }
            goto L_17A7B88;
            L_17A79C8:
            if (x23 != index) goto L_17A7B08;
            if (index >= (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) goto L_17A7B04;
            x24 = 0x18;
            x8 = MEM32(this + 0x28);
            L_17A79E8:
            if (((int)((index << 1)) | 1) >= (x8 - 1)) {
                x23 = ((int)((index << 1)) | 1);
                goto L_17A7A50;
            }
            if (MEM64(this + 0x20) == 0) goto L_17A7B88;
            if (((int)((index << 1)) | 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A7B84;
            if ((((int)((index << 1)) | 1) + 1) >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A7B84;
            if (MEM64(this + 0x18) == 0) goto L_17A7B88;
            t2 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x23 = (t2 >= 0 ? ((int)((index << 1)) | 1) : (((int)((index << 1)) | 1) + 1));
            L_17A7A50:
            if (MEM64(this + 0x20) == 0) goto L_17A7B88;
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A7B84;
            if (MEM64(this + 0x18) == 0) goto L_17A7B88;
            t3 = INDIRECT_CALL(MEM64(MEM64(this + 0x18) + 0x18))(MEM64(MEM64(this + 0x18) + 0x40), MEM64(MEM64(this + 0x18) + 0x28), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x0 = t3;
                goto L_17A7B04;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_17A7B88;
            }
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A7B84;
            }
            local_30 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x30);
            local_20 = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            if (index >= MEM32(MEM64(this + 0x20) + 0x18)) {
                x0 = t3;
                goto L_17A7B84;
            }
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x30) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x30);
            MEM64((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20) = MEM64((MEM64(this + 0x20) + ((int)(x23) * x24)) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(index) * x24)) + 0x20), 0);
            if (x23 < (MEM32(this + 0x28) < 0 ? (MEM32(this + 0x28) + 1) : MEM32(this + 0x28))) {
                x21 = x23;
                x25 = (int)(x23);
                x8 = MEM32(this + 0x28);
                goto L_17A79E8;
            }
            goto L_17A7B08;
            L_17A7B04:
            x23 = x21;
            L_17A7B08:
            local_10 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            if (MEM64(this + 0x20) == 0) goto L_17A7B88;
            local_0 = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            if (x23 >= MEM32(MEM64(this + 0x20) + 0x18)) goto L_17A7B84;
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x30) = f8;
            MEM64((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x20) = MEM64(MEM32(MEM64(this + 0x20) + 0x18) + 0x20);
            MEM32((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x34) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(this + 0x20) + ((int)(x23) * 0x18)) + 0x20), 0);
            L_17A7B54:
            MEM64(x19 + 0x10) = MEM64(x11 + 0x30);
            MEM64(x19) = MEM64(x11 + 0x20);
            return x0;
            L_17A7B84:
            il2cpp_helper_0xB0EBC8(x0);
            L_17A7B88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private IEnumerator System.Collections.IEnumerable.GetEnumerator() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x179A1B4 Offset: 0x179A1B4
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<object, int>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x179B150 Offset: 0x179B150
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<object, int>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<object, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x179C10C Offset: 0x179C10C
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<object, float>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x179D33C Offset: 0x179D33C
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<RearmItem, float>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x179E5A4 Offset: 0x179E5A4
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x179F7D4 Offset: 0x179F7D4
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x17A1F94 Offset: 0x17A1F94
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x118) + 0x10))(MEM64(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x118)), MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x118), this, 0, (sp + 8), x5, x6, x7);
            return local_8;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x17A31FC Offset: 0x17A31FC
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x17A4468 Offset: 0x17A4468
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x17A55F4 Offset: 0x17A55F4
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x17A695C Offset: 0x17A695C
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.GetEnumerator(this); // tail call
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.System.Collections.IEnumerable.GetEnumerator
        // RVA: 0x17A7B8C Offset: 0x17A7B8C
        private IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.GetEnumerator(this); // tail call
        }

        public void CopyTo(Array array, int index) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.CopyTo
        // RVA: 0x179A1C4 Offset: 0x179A1C4
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_179A1FC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_179A1FC:
            if (array == 0) goto L_179A220;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_179A224;
            il2cpp_helper_0xB0EE7C(array);
            L_179A220:
            L_179A224:
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, int>.CopyTo
        // RVA: 0x179B160 Offset: 0x179B160
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_179B198;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_179B198:
            if (array == 0) goto L_179B1BC;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_179B1C0;
            il2cpp_helper_0xB0EE7C(array);
            L_179B1BC:
            L_179B1C0:
            Pixelfactor.IP.PriorityQueue<object, int>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<object, float>.CopyTo
        // RVA: 0x179C11C Offset: 0x179C11C
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_179C154;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_179C154:
            if (array == 0) goto L_179C178;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_179C17C;
            il2cpp_helper_0xB0EE7C(array);
            L_179C178:
            L_179C17C:
            Pixelfactor.IP.PriorityQueue<object, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.CopyTo
        // RVA: 0x179D34C Offset: 0x179D34C
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_179D384;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_179D384:
            if (array == 0) goto L_179D3A8;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_179D3AC;
            il2cpp_helper_0xB0EE7C(array);
            L_179D3A8:
            L_179D3AC:
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.CopyTo
        // RVA: 0x179E5B4 Offset: 0x179E5B4
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_179E5EC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_179E5EC:
            if (array == 0) goto L_179E610;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_179E614;
            il2cpp_helper_0xB0EE7C(array);
            L_179E610:
            L_179E614:
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.CopyTo
        // RVA: 0x179F7E4 Offset: 0x179F7E4
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_179F81C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_179F81C:
            if (array == 0) goto L_179F840;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_179F844;
            il2cpp_helper_0xB0EE7C(array);
            L_179F840:
            L_179F844:
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
        // RVA: 0x17A1FCC Offset: 0x17A1FCC
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x120);
                x2 = index;
                x20 = this;
                x21 = MEM64(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x120));
                x22 = index;
                x23 = array;
                x24 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                x8 = MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132);
                goto L_17A2014;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x19 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x120);
            x21 = MEM64(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x120));
            x24 = x0;
            L_17A2014:
            if (array == 0) goto L_17A2034;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_17A2038;
            il2cpp_helper_0xB0EE7C(array);
            L_17A2034:
            x0 = 0;
            L_17A2038:
            local_1c = index;
            local_0 = x0;
            local_8 = (sp + 0x1c);
            t1 = INDIRECT_CALL(MEM64(x19 + 0x10))(x21, x19, this, sp, (sp + 0x1c), x5, x6, x7);
            return;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.CopyTo
        // RVA: 0x17A320C Offset: 0x17A320C
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_17A3244;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_17A3244:
            if (array == 0) goto L_17A3268;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_17A326C;
            il2cpp_helper_0xB0EE7C(array);
            L_17A3268:
            L_17A326C:
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.CopyTo
        // RVA: 0x17A4478 Offset: 0x17A4478
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_17A44B0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_17A44B0:
            if (array == 0) goto L_17A44D4;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_17A44D8;
            il2cpp_helper_0xB0EE7C(array);
            L_17A44D4:
            L_17A44D8:
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.CopyTo
        // RVA: 0x17A5604 Offset: 0x17A5604
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_17A563C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_17A563C:
            if (array == 0) goto L_17A5660;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_17A5664;
            il2cpp_helper_0xB0EE7C(array);
            L_17A5660:
            L_17A5664:
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.CopyTo
        // RVA: 0x17A696C Offset: 0x17A696C
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_17A69A4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_17A69A4:
            if (array == 0) goto L_17A69C8;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_17A69CC;
            il2cpp_helper_0xB0EE7C(array);
            L_17A69C8:
            L_17A69CC:
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.CopyTo
        // RVA: 0x17A7B9C Offset: 0x17A7B9C
        public void CopyTo(Array array, int index)
        {
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58) + 0x132) & 1) != 0) {
                x19 = index;
                x2 = index;
                x20 = array;
                x21 = this;
                x22 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58);
                goto L_17A7BD4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x58));
            x22 = x0;
            L_17A7BD4:
            if (array == 0) goto L_17A7BF8;
            il2cpp_helper_0xB0EA84(array);
            if (x0 != 0) goto L_17A7BFC;
            il2cpp_helper_0xB0EE7C(array);
            L_17A7BF8:
            L_17A7BFC:
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.CopyTo(this, 0, index); // tail call
            return;
        }

        public bool get_IsSynchronized() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.get_IsSynchronized
        // RVA: 0x179A23C Offset: 0x179A23C
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<object, int>.get_IsSynchronized
        // RVA: 0x179B1D8 Offset: 0x179B1D8
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<object, float>.get_IsSynchronized
        // RVA: 0x179C194 Offset: 0x179C194
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.get_IsSynchronized
        // RVA: 0x179D3C4 Offset: 0x179D3C4
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.get_IsSynchronized
        // RVA: 0x179E62C Offset: 0x179E62C
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.get_IsSynchronized
        // RVA: 0x179F85C Offset: 0x179F85C
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_IsSynchronized
        // RVA: 0x17A2078 Offset: 0x17A2078
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.get_IsSynchronized
        // RVA: 0x17A3284 Offset: 0x17A3284
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.get_IsSynchronized
        // RVA: 0x17A44F0 Offset: 0x17A44F0
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.get_IsSynchronized
        // RVA: 0x17A567C Offset: 0x17A567C
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.get_IsSynchronized
        // RVA: 0x17A69E4 Offset: 0x17A69E4
        public bool get_IsSynchronized()
        {
            return 0;
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.get_IsSynchronized
        // RVA: 0x17A7C14 Offset: 0x17A7C14
        public bool get_IsSynchronized()
        {
            return 0;
        }

        public object get_SyncRoot() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueue<MineSearchSectorItem, float>.get_SyncRoot
        // RVA: 0x179A244 Offset: 0x179A244
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_179A25C;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_179A25C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, int>.get_SyncRoot
        // RVA: 0x179B1E0 Offset: 0x179B1E0
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_179B1F8;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_179B1F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<object, float>.get_SyncRoot
        // RVA: 0x179C19C Offset: 0x179C19C
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_179C1B4;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_179C1B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<RearmItem, float>.get_SyncRoot
        // RVA: 0x179D3CC Offset: 0x179D3CC
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_179D3E4;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_179D3E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<UnitSearchSectorItem, float>.get_SyncRoot
        // RVA: 0x179E634 Offset: 0x179E634
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_179E64C;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_179E64C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.get_SyncRoot
        // RVA: 0x179F864 Offset: 0x179F864
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_179F87C;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_179F87C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_SyncRoot
        // RVA: 0x17A2080 Offset: 0x17A2080
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_17A2098;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_17A2098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<AdvPathfinder.SectorPathNode, float>.get_SyncRoot
        // RVA: 0x17A328C Offset: 0x17A328C
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_17A32A4;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_17A32A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.get_SyncRoot
        // RVA: 0x17A44F8 Offset: 0x17A44F8
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_17A4510;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_17A4510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<NpcPathfinder.SectorPathNode, float>.get_SyncRoot
        // RVA: 0x17A5684 Offset: 0x17A5684
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_17A569C;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_17A569C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<PathFinder.SectorPathNode, float>.get_SyncRoot
        // RVA: 0x17A69EC Offset: 0x17A69EC
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_17A6A04;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_17A6A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.get_SyncRoot
        // RVA: 0x17A7C1C Offset: 0x17A7C1C
        public object get_SyncRoot()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_17A7C34;
            }
            return System.Array.get_SyncRoot(MEM64(this + 0x20)); // tail call
            L_17A7C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
