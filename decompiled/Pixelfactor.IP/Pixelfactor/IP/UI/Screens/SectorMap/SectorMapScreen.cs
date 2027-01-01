// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 530
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapScreen : EngineScreen
    {
        // ---- Fields ----
        public SectorMapForm SectorMapForm; // 0xB8
        public Button BackButton; // 0xC0

        // ---- Methods ----

        // RVA: 0x21C2310 Offset: 0x21C2310
        protected override void awake()
        {
            if ((*(0x3B0C3C7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21C235C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.BackButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C3C7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21C235C:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.BackButton;
                goto L_21C237C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.BackButton;
            L_21C237C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21C23E8;
            if (this.BackButton == 0) {
                x0 = t1;
                goto L_21C23F4;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C23F4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.BackButtonClick()));
            if (MEM64(this.BackButton + 0xF8) == 0) goto L_21C23F4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BackButton + 0xF8), x0); // tail call
            return;
            L_21C23E8:
            return;
            L_21C23F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C23F8 Offset: 0x21C23F8
        private void BackButtonClick()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x21C2400 Offset: 0x21C2400
        public SectorMap get_SectorMap()
        {
            if (this.SectorMapForm == 0) {
                x0 = this;
                goto L_21C2418;
            }
            return MEM64(this.SectorMapForm + 0x58);
            L_21C2418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C241C Offset: 0x21C241C
        public SectorMapZoomer get_Zoomer()
        {
            if (this.SectorMapForm == 0) {
                x0 = this;
                goto L_21C2434;
            }
            return MEM64(this.SectorMapForm + 0x60);
            L_21C2434:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2438 Offset: 0x21C2438
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if (this.SectorMapForm == 0) goto L_21C2464;
            if (MEM64(this.SectorMapForm + 0x58) == 0) {
                x0 = MEM64(this.SectorMapForm + 0x58);
                goto L_21C2464;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.OnShown(MEM64(this.SectorMapForm + 0x58)); // tail call
            return;
            L_21C2464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2468 Offset: 0x21C2468
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RefreshBackButtonVisible(this);
            if (this.SectorMapForm == 0) {
                x0 = this.SectorMapForm;
                goto L_21C2490;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.Tick(this.SectorMapForm); // tail call
            return;
            L_21C2490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2494 Offset: 0x21C2494
        private void RefreshBackButtonVisible()
        {
            if ((*(0x3B0C3C8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21C24C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3C8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21C24C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BackButton;
                goto L_21C24DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BackButton;
            L_21C24DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21C2558;
            if (this.BackButton == 0) {
                x0 = this.BackButton;
                goto L_21C2564;
            }
            t2 = UnityEngine.Component.get_gameObject(this.BackButton);
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                x20 = t2;
                goto L_21C252C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            x20 = t2;
            L_21C252C:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if (x20 == 0) {
                x0 = t4;
                goto L_21C2564;
            }
            UnityEngine.GameObject.SetActive(x20, (t4 & 1)); // tail call
            return;
            L_21C2558:
            return;
            L_21C2564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2568 Offset: 0x21C2568
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RefreshBackButtonVisible(this);
            if (this.SectorMapForm == 0) {
                x0 = this.SectorMapForm;
                goto L_21C2590;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.Refresh(this.SectorMapForm); // tail call
            return;
            L_21C2590:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2594 Offset: 0x21C2594
        public void RestrictNavigationAway()
        {
            MEM8(this + 0x18) = 1;
            if (this.SectorMapForm == 0) {
                x0 = this;
                goto L_21C25F4;
            }
            if (MEM64(this.SectorMapForm + 0x18) == 0) {
                x0 = MEM64(this.SectorMapForm + 0x18);
                goto L_21C25F4;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(this.SectorMapForm + 0x18));
            if (t1 == 0) {
                x0 = t1;
                goto L_21C25F4;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            MEM8(this + 0xB1) = 0;
            if (this.SectorMapForm == 0) goto L_21C25F4;
            if (MEM64(this.SectorMapForm + 0x58) == 0) goto L_21C25F4;
            if (MEM64(MEM64(this.SectorMapForm + 0x58) + 0xC0) == 0) goto L_21C25F4;
            MEM8(MEM64(MEM64(this.SectorMapForm + 0x58) + 0xC0) + 0xA0) = 0;
            return;
            L_21C25F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C25F8 Offset: 0x21C25F8
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
