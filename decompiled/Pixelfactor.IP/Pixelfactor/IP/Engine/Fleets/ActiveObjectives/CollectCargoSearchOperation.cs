// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveObjectives
// TypeDefIndex: 1850
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveObjectives
{
    public class CollectCargoSearchOperation
    {
        // ---- Fields ----
        private bool hasFinished; // 0x10
        private Unit bestCargo; // 0x18
        private float bestScore; // 0x20
        private Fleet fleet; // 0x28
        private Queue<CollectCargoSearchOperationItem> searchItems; // 0x30
        private Vector3 sectorPosition; // 0x38
        private Sector sectorTarget; // 0x48
        private float maxRange; // 0x50
        private float largestCargoSpace; // 0x54

        // ---- Methods ----

        // RVA: 0x2087114 Offset: 0x2087114
        public void Initialise(Fleet fleet, Sector sectorTarget, Vector3 sectorTargetPosition)
        {
            if ((*(0x3B0B7F8) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = this;
                x2 = sectorTarget;
                x20 = fleet;
                x21 = sectorTarget;
                x22 = 0x3b0b000;
                x3 = sectorTargetPosition;
                goto L_2087198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B7F8) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = 0x3b0b000;
            L_2087198:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            this.hasFinished = 0;
            this.bestCargo = 0;
            IL2CPP_WRITE_BARRIER((this + 0x18), 0);
            this.bestScore = 0;
            this.sectorTarget = sectorTarget;
            IL2CPP_WRITE_BARRIER((this + 0x48), sectorTarget);
            this.fleet = fleet;
            IL2CPP_WRITE_BARRIER((this + 0x28), fleet);
            MEM32((this + 0x28) + 0x2C) = 0;
            MEM64((this + 0x28) + 0x10) = f10;
            MEM64((this + 0x28) + 0x18) = f9;
            MEM32((this + 0x28) + 0x18) = f8;
            if (fleet == 0) goto L_208734C;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_208734C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_2087230:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2087318;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2087254;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2087254:
            t3 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2087230;
            }
            if (fleet == 0) {
                x0 = t3;
                goto L_2087344;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x188);
                goto L_2087280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(fleet + 0x188);
            L_2087280:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2087230;
            }
            if (MEM64(fleet + 0x188) == 0) {
                x0 = t4;
                goto L_2087348;
            }
            if (MEM8(MEM64(fleet + 0x188) + 0x30) == 0) {
                x0 = t4;
                goto L_2087230;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0xC8);
                goto L_20872B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(fleet + 0xC8);
            L_20872B8:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2087230;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x160);
                goto L_20872E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(fleet + 0x160);
            L_20872E0:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2087230;
            }
            if (MEM64(fleet + 0xC8) == 0) {
                x0 = MEM64(fleet + 0xC8);
                goto L_2087350;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(MEM64(fleet + 0xC8));
            this.largestCargoSpace = (this.largestCargoSpace > t7 ? this.largestCargoSpace : t7);
            goto L_2087230;
            L_2087318:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2087324:
            return;
            L_2087344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2087348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208734C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2087350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2087384;
            L_2087384:
            if (x1 != 1) {
                x19 = x0;
                goto L_20873B8;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_2087324;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_20873B8:
            x20 = 0;
            goto L_20873C4;
            L_20873C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20873DC;
            _Unwind_Resume(x19);
            L_20873DC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20873E8 Offset: 0x20873E8
        public void InitialiseAndPopulateSearchItem(Fleet fleet, Sector sectorTarget, Vector3 sectorTargetPosition)
        {
            if ((*(0x3B0B7F9) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = this;
                x20 = sectorTarget;
                x21 = fleet;
                x3 = sectorTargetPosition;
                goto L_2087434;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.get_Count()));
            *(0x3B0B7F9) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_2087434:
            Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation.Initialise(this, fleet, sectorTarget, x3);
            Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation.PopulateSearchItems(this);
            if (this.searchItems == 0) goto L_2087488;
            if (MEM32(this.searchItems + 0x20) != 0) goto L_2087470;
            this.hasFinished = 1;
            L_2087470:
            return;
            L_2087488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208748C Offset: 0x208748C
        public void PopulateSearchItems()
        {
            if ((*(0x3B0B7FA) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = this;
                goto L_2087520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.Enqueue()));
            *(0x3B0B7FA) = 1;
            x19 = 0x3b0b000;
            L_2087520:
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_2087810;
            }
            System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.Clear(this.searchItems);
            if (this.fleet == 0) goto L_2087810;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.fleet + 0x148);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_208755C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.fleet + 0x148);
            x25 = &slot(typeof(UnityEngine.Object));
            L_208755C:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_20877E8;
            if (x19 == 0) {
                x0 = t1;
                goto L_2087810;
            }
            if (MEM64(x19 + 0xA0) == 0) {
                x0 = MEM64(x19 + 0xA0);
                goto L_2087810;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetAllDiscoveredUnitIdsOfType(MEM64(x19 + 0xA0), 4);
            if (t2 == 0) goto L_20877E8;
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<int>);
                x19 = t2;
                goto L_20875C8;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<int>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x19 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_20875B0:
            if (MEM64(x10 - 0x8) == x1) goto L_20875D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20875B0;
            }
            L_20875C8:
            il2cpp_helper_0xB00148(x19);
            goto L_20875E4;
            L_20875D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20875E4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                goto L_2087814;
            }
            x0 = t3;
            x19 = t3;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(methodof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.Enqueue()));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<int>));
            x28 = 0x3b06000;
            L_2087620:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_2087650;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2087638:
            if (MEM64(x10 - 0x8) == x1) goto L_2087660;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2087638;
            }
            L_2087650:
            il2cpp_helper_0xB00148(x19);
            goto L_208766C;
            L_2087660:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_208766C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_208777C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20876AC;
            }
            x0 = t4;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2087694:
            if (MEM64(x10 - 0x8) == x1) goto L_20876BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2087694;
            }
            L_20876AC:
            il2cpp_helper_0xB00148(x19);
            goto L_20876C8;
            L_20876BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20876C8:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = t5;
                goto L_20876E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = t5;
            L_20876E8:
            if (MEM8(x28 + 0x7FB) != 0) goto L_20876FC;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0x7FB) = x29;
            L_20876FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2087710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2087710:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2087808;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x22);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t6;
                goto L_208773C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t6;
            L_208773C:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2087620;
            }
            local_8 = x22;
            IL2CPP_WRITE_BARRIER((sp + 8), x22);
            if (this.searchItems == 0) goto L_208780C;
            System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.Enqueue(this.searchItems, x22);
            goto L_2087620;
            L_208777C:
            x20 = 0;
            L_2087780:
            if (x19 == 0) goto L_20877E4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20877BC;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20877A4:
            if (MEM64(x10 - 0x8) == x1) goto L_20877CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20877A4;
            }
            L_20877BC:
            il2cpp_helper_0xB00148(x19);
            goto L_20877D8;
            L_20877CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20877D8:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20877E4:
            if (x20 != 0) goto L_2087818;
            L_20877E8:
            return;
            L_2087808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208780C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2087810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2087814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2087818:
            il2cpp_helper_0xAF5570(x20);
            goto L_2087844;
            L_2087844:
            if (x1 != 1) {
                x21 = x0;
                goto L_2087868;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_2087780;
            L_2087868:
            if (x19 == 0) {
                x20 = 0;
                goto L_20878D0;
            }
            x20 = 0;
            L_2087870:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20878A8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2087890:
            if (MEM64(x10 - 0x8) == x1) goto L_20878B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2087890;
            }
            L_20878A8:
            il2cpp_helper_0xB00148(x19);
            goto L_20878C4;
            L_20878B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20878C4:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20878D0:
            if (x20 != 0) goto L_20878DC;
            _Unwind_Resume(x21);
            L_20878DC:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2087870;
            }
            x21 = x0;
            goto L_20878D0;
        }

        // RVA: 0x20878FC Offset: 0x20878FC
        public void ProcessUntilCompletion()
        {
            if (this.hasFinished != 0) goto L_208792C;
            f8 = *(0x2ADDD84);
            x19 = this;
            L_2087918:
            Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation.Process(this, x1);
            if (this.hasFinished == 0) goto L_2087918;
            L_208792C:
            return;
        }

        // RVA: 0x2087938 Offset: 0x2087938
        public void Process(float elapsedTime)
        {
            if ((*(0x3B0B7FB) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                goto L_208796C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.get_Count()));
            *(0x3B0B7FB) = 1;
            f8 = f0;
            L_208796C:
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation.GetTradeSearches(this, x1);
            if (t1 < 1) goto L_20879B4;
            x0 = t1;
            x20 = t1;
            L_2087984:
            if (this.searchItems == 0) goto L_20879C4;
            if (MEM32(this.searchItems + 0x20) < 1) goto L_20879AC;
            Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation.ProcessNextItem(this);
            if (MEM32(this.searchItems + 0x20) != 1) {
                x20 = (x20 - 1);
                goto L_2087984;
            }
            goto L_20879B4;
            L_20879AC:
            this.hasFinished = 1;
            L_20879B4:
            return;
            L_20879C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2087AFC Offset: 0x2087AFC
        private void ProcessNextItem()
        {
            if ((*(0x3B0B7FC) & 1) != 0) {
                x19 = this;
                goto L_2087B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.Dequeue()));
            *(0x3B0B7FC) = 1;
            L_2087B3C:
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_2087C28;
            }
            t1 = System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.Dequeue(this.searchItems);
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, t1, MEM64(MEM64(this) + 0x180), x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_2087C14;
            if (t1 == 0) {
                x0 = t2;
                goto L_2087C28;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1B8))(t1, MEM64(MEM64(t1) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.Maths.GetDistanceIgnoreY(0, x1);
            if (t4 >= 0) goto L_2087C14;
            if (MEM64(t1 + 0x80) == 0) {
                x0 = MEM64(t1 + 0x80);
                goto L_2087C28;
            }
            t5 = Pixelfactor.IP.Engine.Cargo.get_CreditsValue(MEM64(t1 + 0x80));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = t4;
                f9 = (float)(t5);
                x20 = t1;
                x21 = (this + 0x18);
                x22 = this.bestCargo;
                goto L_2087BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = t4;
            f9 = (float)(t5);
            x20 = t1;
            x21 = (this + 0x18);
            x22 = this.bestCargo;
            L_2087BDC:
            t6 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t6 & 1) != 0) {
                f8 = (f9 - f8);
                goto L_2087C00;
            }
            if ((f9 - f8) <= this.bestScore) goto L_2087C14;
            f8 = (f9 - f8);
            L_2087C00:
            this.bestCargo = x20;
            IL2CPP_WRITE_BARRIER(x21, x20);
            this.bestScore = f8;
            L_2087C14:
            return;
            L_2087C28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20879C8 Offset: 0x20879C8
        private int GetTradeSearches(float elapsedTime)
        {
            if ((*(0x3B0B7FD) & 1) != 0) {
                f8 = f0;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2087A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B7FD) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2087A04:
            t1 = Pixelfactor.IP.Engine.Core.FleetExtensions.IsPlayerFaction(this.fleet);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_2087A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_2087A28:
            if (*(0x3B067FB) != 0) goto L_2087A48;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2087A48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2087A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2087A5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2087AF8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_2087AF8;
            }
            if ((x19 & 1) == 0) {
                x0 = t2;
                goto L_2087A8C;
            }
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(t2 + 0x48);
                goto L_2087AB0;
            }
            f9 = MEM32(t2 + 0x48);
            x19 = 0x3b07000;
            goto L_2087A9C;
            L_2087A8C:
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(x0 + 0x44);
                goto L_2087AB0;
            }
            f9 = MEM32(x0 + 0x44);
            x19 = 0x3b07000;
            L_2087A9C:
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x19 + 0x29D) = 1;
            L_2087AB0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_2087ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_2087ACC:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_2087AF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2087C2C Offset: 0x2087C2C
        private void OnNoMoreSearchItems()
        {
            this.hasFinished = 1;
            return;
        }

        // RVA: 0x2087C38 Offset: 0x2087C38
        public Unit get_BestCargoUnit()
        {
            return this.bestCargo;
        }

        // RVA: 0x2087C40 Offset: 0x2087C40
        public float get_BestScore()
        {
            return this;
        }

        // RVA: 0x2087C48 Offset: 0x2087C48
        public float get_MaxRange()
        {
            return this;
        }

        // RVA: 0x2087C50 Offset: 0x2087C50
        public void set_MaxRange(float value)
        {
            this.maxRange = f0;
            return;
        }

        // RVA: 0x2087C58 Offset: 0x2087C58
        public bool get_HasFinished()
        {
            return this.hasFinished;
        }

        // RVA: 0x2087C60 Offset: 0x2087C60
        protected virtual bool IsCargoUnitValidTarget(Unit cargoUnit)
        {
            if ((*(0x3B0B7FE) & 1) != 0) {
                x1 = cargoUnit;
                x19 = cargoUnit;
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2087C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B7FE) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2087C9C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2087CAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2087CAC:
            t1 = UnityEngine.Object.op_Inequality(cargoUnit, 0);
            if ((t1 & 1) == 0) goto L_2087DC4;
            if (cargoUnit == 0) {
                x0 = t1;
                goto L_2087DD8;
            }
            if (MEM8(cargoUnit + 0x30) == 0) goto L_2087DC4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(cargoUnit + 0x20);
                x22 = this.sectorTarget;
                goto L_2087CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(cargoUnit + 0x20);
            x22 = this.sectorTarget;
            L_2087CE4:
            t2 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t2 & 1) != 0) goto L_2087DC4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(cargoUnit + 0x80);
                goto L_2087D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(cargoUnit + 0x80);
            L_2087D0C:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) != 0) goto L_2087DC4;
            if (MEM64(cargoUnit + 0x80) == 0) {
                x0 = MEM64(cargoUnit + 0x80);
                goto L_2087DD8;
            }
            t4 = Pixelfactor.IP.Engine.Cargo.get_Volume(MEM64(cargoUnit + 0x80));
            if (t4 > (this.largestCargoSpace * *(0x2ADE7A0))) goto L_2087DC4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(cargoUnit + 0xD0);
                goto L_2087D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(cargoUnit + 0xD0);
            L_2087D5C:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) goto L_2087DC4;
            if (this.fleet == 0) {
                x0 = t5;
                goto L_2087DD8;
            }
            t6 = Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoHelper.CalculateCargoOwnership(MEM64(cargoUnit + 0x80), MEM64(this.fleet + 0x148));
            if (MEM64(cargoUnit + 0x80) == 0) {
                x0 = t6;
                goto L_2087DD8;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                x5 = t6;
                goto L_2087DD8;
            }
            t7 = Pixelfactor.IP.Engine.Fleet.ScoreCargoToCollect(this.fleet, 0, cargoUnit, MEM64(MEM64(cargoUnit + 0x80) + 0x18), MEM32(MEM64(cargoUnit + 0x80) + 0x38), t6);
            x0 = (t7 > -0x800001 ? 1 : 0);
            goto L_2087DC8;
            L_2087DC4:
            x0 = 0;
            L_2087DC8:
            return x0;
            L_2087DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2087DDC Offset: 0x2087DDC
        public void .ctor()
        {
            if ((*(0x3B0B7FF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>));
                goto L_2087E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>));
            *(0x3B0B7FF) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<CollectCargoSearchOperationItem>));
            L_2087E1C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2087EB0;
            System.Collections.Generic.Queue<CollectCargoSearchOperationItem>.ctor(x0, 0x64);
            this.searchItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            if (*(0x3B0666F) != 0) goto L_2087E70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2087E70:
            this.maxRange = 0x44bb;
            this.sectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x40) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            System.Object.ctor(this); // tail call
            return;
            L_2087EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
