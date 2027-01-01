// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 364
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class ToggleWaypointButtonController : MonoBehaviour
    {
        // ---- Fields ----
        public Button Button; // 0x18
        public Unit CurrentTarget; // 0x20
        public GameObject ToggleOnObject; // 0x28

        // ---- Methods ----

        // RVA: 0x2176584 Offset: 0x2176584
        private void Awake()
        {
            if ((*(0x3B0C0EB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21765BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ToggleWaypointButtonController.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C0EB) = 1;
            L_21765BC:
            if (this.Button == 0) goto L_2176614;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2176614;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.ToggleWaypointButtonController.ButtonClick()));
            if (MEM64(this.Button + 0xF8) == 0) goto L_2176614;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.Button + 0xF8), x0); // tail call
            return;
            L_2176614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2176618 Offset: 0x2176618
        private void ButtonClick()
        {
            if ((*(0x3B0C0EC) & 1) != 0) {
                x19 = this;
                goto L_2176644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C0EC) = 1;
            L_2176644:
            t1 = Pixelfactor.IP.UI.Screens.ToggleWaypointButtonController.HasValidTarget(this);
            if ((t1 & 1) == 0) goto L_21766C4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2176668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2176668:
            if (*(0x3B067FB) != 0) goto L_2176688;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2176688:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_217669C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_217669C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21766D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_21766D0;
            }
            Pixelfactor.IP.Engine.GamePlayer.ToggleCustomWaypoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), this.CurrentTarget); // tail call
            return;
            L_21766C4:
            return;
            L_21766D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217675C Offset: 0x217675C
        private void Update()
        {
            if ((*(0x3B0C0ED) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_217679C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0C0ED) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_217679C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Button;
                x21 = this.CurrentTarget;
                goto L_21767B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Button;
            x21 = this.CurrentTarget;
            L_21767B0:
            t1 = Pixelfactor.IP.Engine.WorldHelper.AllowToggleWaypoint(x21);
            if (x20 == 0) {
                x0 = t1;
                goto L_2176830;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t1 & 1));
            t2 = Pixelfactor.IP.UI.Screens.ToggleWaypointButtonController.HasValidTarget(this);
            if ((t2 & 1) == 0) {
                x20 = this.ToggleOnObject;
                goto L_2176810;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.CurrentTarget;
                x20 = this.ToggleOnObject;
                goto L_21767FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.CurrentTarget;
            x20 = this.ToggleOnObject;
            L_21767FC:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTarget(x19);
            if (x20 != 0) {
                x0 = t3;
                goto L_2176818;
            }
            x0 = t3;
            goto L_2176830;
            L_2176810:
            if (x20 == 0) {
                x0 = 0;
                goto L_2176830;
            }
            x0 = 0;
            L_2176818:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_2176830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21766D4 Offset: 0x21766D4
        private bool HasValidTarget()
        {
            if ((*(0x3B0C0EE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2176708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C0EE) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2176708:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CurrentTarget;
                goto L_217671C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CurrentTarget;
            L_217671C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2176748;
            if (this.CurrentTarget == 0) {
                x0 = t1;
                goto L_2176758;
            }
            x0 = (MEM8(this.CurrentTarget + 0x30) != 0 ? 1 : 0);
            goto L_217674C;
            L_2176748:
            x0 = 0;
            L_217674C:
            return x0;
            L_2176758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2176834 Offset: 0x2176834
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
