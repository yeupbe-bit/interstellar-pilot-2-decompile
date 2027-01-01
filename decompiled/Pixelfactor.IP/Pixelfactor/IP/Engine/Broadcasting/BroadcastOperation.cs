// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Broadcasting
// TypeDefIndex: 2278
// ============================================================================
namespace Pixelfactor.IP.Engine.Broadcasting
{
    public class BroadcastOperation
    {
        // ---- Fields ----
        private Broadcast <Broadcast>k__BackingField; // 0x10
        private Queue<Faction> queuedFactions; // 0x18
        private Queue<Sector> queuedSectors; // 0x20
        private Sector currentSector; // 0x28
        private HashSet<Faction> broadcastedFactions; // 0x30

        // ---- Methods ----

        // RVA: 0x2148038 Offset: 0x2148038
        public bool get_IsBroadcasting()
        {
            return (this.<Broadcast>k__BackingField != 0 ? 1 : 0);
        }

        // RVA: 0x21495F8 Offset: 0x21495F8
        public Broadcast get_Broadcast()
        {
            return this.<Broadcast>k__BackingField;
        }

        // RVA: 0x2149600 Offset: 0x2149600
        private void set_Broadcast(Broadcast value)
        {
            this.<Broadcast>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x21483B0 Offset: 0x21483B0
        public void Start(Broadcast broadcast)
        {
            if ((*(0x3B0BF27) & 1) != 0) {
                x0 = this;
                x1 = broadcast;
                x19 = broadcast;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_2148470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Sector>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Faction>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Sector>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT("Broadcast sector is expected" /* string literal */);
            *(0x3B0BF27) = 1;
            x21 = 0x3b0b000;
            L_2148470:
            local_20 = f0;
            local_28 = f0;
            if (broadcast == 0) goto L_214867C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(broadcast + 0x48);
                goto L_2148498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(broadcast + 0x48);
            L_2148498:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_21484DC;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Broadcast sector is expected" /* string literal */);
                goto L_21484CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Broadcast sector is expected" /* string literal */);
            L_21484CC:
            UnityEngine.Debug.LogError(MEM64(x19));
            goto L_2148664;
            L_21484DC:
            this.<Broadcast>k__BackingField = x19;
            IL2CPP_WRITE_BARRIER((this + 0x10), x19);
            if (MEM64((this + 0x10) + 0x8) == 0) {
                x0 = MEM64((this + 0x10) + 0x8);
                x21 = (this + 0x10);
                goto L_214867C;
            }
            System.Collections.Generic.Queue<object>.Clear(MEM64((this + 0x10) + 0x8));
            if (this.queuedSectors == 0) {
                x0 = this.queuedSectors;
                x21 = (this + 0x10);
                goto L_214867C;
            }
            System.Collections.Generic.Queue<object>.Clear(this.queuedSectors);
            this.currentSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x28), 0);
            if (MEM64((this + 0x28) + 0x8) == 0) {
                x0 = MEM64((this + 0x28) + 0x8);
                x21 = (this + 0x10);
                goto L_214867C;
            }
            System.Collections.Generic.HashSet<object>.Clear(MEM64((this + 0x28) + 0x8));
            if (MEM32(x19 + 0x18) < 1) {
                x21 = (this + 0x10);
                x23 = &slot(methodof(System.Collections.Generic.Queue<Sector>.Enqueue()));
                goto L_2148650;
            }
            if (MEM64((this + 0x10)) == 0) {
                x21 = (this + 0x10);
                goto L_214867C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x21 = MEM64(MEM64((this + 0x10)) + 0x48);
                x22 = MEM32(MEM64((this + 0x10)) + 0x18);
                x23 = &slot(methodof(System.Collections.Generic.Queue<Sector>.Enqueue()));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_2148588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x21 = MEM64(MEM64((this + 0x10)) + 0x48);
            x22 = MEM32(MEM64((this + 0x10)) + 0x18);
            x23 = &slot(methodof(System.Collections.Generic.Queue<Sector>.Enqueue()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_2148588:
            Pixelfactor.IP.Engine.SectorFinder.FindSectorsWithinJumpDistanceOfSimple(x21, x22, 0);
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_214867C;
            }
            t2 = System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator(MEM64(MEM64(MEM64(x24) + 0xB8)));
            local_20 = local_0;
            local_28 = local_8;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            L_21485D8:
            t3 = System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2148600;
            }
            if (this.queuedSectors == 0) {
                x0 = this.queuedSectors;
                goto L_2148610;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.queuedSectors, local_30);
            goto L_21485D8;
            L_2148600:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x20));
            goto L_2148664;
            L_2148610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_214861C;
            L_214861C:
            if (x1 != 1) {
                x21 = x0;
                goto L_2148680;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x20));
            if (MEM64(t4) != 0) {
                x22 = MEM64(t4);
                goto L_2148688;
            }
            x21 = x0;
            L_2148650:
            if (this.queuedSectors == 0) {
                x0 = this.queuedSectors;
                goto L_214867C;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.queuedSectors, MEM64(x19 + 0x48));
            L_2148664:
            return;
            L_214867C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2148680:
            x22 = 0;
            goto L_2148694;
            L_2148688:
            il2cpp_helper_0xAF5570(x22);
            x21 = x0;
            L_2148694:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_21486B4;
            _Unwind_Resume(x21);
            L_21486B4:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2149608 Offset: 0x2149608
        public void Stop()
        {
            this.<Broadcast>k__BackingField = 0;
            IL2CPP_WRITE_BARRIER((this + 0x10), 0); // tail call
            return;
        }

