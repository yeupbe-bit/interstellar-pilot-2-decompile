// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 626
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class OrderButton : MonoBehaviour, IOrderButton
    {
        // ---- Fields ----
        public bool Stackable; // 0x18
        private Button button; // 0x20
        private NewOrderTarget orderTarget; // 0x28
        private OrderButton.OrderedHandler Ordered; // 0x30
        private OrderButton.OrderingHandler Ordering; // 0x38
        public OrderButtonTargetType TargetType; // 0x40

        // ---- Methods ----

        // RVA: 0x21DE7B0 Offset: 0x21DE7B0
        public void add_Ordered(OrderButton.OrderedHandler value)
        {
            if ((*(0x3B0C508) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21DE7E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderedHandler));
            *(0x3B0C508) = 1;
            L_21DE7E4:
            x20 = (this + 0x30);
            x21 = this.Ordered;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderedHandler));
            L_21DE7F0:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21DE818;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21DE844;
            }
            x8 = t1;
            L_21DE818:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21DE7F0;
            }
            return;
            L_21DE844:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21DE84C Offset: 0x21DE84C
        public void remove_Ordered(OrderButton.OrderedHandler value)
        {
            if ((*(0x3B0C509) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21DE880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderedHandler));
            *(0x3B0C509) = 1;
            L_21DE880:
            x20 = (this + 0x30);
            x21 = this.Ordered;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderedHandler));
            L_21DE88C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21DE8B4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21DE8E0;
            }
            x8 = t1;
            L_21DE8B4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21DE88C;
            }
            return;
            L_21DE8E0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21DE8E8 Offset: 0x21DE8E8
        public void add_Ordering(OrderButton.OrderingHandler value)
        {
            if ((*(0x3B0C50A) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21DE91C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderingHandler));
            *(0x3B0C50A) = 1;
            L_21DE91C:
            x20 = (this + 0x38);
            x21 = this.Ordering;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderingHandler));
            L_21DE928:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21DE950;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21DE97C;
            }
            x8 = t1;
            L_21DE950:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21DE928;
            }
            return;
            L_21DE97C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21DE984 Offset: 0x21DE984
        public void remove_Ordering(OrderButton.OrderingHandler value)
        {
            if ((*(0x3B0C50B) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21DE9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderingHandler));
            *(0x3B0C50B) = 1;
            L_21DE9B8:
            x20 = (this + 0x38);
            x21 = this.Ordering;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.OrderingHandler));
            L_21DE9C4:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21DE9EC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21DEA18;
            }
            x8 = t1;
            L_21DE9EC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21DE9C4;
            }
            return;
            L_21DEA18:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21DEA20 Offset: 0x21DEA20
        private void Awake()
        {
            if ((*(0x3B0C50C) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_21DEA6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C50C) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_21DEA6C:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM64((this + 0x20)) == 0) goto L_21DEAE4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21DEAE4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.ButtonClick()));
            if (MEM64(MEM64((this + 0x20)) + 0xF8) == 0) goto L_21DEAE4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x20)) + 0xF8), x0); // tail call
            return;
            L_21DEAE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DEAE8 Offset: 0x21DEAE8
        private void Start()
        {
            goto MEM64(MEM64(this) + 0x1C8); // indirect jump / switch
        }

        // RVA: 0x21DEAF4 Offset: 0x21DEAF4
        protected virtual void OnStarted()
        {
            return;
        }

        // RVA: 0x21DEAF8 Offset: 0x21DEAF8
        public void Refresh()
        {
            if ((*(0x3B0C50D) & 1) != 0) {
                x19 = this;
                goto L_21DEB78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("my waypoint" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("my target" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B0C50D) = 1;
            L_21DEB78:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, MEM64(MEM64(this) + 0x1F0), x2, x3, x4, x5, x6, x7);
            if (this.button == 0) {
                x0 = t1;
                goto L_21DEE14;
            }
            UnityEngine.UI.Selectable.set_interactable(this.button, (t1 & 1));
            if (this.TargetType == 2) {
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x23 = &slot("]" /* string literal */);
                x24 = &slot("[" /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21DECD0;
            }
            if (this.TargetType != 1) goto L_21DEDFC;
            t2 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_HudTarget(x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x23 = &slot("]" /* string literal */);
                x24 = &slot("[" /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21DEBF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = &slot("]" /* string literal */);
            x24 = &slot("[" /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21DEBF8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21DEDFC;
            t4 = Pixelfactor.IP.UI.Extensions.ButtonExtensions.GetText(this.button);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_21DEC30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_21DEC30:
            if (*(0x3B067FB) != 0) goto L_21DEC50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21DEC50:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_21DEC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_21DEC64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21DEE14;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t5;
                goto L_21DEC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t5;
            L_21DEC90:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForFaction(x20, x22, 0, 0);
            t7 = System.String.Concat(MEM64(x24), t6, MEM64(x23));
            if (x21 == 0) {
                x0 = t7;
                goto L_21DEE14;
            }
            x0 = t7;
            x8 = &slot("my target" /* string literal */);
            goto L_21DEDC0;
            L_21DECD0:
            t8 = Pixelfactor.IP.UI.Screens.Orders.Buttons.OrderButton.get_WaypointTargetUnit(x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t8;
                goto L_21DECEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t8;
            L_21DECEC:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_21DEDFC;
            t10 = Pixelfactor.IP.UI.Extensions.ButtonExtensions.GetText(this.button);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t10;
                goto L_21DED24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t10;
            L_21DED24:
            if (*(0x3B067FB) != 0) goto L_21DED44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21DED44:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_21DED58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_21DED58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21DEE14;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t11;
                goto L_21DED84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t11;
            L_21DED84:
            t12 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForFaction(x20, x22, 0, 0);
            t13 = System.String.Concat(MEM64(x24), t12, MEM64(x23));
            if (x21 == 0) {
                x0 = t13;
                goto L_21DEE14;
            }
            x0 = t13;
            x8 = &slot("my waypoint" /* string literal */);
            L_21DEDC0:
            t14 = System.String.Replace(x21, MEM64(x8), x0);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(this.button, t14); // tail call
            return;
            L_21DEDFC:
            return;
            L_21DEE14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DEE18 Offset: 0x21DEE18
        private void ButtonClick()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, MEM64(MEM64(this) + 0x1F0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_21DEE44;
            goto MEM64(MEM64(this) + 0x1D8); // indirect jump / switch
            L_21DEE44:
            return;
        }

        // RVA: 0x21D531C Offset: 0x21D531C
        protected void OnOrderIssuing(out bool stack)
        {
            MEM8(stack) = 1;
            if (this.Ordering == 0) goto L_21D5344;
            goto MEM64(this.Ordering + 0x18); // indirect jump / switch
            L_21D5344:
            return;
        }

        // RVA: 0x21D5348 Offset: 0x21D5348
        protected void OnOrderIssued()
        {
            if (this.Ordered == 0) goto L_21D5364;
            goto MEM64(this.Ordered + 0x18); // indirect jump / switch
            L_21D5364:
            return;
        }

        // RVA: 0x21D55FC Offset: 0x21D55FC
        protected void OnOrderCancelled()
        {
            if (this.Ordered == 0) goto L_21D5618;
            goto MEM64(this.Ordered + 0x18); // indirect jump / switch
            L_21D5618:
            return;
        }

        // RVA: 0x21D5318 Offset: 0x21D5318
        protected virtual void OnButtonClick()
        {
            return;
        }

        // RVA: 0x21D50A4 Offset: 0x21D50A4
        protected virtual bool ShouldBeInteractable()
        {
            if ((*(0x3B0C50E) & 1) != 0) {
                x19 = this;
                goto L_21D50D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C50E) = 1;
            L_21D50D0:
            if (this.orderTarget == 0) goto L_21D5114;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_IsValid(this.orderTarget);
            if ((t1 & 1) == 0) goto L_21D5114;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = this.orderTarget;
                goto L_21D5100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = this.orderTarget;
            L_21D5100:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanStackOrderOn(x19); // tail call
            L_21D5114:
            return 0;
        }

        // RVA: 0x21DEE4C Offset: 0x21DEE4C
        public NewOrderTarget get_OrderTarget()
        {
            return this.orderTarget;
        }

        // RVA: 0x21DEE54 Offset: 0x21DEE54
        public void set_OrderTarget(NewOrderTarget value)
        {
            if (this.orderTarget == value) goto L_21DEE68;
            MEM64((this + 0x28)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
            L_21DEE68:
            return;
        }

        // RVA: 0x21DEE6C Offset: 0x21DEE6C
        protected virtual void OnOrderFleetChanged(Fleet oldOrderedFleet, Fleet orderedFleet)
        {
            return;
        }

        // RVA: 0x21DEE70 Offset: 0x21DEE70
        public Faction get_OrderedUnitFaction()
        {
            if (this.orderTarget == 0) goto L_21DEE80;
            return MEM64(this.orderTarget + 0x50);
            L_21DEE80:
            return 0;
        }

        // RVA: 0x21D5CA4 Offset: 0x21D5CA4
        public bool get_OrderedFleetIsMobile()
        {
            if (this.orderTarget == 0) {
                x0 = this;
                goto L_21D5CBC;
            }
            return MEM8(this.orderTarget + 0x48);
            L_21D5CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D5124 Offset: 0x21D5124
        public Unit get_HudTarget()
        {
            if ((*(0x3B0C50F) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21D5160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C50F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21D5160:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21D5170;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21D5170:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21D5190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21D5190:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21D51A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21D51A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21D524C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21D51CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
            L_21D51CC:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_21D5240;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21D51F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21D51F8:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21D5214;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21D5214:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21D5228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21D5228:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21D524C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21D524C;
            x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_21D5240:
            return x0;
            L_21D524C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D80E4 Offset: 0x21D80E4
        public Unit get_WaypointTargetUnit()
        {
            if ((*(0x3B0C510) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21D8114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C510) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21D8114:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21D8124;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21D8124:
            if (*(0x3B067FB) != 0) goto L_21D8144;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21D8144:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21D8158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21D8158:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21D817C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_21D817C;
            }
            return Pixelfactor.IP.Engine.GamePlayer.get_CustomUnitWaypoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0)); // tail call
            L_21D817C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21DEE88 Offset: 0x21DEE88
        public Button get_Button()
        {
            return this.button;
        }

        // RVA: 0x21DEE90 Offset: 0x21DEE90
        public bool get_CanStack()
        {
            return this.Stackable;
        }

        // RVA: 0x21D5370 Offset: 0x21D5370
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
