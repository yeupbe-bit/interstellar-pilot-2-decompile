// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPrices
// TypeDefIndex: 828
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPrices
{
    public class OrderShipDockAtButtonController : MonoBehaviour
    {
        // ---- Fields ----
        public Unit TargetUnit; // 0x18
        public Button Button; // 0x20

        // ---- Methods ----

        // RVA: 0x1E9FC44 Offset: 0x1E9FC44
        private void Awake()
        {
            if ((*(0x3B0A6A9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E9FC7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CargoPrices.OrderShipDockAtButtonController.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A6A9) = 1;
            L_1E9FC7C:
            if (this.Button == 0) goto L_1E9FCD4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E9FCD4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CargoPrices.OrderShipDockAtButtonController.ButtonClick()));
            if (MEM64(this.Button + 0xF8) == 0) goto L_1E9FCD4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.Button + 0xF8), x0); // tail call
            return;
            L_1E9FCD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9FCD8 Offset: 0x1E9FCD8
        private void ButtonClick()
        {
            if ((*(0x3B0A6AA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E9FD18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A6AA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E9FD18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E9FD28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E9FD28:
            if (*(0x3B067FB) != 0) goto L_1E9FD48;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9FD48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E9FD5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E9FD5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E9FDB4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E9FD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_1E9FD90:
            Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpcAndFleetAndPilotShip(x20);
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderDockAtTarget(x0, this.TargetUnit, 0); // tail call
            return;
            L_1E9FDB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9FDB8 Offset: 0x1E9FDB8
        private void Update()
        {
            t1 = Pixelfactor.IP.UI.Screens.CargoPrices.OrderShipDockAtButtonController.CanOrderMoveToTarget(this);
            if (this.Button == 0) {
                x0 = t1;
                goto L_1E9FDDC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.Button, (t1 & 1)); // tail call
            return;
            L_1E9FDDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9FDE0 Offset: 0x1E9FDE0
        private bool CanOrderMoveToTarget()
        {
            if ((*(0x3B0A6AB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E9FE20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A6AB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E9FE20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E9FE30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E9FE30:
            if (*(0x3B067FB) != 0) goto L_1E9FE50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9FE50:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E9FE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E9FE64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E9FEB4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = this.TargetUnit;
                x20 = t1;
                goto L_1E9FE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = this.TargetUnit;
            x20 = t1;
            L_1E9FE9C:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(x20, x19); // tail call
            L_1E9FEB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9FEB8 Offset: 0x1E9FEB8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
