// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1309
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CinematicScreen : EngineScreen
    {
        // ---- Fields ----
        public bool AutoPlay; // 0xB2
        public bool ClearOnStop; // 0xB3
        public bool UseRealTime; // 0xB4
        private CinematicScreen.IntroCinematicMsg CurrentMessage; // 0xB8
        public float DefaultShowTime; // 0xC0
        public float DefaultWaitTime; // 0xC4
        public List<CinematicScreen.IntroCinematicMsg> MsgQueue; // 0xC8
        private double playTime; // 0xD0
        public bool FinishWhenNoMessagesLeft; // 0xD8
        public RollingTextUI RollingTextUI; // 0xE0
        public CinematicScreen.SkipWithMouseMode SkipWithMouse; // 0xE8
        private CinematicScreen.IntroState state; // 0xEC
        private double waitExpiryTime; // 0xF0
        private CinematicScreen.FinishedHandler Finished; // 0xF8
        private TapGestureRecognizer tapGesture; // 0x100

        // ---- Methods ----

        // RVA: 0x1FA7688 Offset: 0x1FA7688
        public void add_Finished(CinematicScreen.FinishedHandler value)
        {
            if ((*(0x3B0B14C) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FA76BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CinematicScreen.FinishedHandler));
            *(0x3B0B14C) = 1;
            L_1FA76BC:
            x20 = (this + 0xF8);
            x21 = this.Finished;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CinematicScreen.FinishedHandler));
            L_1FA76C8:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FA76F0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FA771C;
            }
            x8 = t1;
            L_1FA76F0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FA76C8;
            }
            return;
            L_1FA771C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FA7724 Offset: 0x1FA7724
        public void remove_Finished(CinematicScreen.FinishedHandler value)
        {
            if ((*(0x3B0B14D) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1FA7758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CinematicScreen.FinishedHandler));
            *(0x3B0B14D) = 1;
            L_1FA7758:
            x20 = (this + 0xF8);
            x21 = this.Finished;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CinematicScreen.FinishedHandler));
            L_1FA7764:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1FA778C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1FA77B8;
            }
            x8 = t1;
            L_1FA778C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1FA7764;
            }
            return;
            L_1FA77B8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1FA77C0 Offset: 0x1FA77C0
        public bool get_IsPlaying()
        {
            return (this.state != 0 ? 1 : 0);
        }

        // RVA: 0x1FA77D0 Offset: 0x1FA77D0
        protected override void onEnable()
        {
            if ((*(0x3B0B14E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(DigitalRubyShared.TapGestureRecognizer));
                goto L_1FA782C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CinematicScreen.TapGesture_StateUpdated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.TapGestureRecognizer));
            *(0x3B0B14E) = 1;
            x20 = &slot(typeof(DigitalRubyShared.TapGestureRecognizer));
            L_1FA782C:
            Pixelfactor.IP.UI.Screens.ScreenBase.onEnable(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FA78F8;
            DigitalRubyShared.TapGestureRecognizer.ctor(x0);
            DigitalRubyShared.GestureRecognizer.set_MaximumNumberOfTouchesToTrack(x0, 1);
            this.tapGesture = x0;
            IL2CPP_WRITE_BARRIER((this + 0x100), x0);
            il2cpp_helper_0xB0EBB0(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            if (x0 == 0) goto L_1FA78F8;
            DigitalRubyShared.GestureRecognizerStateUpdatedDelegate.ctor(x0, this, methodof(Pixelfactor.IP.Engine.CinematicScreen.TapGesture_StateUpdated()));
            if (this.tapGesture == 0) goto L_1FA78F8;
            DigitalRubyShared.GestureRecognizer.add_StateUpdated(this.tapGesture, x0);
            if (MEM32(typeof(DigitalRubyShared.FingersScript) + 0xE0) != 0) {
                x20 = (this + 0x100);
                goto L_1FA78D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(DigitalRubyShared.FingersScript));
            x20 = (this + 0x100);
            L_1FA78D4:
            t1 = DigitalRubyShared.FingersScript.get_Instance();
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA78F8;
            }
            return DigitalRubyShared.FingersScript.AddGesture(t1, MEM64(x20)); // tail call
            L_1FA78F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA78FC Offset: 0x1FA78FC
        protected override void onDisable()
        {
            if ((*(0x3B0B14F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(DigitalRubyShared.FingersScript));
                goto L_1FA7930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            *(0x3B0B14F) = 1;
            x20 = &slot(typeof(DigitalRubyShared.FingersScript));
            L_1FA7930:
            Pixelfactor.IP.UI.Screens.ScreenBase.onDisable(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FA794C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FA794C:
            t1 = DigitalRubyShared.FingersScript.get_Instance();
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA796C;
            }
            return DigitalRubyShared.FingersScript.RemoveGesture(t1, this.tapGesture); // tail call
            L_1FA796C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA7970 Offset: 0x1FA7970
        private void TapGesture_StateUpdated(GestureRecognizer gesture)
        {
            if (gesture == 0) {
                x0 = this;
                x1 = gesture;
                goto L_1FA7998;
            }
            if (MEM32(gesture + 0x10) != 8) goto L_1FA7990;
            Pixelfactor.IP.Engine.CinematicScreen.TrySkipWithTap(this, 1); // tail call
            return;
            L_1FA7990:
            return;
            L_1FA7998:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1FA7A40 Offset: 0x1FA7A40
        public CinematicScreen.IntroState get_State()
        {
            return this.state;
        }

        // RVA: 0x1FA7A48 Offset: 0x1FA7A48
        public void set_State(CinematicScreen.IntroState value)
        {
            if (this.state != value) {
                x0 = this;
                x1 = value;
                goto L_1FA7A60;
            }
            L_1FA7A58:
            return;
            L_1FA7A60:
            this.state = value;
            if (value > 3) goto L_1FA7A58;
            goto (0x1fa7a8c + MEM8(0x2b42de8[value])); // indirect jump / switch
        }

        // RVA: 0x1FA7B58 Offset: 0x1FA7B58
        private double CurrentGameTime()
        {
            if (this.UseRealTime == 0) goto L_1FA7B68;
            return UnityEngine.Time.get_realtimeSinceStartupAsDouble(); // tail call
            L_1FA7B68:
            return UnityEngine.Time.get_timeAsDouble(); // tail call
        }

        // RVA: 0x1FA7B70 Offset: 0x1FA7B70
        public void Play()
        {
            Pixelfactor.IP.Engine.CinematicScreen.set_State(this, 1); // tail call
            return;
        }

        // RVA: 0x1FA7B78 Offset: 0x1FA7B78
        public void EnqueueSceneName()
        {
            if ((*(0x3B0B150) & 1) != 0) {
                x19 = this;
                goto L_1FA7BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(" {0} Sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Null scene" /* string literal */);
            *(0x3B0B150) = 1;
            L_1FA7BC8:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA7C8C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x2C8);
                goto L_1FA7BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x2C8);
            L_1FA7BF8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FA7C54;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FA7C8C;
            }
            if (MEM64(t3 + 0x2C8) == 0) {
                x0 = t3;
                goto L_1FA7C8C;
            }
            t4 = System.String.Format(" {0} Sector" /* string literal */, MEM64(MEM64(t3 + 0x2C8) + 0xB0));
            Pixelfactor.IP.Engine.CinematicScreen.EnqueueMessage(this, t4, x2); // tail call
            return;
            L_1FA7C54:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Null scene" /* string literal */);
                goto L_1FA7C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Null scene" /* string literal */);
            L_1FA7C74:
            UnityEngine.Debug.LogWarning(MEM64(x20), this); // tail call
            return;
            L_1FA7C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA7DAC Offset: 0x1FA7DAC
        public void EnqueueShipClass(bool getRoot)
        {
            if ((*(0x3B0B151) & 1) != 0) {
                x19 = this;
                x20 = getRoot;
                goto L_1FA7DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT("{0} class {1}" /* string literal */);
            *(0x3B0B151) = 1;
            L_1FA7DF8:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA7EE8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                goto L_1FA7E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            L_1FA7E30:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FA7ED8;
            if ((getRoot & 1) == 0) {
                x0 = t3;
                goto L_1FA7E5C;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1FA7EE8;
            }
            t4 = Pixelfactor.IP.Engine.Unit.GetRootUnit(x21);
            x0 = t4;
            x21 = t4;
            L_1FA7E5C:
            if (x21 == 0) goto L_1FA7EE8;
            if (MEM64(x21 + 0xE0) == 0) {
                x0 = MEM64(x21 + 0xE0);
                goto L_1FA7EE8;
            }
            if (MEM32(MEM64(x21 + 0xE0) + 0xE0) == 2) goto L_1FA7ED8;
            t5 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(x21 + 0xE0), 0);
            if (MEM64(x21 + 0xE0) == 0) {
                x0 = t5;
                goto L_1FA7EE8;
            }
            local_c = MEM32(MEM64(x21 + 0xE0) + 0x9C);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.ShipHullType));
            t6 = System.String.Format("{0} class {1}" /* string literal */, t5, x0);
            Pixelfactor.IP.Engine.CinematicScreen.EnqueueMessage(this, t6, x2);
            L_1FA7ED8:
            return;
            L_1FA7EE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA7C90 Offset: 0x1FA7C90
        public void EnqueueMessage(string message, float duration)
        {
            if ((*(0x3B0B152) & 1) != 0) {
                f8 = f0;
                x1 = message;
                x2 = duration;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.CinematicScreen.IntroCinematicMsg));
                x21 = this;
                x22 = message;
                goto L_1FA7CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CinematicScreen.IntroCinematicMsg));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>.Add()));
            *(0x3B0B152) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CinematicScreen.IntroCinematicMsg));
            L_1FA7CE0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FA7DA8;
            MEM64(x0 + 0x18) = ?;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = message;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), message);
            MEM32((x0 + 0x10) + 0xC) = this.DefaultWaitTime;
            MEM32(x0 + 0x18) = f8;
            if (this.MsgQueue == 0) goto L_1FA7DA8;
            MEM32(this.MsgQueue + 0x1C) = (MEM32(this.MsgQueue + 0x1C) + 1);
            if (MEM64(this.MsgQueue + 0x10) == 0) goto L_1FA7DA8;
            if (MEM64(this.MsgQueue + 0x18) >= MEM32(MEM64(this.MsgQueue + 0x10) + 0x18)) {
                x19 = this.MsgQueue;
                x20 = x0;
                x9 = methodof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>.Add());
                goto L_1FA7D80;
            }
            MEM32(this.MsgQueue + 0x18) = (MEM64(this.MsgQueue + 0x18) + 1);
            MEM64((MEM64(this.MsgQueue + 0x10) + MEM64(this.MsgQueue + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.MsgQueue + 0x10) + MEM64(this.MsgQueue + 0x18)) + 0x20), x0); // tail call
            return;
            L_1FA7D80:
            System.Collections.Generic.List<object>.AddWithResize(x19, x20); // tail call
            return;
            L_1FA7DA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA7EFC Offset: 0x1FA7EFC
        public void EnqueuePlayerUnitName(bool getRoot)
        {
            if ((*(0x3B0B153) & 1) != 0) {
                x19 = this;
                x21 = getRoot;
                goto L_1FA7F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("\"{0}\"" /* string literal */);
            *(0x3B0B153) = 1;
            L_1FA7F48:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA8068;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FA7F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_1FA7F80:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FA8024;
            if ((getRoot & 1) == 0) goto L_1FA7FAC;
            if (x20 == 0) {
                x0 = t3;
                goto L_1FA8068;
            }
            t4 = Pixelfactor.IP.Engine.Unit.GetRootUnit(x20);
            x20 = t4;
            L_1FA7FAC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FA7FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FA7FC4:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x20);
            if ((t5 & 1) == 0) goto L_1FA8024;
            if (x20 == 0) {
                x0 = t5;
                goto L_1FA8068;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(x20);
            if (t6 != 2) {
                x0 = t6;
                x21 = &slot("\"{0}\"" /* string literal */);
                goto L_1FA8034;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = &slot("\"{0}\"" /* string literal */);
                goto L_1FA8004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = &slot("\"{0}\"" /* string literal */);
            L_1FA8004:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetDesignationOrClassAndSeries(x20, 0);
            x0 = MEM64(x21);
            x1 = t7;
            goto L_1FA8044;
            L_1FA8024:
            return;
            L_1FA8034:
            if (MEM64(x20 + 0x88) == 0) goto L_1FA8068;
            x0 = MEM64(x21);
            x1 = MEM64(MEM64(x20 + 0x88) + 0x168);
            L_1FA8044:
            t8 = System.String.Format(x0, x1);
            Pixelfactor.IP.Engine.CinematicScreen.EnqueueMessage(this, t8, x2); // tail call
            return;
            L_1FA8068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA806C Offset: 0x1FA806C
        public void ClearMsgQueue()
        {
            if ((*(0x3B0B154) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FA8098;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>.Clear()));
            *(0x3B0B154) = 1;
            L_1FA8098:
            if (this.MsgQueue == 0) goto L_1FA80D8;
            MEM32(this.MsgQueue + 0x18) = 0;
            MEM32(this.MsgQueue + 0x1C) = (MEM32(this.MsgQueue + 0x1C) + 1);
            if (MEM32(this.MsgQueue + 0x18) < 1) goto L_1FA80CC;
            System.Array.Clear(MEM64(this.MsgQueue + 0x10), 0, MEM32(this.MsgQueue + 0x18)); // tail call
            return;
            L_1FA80CC:
            return;
            L_1FA80D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA80DC Offset: 0x1FA80DC
        protected override void update()
        {
            if ((*(0x3B0B155) & 1) != 0) {
                x19 = this;
                goto L_1FA8108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>.get_Count()));
            *(0x3B0B155) = 1;
            L_1FA8108:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.state > 3) goto L_1FA81E8;
            goto (0x1fa8138 + MEM8(0x2b42dec[this.state])); // indirect jump / switch
            L_1FA81E8:
            return;
        }

        // RVA: 0x1FA82E8 Offset: 0x1FA82E8
        public override void OnNavigateBackFromEscapeKey()
        {
            Pixelfactor.IP.Engine.CinematicScreen.TrySkipWithTap(this, 0); // tail call
            return;
        }

        // RVA: 0x1FA799C Offset: 0x1FA799C
        private void TrySkipWithTap(bool considerDebounce = True)
        {
            if (this.state == 0) goto L_1FA7A20;
            if (this.SkipWithMouse == 0) goto L_1FA7A20;
            if ((considerDebounce & 1) == 0) {
                x1 = considerDebounce;
                x19 = this;
                x8 = this.SkipWithMouse;
                goto L_1FA79EC;
            }
            if (this.UseRealTime == 0) goto L_1FA79CC;
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            f0 = t1;
            goto L_1FA79D4;
            L_1FA79CC:
            t2 = UnityEngine.Time.get_timeAsDouble();
            f0 = t2;
            L_1FA79D4:
            if ((f0 - this.playTime) <= ?) goto L_1FA7A20;
            x8 = this.SkipWithMouse;
            L_1FA79EC:
            if (x8 == 2) goto L_1FA7A08;
            if (x8 != 1) goto L_1FA7A20;
            Pixelfactor.IP.Engine.CinematicScreen.Finish(this); // tail call
            return;
            L_1FA7A08:
            if (this.state == 3) goto L_1FA7A28;
            if (this.state != 2) goto L_1FA7A20;
            this.waitExpiryTime = 0;
            L_1FA7A20:
            return;
            L_1FA7A28:
            if (this.RollingTextUI == 0) {
                x0 = this.RollingTextUI;
                goto L_1FA7A3C;
            }
            Pixelfactor.IP.UI.RollingTextUI.FinishBuilding(this.RollingTextUI); // tail call
            return;
            L_1FA7A3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA81F8 Offset: 0x1FA81F8
        private void TakeNextMessage()
        {
            if ((*(0x3B0B156) & 1) != 0) {
                x19 = this;
                goto L_1FA8230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>.get_Item()));
            *(0x3B0B156) = 1;
            L_1FA8230:
            if (this.MsgQueue == 0) {
                x0 = this.MsgQueue;
                goto L_1FA82AC;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.MsgQueue, 0);
            this.CurrentMessage = t1;
            IL2CPP_WRITE_BARRIER((this + 0xB8), t1);
            if (MEM64((this + 0xB8) + 0x10) == 0) {
                x0 = MEM64((this + 0xB8) + 0x10);
                goto L_1FA82AC;
            }
            System.Collections.Generic.List<object>.RemoveAt(MEM64((this + 0xB8) + 0x10), 0);
            if (this.CurrentMessage == 0) goto L_1FA82AC;
            if (this.RollingTextUI == 0) goto L_1FA82AC;
            MEM64(this.RollingTextUI + 0x68) = ((int)(MEM32(this.CurrentMessage + 0x18)));
            Pixelfactor.IP.Engine.CinematicScreen.set_State(this, 2); // tail call
            return;
            L_1FA82AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA82B0 Offset: 0x1FA82B0
        private void Finish()
        {
            Pixelfactor.IP.Engine.CinematicScreen.set_State(this, 0);
            if (this.Finished == 0) goto L_1FA82E0;
            goto MEM64(this.Finished + 0x18); // indirect jump / switch
            L_1FA82E0:
            return;
        }

        // RVA: 0x1FA82F0 Offset: 0x1FA82F0
        public void .ctor()
        {
            if ((*(0x3B0B157) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>));
                goto L_1FA8330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>));
            *(0x3B0B157) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CinematicScreen.IntroCinematicMsg>));
            L_1FA8330:
            this.ClearOnStop = 0x101;
            this.DefaultShowTime = ?;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FA8390;
            System.Collections.Generic.List<object>.ctor(x0);
            this.MsgQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), x0);
            this.FinishWhenNoMessagesLeft = 1;
            this.SkipWithMouse = 1;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_1FA8390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
