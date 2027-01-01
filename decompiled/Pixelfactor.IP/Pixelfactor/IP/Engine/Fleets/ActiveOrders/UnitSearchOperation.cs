// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1874
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class UnitSearchOperation
    {
        // ---- Fields ----
        private float bestScore; // 0x10
        private float bestDistance; // 0x14
        private bool hasFinished; // 0x18
        private Unit result; // 0x20
        protected Queue<UnitSearchOperationItem> searchItems; // 0x28
        private int searchItemsInitialCount; // 0x30
        private HashSet<int> searchedSectors; // 0x38
        private PriorityQueue<UnitSearchSectorItem, float> remainingSectorsToSearch; // 0x40
        private UnitSearchSectorItem currentSectorItem; // 0x48
        protected Sector startSector; // 0x68
        protected Sector homeSector; // 0x70
        protected Vector3 startPosition; // 0x78
        protected Faction faction; // 0x88
        private int <MaxJumpDistance>k__BackingField; // 0x90
        private int <SearchesPerSeconds>k__BackingField; // 0x94
        private Func<Unit, float, Nullable<float>> <CustomScorer>k__BackingField; // 0x98
        private bool <SearchAllSectors>k__BackingField; // 0xA0

        // ---- Methods ----

        // RVA: 0x20900E4 Offset: 0x20900E4
        public int get_MaxJumpDistance()
        {
            return this.<MaxJumpDistance>k__BackingField;
        }

        // RVA: 0x20900EC Offset: 0x20900EC
        public void set_MaxJumpDistance(int value)
        {
            this.<MaxJumpDistance>k__BackingField = value;
            return;
        }

        // RVA: 0x20900F4 Offset: 0x20900F4
        public int get_SearchesPerSeconds()
        {
            return this.<SearchesPerSeconds>k__BackingField;
        }

        // RVA: 0x20900FC Offset: 0x20900FC
        public void set_SearchesPerSeconds(int value)
        {
            this.<SearchesPerSeconds>k__BackingField = value;
            return;
        }

        // RVA: 0x2090104 Offset: 0x2090104
        public Func<Unit, float, Nullable<float>> get_CustomScorer()
        {
            return this.<CustomScorer>k__BackingField;
        }

        // RVA: 0x209010C Offset: 0x209010C
        public void set_CustomScorer(Func<Unit, float, Nullable<float>> value)
        {
            this.<CustomScorer>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x98), value); // tail call
            return;
        }

        // RVA: 0x2090114 Offset: 0x2090114
        public bool get_SearchAllSectors()
        {
            return this.<SearchAllSectors>k__BackingField;
        }

        // RVA: 0x209011C Offset: 0x209011C
        public void set_SearchAllSectors(bool value)
        {
            this.<SearchAllSectors>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x208F52C Offset: 0x208F52C
        public virtual void Initialise(Sector startSector, Sector homeSector, Vector3 startPosition, Faction faction, int maxJumpDistance)
        {
            if ((*(0x3B0B83F) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = faction;
                x2 = homeSector;
                x20 = homeSector;
                x21 = startPosition;
                x22 = this;
                x23 = startSector;
                x3 = startPosition;
                x4 = faction;
                x5 = maxJumpDistance;
                goto L_208F584;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            *(0x3B0B83F) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_208F584:
            this.hasFinished = 0;
            MEM64(this + 0x58) = f0;
            this.currentSectorItem = f0;
            this.bestScore = f1;
            this.result = 0;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0);
            this.searchItemsInitialCount = 0;
            this.startSector = startSector;
            IL2CPP_WRITE_BARRIER((this + 0x68), startSector);
            this.startPosition = f10;
            MEM64(this + 0x80) = f9;
            MEM32(this + 0x80) = f8;
            this.faction = startPosition;
            IL2CPP_WRITE_BARRIER((this + 0x88), startPosition);
            this.homeSector = homeSector;
            IL2CPP_WRITE_BARRIER((this + 0x70), homeSector);
            MEM32((this + 0x70) + 0x20) = faction;
            if (MEM64((this + 0x70) - 0x38) == 0) {
                x0 = MEM64((this + 0x70) - 0x38);
                goto L_208F61C;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64((this + 0x70) - 0x38)); // tail call
            return;
            L_208F61C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2090128 Offset: 0x2090128
        public void InitialiseAndStartSearch(Sector startSector, Sector homeSector, Vector3 startPosition, Faction faction, int maxJumpDistance)
        {
            if ((*(0x3B0B840) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = this;
                x20 = faction;
                x21 = startPosition;
                x22 = homeSector;
                x23 = startSector;
                goto L_2090180;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.get_Count()));
            *(0x3B0B840) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_2090180:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, startSector, homeSector, startPosition, faction, MEM64(MEM64(this) + 0x180), x6, x7);
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.PopulateSearchItems(this);
            if (this.searchItems == 0) goto L_2090200;
            if (MEM32(this.searchItems + 0x20) == 0) goto L_20901E0;
            return;
            L_20901E0:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.OnNoMoreSearchItems(this); // tail call
            return;
            L_2090200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2090204 Offset: 0x2090204
        public void PopulateSearchItems()
        {
            if ((*(0x3B0B841) & 1) != 0) {
                x19 = this;
                goto L_209024C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.get_Count()));
            *(0x3B0B841) = 1;
            L_209024C:
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_20902F0;
            }
            System.Collections.Generic.Queue<UnitSearchOperationItem>.Clear(this.searchItems);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.startSector;
                goto L_2090280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.startSector;
            L_2090280:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20902D0;
            }
            local_30 = 0;
            local_38 = 0;
            local_20 = this.startSector;
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x20), this.startSector);
            local_28 = 0;
            local_2c = this.startPosition;
            local_34 = MEM32(this + 0x80);
            local_38 = 0;
            local_0 = this.startSector;
            local_8 = 0;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.StartSearchItem(this, sp);
            L_20902D0:
            if (this.searchItems == 0) goto L_20902F0;
            this.searchItemsInitialCount = MEM32(this.searchItems + 0x20);
            return;
            L_20902F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209044C Offset: 0x209044C
        private void StartSearchItem(UnitSearchSectorItem item)
        {
            if ((*(0x3B0B842) & 1) != 0) {
                x1 = item;
                x19 = this;
                x20 = item;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20904FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.Enqueue()));
            *(0x3B0B842) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20904FC:
            local_50 = f0;
            local_58 = f0;
            local_40 = 0;
            local_48 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_209051C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.faction;
            L_209051C:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_20907AC;
            MEM64(this + 0x58) = MEM64(item + 0x8);
            this.currentSectorItem = MEM64(item);
            IL2CPP_WRITE_BARRIER((this + 0x48), 0);
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x188))(this, this.currentSectorItem, MEM64(MEM64(this) + 0x190), x3, x4, x5, x6, x7);
            if (this.currentSectorItem == 0) {
                x0 = t2;
                goto L_209080C;
            }
            if (MEM64(this.currentSectorItem + 0xB8) == 0) {
                x0 = MEM64(this.currentSectorItem + 0xB8);
                goto L_209080C;
            }
            t3 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(this.currentSectorItem + 0xB8));
            local_50 = local_70;
            local_58 = local_78;
            local_18 = this.currentSectorItem;
            f10 = MEM32(this + 0x5C);
            f14 = MEM32(this + 0x54);
            f9 = MEM32(this + 0x58);
            x0 = t3;
            x20 = this.currentSectorItem;
            x21 = 0x3b06000;
            x23 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x24 = ((sp + 0x20) + 8);
            x25 = &slot(methodof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.Enqueue()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x28 = &slot(typeof(System.Math));
            L_20905D0:
            t4 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x50));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_209078C;
            }
            local_40 = local_60;
            if (local_60 == 0) {
                x0 = t4;
                goto L_20907DC;
            }
            if (this.searchedSectors == 0) {
                x0 = this.searchedSectors;
                goto L_20907E4;
            }
            t5 = System.Collections.Generic.HashSet<int>.Contains(this.searchedSectors, MEM32(local_60 + 0x70));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20905D0;
            }
            t6 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x40));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20905D0;
            }
            if (this.faction == 0) {
                x0 = t6;
                goto L_20907EC;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_20907F4;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.HasWormholeBeenEntered(MEM64(this.faction + 0xA0), 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20905D0;
            }
            if (this.faction == 0) {
                x0 = t7;
                goto L_20907FC;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_2090804;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetMinSectorJumpCount(MEM64(this.faction + 0xA0), this.homeSector, local_60);
            if (((t8 >> 31) & 1) != 0) {
                x0 = t8;
                goto L_20905D0;
            }
            if (t8 > this.<MaxJumpDistance>k__BackingField) {
                x0 = t8;
                goto L_20905D0;
            }
            if (0 == 0) {
                x0 = t8;
                goto L_2090810;
            }
            local_10 = f10;
            local_18 = f9;
            if (*(0x68) == 0) {
                x0 = *(0x68);
                goto L_2090818;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(*(0x68)) + 0x1B8))(*(0x68), MEM64(MEM64(*(0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x21 + 0x710) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_20906AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x28);
            MEM8(x21 + 0x710) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_20906AC:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_20906BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_20906BC:
            if (0 == 0) {
                x0 = 0;
                goto L_2090820;
            }
            t10 = Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(0);
            MEM64(x24) = 0;
            MEM64(x24 + 0x8) = 0;
            MEM64(x24 + 0x10) = 0;
            local_20 = x23;
            IL2CPP_WRITE_BARRIER((sp + 0x20), x23);
            local_30 = f1;
            local_38 = f2;
            local_28 = (sqrt((((f10 - f10) * (f10 - f10)) + (((f8 - f14) * (f8 - f14)) + ((f9 - local_14) * (f9 - local_14))))) + MEM32(this + 0x50));
            local_30 = f0;
            local_38 = (MEM32(this + 0x60) + 1);
            if (this.remainingSectorsToSearch == 0) goto L_2090828;
            local_70 = x23;
            local_78 = (sqrt((((f10 - f10) * (f10 - f10)) + (((f8 - f14) * (f8 - f14)) + ((f9 - local_14) * (f9 - local_14))))) + MEM32(this + 0x50));
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.Enqueue(this.remainingSectorsToSearch, (sp + 0x70), MEM64(x25));
            f9 = local_14;
            x20 = x21;
            x23 = x29;
            goto L_20905D0;
            L_209078C:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x50));
            L_2090798:
            if (this.searchedSectors == 0) {
                x0 = this.searchedSectors;
                goto L_209080C;
            }
            System.Collections.Generic.HashSet<int>.Add(this.searchedSectors, MEM32(x20 + 0x70));
            L_20907AC:
            return;
            L_20907DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20907E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20907EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20907F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20907FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2090804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209080C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2090810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2090818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2090820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2090828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_209087C;
            L_209087C:
            if (x1 != 1) {
                x21 = x0;
                goto L_20908C4;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x50));
            if (MEM64(t11) == 0) {
                x23 = x29;
                goto L_2090798;
            }
            il2cpp_helper_0xAF5570(MEM64(t11));
            x21 = x0;
            L_20908C4:
            x22 = 0;
            goto L_20908D0;
            L_20908D0:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x50));
            if (x22 != 0) goto L_20908F0;
            _Unwind_Resume(x21);
            L_20908F0:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20908FC Offset: 0x20908FC
        protected virtual void QueueUnitsInSector(Sector sector)
        {
            if ((*(0x3B0B843) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                x21 = 0x3b0b000;
                goto L_2090964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
            *(0x3B0B843) = 1;
            x21 = 0x3b0b000;
            L_2090964:
            local_10 = 0;
            local_18 = 0;
            local_0 = 0;
            local_8 = 0;
            if (sector == 0) goto L_2090A10;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) goto L_20909F8;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
            L_20909B0:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20909EC;
            }
            local_0 = 0;
            IL2CPP_WRITE_BARRIER(sp, 0);
            if (this.searchItems == 0) goto L_2090A0C;
            System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue(this.searchItems, 0);
            goto L_20909B0;
            L_20909EC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20909F8:
            return;
            L_2090A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2090A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2090A20;
            L_2090A20:
            if (x1 != 1) {
                x19 = x0;
                goto L_2090A54;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20909F8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_2090A54:
            x20 = 0;
            goto L_2090A60;
            L_2090A60:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2090A78;
            _Unwind_Resume(x19);
            L_2090A78:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2090A84 Offset: 0x2090A84
        private static HashSet<Unit> GetStations(Sector sector)
        {
            if (sector == 0) {
                x0 = sector;
                goto L_2090A94;
            }
            return Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2); // tail call
            L_2090A94:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(sector);
        }

        // RVA: 0x2090A9C Offset: 0x2090A9C
        public float GetSearchPercentageComplete()
        {
            if ((*(0x3B0B844) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2090AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.get_Count()));
            *(0x3B0B844) = 1;
            L_2090AC8:
            if (this.searchItemsInitialCount == 0) goto L_2090AF4;
            if (this.searchItems == 0) goto L_2090B04;
            goto L_2090AF8;
            L_2090AF4:
            L_2090AF8:
            return x0;
            L_2090B04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2090B08 Offset: 0x2090B08
        public void ProcessUntilCompletion()
        {
            if (this.hasFinished != 0) goto L_2090B38;
            f8 = *(0x2ADDD84);
            x19 = this;
            L_2090B24:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.Process(this, x1);
            if (this.hasFinished == 0) goto L_2090B24;
            L_2090B38:
            return;
        }

        // RVA: 0x2090B44 Offset: 0x2090B44
        public void Process(float elapsedTime)
        {
            if ((*(0x3B0B845) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                goto L_2090B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.get_Count()));
            *(0x3B0B845) = 1;
            f8 = f0;
            L_2090B78:
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.GetProcessItemCount(this, x1);
            if (this.searchItems == 0) {
                x0 = t1;
                goto L_2090BEC;
            }
            if ((t1 < MEM32(this.searchItems + 0x20) ? t1 : MEM32(this.searchItems + 0x20)) < 1) {
                x8 = this.searchItems;
                goto L_2090BC0;
            }
            x20 = (t1 < MEM32(this.searchItems + 0x20) ? t1 : MEM32(this.searchItems + 0x20));
            x21 = 0;
            L_2090BA4:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.ProcessNextItem(this);
            if ((x21 + 1) < x20) {
                x21 = (x21 + 1);
                goto L_2090BA4;
            }
            if (this.searchItems == 0) goto L_2090BEC;
            x8 = this.searchItems;
            L_2090BC0:
            if (MEM32(x8 + 0x20) == 0) goto L_2090BD8;
            return;
            L_2090BD8:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.OnNoMoreSearchItems(this); // tail call
            return;
            L_2090BEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2090BF0 Offset: 0x2090BF0
        private int GetProcessItemCount(float elapsedTime)
        {
            if (*(0x3B0729D) != 0) {
                f8 = f0;
                f9 = (float)(this.<SearchesPerSeconds>k__BackingField);
                x1 = elapsedTime;
                goto L_2090C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = f0;
            f9 = (float)(this.<SearchesPerSeconds>k__BackingField);
            L_2090C24:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_2090C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_2090C40:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
        }

        // RVA: 0x2090C68 Offset: 0x2090C68
        private void ProcessNextItem()
        {
            if ((*(0x3B0B846) & 1) != 0) {
                x19 = this;
                goto L_2090CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Dequeue()));
            *(0x3B0B846) = 1;
            L_2090CD4:
            local_8 = 0;
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_2090E5C;
            }
            t1 = System.Collections.Generic.Queue<UnitSearchOperationItem>.Dequeue(this.searchItems);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_2090D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_2090D10:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_2090E40;
            if (x20 == 0) {
                x0 = t2;
                goto L_2090E5C;
            }
            if (MEM8(x20 + 0x30) == 0) goto L_2090E40;
            if (this.faction == 0) {
                x0 = t2;
                goto L_2090E5C;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_2090E5C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(this.faction + 0xA0), x20, 0);
            if ((t3 & 1) == 0) goto L_2090E40;
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = MEM32(this + 0x54);
                f12 = MEM32(this + 0x58);
                f13 = MEM32(this + 0x5C);
                f8 = f0;
                f9 = f1;
                goto L_2090D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = MEM32(this + 0x54);
            f12 = MEM32(this + 0x58);
            f13 = MEM32(this + 0x5C);
            f8 = f0;
            f9 = f1;
            L_2090D98:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f11 - f8);
                f8 = (f13 - f10);
                f9 = (f12 - f9);
                goto L_2090DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f11 - f8);
            f8 = (f13 - f10);
            f9 = (f12 - f9);
            L_2090DBC:
            t5 = INDIRECT_CALL(MEM64(MEM64(this) + 0x198))(this, x20, MEM64(MEM64(this) + 0x1A0), x3, x4, x5, x6, x7);
            local_8 = t5;
            if ((t5 & 0xff) == 0) goto L_2090E40;
            if ((t5 & 0xff) == 0) goto L_2090E40;
            if (this.bestScore >= 0) goto L_2090E40;
            this.result = x20;
            IL2CPP_WRITE_BARRIER((this + 0x20), x20);
            MEM32((this + 0x20) - 0xC) = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            t6 = System.Nullable<float>.get_Value((sp + 8));
            MEM32((this + 0x20) - 0x10) = t6;
            L_2090E40:
            return;
            L_2090E5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208F208 Offset: 0x208F208
        protected virtual Nullable<float> ScoreUnit(Unit unit, float distance)
        {
            if ((*(0x3B0B847) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x19 = unit;
                x2 = distance;
                x20 = this;
                goto L_208F240;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B847) = 1;
            f8 = f0;
            L_208F240:
            if (this.<CustomScorer>k__BackingField == 0) goto L_208F268;
            t1 = INDIRECT_CALL(MEM64(this.<CustomScorer>k__BackingField + 0x18))(MEM64(this.<CustomScorer>k__BackingField + 0x40), unit, MEM64(this.<CustomScorer>k__BackingField + 0x28), x3, x4, x5, x6, x7);
            local_8 = t1;
            x0 = t1;
            goto L_208F288;
            L_208F268:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            L_208F288:
            return x0;
        }

        // RVA: 0x2090E60 Offset: 0x2090E60
        public float get_BestDistance()
        {
            return this;
        }

        // RVA: 0x20902F4 Offset: 0x20902F4
        private void OnNoMoreSearchItems()
        {
            if ((*(0x3B0B848) & 1) != 0) {
                x19 = this;
                goto L_2090348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<UnitSearchSectorItem, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.get_Count()));
            *(0x3B0B848) = 1;
            L_2090348:
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            if (this.<SearchAllSectors>k__BackingField != 0) goto L_209038C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.result;
                goto L_2090378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.result;
            L_2090378:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) != 0) goto L_20903DC;
            L_209038C:
            if (this.remainingSectorsToSearch == 0) {
                x0 = this.remainingSectorsToSearch;
                goto L_20903F4;
            }
            if (MEM32(this.remainingSectorsToSearch + 0x28) < 1) goto L_20903DC;
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.Dequeue(this.remainingSectorsToSearch);
            local_50 = local_28;
            local_58 = local_38;
            local_70 = local_48;
            local_0 = local_28;
            local_8 = local_38;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.StartSearchItem(this, sp);
            goto L_20903E4;
            L_20903DC:
            this.hasFinished = 1;
            L_20903E4:
            return;
            L_20903F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2090E68 Offset: 0x2090E68
        public Unit get_Result()
        {
            return this.result;
        }

        // RVA: 0x2090E70 Offset: 0x2090E70
        public bool get_HasFinished()
        {
            return this.hasFinished;
        }

        // RVA: 0x208F29C Offset: 0x208F29C
        public void .ctor()
        {
            if ((*(0x3B0B849) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.Queue<UnitSearchOperationItem>));
                goto L_208F30C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<UnitSearchOperationItem>));
            *(0x3B0B849) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Queue<UnitSearchOperationItem>));
            L_208F30C:
            this.bestScore = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_208F420;
            System.Collections.Generic.Queue<UnitSearchOperationItem>.ctor(x0, 0x64);
            this.searchItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_208F420;
            System.Collections.Generic.HashSet<int>.ctor(x0, 8);
            this.searchedSectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>));
            if (x0 == 0) goto L_208F420;
            Pixelfactor.IP.PriorityQueue<UnitSearchSectorItem, float>.ctor(x0, 8);
            this.remainingSectorsToSearch = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            if (*(0x3B0666F) != 0) goto L_208F3E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_208F3E0:
            this.<MaxJumpDistance>k__BackingField = *(0x2B44368);
            this.startPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x80) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            System.Object.ctor(this); // tail call
            return;
            L_208F420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
