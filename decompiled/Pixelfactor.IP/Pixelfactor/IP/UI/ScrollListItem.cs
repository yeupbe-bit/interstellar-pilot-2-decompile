// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 246
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ScrollListItem<T_Item> : ScrollListItemBase
    {
        // ---- Fields ----
        public T_Item Item; // 0x0
        private ScrollList<T_Item> parentList; // 0x0
        public Toggle Toggle; // 0x0
        private Button button; // 0x0

        // ---- Methods ----

        public override ScrollListBase get_ParentListBase() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.get_ParentListBase
        // RVA: 0x1890144 Offset: 0x1890144
        public override ScrollListBase get_ParentListBase()
        {
            return MEM64(this + 0x20);
        }

        public ScrollList<T_Item> get_ParentList() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.get_ParentList
        // RVA: 0x189014C Offset: 0x189014C
        public ScrollList<T_Item> get_ParentList()
        {
            return MEM64(this + 0x20);
        }

        public void set_ParentList(ScrollList<T_Item> value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.set_ParentList
        // RVA: 0x1890154 Offset: 0x1890154
        public void set_ParentList(ScrollList<T_Item> value)
        {
            MEM64(this + 0x20) = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        public virtual void Refresh() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.Refresh
        // RVA: 0x189015C Offset: 0x189015C
        public virtual void Refresh()
        {
            return;
        }

        public virtual void OnActiveInList() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.OnActiveInList
        // RVA: 0x1890160 Offset: 0x1890160
        public virtual void OnActiveInList()
        {
            return;
        }

        protected virtual void awake() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.awake
        // RVA: 0x1890164 Offset: 0x1890164
        protected virtual void awake()
        {
            return;
        }

        protected virtual void OnToggleValueChanged(bool value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.OnToggleValueChanged
        // RVA: 0x1890168 Offset: 0x1890168
        protected virtual void OnToggleValueChanged(bool value)
        {
            if ((*(0x3B07AE8) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = x2;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_18901C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("ItemListItem button activated but item has no ParentList!" /* string literal */);
            *(0x3B07AE8) = 1;
            x21 = x2;
            x22 = &slot(typeof(UnityEngine.Object));
            L_18901C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this + 0x20);
                goto L_18901D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this + 0x20);
            L_18901D4:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) goto L_1890218;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("ItemListItem button activated but item has no ParentList!" /* string literal */);
                goto L_1890208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("ItemListItem button activated but item has no ParentList!" /* string literal */);
            L_1890208:
            UnityEngine.Debug.LogError(MEM64(x20));
            goto L_189024C;
            L_1890218:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1890268;
            }
            Pixelfactor.IP.UI.ScrollList<object>.NotifyToggleValueChanged(MEM64(this + 0x20), this, (x20 & 1));
            if ((x20 & 1) == 0) goto L_189024C;
            t2 = INDIRECT_CALL(MEM64(this.button + 0x1D8))(this, MEM64(this.button + 0x1E0), x2, x3, x4, x5, x6, x7);
            L_189024C:
            goto MEM64(this.button + 0x1D8); // indirect jump / switch
            L_1890268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        protected virtual void OnButtonClick() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.OnButtonClick
        // RVA: 0x189026C Offset: 0x189026C
        protected virtual void OnButtonClick()
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1890294;
            }
            Pixelfactor.IP.UI.ScrollList<object>.NotifyItemButtonClick(MEM64(this + 0x20), this); // tail call
            return;
            L_1890294:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        protected virtual void OnToggleValueOn() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.OnToggleValueOn
        // RVA: 0x1890298 Offset: 0x1890298
        protected virtual void OnToggleValueOn()
        {
            return;
        }

        private void Awake() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.Awake
        // RVA: 0x189029C Offset: 0x189029C
        private void Awake()
        {
            if ((*(0x3B07AE9) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1890310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B07AE9) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1890310:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                x21 = (this + 0x28);
                goto L_1890328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0x28);
            x21 = (this + 0x28);
            L_1890328:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1890368;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this);
            MEM64(this + 0x28) = t2;
            IL2CPP_WRITE_BARRIER(x21, t2);
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1890368:
            t3 = UnityEngine.Component.GetComponent<object>(this);
            MEM64(this + 0x30) = t3;
            IL2CPP_WRITE_BARRIER((this + 0x30), t3);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x30);
                x22 = MEM64((this + 0x30) - 0x8);
                goto L_189039C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x30);
            x22 = MEM64((this + 0x30) - 0x8);
            L_189039C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1890404;
            if (MEM64(x21) == 0) {
                x0 = t4;
                goto L_1890494;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1890494;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, MEM64(this.button + 0x1C0));
            if (MEM64(MEM64(x21) + 0x110) == 0) goto L_1890494;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64(x21) + 0x110), x0);
            L_1890404:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1890418;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1890418:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1890478;
            if (MEM64(x20) == 0) {
                x0 = t5;
                goto L_1890494;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1890494;
            UnityEngine.Events.UnityAction.ctor(x0, this, MEM64(this.button + 0x1D0));
            if (MEM64(MEM64(x20) + 0xF8) == 0) goto L_1890494;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64(x20) + 0xF8), x0);
            L_1890478:
            goto MEM64(this.button + 0x1A8); // indirect jump / switch
            L_1890494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public Button get_Button() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.get_Button
        // RVA: 0x1890498 Offset: 0x1890498
        public Button get_Button()
        {
            return MEM64(this + 0x30);
        }

        public virtual void Tick() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.Tick
        // RVA: 0x18904A0 Offset: 0x18904A0
        public virtual void Tick()
        {
            return;
        }

        public virtual void CleanupOnDisable() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>.CleanupOnDisable
        // RVA: 0x18904A4 Offset: 0x18904A4
        public virtual void CleanupOnDisable()
        {
            return;
        }

        public void .ctor() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScrollListItem<object>..ctor
        // RVA: 0x18904A8 Offset: 0x18904A8
        public void .ctor()
        {
            Pixelfactor.IP.UI.Controls.ScrollListItemBase.ctor(this); // tail call
            return;
        }
    }
}
