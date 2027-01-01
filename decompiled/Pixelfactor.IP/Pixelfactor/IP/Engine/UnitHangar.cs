// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1220
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitHangar : MonoBehaviour
    {
        // ---- Fields ----
        private static List<ShipHullType> hullTypes; // 0x0
        private static List<UnitHangarBay> unoccupiedBayCache; // 0x8
        private UnitComponentHolder unitComponents; // 0x18
        private List<UnitHangarBay> bays; // 0x20
        private List<UnitHangarBay> unoccupiedBays; // 0x28
        private List<UnitComponentHolder> dockedShips; // 0x30
        private static List<UnitHangarBay> bayCache; // 0x10
        private UnitHangar.DockedUnitsChangedHandler DockedUnitsChanged; // 0x38
        private ShipHullType largestDockableHullType; // 0x40

        // ---- Methods ----

        // RVA: 0x1F6113C Offset: 0x1F6113C
        public void add_DockedUnitsChanged(UnitHangar.DockedUnitsChangedHandler value)
        {
            if ((*(0x3B0AE59) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F61170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler));
            *(0x3B0AE59) = 1;
            L_1F61170:
            x20 = (this + 0x38);
            x21 = this.DockedUnitsChanged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler));
            L_1F6117C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F611A4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F611D0;
            }
            x8 = t1;
            L_1F611A4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F6117C;
            }
            return;
            L_1F611D0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F611D8 Offset: 0x1F611D8
        public void remove_DockedUnitsChanged(UnitHangar.DockedUnitsChangedHandler value)
        {
            if ((*(0x3B0AE5A) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F6120C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler));
            *(0x3B0AE5A) = 1;
            L_1F6120C:
            x20 = (this + 0x38);
            x21 = this.DockedUnitsChanged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar.DockedUnitsChangedHandler));
            L_1F61218:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F61240;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F6126C;
            }
            x8 = t1;
            L_1F61240:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F61218;
            }
            return;
            L_1F6126C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F61274 Offset: 0x1F61274
        public ShipHullType CalculateLargestDockableHullType()
        {
            if ((*(0x3B0AE5B) & 1) != 0) {
                x19 = this;
                goto L_1F612C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.GetEnumerator()));
            *(0x3B0AE5B) = 1;
            L_1F612C8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F6134C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bays);
            x0 = t1;
            x19 = 1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            L_1F61300:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F61328;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1F61348;
            }
            x0 = t2;
            x19 = (*(0x1C) > x19 ? *(0x1C) : x19);
            goto L_1F61300;
            L_1F61328:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F61334:
            return x19;
            L_1F61348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6134C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F61354:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F61390;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F61334;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x21 = x0;
            L_1F61390:
            x20 = 0;
            goto L_1F6139C;
            L_1F6139C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F613BC;
            _Unwind_Resume(x21);
            L_1F613BC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F613C8 Offset: 0x1F613C8
        public UnitComponentHolder get_UnitComponents()
        {
            return this.unitComponents;
        }

        // RVA: 0x1F613D0 Offset: 0x1F613D0
        public void set_UnitComponents(UnitComponentHolder value)
        {
            this.unitComponents = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1F613D8 Offset: 0x1F613D8
        public List<UnitComponentHolder> get_DockedShips()
        {
            return this.dockedShips;
        }

        // RVA: 0x1F58BF0 Offset: 0x1F58BF0
        public int get_DockedUnitCount()
        {
            if ((*(0x3B0AE5C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F58C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            *(0x3B0AE5C) = 1;
            L_1F58C1C:
            if (this.dockedShips == 0) goto L_1F58C34;
            return MEM32(this.dockedShips + 0x18);
            L_1F58C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F51658 Offset: 0x1F51658
        public void Init(UnitComponentHolder unitComponents)
        {
            if ((*(0x3B0AE5D) & 1) != 0) {
                x19 = this;
                x20 = unitComponents;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F516C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unit has hangar without any bays" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UnitHangar is missing UnitComponentHolder component" /* string literal */);
            *(0x3B0AE5D) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F516C4:
            this.unitComponents = unitComponents;
            IL2CPP_WRITE_BARRIER((this + 0x18), unitComponents);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64((this + 0x18));
                x21 = (this + 0x18);
                goto L_1F516EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64((this + 0x18));
            x21 = (this + 0x18);
            L_1F516EC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F51738;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("UnitHangar is missing UnitComponentHolder component" /* string literal */);
                goto L_1F51720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("UnitHangar is missing UnitComponentHolder component" /* string literal */);
            L_1F51720:
            UnityEngine.Debug.LogWarning(MEM64(x19)); // tail call
            return;
            L_1F51738:
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F517B8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_HangarComponent(MEM64(x21), x19);
            Pixelfactor.IP.Engine.UnitHangar.FindBays(x19);
            if (MEM64(x19 + 0x20) == 0) goto L_1F517B8;
            if (MEM32(MEM64(x19 + 0x20) + 0x18) == 0) goto L_1F51784;
            Pixelfactor.IP.Engine.UnitHangar.InitBays(x19);
            t2 = Pixelfactor.IP.Engine.UnitHangar.CalculateLargestDockableHullType(x19);
            MEM32(x19 + 0x40) = t2;
            return;
            L_1F51784:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("Unit has hangar without any bays" /* string literal */);
                goto L_1F5179C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = &slot("Unit has hangar without any bays" /* string literal */);
            L_1F5179C:
            UnityEngine.Debug.LogError(MEM64(x20), x19); // tail call
            return;
            L_1F517B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F61748 Offset: 0x1F61748
        private void OutputDuplicateBayIds()
        {
            if ((*(0x3B0AE5E) & 1) != 0) {
                x19 = this;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar.<>c));
                goto L_1F6186C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.GroupBy<UnitHangarBay, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<IGrouping<int, UnitHangarBay>, IGrouping<int, UnitHangarBay>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<IGrouping<int, UnitHangarBay>, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<IGrouping<int, UnitHangarBay>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<IGrouping<int, UnitHangarBay>>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<IGrouping<int, UnitHangarBay>, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitHangarBay, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<IGrouping<int, UnitHangarBay>, IGrouping<int, UnitHangarBay>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<IGrouping<int, UnitHangarBay>, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IGrouping<int, UnitHangarBay>>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitHangar.<>c.<OutputDuplicateBayIds>b__21_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitHangar.<>c.<OutputDuplicateBayIds>b__21_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitHangar.<>c.<OutputDuplicateBayIds>b__21_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitHangar.<>c.<OutputDuplicateBayIds>b__21_3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitHangar.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("," /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("UnitHangar contains bay with non-unique Id: {0}" /* string literal */);
            *(0x3B0AE5E) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar.<>c));
            L_1F6186C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                x20 = this.bays;
                goto L_1F61884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            x20 = this.bays;
            L_1F61884:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F618EC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<UnitHangarBay, int>));
                goto L_1F618A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x21 = &slot(typeof(System.Func<UnitHangarBay, int>));
            L_1F618A8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F61BE4;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.UnitHangar.<>c.<OutputDuplicateBayIds>b__21_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1F618EC:
            t1 = System.Linq.Enumerable.GroupBy<object, int>(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x26);
                goto L_1F61920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t1;
            x8 = MEM64(x26);
            L_1F61920:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1F6198C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<IGrouping<int, UnitHangarBay>, bool>));
                goto L_1F61948;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<IGrouping<int, UnitHangarBay>, bool>));
            x8 = MEM64(x26);
            L_1F61948:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F61BE4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.UnitHangar.<>c.<OutputDuplicateBayIds>b__21_1()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1F6198C:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x26);
                goto L_1F619C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t2;
            x8 = MEM64(x26);
            L_1F619C0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1F61A2C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<IGrouping<int, UnitHangarBay>, IGrouping<int, UnitHangarBay>>));
                goto L_1F619E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<IGrouping<int, UnitHangarBay>, IGrouping<int, UnitHangarBay>>));
            x8 = MEM64(x26);
            L_1F619E8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F61BE4;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.UnitHangar.<>c.<OutputDuplicateBayIds>b__21_2()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_1F61A2C:
            t3 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F61BE4;
            }
            if (MEM32(t4 + 0x18) < 1) goto L_1F61BCC;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot("UnitHangar contains bay with non-unique Id: {0}" /* string literal */);
                x22 = t4;
                x23 = &slot("," /* string literal */);
                x8 = MEM64(x26);
                goto L_1F61AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = x0;
            x21 = &slot("UnitHangar contains bay with non-unique Id: {0}" /* string literal */);
            x22 = t4;
            x23 = &slot("," /* string literal */);
            x8 = MEM64(x26);
            L_1F61AA8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x21 = MEM64(x21);
                x23 = MEM64(x23);
                x24 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_1F61B1C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = MEM64(x21);
                x23 = MEM64(x23);
                x24 = &slot(typeof(System.Func<IGrouping<int, UnitHangarBay>, string>));
                goto L_1F61AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = MEM64(x21);
            x23 = MEM64(x23);
            x24 = &slot(typeof(System.Func<IGrouping<int, UnitHangarBay>, string>));
            x8 = MEM64(x26);
            L_1F61AD8:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1F61BE4;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.UnitHangar.<>c.<OutputDuplicateBayIds>b__21_3()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x20), x0);
            x24 = x0;
            L_1F61B1C:
            t5 = System.Linq.Enumerable.Select<object, object>(x22, x24);
            t6 = System.Linq.Enumerable.ToArray<object>(t5);
            t7 = System.String.Join(x23, t6);
            if (x20 == 0) {
                x0 = t7;
                goto L_1F61BE4;
            }
            if (t7 == 0) {
                x0 = t7;
                x22 = t7;
                goto L_1F61B74;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_1F61BEC;
            x22 = t7;
            L_1F61B74:
            if (MEM32(x20 + 0x18) == 0) goto L_1F61BE8;
            MEM64(x20 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x22);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) goto L_1F61BA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            L_1F61BA4:
            UnityEngine.Debug.LogErrorFormat(this, x21, x20); // tail call
            return;
            L_1F61BCC:
            return;
            L_1F61BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F61BE8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F61BEC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F61BF8 Offset: 0x1F61BF8
        public ShipHullType get_LargestDockableHullType()
        {
            return this.largestDockableHullType;
        }

        // RVA: 0x1F613E0 Offset: 0x1F613E0
        public void FindBays()
        {
            if ((*(0x3B0AE5F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F6145C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<UnitHangarBay>()));
            *(0x3B0AE5F) = 1;
            L_1F6145C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.bays == 0) goto L_1F61584;
            MEM32(this.bays + 0x18) = 0;
            MEM32(this.bays + 0x1C) = (MEM32(this.bays + 0x1C) + 1);
            if (MEM32(this.bays + 0x18) < 1) {
                x2 = MEM32(this.bays + 0x18);
                x20 = &slot(methodof(Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<UnitHangarBay>()));
                goto L_1F61498;
            }
            System.Array.Clear(MEM64(this.bays + 0x10), 0, MEM32(this.bays + 0x18));
            x20 = &slot(methodof(Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<UnitHangarBay>()));
            L_1F61498:
            t1 = UnityEngine.Component.get_transform(this);
            t2 = Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<object>(t1, 1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F61584;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List<UnitHangarBay>.Add()));
            L_1F614E0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F61554;
            }
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F61574;
            }
            MEM32(this.bays + 0x1C) = (MEM32(this.bays + 0x1C) + 1);
            if (MEM64(this.bays + 0x10) == 0) {
                x0 = this.bays;
                x1 = 0;
                goto L_1F6157C;
            }
            if (MEM64(this.bays + 0x18) >= MEM32(MEM64(this.bays + 0x10) + 0x18)) {
                x0 = this.bays;
                x1 = 0;
                x9 = MEM64(x22);
                goto L_1F61540;
            }
            MEM32(this.bays + 0x18) = (MEM64(this.bays + 0x18) + 1);
            MEM64((MEM64(this.bays + 0x10) + MEM64(this.bays + 0x18)) + 0x20) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.bays + 0x10) + MEM64(this.bays + 0x18)) + 0x20), 0);
            goto L_1F614E0;
            L_1F61540:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_1F614E0;
            L_1F61554:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F61560:
            return;
            L_1F61574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6157C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_1F61584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F61594;
            L_1F61594:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F615C8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1F61560;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F615C8:
            x20 = 0;
            goto L_1F615D4;
            L_1F615D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F615EC;
            _Unwind_Resume(x19);
            L_1F615EC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F61C00 Offset: 0x1F61C00
        public List<UnitHangarBay> get_Bays()
        {
            return this.bays;
        }

        // RVA: 0x1F615F8 Offset: 0x1F615F8
        public void InitBays()
        {
            if ((*(0x3B0AE60) & 1) != 0) {
                x19 = this;
                goto L_1F6164C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.GetEnumerator()));
            *(0x3B0AE60) = 1;
            L_1F6164C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F616C8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bays);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            L_1F61680:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F616A0;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F616C4;
            }
            Pixelfactor.IP.Engine.UnitHangarBay.Init(0);
            goto L_1F61680;
            L_1F616A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F616AC:
            Pixelfactor.IP.Engine.UnitHangar.RefreshUnoccupiedBays(this);
            return;
            L_1F616C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F616C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F616D4;
            L_1F616D4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F61710;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F616AC;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_1F61710:
            x21 = 0;
            goto L_1F6171C;
            L_1F6171C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F6173C;
            _Unwind_Resume(x20);
            L_1F6173C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F56200 Offset: 0x1F56200
        public void UpdateDockedUnitsScene()
        {
            if ((*(0x3B0AE61) & 1) != 0) {
                x19 = this;
                goto L_1F56254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            *(0x3B0AE61) = 1;
            L_1F56254:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.dockedShips == 0) {
                x0 = this.dockedShips;
                goto L_1F56304;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.dockedShips);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            L_1F56298:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F562D8;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1F562F8;
            }
            if (this.unitComponents == 0) {
                x0 = t2;
                goto L_1F562FC;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t2;
                goto L_1F562F4;
            }
            if (MEM64(local_18 + 0x188) == 0) {
                x0 = MEM64(local_18 + 0x188);
                goto L_1F56300;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64(local_18 + 0x188), MEM64(MEM64(this.unitComponents + 0x188) + 0x20));
            goto L_1F56298;
            L_1F562D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F562E4:
            return;
            L_1F562F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F562F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F562FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F56300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F56304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5631C;
            L_1F5631C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F56358;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) == 0) goto L_1F562E4;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1F56358:
            x20 = 0;
            goto L_1F56364;
            L_1F56364:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F56384;
            _Unwind_Resume(x19);
            L_1F56384:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F56764 Offset: 0x1F56764
        public UnitHangarBay GetBestUnoccupiedBay(UnitComponentHolder unit)
        {
            return Pixelfactor.IP.Engine.UnitHangar.GetBestUnoccupiedBay(this, unit, this.unoccupiedBays); // tail call
        }

        // RVA: 0x1F6201C Offset: 0x1F6201C
        public UnitHangarBay GetBestUnoccupiedBay(ShipHullType hullType)
        {
        }

        // RVA: 0x1F61FF4 Offset: 0x1F61FF4
        public UnitHangarBay GetBestUnoccupiedBay(UnitComponentHolder unit, List<UnitHangarBay> unoccupiedBays)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                x2 = unoccupiedBays;
                goto L_1F62018;
            }
            if (MEM64(unit + 0x188) == 0) goto L_1F62018;
            if (MEM64(MEM64(unit + 0x188) + 0xE0) == 0) goto L_1F62018;
            return Pixelfactor.IP.Engine.UnitHangar.GetBestUnoccupiedBay(this, MEM32(MEM64(MEM64(unit + 0x188) + 0xE0) + 0x9C), unoccupiedBays); // tail call
            L_1F62018:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F62024 Offset: 0x1F62024
        public UnitHangarBay GetBestUnoccupiedBay(ShipHullType hullType, List<UnitHangarBay> unoccupiedBays)
        {
            if ((*(0x3B0AE62) & 1) != 0) {
                x0 = this;
                x1 = hullType;
                x19 = unoccupiedBays;
                x2 = unoccupiedBays;
                x20 = hullType;
                x21 = this;
                goto L_1F62068;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.get_Item()));
            *(0x3B0AE62) = 1;
            L_1F62068:
            if (this.largestDockableHullType < hullType) goto L_1F620A8;
            if (unoccupiedBays == 0) goto L_1F620BC;
            if (MEM32(unoccupiedBays + 0x18) < 1) goto L_1F620A8;
            return System.Collections.Generic.List<object>.get_Item(unoccupiedBays, 0); // tail call
            L_1F620A8:
            return 0;
            L_1F620BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F620C0 Offset: 0x1F620C0
        internal void NotifyBayUnitChanged(UnitHangarBay bay, UnitComponentHolder oldUnit, UnitComponentHolder newUnit)
        {
        }

        // RVA: 0x1F62328 Offset: 0x1F62328
        public bool AddUnit(UnitComponentHolder unit)
        {
            if ((*(0x3B0AE63) & 1) != 0) {
                x19 = this;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F6237C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot find bay for unit" /* string literal */);
            *(0x3B0AE63) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F6237C:
            t1 = Pixelfactor.IP.Engine.UnitHangar.GetBestUnoccupiedBay(this, unit, this.unoccupiedBays);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F623A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_1F623A4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F623D0;
            if (x21 == 0) {
                x0 = t2;
                goto L_1F62414;
            }
            Pixelfactor.IP.Engine.UnitHangarBay.set_DockedUnit(x21, unit);
            x0 = 1;
            goto L_1F62404;
            L_1F623D0:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cannot find bay for unit" /* string literal */);
                goto L_1F623F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cannot find bay for unit" /* string literal */);
            L_1F623F0:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            x0 = 0;
            L_1F62404:
            return x0;
            L_1F62414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F62418 Offset: 0x1F62418
        public List<UnitHangarBay> get_UnoccupiedBays()
        {
            return this.unoccupiedBays;
        }

        // RVA: 0x1F620C4 Offset: 0x1F620C4
        private void OnDockedUnitsChanged(UnitHangarBay bay, UnitComponentHolder oldShip, UnitComponentHolder newShip)
        {
            if ((*(0x3B0AE64) & 1) != 0) {
                x1 = bay;
                x19 = newShip;
                x2 = oldShip;
                x20 = oldShip;
                x21 = bay;
                x22 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = newShip;
                goto L_1F6213C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE64) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F6213C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F6214C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F6214C:
            t1 = UnityEngine.Object.op_Inequality(oldShip, newShip);
            if ((t1 & 1) == 0) goto L_1F62310;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F62170;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F62170:
            t2 = UnityEngine.Object.op_Equality(oldShip, 0);
            if ((t2 & 1) != 0) goto L_1F621A8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F62194;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F62194:
            t3 = UnityEngine.Object.op_Equality(newShip, 0);
            if ((t3 & 1) == 0) goto L_1F622D8;
            L_1F621A8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F621B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F621B8:
            t4 = UnityEngine.Object.op_Equality(newShip, 0);
            if ((t4 & 1) == 0) goto L_1F62224;
            if (this.unoccupiedBays == 0) {
                x0 = this.unoccupiedBays;
                goto L_1F62324;
            }
            MEM32(this.unoccupiedBays + 0x1C) = (MEM32(this.unoccupiedBays + 0x1C) + 1);
            if (MEM64(this.unoccupiedBays + 0x10) == 0) {
                x0 = this.unoccupiedBays;
                goto L_1F62324;
            }
            if (MEM64(this.unoccupiedBays + 0x18) >= MEM32(MEM64(this.unoccupiedBays + 0x10) + 0x18)) {
                x0 = this.unoccupiedBays;
                x9 = methodof(System.Collections.Generic.List<UnitHangarBay>.Add());
                goto L_1F6227C;
            }
            MEM32(this.unoccupiedBays + 0x18) = (MEM64(this.unoccupiedBays + 0x18) + 1);
            MEM64((MEM64(this.unoccupiedBays + 0x10) + MEM64(this.unoccupiedBays + 0x18)) + 0x20) = bay;
            IL2CPP_WRITE_BARRIER(((MEM64(this.unoccupiedBays + 0x10) + MEM64(this.unoccupiedBays + 0x18)) + 0x20), bay);
            goto L_1F62290;
            L_1F62224:
            if (this.dockedShips == 0) {
                x0 = this.dockedShips;
                goto L_1F62324;
            }
            MEM32(this.dockedShips + 0x1C) = (MEM32(this.dockedShips + 0x1C) + 1);
            if (MEM64(this.dockedShips + 0x10) == 0) {
                x0 = this.dockedShips;
                goto L_1F62324;
            }
            if (MEM64(this.dockedShips + 0x18) >= MEM32(MEM64(this.dockedShips + 0x10) + 0x18)) {
                x0 = this.dockedShips;
                x9 = methodof(System.Collections.Generic.List<UnitComponentHolder>.Add());
                goto L_1F622A8;
            }
            MEM32(this.dockedShips + 0x18) = (MEM64(this.dockedShips + 0x18) + 1);
            MEM64((MEM64(this.dockedShips + 0x10) + MEM64(this.dockedShips + 0x18)) + 0x20) = newShip;
            IL2CPP_WRITE_BARRIER(((MEM64(this.dockedShips + 0x10) + MEM64(this.dockedShips + 0x18)) + 0x20), newShip);
            goto L_1F622BC;
            L_1F6227C:
            System.Collections.Generic.List<object>.AddWithResize(x0, bay);
            L_1F62290:
            if (this.dockedShips == 0) {
                x0 = this.dockedShips;
                goto L_1F62324;
            }
            x0 = this.dockedShips;
            x1 = oldShip;
            x8 = &slot(methodof(System.Collections.Generic.List<UnitComponentHolder>.Remove()));
            goto L_1F622D0;
            L_1F622A8:
            System.Collections.Generic.List<object>.AddWithResize(x0, newShip);
            L_1F622BC:
            if (this.unoccupiedBays == 0) {
                x0 = this.unoccupiedBays;
                goto L_1F62324;
            }
            x0 = this.unoccupiedBays;
            x1 = bay;
            x8 = &slot(methodof(System.Collections.Generic.List<UnitHangarBay>.Remove()));
            L_1F622D0:
            System.Collections.Generic.List<object>.Remove(x0, bay);
            L_1F622D8:
            if (this.DockedUnitsChanged == 0) goto L_1F62310;
            goto MEM64(this.DockedUnitsChanged + 0x18); // indirect jump / switch
            L_1F62310:
            return;
            L_1F62324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F61CD4 Offset: 0x1F61CD4
        private void RefreshUnoccupiedBays()
        {
            if ((*(0x3B0AE65) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F61D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE65) = 1;
            L_1F61D70:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.dockedShips == 0) goto L_1F61F70;
            MEM32(this.dockedShips + 0x18) = 0;
            MEM32(this.dockedShips + 0x1C) = (MEM32(this.dockedShips + 0x1C) + 1);
            if (MEM32(this.dockedShips + 0x18) < 1) {
                x2 = MEM32(this.dockedShips + 0x18);
                goto L_1F61DA4;
            }
            System.Array.Clear(MEM64(this.dockedShips + 0x10), 0, MEM32(this.dockedShips + 0x18));
            L_1F61DA4:
            if (this.unoccupiedBays == 0) goto L_1F61F70;
            MEM32(this.unoccupiedBays + 0x18) = 0;
            MEM32(this.unoccupiedBays + 0x1C) = (MEM32(this.unoccupiedBays + 0x1C) + 1);
            if (MEM32(this.unoccupiedBays + 0x18) < 1) {
                x2 = MEM32(this.unoccupiedBays + 0x18);
                goto L_1F61DD0;
            }
            System.Array.Clear(MEM64(this.unoccupiedBays + 0x10), 0, MEM32(this.unoccupiedBays + 0x18));
            L_1F61DD0:
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F61F70;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bays);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<UnitHangarBay>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<UnitComponentHolder>.Add()));
            L_1F61E24:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F61F34;
            }
            if (0x3b0a000 == 0) {
                x0 = t2;
                goto L_1F61F5C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                x21 = *(0x3B0A020);
                goto L_1F61E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0a000;
            x21 = *(0x3B0A020);
            L_1F61E50:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F61EB4;
            if (this.unoccupiedBays == 0) {
                x0 = this.unoccupiedBays;
                goto L_1F61F64;
            }
            MEM32(this.unoccupiedBays + 0x1C) = (MEM32(this.unoccupiedBays + 0x1C) + 1);
            if (MEM64(this.unoccupiedBays + 0x10) == 0) {
                x0 = this.unoccupiedBays;
                goto L_1F61F68;
            }
            if (MEM64(this.unoccupiedBays + 0x18) >= MEM32(MEM64(this.unoccupiedBays + 0x10) + 0x18)) {
                x0 = this.unoccupiedBays;
                x9 = MEM64(x25);
                goto L_1F61F04;
            }
            MEM32(this.unoccupiedBays + 0x18) = (MEM64(this.unoccupiedBays + 0x18) + 1);
            MEM64((MEM64(this.unoccupiedBays + 0x10) + MEM64(this.unoccupiedBays + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(this.unoccupiedBays + 0x10) + MEM64(this.unoccupiedBays + 0x18)) + 0x20), x20);
            goto L_1F61E24;
            L_1F61EB4:
            if (this.dockedShips == 0) {
                x0 = this.dockedShips;
                goto L_1F61F60;
            }
            MEM32(this.dockedShips + 0x1C) = (MEM32(this.dockedShips + 0x1C) + 1);
            if (MEM64(this.dockedShips + 0x10) == 0) {
                x0 = this.dockedShips;
                goto L_1F61F6C;
            }
            if (MEM64(this.dockedShips + 0x18) >= MEM32(MEM64(this.dockedShips + 0x10) + 0x18)) {
                x0 = this.dockedShips;
                x9 = MEM64(x26);
                goto L_1F61F1C;
            }
            MEM32(this.dockedShips + 0x18) = (MEM64(this.dockedShips + 0x18) + 1);
            MEM64((MEM64(this.dockedShips + 0x10) + MEM64(this.dockedShips + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(this.dockedShips + 0x10) + MEM64(this.dockedShips + 0x18)) + 0x20), x21);
            goto L_1F61E24;
            L_1F61F04:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            goto L_1F61E24;
            L_1F61F1C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_1F61E24;
            L_1F61F34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F61F40:
            return;
            L_1F61F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F61F60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F61F64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F61F68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F61F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F61F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F61F90;
            L_1F61F90:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F61FC4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1F61F40;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F61FC4:
            x20 = 0;
            goto L_1F61FD0;
            L_1F61FD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F61FE8;
            _Unwind_Resume(x19);
            L_1F61FE8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5C2CC Offset: 0x1F5C2CC
        public bool CanUnitFitInHangarIgnoreOccupancy(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_1F5C2FC;
            }
            if (MEM64(unit + 0x188) == 0) goto L_1F5C2FC;
            if (MEM64(MEM64(unit + 0x188) + 0xE0) == 0) goto L_1F5C2FC;
            return (MEM32(MEM64(MEM64(unit + 0x188) + 0xE0) + 0x9C) <= this.largestDockableHullType ? 1 : 0);
            L_1F5C2FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F62420 Offset: 0x1F62420
        public bool CanUnitsFitInHangarIgnoreOccupancy(List<UnitComponentHolder> units)
        {
            if ((*(0x3B0AE66) & 1) != 0) {
                x1 = units;
                x19 = this;
                x20 = units;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar));
                goto L_1F624AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitHangar));
            *(0x3B0AE66) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar));
            L_1F624AC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F624C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F624C8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F62638;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (units == 0) goto L_1F62638;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(units);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<ShipHullType>.Add()));
            L_1F62524:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F625C0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F6254C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F6254C:
            if (units == 0) goto L_1F62628;
            if (MEM64(units + 0x188) == 0) goto L_1F62630;
            if (MEM64(MEM64(units + 0x188) + 0xE0) == 0) goto L_1F62618;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F62620;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x1 = MEM32(MEM64(MEM64(units + 0x188) + 0xE0) + 0x9C);
                goto L_1F62610;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x1 = MEM32(MEM64(MEM64(units + 0x188) + 0xE0) + 0x9C);
                x9 = MEM64(x24);
                goto L_1F625AC;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = MEM32(MEM64(MEM64(units + 0x188) + 0xE0) + 0x9C);
            x0 = MEM64(MEM64(x0 + 0xB8));
            goto L_1F62524;
            L_1F625AC:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, x1);
            goto L_1F62524;
            L_1F625C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F625CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F625E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F625E0:
            t3 = Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangar(this, MEM64(MEM64(x0 + 0xB8)), this.bays);
            return (t3 & 1);
            L_1F62610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62630:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x23 = x21;
            L_1F62638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F62654;
            L_1F62654:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F62688;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1F625CC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1F62688:
            x21 = 0;
            goto L_1F62694;
            L_1F62694:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F626AC;
            _Unwind_Resume(x20);
            L_1F626AC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F62838 Offset: 0x1F62838
        public bool CanUnitsFitInHangarIgnoreOccupancy(List<ShipHullType> hullTypes)
        {
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangar(this, hullTypes, this.bays); // tail call
        }

        // RVA: 0x1F62840 Offset: 0x1F62840
        public bool CanUnitsFitInHangar(List<UnitComponentHolder> controlledUnits)
        {
            if ((*(0x3B0AE67) & 1) != 0) {
                x1 = controlledUnits;
                x19 = this;
                x20 = controlledUnits;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar));
                goto L_1F628CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitHangar));
            *(0x3B0AE67) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitHangar));
            L_1F628CC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F628E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F628E8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F62A58;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (controlledUnits == 0) goto L_1F62A58;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(controlledUnits);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<ShipHullType>.Add()));
            L_1F62944:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F629E0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F6296C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F6296C:
            if (controlledUnits == 0) goto L_1F62A48;
            if (MEM64(controlledUnits + 0x188) == 0) goto L_1F62A50;
            if (MEM64(MEM64(controlledUnits + 0x188) + 0xE0) == 0) goto L_1F62A38;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F62A40;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x1 = MEM32(MEM64(MEM64(controlledUnits + 0x188) + 0xE0) + 0x9C);
                goto L_1F62A30;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x1 = MEM32(MEM64(MEM64(controlledUnits + 0x188) + 0xE0) + 0x9C);
                x9 = MEM64(x24);
                goto L_1F629CC;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = MEM32(MEM64(MEM64(controlledUnits + 0x188) + 0xE0) + 0x9C);
            x0 = MEM64(MEM64(x0 + 0xB8));
            goto L_1F62944;
            L_1F629CC:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, x1);
            goto L_1F62944;
            L_1F629E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F629EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F62A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F62A00:
            t3 = Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangar(this, MEM64(MEM64(x0 + 0xB8)), this.unoccupiedBays);
            return (t3 & 1);
            L_1F62A30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62A40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62A50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x23 = x21;
            L_1F62A58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F62A74;
            L_1F62A74:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F62AA8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1F629EC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1F62AA8:
            x21 = 0;
            goto L_1F62AB4;
            L_1F62AB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F62ACC;
            _Unwind_Resume(x20);
            L_1F62ACC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F62AD8 Offset: 0x1F62AD8
        public bool CanUnitsFitInHangar(List<ShipHullType> unitHullTypes)
        {
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangar(this, unitHullTypes, this.unoccupiedBays); // tail call
        }

        // RVA: 0x1F626B8 Offset: 0x1F626B8
        public bool CanUnitsFitInHangar(List<ShipHullType> unitHullTypes, List<UnitHangarBay> availableBays)
        {
            if ((*(0x3B0AE68) & 1) != 0) {
                x0 = this;
                x1 = unitHullTypes;
                x19 = availableBays;
                x2 = availableBays;
                x20 = this;
                x21 = unitHullTypes;
                goto L_1F62728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipHullType>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipHullType>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipHullType>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.get_Count()));
            *(0x3B0AE68) = 1;
            L_1F62728:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unitHullTypes == 0) goto L_1F627D0;
            t1 = System.Collections.Generic.List<Int32Enum>.GetEnumerator(unitHullTypes);
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipHullType>.MoveNext()));
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipHullType>.Dispose()));
            x25 = 0;
            L_1F62764:
            t2 = System.Collections.Generic.List.Enumerator<Int32Enum>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F62788;
            }
            x0 = t2;
            x23 = (x23 + 1);
            x25 = (0 > x25 ? 0 : x25);
            goto L_1F62764;
            L_1F62788:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 8));
            L_1F62794:
            if (x25 <= this.largestDockableHullType) goto L_1F627A8;
            x0 = 0;
            goto L_1F627B8;
            L_1F627A8:
            if (availableBays == 0) goto L_1F627D0;
            x0 = (x23 < MEM32(availableBays + 0x18) ? 1 : 0);
            L_1F627B8:
            return x0;
            L_1F627D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x22 = x0;
                goto L_1F62808;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F62794;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x22 = x0;
            L_1F62808:
            x21 = 0;
            goto L_1F62814;
            L_1F62814:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F6282C;
            _Unwind_Resume(x22);
            L_1F6282C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F62AE0 Offset: 0x1F62AE0
        public UnitHangarBay GetBayById(int bayId)
        {
            if ((*(0x3B0AE69) & 1) != 0) {
                x1 = bayId;
                x19 = bayId;
                x20 = this;
                x21 = 0x3b0a000;
                goto L_1F62B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.GetEnumerator()));
            *(0x3B0AE69) = 1;
            x21 = 0x3b0a000;
            L_1F62B3C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F62BD0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bays);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitHangarBay>.MoveNext()));
            L_1F62B70:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F62B9C;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1F62BCC;
            }
            if (this.unitComponents != bayId) {
                x0 = t2;
                goto L_1F62B70;
            }
            x0 = t2;
            x19 = 4;
            goto L_1F62BA4;
            L_1F62B9C:
            x19 = 5;
            x20 = 0;
            L_1F62BA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F62BB0:
            return (x19 == 4 ? x20 : 0);
            L_1F62BCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F62BD8:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F62C0C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) != 0) {
                x19 = MEM64(t3);
                goto L_1F62C14;
            }
            x19 = MEM64(t3);
            x20 = 0;
            goto L_1F62BB0;
            L_1F62C0C:
            x19 = 0;
            goto L_1F62C20;
            L_1F62C14:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_1F62C20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1F62C38;
            _Unwind_Resume(x20);
            L_1F62C38:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F62C44 Offset: 0x1F62C44
        public bool get_IsFull()
        {
            if ((*(0x3B0AE6A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F62C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.get_Count()));
            *(0x3B0AE6A) = 1;
            L_1F62C70:
            if (this.unoccupiedBays == 0) goto L_1F62C90;
            return (MEM32(this.unoccupiedBays + 0x18) == 0 ? 1 : 0);
            L_1F62C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F62C94 Offset: 0x1F62C94
        public void .ctor()
        {
            if ((*(0x3B0AE6B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitHangarBay>));
                goto L_1F62CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitHangarBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            *(0x3B0AE6B) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitHangarBay>));
            L_1F62CF0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F62DA0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.bays = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F62DA0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.unoccupiedBays = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            if (x0 == 0) goto L_1F62DA0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.dockedShips = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            this.largestDockableHullType = 0x20;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F62DA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F62DA4 Offset: 0x1F62DA4
        private static void .cctor()
        {
            if ((*(0x3B0AE6C) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<ShipHullType>));
                goto L_1F62E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitHangarBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ShipHullType>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitHangar));
            *(0x3B0AE6C) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ShipHullType>));
            L_1F62E08:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F62EC4;
            System.Collections.Generic.List<Int32Enum>.ctor(x0, 10);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitHangar) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.UnitHangar) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<UnitHangarBay>));
            if (x0 == 0) goto L_1F62EC4;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitHangar) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.UnitHangar) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<UnitHangarBay>));
            if (x0 == 0) goto L_1F62EC4;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitHangar) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.UnitHangar) + 0xB8) + 0x10), x0); // tail call
            return;
            L_1F62EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
