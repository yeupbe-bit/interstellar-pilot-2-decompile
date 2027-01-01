// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 442
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class GodModeDiplomacyOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Button ApplyButton; // 0x18
        private List<Faction> factionList1; // 0x20
        private List<Faction> factionList2; // 0x28
        public Toggle AtWarToggle; // 0x30
        public Toggle LockAtWarToggle; // 0x38
        public Slider OpinionSlider; // 0x40
        public TextMeshProUGUI OpinionValueText; // 0x48
        public Button PickFaction1Button; // 0x50
        public Button PickFaction2Button; // 0x58
        public TextMeshProUGUI Faction1Label; // 0x60
        public TextMeshProUGUI Faction2Label; // 0x68

        // ---- Methods ----

        // RVA: 0x2197690 Offset: 0x2197690
        private void Awake()
        {
            if ((*(0x3B0C235) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2197770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C235) = 1;
            L_2197770:
            if (this.OpinionSlider == 0) goto L_2197CA8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_2197CA8;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_0()));
            if (MEM64(this.OpinionSlider + 0x120) == 0) goto L_2197CA8;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.OpinionSlider + 0x120), x0);
            if (this.AtWarToggle == 0) goto L_2197CA8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_2197CA8;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_1()));
            if (MEM64(this.AtWarToggle + 0x110) == 0) goto L_2197CA8;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AtWarToggle + 0x110), x0);
            if (this.ApplyButton == 0) goto L_2197CA8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2197CA8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_2()));
            if (MEM64(this.ApplyButton + 0xF8) == 0) goto L_2197CA8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ApplyButton + 0xF8), x0);
            if (this.PickFaction1Button == 0) goto L_2197CA8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2197CA8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_3()));
            if (MEM64(this.PickFaction1Button + 0xF8) == 0) goto L_2197CA8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PickFaction1Button + 0xF8), x0);
            if (this.PickFaction2Button == 0) goto L_2197CA8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2197CA8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<Awake>b__11_4()));
            if (MEM64(this.PickFaction2Button + 0xF8) == 0) goto L_2197CA8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PickFaction2Button + 0xF8), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2197918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2197918:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_2197938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_2197938:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219794C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219794C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2197CA8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_2197980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x27 = &slot(typeof(UnityEngine.Object));
            L_2197980:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x23 = &slot(methodof(System.Collections.Generic.List<Faction>..ctor()));
                x24 = &slot(typeof(System.Collections.Generic.List<Faction>));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction[]));
                goto L_2197A78;
            }
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.Factions.Faction[]));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                x23 = &slot(methodof(System.Collections.Generic.List<Faction>..ctor()));
                x24 = &slot(typeof(System.Collections.Generic.List<Faction>));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction[]));
                goto L_21979D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List<Faction>..ctor()));
            x24 = &slot(typeof(System.Collections.Generic.List<Faction>));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction[]));
            L_21979D0:
            if (MEM8(x25 + 0x7FB) != 0) goto L_21979EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_21979EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2197A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2197A00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2197CA8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t3;
                goto L_2197CA8;
            }
            if (t3 == 0) {
                x0 = t3;
                x21 = t3;
                goto L_2197A34;
            }
            il2cpp_helper_0xB0EA84(t3);
            if (x0 == 0) goto L_2197CB0;
            x21 = t3;
            L_2197A34:
            if (MEM32(x20 + 0x18) == 0) goto L_2197CAC;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197CA8;
            System.Collections.Generic.List<object>.ctor(x0, x20);
            this.factionList1 = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            L_2197A78:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2197A88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2197A88:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2197AA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2197AA4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2197AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2197AB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2197CA8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = t4;
                goto L_2197AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = t4;
            L_2197AE4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_2197C8C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2197B08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2197B08:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2197B24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2197B24:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2197B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2197B38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2197CA8;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x25 + 0x7FB) != 0) {
                x20 = t6;
                goto L_2197B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            x20 = t6;
            L_2197B6C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2197B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2197B80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2197CA8;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t7;
                goto L_2197BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t7;
            L_2197BAC:
            t8 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t8 & 1) == 0) goto L_2197C8C;
            il2cpp_helper_0xB0E9F0(MEM64(x26));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                goto L_2197BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            L_2197BE4:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2197C00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2197C00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2197C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2197C14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2197CA8;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t9;
                goto L_2197CA8;
            }
            if (t9 == 0) {
                x0 = t9;
                x21 = t9;
                goto L_2197C48;
            }
            il2cpp_helper_0xB0EA84(t9);
            if (x0 == 0) goto L_2197CB0;
            x21 = t9;
            L_2197C48:
            if (MEM32(x20 + 0x18) == 0) goto L_2197CAC;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197CA8;
            System.Collections.Generic.List<object>.ctor(x0, x20);
            this.factionList2 = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            L_2197C8C:
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.OnFactionsPicked(this); // tail call
            return;
            L_2197CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2197CAC:
            il2cpp_helper_0xB0EBC8(x0);
            L_2197CB0:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2197E7C Offset: 0x2197E7C
        private void RefreshLockAtWarToggle()
        {
            if (this.LockAtWarToggle == 0) {
                x0 = this.LockAtWarToggle;
                goto L_2197EB0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.LockAtWarToggle);
            if (this.AtWarToggle == 0) {
                x0 = t1;
                goto L_2197EB0;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2197EB0;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(this.AtWarToggle + 0x118)); // tail call
            return;
            L_2197EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2197EB4 Offset: 0x2197EB4
        private void OnEnable()
        {
        }

        // RVA: 0x2197FFC Offset: 0x2197FFC
        private void RefreshOpinionValueColor()
        {
            t1 = Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.GetOpinionValueTextColor(this);
            if (this.OpinionValueText == 0) {
                x0 = t1;
                goto L_2198024;
            }
            goto MEM64(MEM64(this.OpinionValueText) + 0x2A8); // indirect jump / switch
            L_2198024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2198028 Offset: 0x2198028
        private Color GetOpinionValueTextColor()
        {
            if ((*(0x3B0C236) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2198058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C236) = 1;
            L_2198058:
            if (this.AtWarToggle == 0) goto L_219811C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = MEM8(this.AtWarToggle + 0x118);
                goto L_219807C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM8(this.AtWarToggle + 0x118);
            L_219807C:
            if (*(0x3B067FB) != 0) goto L_219809C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219809C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21980B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21980B0:
            if (x21 == 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21980D4;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219811C;
            goto L_219810C;
            L_21980D4:
            if (this.OpinionSlider == 0) {
                x0 = this.OpinionSlider;
                goto L_219811C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.OpinionSlider) + 0x418))(this.OpinionSlider, MEM64(MEM64(this.OpinionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t1;
                goto L_219811C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x20, 0);
            x0 = t2;
            L_219810C:
            return x0;
            L_219811C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2198120 Offset: 0x2198120
        private float NormalizeOpinion(float attitude)
        {
            return this;
        }

        // RVA: 0x2198134 Offset: 0x2198134
        private void ApplyDiplomacy()
        {
            if ((*(0x3B0C237) & 1) != 0) {
                x19 = this;
                goto L_21981D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Factions were updated" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Both factions are required" /* string literal */);
            *(0x3B0C237) = 1;
            L_21981D0:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.factionList1 == 0) goto L_2198358;
            if (MEM32(this.factionList1 + 0x18) == 0) goto L_2198358;
            if (this.factionList2 == 0) goto L_2198358;
            if (MEM32(this.factionList2 + 0x18) == 0) goto L_2198358;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.factionList1);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x22 = &slot("Factions were updated" /* string literal */);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_2198244:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21983A4;
            }
            if (this.factionList2 == 0) {
                x0 = this.factionList2;
                goto L_2198438;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.factionList2);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x20 = 0x3b0c000;
            L_219827C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2198300;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_21982A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_21982A0:
            t5 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_219827C;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_2198318;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x20, x21);
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.ApplyToAttitude(this, x20, t6);
            if (x21 == 0) goto L_2198320;
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x21, x20);
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.ApplyToAttitude(this, x21, t7);
            goto L_219827C;
            L_2198300:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_2198244;
            }
            x21 = 0;
            goto L_219843C;
            L_2198318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2198438;
            L_2198320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2198438;
            L_2198358:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Both factions are required" /* string literal */);
                goto L_2198378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Both factions are required" /* string literal */);
            L_2198378:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_2198388:
            return;
            L_21983A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_21983B0:
            if (*(0x3B067FC) != 0) goto L_21983D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21983D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2198444;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), MEM64(x22), 1, 0, 3, 0, 0x202);
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.Refresh(this);
            goto L_2198388;
            L_2198438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219843C:
            il2cpp_helper_0xAF5570(x21);
            L_2198444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2198464;
            L_2198464:
            local_68 = x0;
            if (x1 != 1) goto L_219849C;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_21983B0;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_219849C:
            x20 = 0;
            goto L_21984A8;
            L_21984A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_21984C0;
            _Unwind_Resume(x0);
            L_21984C0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21984CC Offset: 0x21984CC
        private void ApplyToAttitude(Faction faction, FactionAttitude factionAttitude)
        {
            if ((*(0x3B0C238) & 1) != 0) {
                x1 = faction;
                x19 = factionAttitude;
                x2 = factionAttitude;
                x20 = this;
                x21 = faction;
                goto L_2198504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C238) = 1;
            L_2198504:
            if (this.OpinionSlider == 0) {
                x0 = this.OpinionSlider;
                goto L_2198600;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.OpinionSlider) + 0x418))(this.OpinionSlider, MEM64(MEM64(this.OpinionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (factionAttitude == 0) {
                x0 = t1;
                goto L_2198600;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(factionAttitude, 0, 0);
            if (this.AtWarToggle == 0) goto L_2198600;
            if (MEM8(this.AtWarToggle + 0x118) == 0) {
                x8 = MEM32(factionAttitude + 0x18);
                goto L_219855C;
            }
            if (MEM32(factionAttitude + 0x18) > 1) goto L_2198564;
            MEM32(factionAttitude + 0x18) = -1;
            if (faction != 0) goto L_2198568;
            goto L_2198600;
            L_219855C:
            if (x8 == 1) goto L_21985E8;
            L_2198564:
            if (faction == 0) goto L_2198600;
            L_2198568:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(faction + 0x110);
                goto L_2198584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(faction + 0x110);
            L_2198584:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21985A4;
            }
            if (MEM64(faction + 0x110) == 0) {
                x0 = t2;
                goto L_2198600;
            }
            MEM8(MEM64(faction + 0x110) + 0x4C) = 0;
            x0 = t2;
            L_21985A4:
            MEM8(factionAttitude + 0x20) = 0;
            if (this.LockAtWarToggle == 0) goto L_2198600;
            if (MEM8(this.LockAtWarToggle + 0x118) == 0) goto L_21985D4;
            if (this.AtWarToggle == 0) goto L_2198600;
            if (MEM8(this.AtWarToggle + 0x118) == 0) goto L_21985D4;
            MEM8(factionAttitude + 0x21) = 1;
            goto L_21985D8;
            L_21985D4:
            MEM8(factionAttitude + 0x21) = 0;
            L_21985D8:
            return;
            L_21985E8:
            if (faction == 0) goto L_2198600;
            Pixelfactor.IP.Engine.Factions.Faction.MakePeace(faction, MEM64(factionAttitude + 0x28));
            goto L_2198568;
            L_2198600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2198604 Offset: 0x2198604
        private void ShowFactionPicker(bool firstFaction)
        {
            if ((*(0x3B0C239) & 1) != 0) {
                x1 = firstFaction;
                x20 = this;
                x21 = firstFaction;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_0));
                goto L_2198658;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<FactionPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_0.<ShowFactionPicker>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_0));
            *(0x3B0C239) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_0));
            L_2198658:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2198710;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            MEM8((x0 + 0x18) - 0x8) = (firstFaction & 1);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (*(0x3B067FC) != 0) {
                x19 = x0;
                goto L_21986A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = x0;
            L_21986A8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2198710;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<FactionPickerScreen>));
            if (x0 == 0) goto L_2198710;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<>c__DisplayClass19_0.<ShowFactionPicker>b__0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFactionPickerScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_2198710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2197CBC Offset: 0x2197CBC
        private void OnFactionsPicked()
        {
            if ((*(0x3B0C23A) & 1) != 0) {
                x19 = this;
                goto L_2197D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C23A) = 1;
            L_2197D04:
            if (this.factionList1 == 0) goto L_2197E28;
            if (this.factionList2 == 0) goto L_2197E28;
            if (MEM32(this.factionList1 + 0x18) != 1) goto L_2197E28;
            if (MEM32(this.factionList2 + 0x18) != 1) goto L_2197E28;
            t1 = System.Linq.Enumerable.First<object>(this.factionList1);
            t2 = System.Linq.Enumerable.First<object>(this.factionList2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.First<Faction>()));
                goto L_2197D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = t2;
            x22 = &slot(methodof(System.Linq.Enumerable.First<Faction>()));
            L_2197D70:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_2197E28;
            t4 = System.Linq.Enumerable.First<object>(this.factionList1);
            t5 = System.Linq.Enumerable.First<object>(this.factionList2);
            if (t4 == 0) {
                x0 = t5;
                goto L_2197E78;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(t4, t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_2197E78;
            }
            if (this.OpinionSlider == 0) {
                x0 = this.OpinionSlider;
                goto L_2197E78;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.OpinionSlider) + 0x438))(this.OpinionSlider, MEM64(MEM64(this.OpinionSlider) + 0x440), x2, x3, x4, x5, x6, x7);
            t8 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(t4, t5);
            if (this.AtWarToggle == 0) {
                x0 = t8;
                goto L_2197E78;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(this.AtWarToggle, (t8 & 1));
            if (this.LockAtWarToggle == 0) {
                x0 = this.LockAtWarToggle;
                goto L_2197E78;
            }
            goto L_2197E64;
            L_2197E28:
            if (this.OpinionSlider == 0) {
                x0 = this.OpinionSlider;
                goto L_2197E78;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.OpinionSlider) + 0x438))(this.OpinionSlider, MEM64(MEM64(this.OpinionSlider) + 0x440), x2, x3, x4, x5, x6, x7);
            if (this.AtWarToggle == 0) {
                x0 = this.AtWarToggle;
                goto L_2197E78;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(this.AtWarToggle, 0);
            if (this.LockAtWarToggle == 0) {
                x0 = this.LockAtWarToggle;
                goto L_2197E78;
            }
            L_2197E64:
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(this.LockAtWarToggle, 0); // tail call
            return;
            L_2197E78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2197EB8 Offset: 0x2197EB8
        private void Refresh()
        {
            if ((*(0x3B0C23B) & 1) != 0) {
                x19 = this;
                goto L_2197F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C23B) = 1;
            L_2197F00:
            if (this.factionList1 == 0) {
                x0 = this.factionList1;
                x20 = this.ApplyButton;
                goto L_2197F9C;
            }
            if (this.factionList2 == 0) {
                x0 = this.factionList1;
                x20 = this.ApplyButton;
                goto L_2197F9C;
            }
            if (MEM32(this.factionList1 + 0x18) < 1) {
                x0 = this.factionList1;
                x20 = this.ApplyButton;
                goto L_2197F9C;
            }
            if (MEM32(this.factionList2 + 0x18) < 1) {
                x0 = this.factionList1;
                x20 = this.ApplyButton;
                goto L_2197F9C;
            }
            if (MEM32(this.factionList1 + 0x18) > 1) {
                x0 = this.factionList1;
                x20 = this.ApplyButton;
                x8 = 1;
                goto L_2197FA0;
            }
            if (MEM32(this.factionList2 + 0x18) != 1) {
                x0 = this.factionList1;
                x20 = this.ApplyButton;
                x8 = 1;
                goto L_2197FA0;
            }
            t1 = System.Linq.Enumerable.First<object>(this.factionList1);
            t2 = System.Linq.Enumerable.First<object>(this.factionList2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ApplyButton;
                x21 = t1;
                x22 = t2;
                goto L_2197F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ApplyButton;
            x21 = t1;
            x22 = t2;
            L_2197F80:
            t3 = UnityEngine.Object.op_Inequality(x21, x22);
            if (x20 != 0) {
                x8 = t3;
                goto L_2197FA4;
            }
            x0 = t3;
            goto L_2197FF8;
            L_2197F9C:
            x8 = 0;
            L_2197FA0:
            if (x20 == 0) goto L_2197FF8;
            L_2197FA4:
            UnityEngine.UI.Selectable.set_interactable(x20, (x8 & 1));
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.RefreshFactionNameLabel(this, this.Faction1Label, this.factionList1);
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.RefreshFactionNameLabel(this, this.Faction2Label, this.factionList2);
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.RefreshOpinionValueText(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.RefreshOpinionValueColor(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.RefreshLockAtWarToggle(this); // tail call
            return;
            L_2197FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21988F4 Offset: 0x21988F4
        private void RefreshOpinionValueText()
        {
            if ((*(0x3B0C23C) & 1) != 0) {
                x19 = this;
                goto L_2198930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0:N2}" /* string literal */);
            *(0x3B0C23C) = 1;
            L_2198930:
            if (this.OpinionSlider == 0) {
                x0 = this.OpinionSlider;
                goto L_21989AC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.OpinionSlider) + 0x418))(this.OpinionSlider, MEM64(MEM64(this.OpinionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            local_c = f0;
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("{0:N2}" /* string literal */, x0);
            if (this.OpinionValueText == 0) {
                x0 = t2;
                goto L_21989AC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.OpinionValueText) + 0x558))(this.OpinionValueText, t2, MEM64(MEM64(this.OpinionValueText) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_21989AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219871C Offset: 0x219871C
        private void RefreshFactionNameLabel(TextMeshProUGUI label, List<Faction> factions)
        {
            if ((*(0x3B0C23D) & 1) != 0) {
                x0 = this;
                x1 = label;
                x19 = label;
                x2 = factions;
                x20 = factions;
                x21 = this;
                goto L_2198778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Single<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT("Pick..." /* string literal */);
            *(0x3B0C23D) = 1;
            L_2198778:
            if (factions == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2198834;
            }
            if (MEM32(factions + 0x18) < 1) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2198834;
            }
            if (MEM32(factions + 0x18) != 1) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219884C;
            }
            t1 = System.Linq.Enumerable.Single<object>(factions);
            if (t1 == 0) {
                x0 = t1;
                goto L_21988F0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(t1);
            if (label == 0) {
                x0 = t2;
                goto L_21988F0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(label) + 0x558))(label, t2, MEM64(MEM64(label) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21987E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21987E4:
            if (*(0x3B067FB) != 0) goto L_2198804;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2198804:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2198818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2198818:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21988F0;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), x20);
            goto L_21988D0;
            L_2198834:
            if (label == 0) goto L_21988F0;
            x1 = "Pick..." /* string literal */;
            x8 = MEM64(label);
            goto L_2198868;
            L_219884C:
            t4 = Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.GetFactionList(x21, x20, 4);
            if (label == 0) {
                x0 = t4;
                goto L_21988F0;
            }
            x1 = t4;
            x8 = MEM64(label);
            L_2198868:
            t5 = INDIRECT_CALL(MEM64(x8 + 0x558))(label, x1, MEM64(x8 + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2198888;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2198888:
            if (*(0x3B067FB) != 0) goto L_21988A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21988A8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21988BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21988BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21988F0;
            }
            Pixelfactor.IP.Engine.EngineASX.get_AttitudeNeutralColor(MEM64(MEM64(x0 + 0xB8) + 0x10));
            L_21988D0:
            goto MEM64(MEM64(label) + 0x2A8); // indirect jump / switch
            L_21988F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21989B0 Offset: 0x21989B0
        private string GetFactionList(List<Faction> factions, int maxDisplay)
        {
            if ((*(0x3B0C23E) & 1) != 0) {
                x19 = factions;
                x2 = maxDisplay;
                x20 = this;
                x21 = maxDisplay;
                x23 = &slot(methodof(System.Linq.Enumerable.Count<Faction>()));
                goto L_2198A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Faction, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Take<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<GetFactionList>b__24_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" + {0} others" /* string literal */);
            *(0x3B0C23E) = 1;
            x23 = &slot(methodof(System.Linq.Enumerable.Count<Faction>()));
            L_2198A70:
            t1 = System.Linq.Enumerable.Count<object>(factions);
            if (t1 == 0) goto L_2198B94;
            t2 = System.Linq.Enumerable.Take<object>(factions, maxDisplay);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, string>));
            if (x0 == 0) goto L_2198BBC;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.<GetFactionList>b__24_0()));
            t3 = System.Linq.Enumerable.Select<object, object>(t2, x0);
            t4 = System.Linq.Enumerable.ToArray<object>(t3);
            t5 = System.String.Join(", " /* string literal */, t4);
            t6 = System.Linq.Enumerable.Count<object>(t2);
            if (factions == 0) {
                x0 = t6;
                goto L_2198BBC;
            }
            if (t6 >= MEM32(factions + 0x18)) {
                x20 = t5;
                goto L_2198BA0;
            }
            t7 = System.Linq.Enumerable.Count<object>(t2);
            local_c = (MEM32(factions + 0x18) - t7);
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format(" + {0} others" /* string literal */, x0);
            t9 = System.String.Concat(t5, t8);
            x20 = t9;
            goto L_2198BA0;
            L_2198B94:
            x20 = "None" /* string literal */;
            L_2198BA0:
            return x20;
            L_2198BBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2198BC0 Offset: 0x2198BC0
        private string GetColoredFactionListItemName(Faction otherFaction)
        {
            if ((*(0x3B0C23F) & 1) != 0) {
                x0 = this;
                x1 = otherFaction;
                x19 = otherFaction;
                goto L_2198BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C23F) = 1;
            L_2198BF0:
            if (otherFaction == 0) goto L_2198CD8;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(otherFaction);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2198C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2198C20:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2198C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2198C40:
            if (MEM32(MEM64(x21) + 0xE0) == 0) {
                x0 = MEM64(x21);
                goto L_2198C58;
            }
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            goto L_2198C84;
            L_2198C58:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x23 + 0x7FB) != 0) {
                x0 = MEM64(x21);
                x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
                goto L_2198C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            L_2198C84:
            if (MEM32(x0 + 0xE0) != 0) goto L_2198C94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_2198C94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2198CD8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t2;
                goto L_2198CD8;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x22, otherFaction, t2);
            return Pixelfactor.IP.UnityRichTextHelper.Color(x20, 0); // tail call
            L_2198CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2198CDC Offset: 0x2198CDC
        public void .ctor()
        {
            if ((*(0x3B0C240) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_2198D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0C240) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_2198D20:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2198D90;
            System.Collections.Generic.List<object>.ctor(x0);
            this.factionList1 = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2198D90;
            System.Collections.Generic.List<object>.ctor(x0);
            this.factionList2 = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2198D90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2198D94 Offset: 0x2198D94
        private void <Awake>b__11_0(float value)
        {
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.RefreshOpinionValueText(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.RefreshOpinionValueColor(this); // tail call
            return;
        }

        // RVA: 0x2198DAC Offset: 0x2198DAC
        private void <Awake>b__11_1(bool value)
        {
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.RefreshOpinionValueColor(this);
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.RefreshLockAtWarToggle(this); // tail call
            return;
        }

        // RVA: 0x2198DC4 Offset: 0x2198DC4
        private void <Awake>b__11_2()
        {
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.ApplyDiplomacy(this); // tail call
            return;
        }

        // RVA: 0x2198DC8 Offset: 0x2198DC8
        private void <Awake>b__11_3()
        {
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.ShowFactionPicker(this, 1); // tail call
            return;
        }

        // RVA: 0x2198DD0 Offset: 0x2198DD0
        private void <Awake>b__11_4()
        {
            Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.ShowFactionPicker(this, 0); // tail call
            return;
        }

        // RVA: 0x2198DD8 Offset: 0x2198DD8
        private string <GetFactionList>b__24_0(Faction faction)
        {
            return Pixelfactor.IP.UI.Screens.Test.GodModeDiplomacyOptions.GetColoredFactionListItemName(this, faction); // tail call
        }
    }
}
