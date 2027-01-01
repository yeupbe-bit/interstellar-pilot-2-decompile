// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1865
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class MineSearchOperation
    {
        // ---- Fields ----
        private float bestMineScore; // 0x10
        private float bestMineDistance; // 0x14
        private bool hasFinished; // 0x18
        private Unit result; // 0x20
        private Queue<MineSearchOperationItem> searchItems; // 0x28
        private TradeSearchFleetStats <FleetStats>k__BackingField; // 0x30
        private int searchItemsInitialCount; // 0x38
        private HashSet<int> searchedSectors; // 0x40
        private PriorityQueue<MineSearchSectorItem, float> remainingSectorsToSearch; // 0x48
        private MineSearchSectorItem currentSectorItem; // 0x50
        private Sector startSector; // 0x70
        private Vector3 startPosition; // 0x78
        private Faction faction; // 0x88
        private int maxJumpDistance; // 0x90

        // ---- Methods ----

        // RVA: 0x208DEA8 Offset: 0x208DEA8
        public TradeSearchFleetStats get_FleetStats()
        {
            return this.<FleetStats>k__BackingField;
        }

        // RVA: 0x208DEB0 Offset: 0x208DEB0
        public void set_FleetStats(TradeSearchFleetStats value)
        {
            this.<FleetStats>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x208DEB8 Offset: 0x208DEB8
        public void Initialise(Sector startSector, Vector3 startPosition, Faction faction, int maxJumpDistance)
        {
            this.hasFinished = 0;
            this.bestMineScore = f0;
            this.result = 0;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0);
            this.searchItemsInitialCount = 0;
            this.startSector = startSector;
            IL2CPP_WRITE_BARRIER((this + 0x70), startSector);
            this.faction = startPosition;
            MEM64((this + 0x88) - 0x10) = f0;
            MEM64((this + 0x88) - 0x8) = f1;
            MEM32((this + 0x88) - 0x8) = f2;
            MEM32((this + 0x88) + 0x8) = faction;
            IL2CPP_WRITE_BARRIER((this + 0x88), startPosition); // tail call
            return;
        }

        // RVA: 0x208DF44 Offset: 0x208DF44
        public void InitialiseAndStartSearch(Sector startSector, Vector3 startPosition, Faction faction, int maxJumpDistance)
        {
            if ((*(0x3B0B830) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = this;
                x20 = faction;
                x21 = startPosition;
                x22 = startSector;
                x4 = maxJumpDistance;
                goto L_208DF94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<MineSearchOperationItem>.get_Count()));
            *(0x3B0B830) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_208DF94:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.Initialise(this, startSector, startPosition, faction, x4);
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.PopulateSearchItems(this);
            if (this.searchItems == 0) goto L_208E000;
            if (MEM32(this.searchItems + 0x20) == 0) goto L_208DFE4;
            return;
            L_208DFE4:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.OnNoMoreSearchItems(this); // tail call
            return;
            L_208E000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208E004 Offset: 0x208E004
        public void PopulateSearchItems()
        {
            if ((*(0x3B0B831) & 1) != 0) {
                x19 = this;
                goto L_208E04C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<MineSearchOperationItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<MineSearchOperationItem>.get_Count()));
            *(0x3B0B831) = 1;
            L_208E04C:
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_208E0F0;
            }
            System.Collections.Generic.Queue<MineSearchOperationItem>.Clear(this.searchItems);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.startSector;
                goto L_208E080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.startSector;
            L_208E080:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_208E0D0;
            }
            local_20 = f0;
            local_28 = f0;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchSectorItem.ctor((sp + 0x20), this.startSector, 0, 0, x4);
            local_0 = f0;
            local_8 = f0;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.StartSearchItem(this, sp);
            L_208E0D0:
            if (this.searchItems == 0) goto L_208E0F0;
            this.searchItemsInitialCount = MEM32(this.searchItems + 0x20);
            return;
            L_208E0F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208E1F0 Offset: 0x208E1F0
        private void StartSearchItem(MineSearchSectorItem item)
        {
            if ((*(0x3B0B832) & 1) != 0) {
                x1 = item;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = item;
                goto L_208E2DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<MineSearchOperationItem>.Enqueue()));
            *(0x3B0B832) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_208E2DC:
            local_88 = 0;
            local_90 = 0;
            local_80 = 0;
            local_c8 = 0;
            local_60 = f0;
            local_68 = f0;
            local_50 = 0;
            local_58 = 0;
            local_30 = f0;
            local_38 = f0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_208E30C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.faction;
            L_208E30C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_208E5C0;
            this.currentSectorItem = MEM64(item);
            MEM64(this + 0x58) = MEM64(item + 0x8);
            IL2CPP_WRITE_BARRIER((this + 0x50), 0);
            if (this.currentSectorItem == 0) {
                x20 = this.currentSectorItem;
                goto L_208E604;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.currentSectorItem, 0x10);
            if (t2 == 0) {
                f11 = MEM32(this + 0x60);
                f12 = MEM32(this + 0x64);
                f13 = MEM32(this + 0x68);
                x20 = this.currentSectorItem;
                goto L_208E3DC;
            }
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            local_80 = local_a0;
            local_90 = local_b0;
            f11 = MEM32(this + 0x60);
            f12 = MEM32(this + 0x64);
            f13 = MEM32(this + 0x68);
            x0 = t3;
            x20 = this.currentSectorItem;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.Queue<MineSearchOperationItem>.Enqueue()));
            L_208E394:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x80));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_208E3D0;
            }
            local_c8 = local_b0;
            IL2CPP_WRITE_BARRIER((sp + 0xc8), local_b0);
            if (this.searchItems == 0) goto L_208E5F0;
            System.Collections.Generic.Queue<MineSearchOperationItem>.Enqueue(this.searchItems, local_b0);
            goto L_208E394;
            L_208E3D0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x80));
            L_208E3DC:
            if (MEM32(item + 0xC) >= this.maxJumpDistance) goto L_208E5A4;
            if (MEM64(x20 + 0xB8) == 0) {
                x0 = MEM64(x20 + 0xB8);
                goto L_208E604;
            }
            t5 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(x20 + 0xB8));
            local_60 = local_a0;
            local_68 = local_a8;
            x0 = t5;
            x21 = &slot(typeof(System.Math));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x26 = &slot(methodof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.Enqueue()));
            x27 = 1;
            x28 = 0x3b06000;
            L_208E440:
            t6 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x60));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_208E598;
            }
            local_50 = local_70;
            if (local_70 == 0) {
                x0 = t6;
                goto L_208E5F4;
            }
            if (this.searchedSectors == 0) {
                x0 = this.searchedSectors;
                goto L_208E5F8;
            }
            t7 = System.Collections.Generic.HashSet<int>.Contains(this.searchedSectors, MEM32(local_70 + 0x70));
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_208E440;
            }
            t8 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x50));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_208E440;
            }
            if (this.faction == 0) {
                x0 = t8;
                goto L_208E5FC;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_208E600;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.CanTraverseIntoNeighbour(MEM64(this.faction + 0xA0), local_70, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_208E440;
            }
            if (0 == 0) {
                x0 = t9;
                goto L_208E610;
            }
            if (*(0x68) == 0) {
                x0 = *(0x68);
                goto L_208E608;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(*(0x68)) + 0x1B8))(*(0x68), MEM64(MEM64(*(0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x28 + 0x710) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_208E4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0x710) = x27;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_208E4E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_208E4F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_208E4F8:
            if (0 == 0) {
                x0 = 0;
                goto L_208E60C;
            }
            t11 = Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(0);
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchSectorItem.ctor((sp + 0x30), this.searchItems, (MEM32(this + 0x5C) + 1), 0, x4);
            local_10 = f0;
            local_18 = f0;
            if (this.remainingSectorsToSearch == 0) {
                x0 = this.remainingSectorsToSearch;
                goto L_208E614;
            }
            local_a0 = f0;
            local_a8 = f0;
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.Enqueue(this.remainingSectorsToSearch, (sp + 0xa0), MEM64(x26));
            goto L_208E440;
            L_208E598:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x60));
            L_208E5A4:
            if (this.searchedSectors == 0) {
                x0 = this.searchedSectors;
                goto L_208E604;
            }
            System.Collections.Generic.HashSet<int>.Add(this.searchedSectors, MEM32(x20 + 0x70));
            L_208E5C0:
            return;
            L_208E5F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208E5F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208E5F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208E5FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208E600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208E604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208E608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208E60C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208E610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208E614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208E65C;
            L_208E65C:
            if (x1 != 1) {
                x22 = x0;
                goto L_208E694;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x60));
            if (MEM64(t12) == 0) goto L_208E5A4;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x22 = x0;
            L_208E694:
            x21 = 0;
            goto L_208E6A0;
            L_208E6A0:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x60));
            if (x21 == 0) goto L_208E710;
            il2cpp_helper_0xAF5570(x21);
            goto L_208E6C0;
            L_208E6C0:
            if (x1 != 1) {
                x22 = x0;
                goto L_208E6F4;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x80));
            if (MEM64(t14) == 0) {
                x23 = MEM64(t14);
                goto L_208E3DC;
            }
            il2cpp_helper_0xAF5570(MEM64(t14));
            x22 = x0;
            L_208E6F4:
            x23 = 0;
            goto L_208E700;
            L_208E700:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x80));
            if (x23 != 0) goto L_208E718;
            L_208E710:
            _Unwind_Resume(x22);
            L_208E718:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208E724 Offset: 0x208E724
        public float GetSearchPercentageComplete()
        {
            if ((*(0x3B0B833) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_208E750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<MineSearchOperationItem>.get_Count()));
            *(0x3B0B833) = 1;
            L_208E750:
            if (this.searchItemsInitialCount == 0) goto L_208E77C;
            if (this.searchItems == 0) goto L_208E78C;
            goto L_208E780;
            L_208E77C:
            L_208E780:
            return x0;
            L_208E78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208E790 Offset: 0x208E790
        public void ProcessUntilCompletion()
        {
            if (this.hasFinished != 0) goto L_208E7C0;
            f8 = *(0x2ADDD84);
            x19 = this;
            L_208E7AC:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.Process(this, x1);
            if (this.hasFinished == 0) goto L_208E7AC;
            L_208E7C0:
            return;
        }

        // RVA: 0x208E7CC Offset: 0x208E7CC
        public void Process(float elapsedTime)
        {
            if ((*(0x3B0B834) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_208E800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<MineSearchOperationItem>.get_Count()));
            *(0x3B0B834) = 1;
            f8 = f0;
            L_208E800:
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.GetProcessItemCount(x0, x1);
            if (this.searchItems == 0) {
                x0 = t1;
                goto L_208E870;
            }
            if ((t1 < MEM32(this.searchItems + 0x20) ? t1 : MEM32(this.searchItems + 0x20)) < 1) {
                x8 = this.searchItems;
                goto L_208E844;
            }
            x20 = (t1 < MEM32(this.searchItems + 0x20) ? t1 : MEM32(this.searchItems + 0x20));
            x21 = 0;
            L_208E828:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.ProcessNextItem(this);
            if ((x21 + 1) < x20) {
                x21 = (x21 + 1);
                goto L_208E828;
            }
            if (this.searchItems == 0) goto L_208E870;
            x8 = this.searchItems;
            L_208E844:
            if (MEM32(x8 + 0x20) == 0) goto L_208E85C;
            return;
            L_208E85C:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.OnNoMoreSearchItems(this); // tail call
            return;
            L_208E870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208E874 Offset: 0x208E874
        private int GetProcessItemCount(float elapsedTime)
        {
            if ((*(0x3B0B835) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_208E8AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B835) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_208E8AC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_208E8BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_208E8BC:
            if (*(0x3B067FB) != 0) goto L_208E8DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_208E8DC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_208E8F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_208E8F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_208E978;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_208E978;
            }
            if (*(0x3B0729D) != 0) {
                f9 = (float)(MEM32(t1 + 0xA0));
                goto L_208E930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = (float)(MEM32(t1 + 0xA0));
            L_208E930:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_208E94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_208E94C:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_208E978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208E97C Offset: 0x208E97C
        private void ProcessNextItem()
        {
            if ((*(0x3B0B836) & 1) != 0) {
                x19 = this;
                goto L_208E9D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<MineSearchOperationItem>.Dequeue()));
            *(0x3B0B836) = 1;
            L_208E9D4:
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_208EC50;
            }
            t1 = System.Collections.Generic.Queue<MineSearchOperationItem>.Dequeue(this.searchItems);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_208EA0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_208EA0C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_208EC30;
            if (x20 == 0) {
                x0 = t2;
                goto L_208EC50;
            }
            if (MEM8(x20 + 0x30) == 0) goto L_208EC30;
            if (this.faction == 0) {
                x0 = t2;
                goto L_208EC50;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_208EC50;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(this.faction + 0xA0), x20, 0);
            if ((t3 & 1) == 0) goto L_208EC30;
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = MEM32(this + 0x68);
                f12 = MEM32(this + 0x64);
                f13 = MEM32(this + 0x60);
                f8 = f0;
                f9 = f1;
                goto L_208EA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = MEM32(this + 0x68);
            f12 = MEM32(this + 0x64);
            f13 = MEM32(this + 0x60);
            f8 = f0;
            f9 = f1;
            L_208EA94:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_208EAAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_208EAAC:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_208EC50;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this.faction);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = t5;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_208EADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = t5;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_208EADC:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_208EAFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_208EAFC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_208EB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_208EB10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_208EC50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_208EC50;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x68) == 0) goto L_208EC50;
            t6 = UnityEngine.Random.get_value();
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_208EC50;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this.faction);
            if ((t7 & 1) != 0) {
                f9 = (sqrt((((f11 - f10) * (f11 - f10)) + (((f13 - f8) * (f13 - f8)) + ((f12 - f9) * (f12 - f9))))) * ((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x68)[((x21 & 1) != 0 ? 0x1c : 0x18)]) * t6) + ?));
                goto L_208EC04;
            }
            t8 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = t8;
                f9 = (sqrt((((f11 - f10) * (f11 - f10)) + (((f13 - f8) * (f13 - f8)) + ((f12 - f9) * (f12 - f9))))) * ((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x68)[((x21 & 1) != 0 ? 0x1c : 0x18)]) * t6) + ?));
                goto L_208EBAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = t8;
            f9 = (sqrt((((f11 - f10) * (f11 - f10)) + (((f13 - f8) * (f13 - f8)) + ((f12 - f9) * (f12 - f9))))) * ((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x68)[((x21 & 1) != 0 ? 0x1c : 0x18)]) * t6) + ?));
            L_208EBAC:
            if (MEM8(x23 + 0xB16) != 0) goto L_208EBC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_208EBC8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_208EBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_208EBDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_208EC50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_208EC50;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x68) == 0) goto L_208EC50;
            f9 = (f9 + (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x68) + 0x20)));
            L_208EC04:
            if (this.bestMineScore >= 0) goto L_208EC30;
            this.result = x20;
            IL2CPP_WRITE_BARRIER((this + 0x20), x20);
            MEM64((this + 0x20) - 0x10) = (-(f9 + MEM32(this + 0x58)));
            MEM64((this + 0x20) - 0x8) = (f9 + MEM32(this + 0x58));
            L_208EC30:
            return;
            L_208EC50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208EC54 Offset: 0x208EC54
        public float get_BestMineDistance()
        {
            return this;
        }

        // RVA: 0x208E0F4 Offset: 0x208E0F4
        private void OnNoMoreSearchItems()
        {
            if ((*(0x3B0B837) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_208E150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<MineSearchSectorItem, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.get_Count()));
            *(0x3B0B837) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_208E150:
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.result;
                goto L_208E170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.result;
            L_208E170:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) != 0) goto L_208E1D4;
            if (this.remainingSectorsToSearch == 0) {
                x0 = this.remainingSectorsToSearch;
                goto L_208E1EC;
            }
            if (MEM32(this.remainingSectorsToSearch + 0x28) < 1) goto L_208E1D4;
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.Dequeue(this.remainingSectorsToSearch);
            local_50 = local_28;
            local_58 = local_38;
            local_70 = local_48;
            local_0 = local_28;
            local_8 = local_38;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.StartSearchItem(this, sp);
            goto L_208E1DC;
            L_208E1D4:
            this.hasFinished = 1;
            L_208E1DC:
            return;
            L_208E1EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208EC5C Offset: 0x208EC5C
        public Unit get_Result()
        {
            return this.result;
        }

        // RVA: 0x208EC64 Offset: 0x208EC64
        public bool get_HasFinished()
        {
            return this.hasFinished;
        }

        // RVA: 0x208EC6C Offset: 0x208EC6C
        public void .ctor()
        {
            if ((*(0x3B0B838) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.Queue<MineSearchOperationItem>));
                goto L_208ECDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<MineSearchOperationItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<MineSearchOperationItem>));
            *(0x3B0B838) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Queue<MineSearchOperationItem>));
            L_208ECDC:
            this.bestMineScore = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_208EDEC;
            System.Collections.Generic.Queue<MineSearchOperationItem>.ctor(x0, 0x64);
            this.searchItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_208EDEC;
            System.Collections.Generic.HashSet<int>.ctor(x0, 8);
            this.searchedSectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>));
            if (x0 == 0) goto L_208EDEC;
            Pixelfactor.IP.PriorityQueue<MineSearchSectorItem, float>.ctor(x0, 8);
            this.remainingSectorsToSearch = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            if (*(0x3B0666F) != 0) goto L_208EDB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_208EDB0:
            this.maxJumpDistance = 0x63;
            this.startPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x80) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            System.Object.ctor(this); // tail call
            return;
            L_208EDEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
