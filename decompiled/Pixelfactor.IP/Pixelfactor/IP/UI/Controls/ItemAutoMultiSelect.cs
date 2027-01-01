// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 914
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class ItemAutoMultiSelect : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        // ---- Fields ----
        private Nullable<double> timePointerDown; // 0x18
        public Toggle ToggleTarget; // 0x28
        public ScrollListItemBase Item; // 0x30

        // ---- Methods ----

        // RVA: 0x1EB9578 Offset: 0x1EB9578
        private void Awake()
        {
            if ((*(0x3B0A7C6) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EB95BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7C6) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EB95BC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x21 = this.ToggleTarget;
                goto L_1EB95D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x28);
            x21 = this.ToggleTarget;
            L_1EB95D4:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EB9618;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.ToggleTarget = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_1EB9618:
            return;
        }

        // RVA: 0x1EB9628 Offset: 0x1EB9628
        public void OnPointerDown(PointerEventData eventData)
        {
            if ((*(0x3B0A7C7) & 1) != 0) {
                x1 = eventData;
                x19 = this;
                x20 = &slot(methodof(System.Nullable<double>..ctor()));
                goto L_1EB9660;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0A7C7) = 1;
            x20 = &slot(methodof(System.Nullable<double>..ctor()));
            L_1EB9660:
            UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x20));
            this.timePointerDown = 0;
            return;
        }

        // RVA: 0x1EB9690 Offset: 0x1EB9690
        public void OnPointerUp(PointerEventData eventData)
        {
            this.timePointerDown = 0;
            MEM64(this + 0x20) = 0;
            return;
        }

        // RVA: 0x1EB9698 Offset: 0x1EB9698
        private void OnDisable()
        {
            this.timePointerDown = 0;
            MEM64(this + 0x20) = 0;
            return;
        }

        // RVA: 0x1EB96A0 Offset: 0x1EB96A0
        private void Update()
        {
            if ((*(0x3B0A7C8) & 1) != 0) {
                x19 = this;
                goto L_1EB9730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.EventSystems.EventSystem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.EventSystems.PointerEventData));
            *(0x3B0A7C8) = 1;
            L_1EB9730:
            t1 = Pixelfactor.IP.UI.UI.get_TouchInputEnabled();
            if ((t1 & 1) == 0) goto L_1EB9A40;
            if (this.timePointerDown == 0) goto L_1EB9A40;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ToggleTarget;
                x21 = (this + 0x18);
                goto L_1EB9764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ToggleTarget;
            x21 = (this + 0x18);
            L_1EB9764:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EB9A40;
            if (this.Item == 0) {
                x0 = this.Item;
                goto L_1EB9A5C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.Item) + 0x178))(this.Item, MEM64(MEM64(this.Item) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EB9A5C;
            }
            if (MEM8(t3 + 0x28) == 0) goto L_1EB9A40;
            t4 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t4;
                f9 = MEM64(this + 0x20);
                x20 = this.timePointerDown;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EB97C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t4;
            f9 = MEM64(this + 0x20);
            x20 = this.timePointerDown;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EB97C4:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1EB97E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1EB97E4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EB97F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EB97F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB9A5C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1EB9A5C;
            if (x20 == 0) goto L_1EB9A40;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            if (0 == 0) goto L_1EB9A40;
            if (f8 <= 0) goto L_1EB9A40;
            if (this.Item == 0) {
                x0 = this.Item;
                goto L_1EB9A5C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.Item) + 0x178))(this.Item, MEM64(MEM64(this.Item) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_1EB9A5C;
            }
            if (this.Item == 0) {
                x0 = this.Item;
                goto L_1EB9A5C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.Item) + 0x178))(this.Item, MEM64(MEM64(this.Item) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.Item == 0) {
                x0 = t6;
                goto L_1EB9A5C;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.Item) + 0x178))(this.Item, MEM64(MEM64(this.Item) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_1EB9A5C;
            }
            if (t6 == 0) {
                x0 = t7;
                goto L_1EB9A5C;
            }
            MEM8(t6 + 0x29) = (MEM8(t7 + 0x29) ^ 1);
            if (this.ToggleTarget == 0) {
                x0 = this.ToggleTarget;
                goto L_1EB9A5C;
            }
            UnityEngine.UI.Toggle.set_isOn(this.ToggleTarget, 1);
            MEM64(x21) = 0;
            MEM64(x21 + 0x8) = 0;
            if (MEM32(typeof(UnityEngine.EventSystems.EventSystem) + 0xE0) != 0) {
                x20 = this.ToggleTarget;
                x22 = &slot(typeof(UnityEngine.EventSystems.PointerEventData));
                goto L_1EB98E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.EventSystems.EventSystem));
            x20 = this.ToggleTarget;
            x22 = &slot(typeof(UnityEngine.EventSystems.PointerEventData));
            L_1EB98E0:
            t8 = UnityEngine.EventSystems.EventSystem.get_current();
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB9A5C;
            UnityEngine.EventSystems.PointerEventData.ctor(x0, t8);
            if (x20 == 0) goto L_1EB9A5C;
            t9 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x348))(x20, x0, MEM64(MEM64(x20) + 0x350), x3, x4, x5, x6, x7);
            t10 = UnityEngine.EventSystems.EventSystem.get_current();
            if (t10 == 0) {
                x0 = t10;
                goto L_1EB9A5C;
            }
            UnityEngine.EventSystems.EventSystem.SetSelectedGameObject(t10, 0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1EB9950;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1EB9950:
            if (MEM8(x24 + 0xB16) != 0) goto L_1EB996C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_1EB996C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EB9980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EB9980:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EB9A5C;
            }
            Pixelfactor.IP.Engine.GameController.DebouceEventSystem(MEM64(MEM64(x0 + 0xB8) + 0x8), 0);
            if (MEM32(typeof(DigitalRubyShared.FingersScript) + 0xE0) != 0) goto L_1EB99B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(DigitalRubyShared.FingersScript));
            L_1EB99B4:
            t11 = DigitalRubyShared.FingersScript.get_Instance();
            if (t11 == 0) {
                x0 = t11;
                goto L_1EB9A5C;
            }
            DigitalRubyShared.FingersScript.ResetState(t11, 1);
            if (this.Item == 0) {
                x0 = this.Item;
                goto L_1EB9A5C;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.Item) + 0x178))(this.Item, MEM64(MEM64(this.Item) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t12 == 0) {
                x0 = t12;
                goto L_1EB9A5C;
            }
            if (MEM8(t12 + 0x29) != 0) goto L_1EB9A40;
            if (this.Item == 0) {
                x0 = this.Item;
                goto L_1EB9A5C;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(this.Item) + 0x178))(this.Item, MEM64(MEM64(this.Item) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t13 == 0) {
                x0 = t13;
                goto L_1EB9A5C;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(t13) + 0x198))(t13, MEM64(MEM64(t13) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t14 < 2) goto L_1EB9A40;
            if (this.Item == 0) {
                x0 = this.Item;
                goto L_1EB9A5C;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(this.Item) + 0x178))(this.Item, MEM64(MEM64(this.Item) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t15 == 0) {
                x0 = t15;
                goto L_1EB9A5C;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(t15) + 0x1D8))(t15, this.Item, MEM64(MEM64(t15) + 0x1E0), x3, x4, x5, x6, x7);
            L_1EB9A40:
            return;
            L_1EB9A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB9A60 Offset: 0x1EB9A60
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
