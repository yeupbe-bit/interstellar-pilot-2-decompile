// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hypersleep
// TypeDefIndex: 688
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hypersleep
{
    public class HypersleepScreen : EngineScreen
    {
        // ---- Fields ----
        public SectorMapLabelDrawer SectorMapLabelDrawer; // 0xB8
        public Button ToggleMapButton; // 0xC0
        public Transform SectorMapRoot; // 0xC8
        public TextMeshProUGUI CreditsLabel; // 0xD0
        public SectorMap SectorMap; // 0xD8
        public SectorMapSceneDrawer SectorMapDrawer; // 0xE0
        public TextMeshProUGUI CurrentTimeLabel; // 0xE8
        public TextMeshProUGUI CurrentTimeMultiplierLabel; // 0xF0
        public TextMeshProUGUI CurrentLocationLabel; // 0xF8
        public TextMeshProUGUI CurrentOrderLabel; // 0x100
        private StringBuilder currentTimeStringBuilder; // 0x108
        private StringBuilder currentTimeMultiplierStringBuilder; // 0x110
        private StringBuilder currentLocationStringBuilder; // 0x118
        public Button BackButton; // 0x120
        public Transform TimeMultiplierOptionsTransform; // 0x128
        public Toggle TimeMultiplierTogglePrefab; // 0x130
        private float lastUpdateLocationRealTime; // 0x138
        public Toggle ExitWhenCurrentOrderCompletesToggle; // 0x140
        private ActiveFleetOrder currentPlayerOrder; // 0x148
        public UnitConditionControllerUI UnitConditionController; // 0x150
        public float NextSectorMapAutoRebuildTime; // 0x158
        public float TimeBetweenSectorMapRebuild; // 0x15C
        private int oldCredits; // 0x160

        // ---- Methods ----

        // RVA: 0x21ED7D4 Offset: 0x21ED7D4
        public bool get_IsSectorMapEnabled()
        {
            if (this.SectorMapRoot == 0) {
                x0 = this.SectorMapRoot;
                goto L_21ED7F8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SectorMapRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_21ED7F8;
            }
            return UnityEngine.GameObject.get_activeSelf(t1); // tail call
            L_21ED7F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ED7FC Offset: 0x21ED7FC
        protected override void awake()
        {
            if ((*(0x3B0C5B6) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21ED944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<ToggleGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<HypersleepTimescaleSetting, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<HypersleepTimescaleSetting, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.BackButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.ExitWhenCurrentOrderCompletesToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.ToggleMapButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<HypersleepTimescaleSetting>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<HypersleepTimescaleSetting>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c.<awake>b__25_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c__DisplayClass25_0.<awake>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c__DisplayClass25_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT("{0:N2}x" /* string literal */);
            *(0x3B0C5B6) = 1;
            x20 = 0x3b0c000;
            L_21ED944:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.BackButton == 0) goto L_21EDF74;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21EDF74;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.BackButtonClick()));
            if (MEM64(this.BackButton + 0xF8) == 0) {
                x22 = x0;
                goto L_21EDF74;
            }
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BackButton + 0xF8), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = x0;
                goto L_21ED9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = x0;
            L_21ED9B8:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21ED9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21ED9D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21ED9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21ED9EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21EDF74;
            if (MEM8(x21 + 0xB16) != 0) {
                f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x394);
                goto L_21EDA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            f8 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x394);
            x0 = MEM64(x20);
            L_21EDA18:
            if (MEM32(x0 + 0xE0) != 0) goto L_21EDA28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_21EDA28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21EDF74;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21EDF74;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x60) == 0) goto L_21EDF74;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c);
                x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x60) + 0x20);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c));
                goto L_21EDA64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c);
            x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x60) + 0x20);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c));
            L_21EDA64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21EDACC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<HypersleepTimescaleSetting, float>));
                goto L_21EDA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<HypersleepTimescaleSetting, float>));
            L_21EDA88:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_21EDF74;
            }
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c.<awake>b__25_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_21EDACC:
            t1 = System.Linq.Enumerable.OrderBy<object, float>(x20, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_21EDF74;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<HypersleepTimescaleSetting>);
                x20 = t1;
                goto L_21EDB24;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<HypersleepTimescaleSetting>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21EDB0C:
            if (MEM64(x10 - 0x8) == x1) goto L_21EDB34;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21EDB0C;
            }
            L_21EDB24:
            il2cpp_helper_0xB00148(x20);
            goto L_21EDB40;
            L_21EDB34:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21EDB40:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x20 = t2;
                goto L_21EDF78;
            }
            x0 = t2;
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot("{0:N2}x" /* string literal */);
            L_21EDB70:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_21EDBA0;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21EDB88:
            if (MEM64(x10 - 0x8) == x1) goto L_21EDBB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21EDB88;
            }
            L_21EDBA0:
            il2cpp_helper_0xB00148(x20);
            goto L_21EDBBC;
            L_21EDBB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21EDBBC:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21EDE08;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c__DisplayClass25_0));
            if (x0 == 0) goto L_21EDF4C;
            System.Object.ctor(x0);
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<HypersleepTimescaleSetting>);
                x23 = x0;
                goto L_21EDC28;
            }
            x1 = typeof(System.Collections.Generic.IEnumerator<HypersleepTimescaleSetting>);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x23 = x0;
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21EDC10:
            if (MEM64(x10 - 0x8) == x1) goto L_21EDC38;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21EDC10;
            }
            L_21EDC28:
            il2cpp_helper_0xB00148(x20);
            goto L_21EDC44;
            L_21EDC38:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21EDC44:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x23 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x23 + 0x10), t4);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = (x23 + 0x10);
                x24 = this.TimeMultiplierTogglePrefab;
                goto L_21EDC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = (x23 + 0x10);
            x24 = this.TimeMultiplierTogglePrefab;
            L_21EDC80:
            t5 = UnityEngine.Object.Instantiate<object>(x24);
            if (t5 == 0) {
                x0 = t5;
                goto L_21EDF50;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_21EDF54;
            }
            UnityEngine.Transform.SetParent(t6, this.TimeMultiplierOptionsTransform);
            if (MEM64(x22) == 0) goto L_21EDF58;
            UnityEngine.UI.Toggle.set_isOn(t5, (MEM32(MEM64(x22) + 0x10) == f8 ? 1 : 0));
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21EDF5C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, x23, methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.<>c__DisplayClass25_0.<awake>b__1()));
            if (MEM64(t5 + 0x110) == 0) goto L_21EDF60;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(t5 + 0x110), x0);
            t7 = UnityEngine.Component.get_transform(t5);
            if (local_bb17 != 0) {
                x0 = t7;
                x23 = t7;
                x24 = t5;
                goto L_21EDD54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            local_bb17 = 1;
            x23 = t7;
            x24 = t5;
            L_21EDD54:
            if (x23 == 0) goto L_21EDF64;
            UnityEngine.Transform.set_localScale(x23, 0);
            if (this.TimeMultiplierOptionsTransform == 0) {
                x0 = this.TimeMultiplierOptionsTransform;
                goto L_21EDF68;
            }
            t8 = UnityEngine.Component.GetComponentInChildren<object>(this.TimeMultiplierOptionsTransform);
            UnityEngine.UI.Toggle.set_group(x24, t8);
            t9 = UnityEngine.Component.GetComponentInChildren<object>(x24);
            if (MEM64(x22) == 0) {
                x0 = t9;
                goto L_21EDF6C;
            }
            local_c = MEM32(MEM64(x22) + 0x10);
            il2cpp_helper_0xB0EA88(typeof(float));
            t10 = System.String.Format(MEM64(x28), x0);
            if (t9 == 0) {
                x0 = t10;
                x1 = t10;
                goto L_21EDF70;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(t9) + 0x558))(t9, t10, MEM64(MEM64(t9) + 0x560), x3, x4, x5, x6, x7);
            x0 = t11;
            goto L_21EDB70;
            L_21EDE08:
            if (x20 == 0) {
                x21 = 5;
                x22 = 0;
                goto L_21EDE74;
            }
            x21 = 5;
            x22 = 0;
            L_21EDE14:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21EDE4C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21EDE34:
            if (MEM64(x10 - 0x8) == x1) goto L_21EDE5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21EDE34;
            }
            L_21EDE4C:
            il2cpp_helper_0xB00148(x20);
            goto L_21EDE68;
            L_21EDE5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21EDE68:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t12;
            L_21EDE74:
            if (x22 != 0) goto L_21EDF7C;
            if (x21 == 5) goto L_21EDE84;
            if (x21 != 0) goto L_21EDF2C;
            L_21EDE84:
            if (this.ExitWhenCurrentOrderCompletesToggle == 0) goto L_21EDF74;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) {
                x20 = MEM64(this.ExitWhenCurrentOrderCompletesToggle + 0x110);
                goto L_21EDF74;
            }
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.ExitWhenCurrentOrderCompletesToggleValueChanged()));
            if (MEM64(this.ExitWhenCurrentOrderCompletesToggle + 0x110) == 0) {
                x20 = MEM64(this.ExitWhenCurrentOrderCompletesToggle + 0x110);
                goto L_21EDF74;
            }
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ExitWhenCurrentOrderCompletesToggle + 0x110), x0);
            if (this.ToggleMapButton == 0) {
                x20 = MEM64(this.ExitWhenCurrentOrderCompletesToggle + 0x110);
                goto L_21EDF74;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) {
                x20 = MEM64(this.ToggleMapButton + 0xF8);
                goto L_21EDF74;
            }
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.ToggleMapButtonClick()));
            if (MEM64(this.ToggleMapButton + 0xF8) == 0) {
                x20 = MEM64(this.ToggleMapButton + 0xF8);
                goto L_21EDF74;
            }
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ToggleMapButton + 0xF8), x0);
            L_21EDF2C:
            return;
            L_21EDF4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21EDF7C:
            il2cpp_helper_0xAF5570(x22);
            goto L_21EDFE8;
            L_21EDFE8:
            if (x1 != 1) {
                x21 = x0;
                goto L_21EE014;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            if (x20 != 0) {
                x0 = t14;
                x21 = 0;
                x22 = MEM64(t13);
                goto L_21EDE14;
            }
            x0 = t14;
            x21 = 0;
            x22 = MEM64(t13);
            goto L_21EDE74;
            L_21EE014:
            if (x20 == 0) {
                x22 = 0;
                goto L_21EE07C;
            }
            x22 = 0;
            L_21EE01C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21EE054;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21EE03C:
            if (MEM64(x10 - 0x8) == x1) goto L_21EE064;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21EE03C;
            }
            L_21EE054:
            il2cpp_helper_0xB00148(x20);
            goto L_21EE070;
            L_21EE064:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21EE070:
            t15 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21EE07C:
            if (x22 != 0) goto L_21EE088;
            _Unwind_Resume(x21);
            L_21EE088:
            il2cpp_helper_0xAF5570(x22);
            if (x20 != 0) {
                x21 = x0;
                goto L_21EE01C;
            }
            x21 = x0;
            goto L_21EE07C;
        }

        // RVA: 0x21EE0A8 Offset: 0x21EE0A8
        private void ToggleMapButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.get_IsSectorMapEnabled(this);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.SetSectorMapEnabled(this, ((-t1) & 1)); // tail call
            return;
        }

        // RVA: 0x21EE0C8 Offset: 0x21EE0C8
        private void ToggleSectorMap()
        {
            t1 = Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.get_IsSectorMapEnabled(this);
        }

        // RVA: 0x21EE0E8 Offset: 0x21EE0E8
        private void SetSectorMapEnabled(bool value)
        {
            if (this.SectorMapRoot == 0) {
                x0 = this.SectorMapRoot;
                x1 = value;
                goto L_21EE138;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SectorMapRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_21EE138;
            }
            UnityEngine.GameObject.SetActive(t1, (value & 1));
            if ((value & 1) == 0) goto L_21EE12C;
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshSectorMap(this); // tail call
            return;
            L_21EE12C:
            return;
            L_21EE138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EE324 Offset: 0x21EE324
        private void ExitWhenCurrentOrderCompletesToggleValueChanged(bool value)
        {
            if ((*(0x3B0C5B7) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_21EE360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C5B7) = 1;
            L_21EE360:
            if ((value & 1) == 0) goto L_21EE408;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EE37C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EE37C:
            if (*(0x3B067FB) != 0) goto L_21EE39C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21EE39C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EE3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EE3B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE414;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_21EE3E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_21EE3E4:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetFleetCurrentOrder(x20);
            this.currentPlayerOrder = t2;
            IL2CPP_WRITE_BARRIER((this + 0x148), t2); // tail call
            return;
            L_21EE408:
            return;
            L_21EE414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EE418 Offset: 0x21EE418
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            if ((*(0x3B0C5B8) & 1) != 0) {
                x1 = navigatedForward;
                x19 = navigatedForward;
                x20 = this;
                goto L_21EE448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C5B8) = 1;
            L_21EE448:
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) == 0) goto L_21EE4C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EE474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EE474:
            if (*(0x3B067FB) != 0) goto L_21EE494;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21EE494:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21EE4A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21EE4A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE4D4;
            }
            Pixelfactor.IP.Engine.EngineASX.set_ActiveSector(MEM64(MEM64(x0 + 0xB8) + 0x10), 0); // tail call
            return;
            L_21EE4C8:
            return;
            L_21EE4D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EE4D8 Offset: 0x21EE4D8
        protected override void update()
        {
            if ((*(0x3B0C5B9) & 1) != 0) {
                x19 = this;
                goto L_21EE540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Exiting hypersleep: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Exiting hypersleep: Order complete" /* string literal */);
            *(0x3B0C5B9) = 1;
            L_21EE540:
            local_8 = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCurrentTime(this);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCurrentTimeMultiplier(this);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.UpdateTimescale();
            t1 = Pixelfactor.IP.Engine.Hypersleep.HypersleepHelper.IsHypersleepAvailable((sp + 8));
            if ((t1 & 1) == 0) {
                x0 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = 0x3b06000;
                x25 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x26 = 0x3b06000;
                goto L_21EE71C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.UnitConditionController;
                x22 = &slot(typeof(UnityEngine.Object));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = 0x3b06000;
                x25 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x26 = 0x3b06000;
                goto L_21EE5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.UnitConditionController;
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = 0x3b06000;
            x25 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            x26 = 0x3b06000;
            L_21EE5A8:
            if (MEM8(x24 + 0x7FB) != 0) goto L_21EE5C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_21EE5C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21EE5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21EE5D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE9F4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t2;
                goto L_21EE9F4;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(x20, t2);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_21EE9F4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.UnitConditionController) + 0x178))(this.UnitConditionController, MEM64(MEM64(this.UnitConditionController) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM8(x24 + 0x7FB) != 0) {
                x20 = this.ExitWhenCurrentOrderCompletesToggle;
                goto L_21EE634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x20 = this.ExitWhenCurrentOrderCompletesToggle;
            L_21EE634:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21EE648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21EE648:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE9F4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t4;
                goto L_21EE67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t4;
            L_21EE67C:
            t5 = Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(x21);
            if (x20 == 0) {
                x0 = t5;
                goto L_21EE9F4;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t5 & 1));
            if (this.ExitWhenCurrentOrderCompletesToggle == 0) goto L_21EE9F4;
            if (MEM8(this.ExitWhenCurrentOrderCompletesToggle + 0x118) == 0) goto L_21EE784;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.currentPlayerOrder;
                goto L_21EE6C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.currentPlayerOrder;
            L_21EE6C0:
            t6 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t6 & 1) == 0) goto L_21EE784;
            if (MEM8(x26 + 0x7FC) != 0) {
                x0 = t6;
                goto L_21EE6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x26 + 0x7FC) = 1;
            L_21EE6F0:
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) goto L_21EE9F4;
            if (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x60);
                goto L_21EE9F4;
            }
            x0 = MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x60);
            x1 = "Exiting hypersleep: Order complete" /* string literal */;
            goto L_21EE774;
            L_21EE71C:
            if (MEM8(x26 + 0x7FC) != 0) goto L_21EE738;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x26 + 0x7FC) = 1;
            L_21EE738:
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) goto L_21EE9F4;
            t7 = System.String.Concat("Exiting hypersleep: " /* string literal */, 0);
            if (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x60) == 0) {
                x0 = t7;
                goto L_21EE9F4;
            }
            x0 = MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x60);
            x1 = t7;
            L_21EE774:
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(x0, x1, 0, 0);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.ExitHypersleepAndSetUI();
            L_21EE784:
            t8 = RealTime.get_time();
            if (t8 <= (this.lastUpdateLocationRealTime + ?)) goto L_21EE7BC;
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCurrentLocation(this);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCurrentOrder(this);
            t9 = RealTime.get_time();
            this.lastUpdateLocationRealTime = t9;
            L_21EE7BC:
            t10 = Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.get_IsSectorMapEnabled(this);
            if ((t10 & 1) == 0) goto L_21EE9D4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21EE7D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21EE7D8:
            if (MEM8(x24 + 0x7FB) != 0) goto L_21EE7F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_21EE7F4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21EE808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21EE808:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE9F4;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t11;
                goto L_21EE834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t11;
            L_21EE834:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_21EE85C;
            }
            t13 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t13 > this.NextSectorMapAutoRebuildTime) goto L_21EE8E8;
            L_21EE85C:
            if (this.SectorMapDrawer == 0) goto L_21EE9F4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.SectorMapDrawer + 0x30);
                goto L_21EE878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.SectorMapDrawer + 0x30);
            L_21EE878:
            if (MEM8(x24 + 0x7FB) != 0) goto L_21EE894;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_21EE894:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21EE8A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21EE8A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE9F4;
            }
            t14 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t14;
                goto L_21EE8D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t14;
            L_21EE8D4:
            t15 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t15 & 1) == 0) goto L_21EE904;
            L_21EE8E8:
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshSectorMap(this);
            t16 = UnityEngine.Time.get_realtimeSinceStartup();
            this.NextSectorMapAutoRebuildTime = (t16 + this.TimeBetweenSectorMapRebuild);
            L_21EE904:
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21EE9F4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.UpdateMapSize(this.SectorMap);
            if (this.SectorMapDrawer == 0) {
                x0 = this.SectorMapDrawer;
                goto L_21EE9F4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.Tick(this.SectorMapDrawer);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21EE934;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21EE934:
            if (MEM8(x24 + 0x7FB) != 0) goto L_21EE950;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_21EE950:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21EE964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21EE964:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE9F4;
            }
            t17 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t17;
                goto L_21EE990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t17;
            L_21EE990:
            t18 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t18 & 1) == 0) goto L_21EE9B4;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21EE9F4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnLocalUnit(this.SectorMap);
            L_21EE9B4:
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21EE9F4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.RepositionMapItems(this.SectorMap);
            if (this.SectorMapLabelDrawer == 0) {
                x0 = this.SectorMapLabelDrawer;
                goto L_21EE9F4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapLabelDrawer.Tick(this.SectorMapLabelDrawer);
            L_21EE9D4:
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCreditsLabel(this);
            return;
            L_21EE9F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EF21C Offset: 0x21EF21C
        private void RefreshCreditsLabel()
        {
            if ((*(0x3B0C5BA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EF25C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0C5BA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EF25C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21EF26C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21EF26C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21EF28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21EF28C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EF2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EF2A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EF3D4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_21EF3D4;
            }
            if (MEM32(t1 + 0x160) != this.oldCredits) goto L_21EF2D4;
            return;
            L_21EF2D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21EF2E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21EF2E4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21EF300;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21EF300:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EF314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EF314:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EF3D4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_21EF3D4;
            }
            this.oldCredits = MEM32(t2 + 0x160);
            if (MEM8(x21 + 0x7FB) != 0) {
                x19 = this.CreditsLabel;
                goto L_21EF354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x19 = this.CreditsLabel;
            L_21EF354:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EF368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EF368:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EF3D4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_21EF3D4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = MEM32(t3 + 0x160);
                goto L_21EF3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = MEM32(t3 + 0x160);
            L_21EF3A0:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t4;
                goto L_21EF3D4;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_21EF3D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EF1F8 Offset: 0x21EF1F8
        public void SetNextSectorMapAutoRebuildTime()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.NextSectorMapAutoRebuildTime = (t1 + this.TimeBetweenSectorMapRebuild);
            return;
        }

        // RVA: 0x21EEBA0 Offset: 0x21EEBA0
        private static void UpdateTimescale()
        {
            if ((*(0x3B0C5BB) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21EEBD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C5BB) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21EEBD8:
            t1 = UnityEngine.Time.get_timeScale();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                f8 = t1;
                goto L_21EEBF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f8 = t1;
            L_21EEBF4:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_21EEC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_21EEC14:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21EEC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21EEC28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21EED4C;
            if (f8 == MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x394)) goto L_21EED38;
            t2 = UnityEngine.Time.get_timeScale();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                f8 = t2;
                goto L_21EEC5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f8 = t2;
            L_21EEC5C:
            if (MEM8(x20 + 0xB16) != 0) goto L_21EEC78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_21EEC78:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21EEC8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21EEC8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21EED4C;
            if (MEM8(x20 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x394);
                goto L_21EECB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x20 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x394);
            x0 = MEM64(x19);
            L_21EECB8:
            if (MEM32(x0 + 0xE0) != 0) goto L_21EECC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21EECC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21EED4C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21EED4C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x60) == 0) goto L_21EED4C;
            t3 = RealTime.get_deltaTime();
            if (f1 <= (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x60) + 0x1C) * t3)) goto L_21EED1C;
            f9 = (f8 + (((f9 - f8) >= 0 ? ? : ?) * (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x60) + 0x1C) * t3)));
            L_21EED1C:
            UnityEngine.Time.set_timeScale(0); // tail call
            return;
            L_21EED38:
            return;
            L_21EED4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EF3D8 Offset: 0x21EF3D8
        protected override void refresh()
        {
            if ((*(0x3B0C5BC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EF410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C5BC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EF410:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.UnitConditionController;
                goto L_21EF430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.UnitConditionController;
            L_21EF430:
            if (*(0x3B067FB) != 0) goto L_21EF450;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21EF450:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21EF464;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21EF464:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EF4FC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t1;
                goto L_21EF4FC;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(x20, t1);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_21EF4FC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.UnitConditionController) + 0x178))(this.UnitConditionController, MEM64(MEM64(this.UnitConditionController) + 0x180), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCurrentOrder(this);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCurrentTime(this);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCurrentTimeMultiplier(this);
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCurrentLocation(this);
            t3 = Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.get_IsSectorMapEnabled(this);
            if ((t3 & 1) == 0) goto L_21EF4E8;
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshSectorMap(this);
            t4 = UnityEngine.Time.get_realtimeSinceStartup();
            this.NextSectorMapAutoRebuildTime = (t4 + this.TimeBetweenSectorMapRebuild);
            L_21EF4E8:
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.RefreshCreditsLabel(this); // tail call
            return;
            L_21EF4FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EE13C Offset: 0x21EE13C
        private void RefreshSectorMap()
        {
            if ((*(0x3B0C5BD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EE180;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5BD) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EE180:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21EE190;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21EE190:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21EE1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21EE1B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21EE1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21EE1C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE320;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_21EE1F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_21EE1F8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21EE310;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.SectorMapDrawer;
                goto L_21EE220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.SectorMapDrawer;
            L_21EE220:
            if (MEM8(x22 + 0x7FB) != 0) goto L_21EE23C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21EE23C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21EE250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21EE250:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE320;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t3;
                goto L_21EE320;
            }
            MEM64(x20 + 0x30) = t3;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), t3);
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = this.SectorMap;
                goto L_21EE298;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = this.SectorMap;
            L_21EE298:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21EE2AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21EE2AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EE320;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t4;
                goto L_21EE320;
            }
            MEM64(x20 + 0x30) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), t4);
            if (this.SectorMapDrawer == 0) {
                x0 = this.SectorMapDrawer;
                goto L_21EE320;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RebuildMap(this.SectorMapDrawer);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21EE320;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnLocalUnit(this.SectorMap);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21EE320;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.Refresh(this.SectorMap); // tail call
            return;
            L_21EE310:
            return;
            L_21EE320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EF1C8 Offset: 0x21EF1C8
        private void RefreshCurrentOrder()
        {
            t1 = Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.GetCurrentOrderText(this);
            if (this.CurrentOrderLabel == 0) {
                x0 = t1;
                goto L_21EF1F4;
            }
            goto MEM64(MEM64(this.CurrentOrderLabel) + 0x558); // indirect jump / switch
            L_21EF1F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EF500 Offset: 0x21EF500
        private string GetCurrentOrderText()
        {
            if ((*(0x3B0C5BE) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EF54C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0C5BE) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EF54C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21EF55C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21EF55C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21EF57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21EF57C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EF590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EF590:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EF6C8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21EF5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21EF5C4:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(x19);
            if ((t2 & 1) == 0) goto L_21EF6A4;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21EF5E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21EF5E4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21EF600;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21EF600:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EF614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EF614:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EF6C8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x21 + 0x7FB) != 0) {
                x19 = t3;
                goto L_21EF648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x19 = t3;
            L_21EF648:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EF65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EF65C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EF6C8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_21EF688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_21EF688:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.GetOrdersTextAndFleetStatus(x19, x20); // tail call
            L_21EF6A4:
            return MEM64(MEM64(typeof(string) + 0xB8));
            L_21EF6C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EEFEC Offset: 0x21EEFEC
        private void RefreshCurrentLocation()
        {
            if ((*(0x3B0C5BF) & 1) != 0) {
                x19 = this;
                goto L_21EF048;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockUIHeader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            *(0x3B0C5BF) = 1;
            L_21EF048:
            if (this.currentLocationStringBuilder == 0) {
                x0 = this.currentLocationStringBuilder;
                goto L_21EF1C4;
            }
            System.Text.StringBuilder.Clear(this.currentLocationStringBuilder);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EF070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EF070:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_21EF090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_21EF090:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21EF0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21EF0A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EF1C4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.DockUIHeader) + 0xE0) != 0) {
                x20 = this.currentLocationStringBuilder;
                x21 = t1;
                goto L_21EF0DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.DockUIHeader));
            x20 = this.currentLocationStringBuilder;
            x21 = t1;
            L_21EF0DC:
            Pixelfactor.IP.UI.DockUIHeader.GetLocationTextNonAlloc(x21, x20);
            if (this.currentLocationStringBuilder == 0) {
                x0 = this.currentLocationStringBuilder;
                goto L_21EF1C4;
            }
            System.Text.StringBuilder.Append(this.currentLocationStringBuilder, " " /* string literal */);
            if (MEM8(x23 + 0x7FB) != 0) goto L_21EF124;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21EF124:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21EF138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21EF138:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EF1C4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_21EF1C4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, MEM64(MEM64(t2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = this.currentLocationStringBuilder;
                goto L_21EF184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = this.currentLocationStringBuilder;
            L_21EF184:
            Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPositionNonAlloc(x20, 0);
            if (this.CurrentLocationLabel == 0) {
                x0 = this.CurrentLocationLabel;
                goto L_21EF1C4;
            }
            TMPro.TMP_Text.SetText(this.CurrentLocationLabel, this.currentLocationStringBuilder); // tail call
            return;
            L_21EF1C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EE9F8 Offset: 0x21EE9F8
        private void RefreshCurrentTime()
        {
            if ((*(0x3B0C5C0) & 1) != 0) {
                x19 = this;
                goto L_21EEA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C5C0) = 1;
            L_21EEA24:
            if (this.currentTimeStringBuilder == 0) {
                x0 = this.currentTimeStringBuilder;
                goto L_21EEABC;
            }
            System.Text.StringBuilder.Clear(this.currentTimeStringBuilder);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EEA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EEA4C:
            if (*(0x3B067FB) != 0) goto L_21EEA6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21EEA6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EEA80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EEA80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21EEABC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_21EEABC;
            }
            Pixelfactor.IP.Engine.DateAndTimeUtils.GetFormattedGameWorldDateAndDayNonAlloc(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718), this.currentTimeStringBuilder);
            if (this.CurrentTimeLabel == 0) {
                x0 = this.CurrentTimeLabel;
                goto L_21EEABC;
            }
            TMPro.TMP_Text.SetText(this.CurrentTimeLabel, this.currentTimeStringBuilder); // tail call
            return;
            L_21EEABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EEAC0 Offset: 0x21EEAC0
        private void RefreshCurrentTimeMultiplier()
        {
            if ((*(0x3B0C5C1) & 1) != 0) {
                x19 = this;
                goto L_21EEB08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Time Multiplier: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0:N2}x" /* string literal */);
            *(0x3B0C5C1) = 1;
            L_21EEB08:
            if (this.currentTimeMultiplierStringBuilder == 0) {
                x0 = this.currentTimeMultiplierStringBuilder;
                goto L_21EEB9C;
            }
            System.Text.StringBuilder.Clear(this.currentTimeMultiplierStringBuilder);
            if (this.currentTimeMultiplierStringBuilder == 0) {
                x0 = this.currentTimeMultiplierStringBuilder;
                goto L_21EEB9C;
            }
            System.Text.StringBuilder.Append(this.currentTimeMultiplierStringBuilder, "Time Multiplier: " /* string literal */);
            t1 = UnityEngine.Time.get_timeScale();
            local_c = t1;
            il2cpp_helper_0xB0EA88(typeof(float));
            if (this.currentTimeMultiplierStringBuilder == 0) goto L_21EEB9C;
            System.Text.StringBuilder.AppendFormat(this.currentTimeMultiplierStringBuilder, "{0:N2}x" /* string literal */, x0);
            if (this.CurrentTimeMultiplierLabel == 0) {
                x0 = this.CurrentTimeMultiplierLabel;
                goto L_21EEB9C;
            }
            TMPro.TMP_Text.SetText(this.CurrentTimeMultiplierLabel, this.currentTimeMultiplierStringBuilder);
            return;
            L_21EEB9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EF6CC Offset: 0x21EF6CC
        public override void OnNavigateBackFromEscapeKey()
        {
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.ExitHypersleepAndSetUI(); // tail call
            return;
        }

        // RVA: 0x21EF6D0 Offset: 0x21EF6D0
        private void BackButtonClick()
        {
            Pixelfactor.IP.UI.Screens.Hypersleep.HypersleepScreen.ExitHypersleepAndSetUI(); // tail call
            return;
        }

        // RVA: 0x21EF6D4 Offset: 0x21EF6D4
        protected override void onNotCurrentPanel()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onNotCurrentPanel(this);
            t1 = UnityEngine.Time.get_timeScale();
            if (t1 <= ?) goto L_21EF704;
            UnityEngine.Time.set_timeScale(0); // tail call
            return;
            L_21EF704:
            return;
        }

        // RVA: 0x21EED50 Offset: 0x21EED50
        public static void ExitHypersleepAndSetUI()
        {
            if ((*(0x3B0C5C2) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21EED9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5C2) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21EED9C:
            UnityEngine.Time.set_timeScale(0);
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21EEDB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21EEDB8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21EEDD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21EEDD8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21EEDEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21EEDEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EEFE8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_21EEE20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_21EEE20:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21EEEE0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21EEE44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21EEE44:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21EEE60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21EEE60:
            if (MEM32(MEM64(x19) + 0xE0) == 0) {
                x0 = MEM64(x19);
                goto L_21EEE78;
            }
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            goto L_21EEEA4;
            L_21EEE78:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x21 + 0x7FB) != 0) {
                x0 = MEM64(x19);
                x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
                goto L_21EEEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            L_21EEEA4:
            if (MEM32(x0 + 0xE0) != 0) goto L_21EEEB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21EEEB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EEFE8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_21EEFE8;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_21EEFE8;
            }
            Pixelfactor.IP.Engine.EngineASX.set_ActiveSector(x20, MEM64(t3 + 0x20));
            L_21EEEE0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21EEEF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21EEEF0:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21EEF0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21EEF0C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21EEF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21EEF20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EEFE8;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(MEM64(MEM64(x0 + 0xB8) + 0x10), 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21EEF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21EEF50:
            if (*(0x3B07B16) != 0) goto L_21EEF70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21EEF70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21EEF84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21EEF84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21EEFE8;
            }
            Pixelfactor.IP.Engine.GameController.SaveHypersleepTimeMultiplier(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (MEM8(x21 + 0x7FB) != 0) goto L_21EEFB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21EEFB4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21EEFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21EEFC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21EEFE8;
            }
            Pixelfactor.IP.Engine.EngineASX.OnCameraMoved(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_21EEFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21EF70C Offset: 0x21EF70C
        public void .ctor()
        {
            if ((*(0x3B0C5C3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Text.StringBuilder));
                goto L_21EF740;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0C5C3) = 1;
            x21 = &slot(typeof(System.Text.StringBuilder));
            L_21EF740:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21EF7E0;
            System.Text.StringBuilder.ctor(x0);
            this.currentTimeStringBuilder = x0;
            IL2CPP_WRITE_BARRIER((this + 0x108), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21EF7E0;
            System.Text.StringBuilder.ctor(x0);
            this.currentTimeMultiplierStringBuilder = x0;
            IL2CPP_WRITE_BARRIER((this + 0x110), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21EF7E0;
            System.Text.StringBuilder.ctor(x0);
            this.currentLocationStringBuilder = x0;
            IL2CPP_WRITE_BARRIER((this + 0x118), x0);
            this.oldCredits = -1;
            this.NextSectorMapAutoRebuildTime = *(0x2B455A8);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_21EF7E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
