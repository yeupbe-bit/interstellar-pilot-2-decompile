// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 154
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class InGameMenuControllerUI : MonoBehaviour
    {
        // ---- Fields ----
        public bool AutoCloseMenu; // 0x18
        private InGameMenuBase currentGameMenu; // 0x20
        private EngineASX engine; // 0x28
        private float expiryTime; // 0x30
        private HudScreen hud; // 0x38
        public InGameMenuBase InitialMenu; // 0x40
        public Button OpenMenuButton; // 0x48
        private InGameMenuControllerUI.MenuChangedHandler MenuChanged; // 0x50

        // ---- Methods ----

        // RVA: 0x1E756F4 Offset: 0x1E756F4
        public void add_MenuChanged(InGameMenuControllerUI.MenuChangedHandler value)
        {
            if ((*(0x3B0A4B3) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E75728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.InGameMenuControllerUI.MenuChangedHandler));
            *(0x3B0A4B3) = 1;
            L_1E75728:
            x20 = (this + 0x50);
            x21 = this.MenuChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.InGameMenuControllerUI.MenuChangedHandler));
            L_1E75734:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E7575C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E75788;
            }
            x8 = t1;
            L_1E7575C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E75734;
            }
            return;
            L_1E75788:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E75790 Offset: 0x1E75790
        public void remove_MenuChanged(InGameMenuControllerUI.MenuChangedHandler value)
        {
            if ((*(0x3B0A4B4) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E757C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.InGameMenuControllerUI.MenuChangedHandler));
            *(0x3B0A4B4) = 1;
            L_1E757C4:
            x20 = (this + 0x50);
            x21 = this.MenuChanged;
            x22 = &slot(typeof(Pixelfactor.IP.UI.InGameMenuControllerUI.MenuChangedHandler));
            L_1E757D0:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E757F8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E75824;
            }
            x8 = t1;
            L_1E757F8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E757D0;
            }
            return;
            L_1E75824:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E7582C Offset: 0x1E7582C
        public void Close()
        {
        }

        // RVA: 0x1E75AE8 Offset: 0x1E75AE8
        public InGameMenuBase get_CurrentGameMenu()
        {
            return this.currentGameMenu;
        }

        // RVA: 0x1E75834 Offset: 0x1E75834
        public void set_CurrentGameMenu(InGameMenuBase value)
        {
            if ((*(0x3B0A4B5) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1E758A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Changing menu from {1} to {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Null" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Refresh" /* string literal */);
            *(0x3B0A4B5) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1E758A8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.currentGameMenu;
                goto L_1E758C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = (this + 0x20);
            x21 = this.currentGameMenu;
            L_1E758C0:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1E75ACC;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = MEM64(x20);
                x26 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1E758F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = MEM64(x20);
            x26 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1E758F0:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_1E759DC;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x20);
                x24 = &slot("{0}: Changing menu from {1} to {2}" /* string literal */);
                goto L_1E75918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x20);
            x24 = &slot("{0}: Changing menu from {1} to {2}" /* string literal */);
            L_1E75918:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x23 = MEM64(x24);
                x27 = &slot("Null" /* string literal */);
                goto L_1E75954;
            }
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1E75AE4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x168))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x170), x2, x3, x4, x5, x6, x7);
            x23 = MEM64(x24);
            x24 = t4;
            x27 = &slot("Null" /* string literal */);
            goto L_1E75958;
            L_1E75954:
            x24 = MEM64(x27);
            L_1E75958:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1E75968;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1E75968:
            t5 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t5 & 1) == 0) goto L_1E75998;
            if (value == 0) {
                x0 = t5;
                goto L_1E75AE4;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(value) + 0x168))(value, MEM64(MEM64(value) + 0x170), x2, x3, x4, x5, x6, x7);
            x3 = t6;
            goto L_1E7599C;
            L_1E75998:
            x3 = MEM64(x27);
            L_1E7599C:
            t7 = System.String.Format(x23, this, x24, x3);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t7;
                goto L_1E759C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t7;
            L_1E759C8:
            Pixelfactor.IP.LogWrapper.Log(x23, this, 3);
            L_1E759DC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x20);
                goto L_1E759F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x20);
            L_1E759F0:
            t8 = UnityEngine.Object.op_Implicit(x23);
            if ((t8 & 1) == 0) goto L_1E75A20;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1E75AE4;
            }
            t9 = UnityEngine.Component.get_gameObject(MEM64(x20));
            if (t9 == 0) {
                x0 = t9;
                goto L_1E75AE4;
            }
            UnityEngine.GameObject.SetActive(t9, 0);
            L_1E75A20:
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1E75A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x20);
            L_1E75A44:
            t10 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t10 & 1) == 0) goto L_1E75A98;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1E75AE4;
            }
            t11 = UnityEngine.Component.get_gameObject(MEM64(x20));
            if (t11 == 0) {
                x0 = t11;
                goto L_1E75AE4;
            }
            UnityEngine.GameObject.SetActive(t11, 1);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1E75AE4;
            }
            UnityEngine.Component.SendMessage(MEM64(x20), "Refresh" /* string literal */, 1);
            L_1E75A98:
            if (this.MenuChanged == 0) goto L_1E75ACC;
            goto MEM64(this.MenuChanged + 0x18); // indirect jump / switch
            L_1E75ACC:
            return;
            L_1E75AE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75AF0 Offset: 0x1E75AF0
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1E75AF8 Offset: 0x1E75AF8
        public HudScreen get_Hud()
        {
            return this.hud;
        }

        // RVA: 0x1E75B00 Offset: 0x1E75B00
        public void MenuButtonOpenClick()
        {
            if ((*(0x3B0A4B6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E75B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4B6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E75B34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentGameMenu;
                goto L_1E75B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentGameMenu;
            L_1E75B48:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E75B84;
            if (this.InitialMenu == 0) {
                x0 = this.InitialMenu;
                goto L_1E75B94;
            }
            t2 = UnityEngine.Component.get_gameObject(this.InitialMenu);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E75B94;
            }
            UnityEngine.GameObject.SetActive(t2, 1); // tail call
            return;
            L_1E75B84:
            Pixelfactor.IP.UI.InGameMenuControllerUI.OpenPreviousMenu(this); // tail call
            return;
            L_1E75B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75B98 Offset: 0x1E75B98
        public void OpenPreviousMenu()
        {
            if ((*(0x3B0A4B7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E75BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4B7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E75BCC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentGameMenu;
                goto L_1E75BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentGameMenu;
            L_1E75BE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E75C04;
            if (this.currentGameMenu == 0) {
                x0 = t1;
                x1 = 0;
                goto L_1E75C14;
            }
            L_1E75C04:
            Pixelfactor.IP.UI.InGameMenuControllerUI.set_CurrentGameMenu(this, MEM64(this.currentGameMenu + 0x18)); // tail call
            return;
            L_1E75C14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75C18 Offset: 0x1E75C18
        public void ResetTimeout()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            if (this.hud == 0) goto L_1E75C44;
            this.expiryTime = (t1 + MEM32(this.hud + 0x1B8));
            return;
            L_1E75C44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75648 Offset: 0x1E75648
        public void OpenNewMenu(InGameMenuBase newMenu)
        {
            if ((*(0x3B0A4B8) & 1) != 0) {
                x1 = newMenu;
                x19 = this;
                x20 = newMenu;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E75684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4B8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E75684:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.currentGameMenu;
                goto L_1E75698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.currentGameMenu;
            L_1E75698:
            t1 = UnityEngine.Object.op_Inequality(newMenu, x21);
            if ((t1 & 1) == 0) goto L_1E756CC;
            if (newMenu == 0) {
                x0 = t1;
                goto L_1E756E0;
            }
            MEM64(newMenu + 0x18) = this.currentGameMenu;
            IL2CPP_WRITE_BARRIER((newMenu + 0x18), this.currentGameMenu);
            Pixelfactor.IP.UI.InGameMenuControllerUI.set_CurrentGameMenu(this, newMenu);
            L_1E756CC:
            Pixelfactor.IP.UI.InGameMenuControllerUI.ResetTimeout(this); // tail call
            return;
            L_1E756E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75C48 Offset: 0x1E75C48
        private void Awake()
        {
            if ((*(0x3B0A4B9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
                goto L_1E75CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenuControllerUI.OpenMenuButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
            *(0x3B0A4B9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
            L_1E75CAC:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.hud = t2;
            IL2CPP_WRITE_BARRIER((this + 0x38), t2);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E75CE0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E75CE0:
            if (*(0x3B067FB) != 0) goto L_1E75D00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E75D00:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E75D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E75D14:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64((this + 0x28) + 0x20) == 0) goto L_1E75D88;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E75D88;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.InGameMenuControllerUI.OpenMenuButton_Activated()));
            if (MEM64(MEM64((this + 0x28) + 0x20) + 0xF8) == 0) goto L_1E75D88;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x28) + 0x20) + 0xF8), x0); // tail call
            return;
            L_1E75D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75D8C Offset: 0x1E75D8C
        private void Start()
        {
            if ((*(0x3B0A4BA) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<Button>()));
                goto L_1E75DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.InGameMenuControllerUI.button_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A4BA) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<Button>()));
            L_1E75DE0:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E75E88;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1E75E74;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot(typeof(UnityEngine.Events.UnityAction));
            x25 = &slot(methodof(Pixelfactor.IP.UI.InGameMenuControllerUI.button_Activated()));
            x8 = MEM32(t1 + 0x18);
            L_1E75E18:
            if (x23 >= x8) goto L_1E75E8C;
            if (MEM64((x20 + x23) + 0x20) == 0) goto L_1E75E88;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E75E88;
            UnityEngine.Events.UnityAction.ctor(x0, this, MEM64(x25));
            if (MEM64(MEM64((x20 + x23) + 0x20) + 0xF8) == 0) goto L_1E75E88;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((x20 + x23) + 0x20) + 0xF8), x0);
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1E75E18;
            }
            L_1E75E74:
            return;
            L_1E75E88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E75E8C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E75E90 Offset: 0x1E75E90
        private void OpenMenuButton_Activated()
        {
            Pixelfactor.IP.UI.InGameMenuControllerUI.MenuButtonOpenClick(this); // tail call
            return;
        }

        // RVA: 0x1E75E94 Offset: 0x1E75E94
        private void button_Activated()
        {
            Pixelfactor.IP.UI.InGameMenuControllerUI.ResetTimeout(this); // tail call
            return;
        }

        // RVA: 0x1E75E98 Offset: 0x1E75E98
        private void Update()
        {
            if ((*(0x3B0A4BB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E75ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4BB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E75ECC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentGameMenu;
                goto L_1E75EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentGameMenu;
            L_1E75EE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E75F34;
            if (this.AutoCloseMenu == 0) goto L_1E75F34;
            if (this.currentGameMenu == 0) {
                x0 = t1;
                goto L_1E75F40;
            }
            if (MEM8(this.currentGameMenu + 0x28) == 0) goto L_1E75F34;
            t2 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t2 <= this.expiryTime) goto L_1E75F34;
            Pixelfactor.IP.UI.InGameMenuControllerUI.set_CurrentGameMenu(this, 0); // tail call
            return;
            L_1E75F34:
            return;
            L_1E75F40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75F44 Offset: 0x1E75F44
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
