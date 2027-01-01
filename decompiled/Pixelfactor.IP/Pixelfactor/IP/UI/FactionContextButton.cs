// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 123
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class FactionContextButton : MonoBehaviour
    {
        // ---- Fields ----
        public FactionContextButtonNoFactionMode HideWhenNoFactionMode; // 0x18
        public Button Button; // 0x20
        public Faction Faction; // 0x28
        public bool Interactable; // 0x30
        private TextMeshProUGUI label; // 0x38
        public bool ShortName; // 0x40

        // ---- Methods ----

        // RVA: 0x1E6CFC0 Offset: 0x1E6CFC0
        private void Awake()
        {
            if ((*(0x3B0A456) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E6D004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.FactionContextButton.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A456) = 1;
            L_1E6D004:
            if (this.Button == 0) goto L_1E6D084;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E6D084;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.FactionContextButton.ButtonClick()));
            if (MEM64(this.Button + 0xF8) == 0) goto L_1E6D084;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.Button + 0xF8), x0);
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E6D084;
            }
            t1 = UnityEngine.Component.GetComponentInChildren<object>(this.Button);
            this.label = t1;
            IL2CPP_WRITE_BARRIER((this + 0x38), t1); // tail call
            return;
            L_1E6D084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6D088 Offset: 0x1E6D088
        private void Start()
        {
        }

        // RVA: 0x1E6D3E0 Offset: 0x1E6D3E0
        private void Update()
        {
        }

        // RVA: 0x1E6D3E4 Offset: 0x1E6D3E4
        public void RefreshIsInteractable()
        {
            if ((*(0x3B0A457) & 1) != 0) {
                x19 = this;
                goto L_1E6D410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A457) = 1;
            L_1E6D410:
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E6D4B0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.Button);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6D4B0;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_1E6D484;
            if (this.Interactable == 0) {
                x20 = this.Button;
                goto L_1E6D490;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Button;
                x21 = this.Faction;
                goto L_1E6D458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Button;
            x21 = this.Faction;
            L_1E6D458:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1E6D490;
            if (this.Faction == 0) {
                x0 = this.Faction;
                goto L_1E6D4B0;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(this.Faction);
            if (x20 != 0) {
                x0 = t4;
                goto L_1E6D498;
            }
            x0 = t4;
            goto L_1E6D4B0;
            L_1E6D484:
            return;
            L_1E6D490:
            if (x20 == 0) {
                x0 = 0;
                goto L_1E6D4B0;
            }
            x0 = 0;
            L_1E6D498:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1)); // tail call
            return;
            L_1E6D4B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6D08C Offset: 0x1E6D08C
        public void Refresh()
        {
            if ((*(0x3B0A458) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E6D100;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Missing button" /* string literal */);
            *(0x3B0A458) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E6D100:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Button;
                goto L_1E6D114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Button;
            L_1E6D114:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E6D164;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Missing button" /* string literal */);
                goto L_1E6D148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Missing button" /* string literal */);
            L_1E6D148:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1E6D164:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Faction;
                goto L_1E6D178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Faction;
            L_1E6D178:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6D2C0;
            }
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E6D3DC;
            }
            t3 = UnityEngine.Component.get_gameObject(this.Button);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6D3DC;
            }
            UnityEngine.GameObject.SetActive(t3, 1);
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E6D3DC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.Button, 1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.label;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6D1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.label;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6D1DC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E6D3C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x20 = this.label;
                x21 = this.Faction;
                x23 = this.ShortName;
                goto L_1E6D214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x20 = this.label;
            x21 = this.Faction;
            x23 = this.ShortName;
            L_1E6D214:
            t5 = Pixelfactor.IP.Engine.FactionExtensions.GetDescriptiveFactionNameIncludingPilotName(x21, (x23 != 0 ? 1 : 0));
            if (x20 == 0) {
                x0 = t5;
                goto L_1E6D3DC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t5, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.label;
                goto L_1E6D258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.label;
            L_1E6D258:
            if (*(0x3B067FB) != 0) goto L_1E6D278;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6D278:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E6D28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E6D28C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E6D3DC;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), this.Faction);
            if (x20 == 0) {
                x0 = t7;
                goto L_1E6D3DC;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            goto L_1E6D3C8;
            L_1E6D2C0:
            if (this.HideWhenNoFactionMode == 1) goto L_1E6D2F4;
            if (this.HideWhenNoFactionMode != 0) goto L_1E6D3C8;
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E6D3DC;
            }
            t9 = UnityEngine.Component.get_gameObject(this.Button);
            if (t9 == 0) {
                x0 = t9;
                goto L_1E6D3DC;
            }
            UnityEngine.GameObject.SetActive(t9, 0);
            goto L_1E6D3C8;
            L_1E6D2F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.label;
                goto L_1E6D308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.label;
            L_1E6D308:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_1E6D3C8;
            if (this.label == 0) {
                x0 = this.label;
                goto L_1E6D3DC;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(this.label) + 0x558))(this.label, "[None]" /* string literal */, MEM64(MEM64(this.label) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.label;
                goto L_1E6D354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.label;
            L_1E6D354:
            if (*(0x3B067FB) != 0) goto L_1E6D374;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6D374:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E6D388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E6D388:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E6D3DC;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_AttitudeNeutralColor(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t12;
                goto L_1E6D3DC;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_1E6D3DC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.Button, 0);
            L_1E6D3C8:
            Pixelfactor.IP.UI.FactionContextButton.RefreshIsInteractable(this); // tail call
            return;
            L_1E6D3DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6D4B4 Offset: 0x1E6D4B4
        public void SetFaction(Faction faction)
        {
            this.Faction = faction;
            IL2CPP_WRITE_BARRIER((this + 0x28), faction);
            Pixelfactor.IP.UI.FactionContextButton.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E6D4D0 Offset: 0x1E6D4D0
        private void ButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E6D4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6D4FC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6D52C;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFactionsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Faction); // tail call
            return;
            L_1E6D52C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6D530 Offset: 0x1E6D530
        public void .ctor()
        {
            this.Interactable = 1;
            this.ShortName = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