        // RVA: 0x2148048 Offset: 0x2148048
        public void Tick()
        {
            if ((*(0x3B0BF28) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21480E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Faction>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Sector>.TryDequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Faction>.TryDequeue()));
            *(0x3B0BF28) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21480E4:
            local_28 = 0;
            local_10 = 0;
            local_18 = 0;
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x21 = this.currentSector;
                goto L_2148108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x28);
            x21 = this.currentSector;
            L_2148108:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_214819C;
            if (this.queuedFactions == 0) {
                x0 = this.queuedFactions;
                goto L_21482F4;
            }
            t2 = System.Collections.Generic.Queue<object>.TryDequeue(this.queuedFactions, (sp + 0x28));
            if ((t2 & 1) == 0) goto L_2148230;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2148150;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2148150:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2148364;
            if (this.broadcastedFactions == 0) {
                x0 = this.broadcastedFactions;
                goto L_21482F4;
            }
            t4 = System.Collections.Generic.HashSet<object>.Add(this.broadcastedFactions, 0);
            if ((t4 & 1) == 0) goto L_2148364;
            if (0 == 0) {
                x0 = 0;
                goto L_2148250;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ProcessBroadcastedMessage(0, this.<Broadcast>k__BackingField);
            goto L_2148364;
            L_214819C:
            if (this.queuedSectors == 0) {
                x0 = this.queuedSectors;
                goto L_21482F4;
            }
            t5 = System.Collections.Generic.Queue<object>.TryDequeue(this.queuedSectors, (sp + 0x18));
            if ((t5 & 1) == 0) goto L_2148354;
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            if (MEM64(x20) == 0) goto L_21482F4;
            if (MEM64(MEM64(x20) + 0x18) == 0) {
                x0 = MEM64(MEM64(x20) + 0x18);
                goto L_21482F4;
            }
            System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(MEM64(x20) + 0x18));
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.Queue<Faction>.Enqueue()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.Dispose()));
            L_2148208:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext(sp);
            if ((t6 & 1) == 0) goto L_214823C;
            if (this.queuedFactions == 0) {
                x0 = this.queuedFactions;
                goto L_214824C;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.queuedFactions, 0);
            goto L_2148208;
            L_2148230:
            MEM64(x20) = 0;
            x0 = x20;
            goto L_214835C;
            L_214823C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose(sp);
            goto L_2148364;
            L_214824C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2148250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2148328;
            L_21482F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t7 = __cxa_allocate_exception(8);
            MEM64(t7) = MEM64(this);
            t8 = __cxa_throw(t7);
            __cxa_end_catch(t8);
            x20 = t8;
            goto L_214839C;
            L_2148328:
            if (x1 != 1) {
                x20 = x0;
                goto L_2148378;
            }
            t9 = __cxa_begin_catch(x0);
            __cxa_end_catch(t9);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose(sp);
            if (MEM64(t9) != 0) {
                x21 = MEM64(t9);
                goto L_2148380;
            }
            L_2148354:
            this.<Broadcast>k__BackingField = 0;
            x0 = (this + 0x10);
            L_214835C:
            IL2CPP_WRITE_BARRIER(x0, 0);
            L_2148364:
            return;
            L_2148378:
            x21 = 0;
            goto L_214838C;
            L_2148380:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_214838C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose(sp);
            if (x21 != 0) goto L_21483A4;
            L_214839C:
            _Unwind_Resume(x20);
            L_21483A4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21494C4 Offset: 0x21494C4
        public void .ctor()
        {
            if ((*(0x3B0BF29) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<Faction>));
                goto L_2149534;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Faction>));
            *(0x3B0BF29) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<Faction>));
            L_2149534:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21495F4;
            System.Collections.Generic.Queue<object>.ctor(x0, 0x10);
            this.queuedFactions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<Sector>));
            if (x0 == 0) goto L_21495F4;
            System.Collections.Generic.Queue<object>.ctor(x0, 10);
            this.queuedSectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<Faction>));
            if (x0 == 0) goto L_21495F4;
            System.Collections.Generic.HashSet<object>.ctor(x0, 0x14);
            this.broadcastedFactions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            System.Object.ctor(this); // tail call
            return;
            L_21495F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
