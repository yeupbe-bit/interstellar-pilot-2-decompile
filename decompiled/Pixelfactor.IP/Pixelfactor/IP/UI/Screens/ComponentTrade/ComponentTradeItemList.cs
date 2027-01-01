// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ComponentTrade
// TypeDefIndex: 805
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ComponentTrade
{
    public class ComponentTradeItemList : ScrollList<ComponentClass>
    {
        // ---- Fields ----
        public ComponentTradeScreen ComponentTradeUI; // 0xF8
        public Color IncompatibleColor; // 0x100
        private ComponentTradeItemList.ComponentItemComparer ItemComparer; // 0x110
        public Toggle ShowCompatibleOnlyCheck; // 0x118

        // ---- Methods ----

        // RVA: 0x1E961A0 Offset: 0x1E961A0
        public EngineASX get_Eng()
        {
            if (this.ComponentTradeUI == 0) {
                x0 = this.ComponentTradeUI;
                goto L_1E961B8;
            }
            return Pixelfactor.IP.UI.EngineScreen.get_Eng(this.ComponentTradeUI); // tail call
            L_1E961B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E96130 Offset: 0x1E96130
        public void SortItems(ComponentTradeItemList.SortPriceMode sortMode, int sortDirection)
        {
            if ((*(0x3B0A629) & 1) != 0) {
                x0 = this;
                x1 = sortMode;
                x19 = sortMode;
                x2 = sortDirection;
                x20 = sortDirection;
                x21 = this;
                goto L_1E96168;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.Refresh()));
            *(0x3B0A629) = 1;
            L_1E96168:
            if (this.ItemComparer == 0) goto L_1E96194;
            MEM32(this.ItemComparer + 0x18) = sortDirection;
            MEM32(this.ItemComparer + 0x1C) = sortMode;
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this); // tail call
            return;
            L_1E96194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E961BC Offset: 0x1E961BC
        protected override void awake()
        {
            if ((*(0x3B0A62A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.ComponentItemComparer));
                goto L_1E96224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.ComponentItemComparer));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.ShowCompatibleOnlyCheck_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.awake()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A62A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.ComponentItemComparer));
            L_1E96224:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E962E0;
            MEM64(x0 + 0x18) = f0;
            System.Object.ctor(x0);
            this.ItemComparer = x0;
            IL2CPP_WRITE_BARRIER((this + 0x110), x0);
            if (this.ItemComparer == 0) {
                x0 = this.ItemComparer;
                goto L_1E962E0;
            }
            MEM64(this.ItemComparer + 0x10) = this;
            IL2CPP_WRITE_BARRIER((this.ItemComparer + 0x10), this);
            if (this.ShowCompatibleOnlyCheck == 0) goto L_1E962E0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1E962E0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.ShowCompatibleOnlyCheck_Activated()));
            if (MEM64(this.ShowCompatibleOnlyCheck + 0x110) == 0) goto L_1E962E0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowCompatibleOnlyCheck + 0x110), x0);
            Pixelfactor.IP.UI.ScrollList<object>.awake(this); // tail call
            return;
            L_1E962E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E962F4 Offset: 0x1E962F4
        protected override void update()
        {
            if ((*(0x3B0A62B) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.TickVisibleItems()));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.update()));
                goto L_1E96340;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.TickVisibleItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.update()));
            *(0x3B0A62B) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.TickVisibleItems()));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.update()));
            L_1E96340:
            Pixelfactor.IP.UI.ScrollList<object>.update(this);
            Pixelfactor.IP.UI.ScrollList<object>.TickVisibleItems(this); // tail call
            return;
        }

        // RVA: 0x1E96364 Offset: 0x1E96364
        protected override void OnRefreshing()
        {
            if ((*(0x3B0A62C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.OnRefreshing()));
                goto L_1E96458;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ComponentClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ComponentClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.Sort()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.OnRefreshing()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c.<OnRefreshing>b__10_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c));
            *(0x3B0A62C) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.OnRefreshing()));
            L_1E96458:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E96784;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.ComponentTradeUI == 0) {
                x20 = x0;
                goto L_1E96784;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(this.ComponentTradeUI + 0xD0);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1E964B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = MEM64(this.ComponentTradeUI + 0xD0);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1E964B0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E96738;
            if (this.ComponentTradeUI == 0) {
                x0 = this.ComponentTradeUI;
                goto L_1E96784;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.ComponentTradeUI);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E96784;
            }
            if (this.ComponentTradeUI == 0) {
                x0 = t2;
                goto L_1E96784;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(t2 + 0x3C0);
                x22 = MEM64(this.ComponentTradeUI + 0xE8);
                goto L_1E964FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(t2 + 0x3C0);
            x22 = MEM64(this.ComponentTradeUI + 0xE8);
            L_1E964FC:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E965DC;
            }
            if (this.ComponentTradeUI == 0) {
                x0 = t3;
                goto L_1E96784;
            }
            if (MEM64(this.ComponentTradeUI + 0xE8) == 0) {
                x0 = t3;
                goto L_1E96784;
            }
            if (MEM8(MEM64(this.ComponentTradeUI + 0xE8) + 0x18) == 0) {
                x0 = t3;
                goto L_1E965DC;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c);
                x21 = MEM64(MEM64(this.ComponentTradeUI + 0xE8) + 0x20);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c));
                goto L_1E96548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c);
            x21 = MEM64(MEM64(this.ComponentTradeUI + 0xE8) + 0x20);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c));
            L_1E96548:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E965B0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<ComponentClass, bool>));
                goto L_1E9656C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x22 = &slot(typeof(System.Func<ComponentClass, bool>));
            L_1E9656C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E96784;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeItemList.<>c.<OnRefreshing>b__10_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1E965B0:
            t4 = System.Linq.Enumerable.Where<object>(x21, x22);
            t5 = System.Linq.Enumerable.ToList<object>(t4);
            x0 = t5;
            x21 = t5;
            L_1E965DC:
            if (x21 == 0) goto L_1E96784;
            t6 = System.Collections.Generic.List<object>.GetEnumerator(x21);
            local_20 = local_0;
            local_30 = local_10;
            x0 = t6;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<ComponentClass>.Add()));
            L_1E96620:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1E9672C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1E96644;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1E96644:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1E96620;
            }
            if (x21 == 0) {
                x0 = t8;
                goto L_1E96780;
            }
            if (MEM8(x21 + 0x30) == 0) {
                x0 = t8;
                goto L_1E96620;
            }
            if (this.ComponentTradeUI == 0) {
                x0 = t8;
                goto L_1E96788;
            }
            if (MEM64(this.ComponentTradeUI + 0x110) == 0) {
                x0 = t8;
                goto L_1E9678C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x38);
                x23 = MEM64(MEM64(this.ComponentTradeUI + 0x110) + 0x18);
                goto L_1E9668C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21 + 0x38);
            x23 = MEM64(MEM64(this.ComponentTradeUI + 0x110) + 0x18);
            L_1E9668C:
            t9 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1E96620;
            }
            local_18 = 0;
            if (this.ComponentTradeUI == 0) {
                x0 = this.ComponentTradeUI;
                goto L_1E96794;
            }
            if (this.ShowCompatibleOnlyCheck == 0) {
                x0 = this.ComponentTradeUI;
                goto L_1E96790;
            }
            t10 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.IsComponentCompatible(this.ComponentTradeUI, MEM64(this.ComponentTradeUI + 0x110), x21, MEM8(this.ShowCompatibleOnlyCheck + 0x118), (sp + 0x18));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1E96620;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t10;
                goto L_1E96798;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = MEM64(x27);
                goto L_1E96710;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x21);
            goto L_1E96620;
            L_1E96710:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            goto L_1E96620;
            L_1E9672C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1E96738:
            System.Collections.Generic.List<object>.Sort(x20, this.ItemComparer);
            t11 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, x20, MEM64(MEM64(this) + 0x1F0), x3, x4, x5, x6, x7);
            return;
            L_1E96780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E96784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E96788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E9678C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E96790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E96794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E96798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E967CC;
            L_1E967CC:
            if (x1 != 1) {
                x21 = x0;
                goto L_1E96800;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_1E96738;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x21 = x0;
            L_1E96800:
            x22 = 0;
            goto L_1E9680C;
            L_1E9680C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1E96824;
            _Unwind_Resume(x21);
            L_1E96824:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E9694C Offset: 0x1E9694C
        private void ShowCompatibleOnlyCheck_Activated(bool state)
        {
            if ((*(0x3B0A62D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.Refresh()));
                goto L_1E96980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.Refresh()));
            *(0x3B0A62D) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>.Refresh()));
            L_1E96980:
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this);
            goto MEM64(MEM64(this) + 0x208); // indirect jump / switch
        }

        // RVA: 0x1E969A8 Offset: 0x1E969A8
        public void .ctor()
        {
            if ((*(0x3B0A62E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentClass>));
                goto L_1E969E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ComponentClass>));
            *(0x3B0A62E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentClass>));
            L_1E969E8:
            this.IncompatibleColor = ?;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>..ctor()));
                goto L_1E96A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentClass>..ctor()));
            L_1E96A08:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
