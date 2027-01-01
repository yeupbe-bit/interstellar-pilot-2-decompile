// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 691
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class HudAutoPilotController : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject AutoPilotEnabledRoot; // 0x18
        public Button CancelAutoPilotButton; // 0x20
        public Button SetOrderButton; // 0x28
        private EngineASX engine; // 0x30
        public TextMeshProUGUI CurrentOrderText; // 0x38
        public TextMeshProUGUI AutoPilotText; // 0x40
        private double lastRefreshTime; // 0x48

        // ---- Methods ----

        // RVA: 0x21EFB08 Offset: 0x21EFB08
        private void Awake()
        {
            if ((*(0x3B0C5C7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EFB64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.CancelAutoPilot()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.SetOrderButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C5C7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EFB64:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21EFB74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21EFB74:
            if (*(0x3B067FB) != 0) goto L_21EFB94;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21EFB94:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EFBA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EFBA8:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64((this + 0x30) - 0x10) == 0) goto L_21EFC64;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21EFC64;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.CancelAutoPilot()));
            if (MEM64(MEM64((this + 0x30) - 0x10) + 0xF8) == 0) goto L_21EFC64;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x30) - 0x10) + 0xF8), x0);
            if (this.SetOrderButton == 0) goto L_21EFC64;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21EFC64;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.SetOrderButtonClick()));
            if (MEM64(this.SetOrderButton + 0xF8) == 0) goto L_21EFC64;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetOrderButton + 0xF8), x0); // tail call
            return;
            L_21EFC64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EFC68 Offset: 0x21EFC68
        private void Update()
        {
            if ((*(0x3B0C5C8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21EFC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5C8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21EFC9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_21EFCB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.engine;
            L_21EFCB0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21EFD20;
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.ShouldShowAutoPilot(this);
            if ((t2 & 1) == 0) {
                x20 = t2;
                goto L_21EFCF8;
            }
            t3 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t3 <= (this.lastRefreshTime + ?)) {
                x20 = t2;
                goto L_21EFCF8;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.Refresh(this);
            x20 = t2;
            L_21EFCF8:
            if (this.AutoPilotEnabledRoot == 0) {
                x0 = this.AutoPilotEnabledRoot;
                goto L_21EFD2C;
            }
            t4 = UnityEngine.GameObject.get_gameObject(this.AutoPilotEnabledRoot);
            if (t4 == 0) {
                x0 = t4;
                goto L_21EFD2C;
            }
            UnityEngine.GameObject.SetActive(t4, (x20 & 1)); // tail call
            return;
            L_21EFD20:
            return;
            L_21EFD2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EFE7C Offset: 0x21EFE7C
        private void SetOrderButtonClick()
        {
            if ((*(0x3B0C5C9) & 1) != 0) {
                x19 = this;
                goto L_21EFED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c.<SetOrderButtonClick>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C5C9) = 1;
            L_21EFED0:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_21EFFF8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t1;
                goto L_21EFF00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t1;
            L_21EFF00:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x19);
            t3 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateFromFleets(t2);
            if (*(0x3B067FC) != 0) {
                x0 = t3;
                x19 = t3;
                goto L_21EFF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = t3;
            L_21EFF34:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21EFFF8;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c);
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c));
                goto L_21EFF6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c);
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c));
            L_21EFF6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21EFFD4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action));
                goto L_21EFF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Action));
            L_21EFF90:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21EFFF8;
            System.Action.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.<>c.<SetOrderButtonClick>b__9_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21EFFD4:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowNewFleetOrderScreen(x20, x19, x21, 0); // tail call
            return;
            L_21EFFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EFE08 Offset: 0x21EFE08
        public void Refresh()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.lastRefreshTime = t1;
            t2 = Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.GetCurrentOrderText(this);
            if (this.CurrentOrderText == 0) {
                x0 = t2;
                goto L_21EFE78;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.CurrentOrderText) + 0x558))(this.CurrentOrderText, t2, MEM64(MEM64(this.CurrentOrderText) + 0x560), x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.GetAutopilotText(this);
            if (this.AutoPilotText == 0) {
                x0 = t4;
                goto L_21EFE78;
            }
            goto MEM64(MEM64(this.AutoPilotText) + 0x558); // indirect jump / switch
            L_21EFE78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F016C Offset: 0x21F016C
        private string GetAutopilotText()
        {
            if ((*(0x3B0C5CA) & 1) != 0) {
                x0 = this;
                x20 = &slot("Ship pilotted by " /* string literal */);
                x21 = &slot("[Unknown]" /* string literal */);
                goto L_21F01B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Ship pilotted by " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Unknown]" /* string literal */);
            *(0x3B0C5CA) = 1;
            x20 = &slot("Ship pilotted by " /* string literal */);
            x21 = &slot("[Unknown]" /* string literal */);
            L_21F01B0:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudAutoPilotController.GetAutopilotName(x0);
            t2 = System.String.IsNullOrWhiteSpace(t1);
            return System.String.Concat(MEM64(x20), ((t2 & 1) != 0 ? MEM64(x21) : t1)); // tail call
        }

        // RVA: 0x21F01E4 Offset: 0x21F01E4
        private string GetAutopilotName()
        {
            if ((*(0x3B0C5CB) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F0230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C5CB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F0230:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F0240;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F0240:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21F0260;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21F0260:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F0274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F0274:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F03F8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F02A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F02A8:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t2 & 1) != 0) goto L_21F0368;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F02CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F02CC:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21F02E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21F02E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F02FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F02FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F03F8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t3;
                goto L_21F0330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t3;
            L_21F0330:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x19);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                goto L_21F0354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            L_21F0354:
            t5 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t5 & 1) == 0) goto L_21F037C;
            L_21F0368:
            return 0;
            L_21F037C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F038C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F038C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21F03A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21F03A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F03BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F03BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F03F8;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_21F03F8;
            }
            if (MEM64(t6 + 0x88) == 0) {
                x0 = t6;
                goto L_21F03F8;
            }
            if (MEM64(MEM64(t6 + 0x88) + 0x140) == 0) {
                x0 = MEM64(MEM64(t6 + 0x88) + 0x140);
                goto L_21F03F8;
            }
            return Pixelfactor.IP.Engine.Person.get_ShortNameWithFullRank(MEM64(MEM64(t6 + 0x88) + 0x140)); // tail call
            L_21F03F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EFD30 Offset: 0x21EFD30
        private bool ShouldShowAutoPilot()
        {
            if ((*(0x3B0C5CC) & 1) != 0) {
                x19 = this;
                goto L_21EFD68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C5CC) = 1;
            L_21EFD68:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_21EFE04;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_21EFD98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_21EFD98:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_21EFDF4;
            if (x19 == 0) {
                x0 = t2;
                goto L_21EFE04;
            }
            if (MEM8(x19 + 0x30) == 0) goto L_21EFDF4;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x19);
            if ((t3 & 1) == 0) goto L_21EFDF4;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_21EFDE0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21EFDE0:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(x19); // tail call
            L_21EFDF4:
            return 0;
            L_21EFE04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EFFFC Offset: 0x21EFFFC
        private string GetCurrentOrderText()
        {
            if ((*(0x3B0C5CD) & 1) != 0) {
                x19 = this;
                goto L_21F0034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C5CD) = 1;
            L_21F0034:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_21F00E0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F0060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F0060:
            if (*(0x3B067FB) != 0) goto L_21F0080;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F0080:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F0094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F0094:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F00E4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t2;
                goto L_21F00C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t2;
            L_21F00C4:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetOrdersTextAndFleetStatus(x19, x20);
            x0 = t3;
            L_21F00D4:
            return x0;
            L_21F00E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F00E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21F00F8;
            L_21F00F8:
            if (x1 != 1) {
                x19 = x0;
                goto L_21F0160;
            }
            t4 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t4;
                goto L_21F0138;
            }
            __cxa_end_catch(x0);
            x0 = 0;
            goto L_21F00D4;
            L_21F0138:
            t5 = __cxa_allocate_exception(8);
            MEM64(t5) = MEM64(x19);
            t6 = __cxa_throw(t5);
            __cxa_end_catch(t6);
            x19 = t6;
            L_21F0160:
            t7 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t7);
        }

        // RVA: 0x21F03FC Offset: 0x21F03FC
        private void CancelAutoPilot()
        {
            if ((*(0x3B0C5CE) & 1) != 0) {
                x19 = this;
                goto L_21F0450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C5CE) = 1;
            L_21F0450:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_21F05E8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21F0480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21F0480:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F05D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21F04AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21F04AC:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_21F04D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_21F04D0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_21F0550;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F04FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F04FC:
            if (*(0x3B067FB) != 0) goto L_21F051C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F051C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21F0530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21F0530:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F05E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50);
                goto L_21F05E8;
            }
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.CacheForUnit(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50), x20);
            L_21F0550:
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_21F0568;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21F0568:
            Pixelfactor.IP.UI.Screens.OrdersHelper.StopUnitAndCancelAutoPilot(x20);
            if (this.engine == 0) goto L_21F05E8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x480);
                goto L_21F0590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.engine + 0x480);
            L_21F0590:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_21F05D8;
            if (this.engine == 0) {
                x0 = t5;
                goto L_21F05E8;
            }
            if (MEM64(this.engine + 0x480) == 0) {
                x0 = MEM64(this.engine + 0x480);
                goto L_21F05E8;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ClearDesiredTurn(MEM64(this.engine + 0x480));
            if (this.engine == 0) goto L_21F05E8;
            if (MEM64(this.engine + 0x480) == 0) {
                x0 = MEM64(this.engine + 0x480);
                goto L_21F05E8;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ClearAutoTurnDesiredBearing(MEM64(this.engine + 0x480)); // tail call
            return;
            L_21F05D8:
            return;
            L_21F05E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F0798 Offset: 0x21F0798
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
