// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 531
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapSelectableUnit : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18
        private SectorMapUnitItem unitItem; // 0x20

        // ---- Methods ----

        // RVA: 0x21C2600 Offset: 0x21C2600
        private void Awake()
        {
            if ((*(0x3B0C3C9) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_21C265C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<SectorMapUnitItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectableUnit.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C3C9) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_21C265C:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_21C26FC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C26FC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectableUnit.OnClick()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_21C26FC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0);
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.unitItem = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2); // tail call
            return;
            L_21C26FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2700 Offset: 0x21C2700
        private void OnClick()
        {
            if ((*(0x3B0C3CA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21C2740;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3CA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21C2740:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unitItem;
                goto L_21C2754;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unitItem;
            L_21C2754:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21C27AC;
            if (this.unitItem == 0) {
                x0 = t1;
                goto L_21C282C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this.unitItem + 0x30);
                goto L_21C2784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this.unitItem + 0x30);
            L_21C2784:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_21C27AC;
            if (x19 == 0) {
                x0 = t2;
                goto L_21C282C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(x19);
            if ((t3 & 1) == 0) goto L_21C27B8;
            L_21C27AC:
            return;
            L_21C27B8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21C27D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21C27D0:
            if (*(0x3B067FB) != 0) goto L_21C27F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21C27F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C2804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C2804:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21C282C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21C282C;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480), x19); // tail call
            return;
            L_21C282C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2830 Offset: 0x21C2830
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
