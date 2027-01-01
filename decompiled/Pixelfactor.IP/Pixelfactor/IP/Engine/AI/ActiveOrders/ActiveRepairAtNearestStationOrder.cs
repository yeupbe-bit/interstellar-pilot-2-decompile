// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1898
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveRepairAtNearestStationOrder : ActiveRepairFleetOrder
    {
        // ---- Fields ----
        private PriorityQueue<Sector, int> queuedSearchSectors; // 0x68
        private float nextStartSearchTime; // 0x70

        // ---- Methods ----

        // RVA: 0x209AEE0 Offset: 0x209AEE0
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B8BF) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_209AF44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<Sector, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Sector, int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Sector, int>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Sector, int>.get_Count()));
            *(0x3B0B8BF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_209AF44:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.tick(this, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                goto L_209AF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x50);
            L_209AF60:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x8 = MEM8(this + 0x28);
                goto L_209AFD4;
            }
            if (MEM8(this + 0x28) == 1) goto L_209AF90;
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this);
            L_209AF90:
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairAtNearestStationOrder.get_IsSearching(this);
            if ((t2 & 1) != 0) goto L_209AFE0;
            t3 = UnityEngine.Time.get_time();
            if (t3 <= this.nextStartSearchTime) goto L_209AFE0;
            t4 = UnityEngine.Time.get_time();
            this.nextStartSearchTime = (t4 + ?);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairAtNearestStationOrder.StartSearch(this); // tail call
            return;
            L_209AFD4:
            if (x8 == 0) goto L_209B068;
            MEM8(this + 0x28) = 0;
            goto L_209B068;
            L_209AFE0:
            if (this.queuedSearchSectors == 0) {
                x0 = this.queuedSearchSectors;
                goto L_209B074;
            }
            if (MEM32(this.queuedSearchSectors + 0x28) < 1) goto L_209B068;
            t5 = Pixelfactor.IP.PriorityQueue<object, int>.Dequeue(this.queuedSearchSectors);
            t6 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairAtNearestStationOrder.SearchInSector(this, t5);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t6;
                goto L_209B028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t6;
            L_209B028:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_209B068;
            if (this.queuedSearchSectors == 0) {
                x0 = this.queuedSearchSectors;
                goto L_209B074;
            }
            Pixelfactor.IP.PriorityQueue<object, int>.Clear(this.queuedSearchSectors);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.set_CurrentRepairLocation(this, x20); // tail call
            return;
            L_209B068:
            return;
            L_209B074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209B640 Offset: 0x209B640
        private Unit SearchInSector(Sector searchSector)
        {
            if ((*(0x3B0B8C0) & 1) != 0) {
                x1 = searchSector;
                x19 = this;
                x20 = 0x3b0b000;
                x22 = searchSector;
                goto L_209B6EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B8C0) = 1;
            x20 = 0x3b0b000;
            L_209B6EC:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209B904;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = MEM64(MEM64(this + 0x38) + 0x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_209B738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = MEM64(MEM64(this + 0x38) + 0x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_209B738:
            t2 = Pixelfactor.IP.Engine.WorldHelper.FindNearestStationOrWormhole(x20, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_209B768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_209B768:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x20 = 0;
                goto L_209B8C8;
            }
            if (searchSector == 0) {
                x0 = t3;
                x20 = 0;
                goto L_209B904;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(searchSector, 2);
            if (t4 == 0) goto L_209B8C4;
            t5 = System.Collections.Generic.HashSet<object>.GetEnumerator(t4);
            local_20 = local_0;
            local_30 = local_10;
            f0 = -0x800001;
            x0 = t5;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(methodof(System.Nullable<float>.get_Value()));
            x27 = 0x3b06000;
            x28 = 1;
            L_209B7F0:
            f8 = f0;
            x20 = x23;
            L_209B7F8:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_209B8B4;
            }
            if (x23 == 0) {
                x0 = t6;
                goto L_209B8F4;
            }
            if (MEM64(x23 + 0xE0) == 0) {
                x0 = t6;
                goto L_209B8F8;
            }
            if (MEM8(MEM64(x23 + 0xE0) + 0x96) == 0) {
                x0 = t6;
                goto L_209B7F8;
            }
            t7 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.IsRepairLocationValid(this, x23);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_209B7F8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_209B840;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_209B840:
            if (MEM8(x27 + 0x7FB) != 0) goto L_209B854;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x27 + 0x7FB) = x28;
            L_209B854:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_209B868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_209B868:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_209B8FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200);
                goto L_209B900;
            }
            t8 = Pixelfactor.IP.Engine.StationDistanceCalculator.GetDistance(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200), x21, x23);
            local_18 = t8;
            if ((t8 & 0xff) == 0) {
                x0 = t8;
                goto L_209B7F8;
            }
            t9 = System.Nullable<float>.get_Value((sp + 0x18));
            if (f8 >= 0) goto L_209B7F8;
            f0 = (-t9);
            goto L_209B7F0;
            L_209B8B4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_209B8C8;
            L_209B8C4:
            x20 = 0;
            L_209B8C8:
            return x20;
            L_209B8F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209B8F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209B8FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209B900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209B904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_209B92C;
            L_209B92C:
            if (x1 != 1) {
                x19 = x0;
                goto L_209B960;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_209B8C8;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_209B960:
            x21 = 0;
            goto L_209B96C;
            L_209B96C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_209B984;
            _Unwind_Resume(x19);
            L_209B984:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x209B3E4 Offset: 0x209B3E4
        private void StartSearch()
        {
            if ((*(0x3B0B8C1) & 1) != 0) {
                x19 = this;
                goto L_209B46C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Sector, int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Sector, int>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            *(0x3B0B8C1) = 1;
            L_209B46C:
            local_30 = f0;
            local_38 = f0;
            if (this.queuedSearchSectors == 0) {
                x0 = this.queuedSearchSectors;
                goto L_209B5C4;
            }
            Pixelfactor.IP.PriorityQueue<object, int>.Clear(this.queuedSearchSectors);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209B5C4;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(MEM64(this + 0x38));
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            local_28 = 0;
            System.Nullable<int>.ctor((sp + 0x28), t2);
            if (MEM64(this + 0x38) == 0) {
                x21 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_209B5C4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(MEM64(this + 0x38) + 0x148);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_209B4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x20 = t1;
            x21 = MEM64(MEM64(this + 0x38) + 0x148);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_209B4E8:
            Pixelfactor.IP.Engine.SectorFinder.FindNavigableDiscoveredSectorsWithinJumpDistanceOf(x20, 0, x21, 0);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_209B5C4;
            }
            t3 = System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator(MEM64(MEM64(MEM64(x22) + 0xB8)));
            local_30 = local_8;
            local_38 = local_18;
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            x23 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Sector, int>.Enqueue()));
            L_209B548:
            t4 = System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_209B598;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t4;
                goto L_209B5BC;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_209B5C0;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(x20, MEM64(MEM64(this + 0x38) + 0x20));
            if (this.queuedSearchSectors == 0) {
                x0 = t5;
                goto L_209B5B8;
            }
            Pixelfactor.IP.PriorityQueue<object, int>.Enqueue(this.queuedSearchSectors, x20, (-t5));
            goto L_209B548;
            L_209B598:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            L_209B5A4:
            return;
            L_209B5B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209B5BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209B5C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209B5C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_209B5DC;
            L_209B5DC:
            if (x1 != 1) {
                x19 = x0;
                goto L_209B610;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            if (MEM64(t6) == 0) goto L_209B5A4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_209B610:
            x20 = 0;
            goto L_209B61C;
            L_209B61C:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_209B634;
            _Unwind_Resume(x19);
            L_209B634:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x209BA44 Offset: 0x209BA44
        public override void OnFleetFailedToFindPathToTarget()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.set_CurrentRepairLocation(this, 0);
            if (MEM32(this + 0x60) == 0) goto L_209BA6C;
            MEM32(this + 0x60) = 0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            MEM8(this + 0x4C) = 0;
            L_209BA6C:
            return;
        }

        // RVA: 0x209B394 Offset: 0x209B394
        public bool get_IsSearching()
        {
            if ((*(0x3B0B8C2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209B3C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Sector, int>.get_Count()));
            *(0x3B0B8C2) = 1;
            L_209B3C0:
            if (this.queuedSearchSectors == 0) goto L_209B3E0;
            return (MEM32(this.queuedSearchSectors + 0x28) > 0 ? 1 : 0);
            L_209B3E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209BAC4 Offset: 0x209BAC4
        public void .ctor()
        {
            if ((*(0x3B0B8C3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.PriorityQueue<Sector, int>));
                goto L_209BB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Sector, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<Sector, int>));
            *(0x3B0B8C3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.PriorityQueue<Sector, int>));
            L_209BB04:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_209BB48;
            Pixelfactor.IP.PriorityQueue<object, int>.ctor(x0);
            this.queuedSearchSectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_209BB48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
