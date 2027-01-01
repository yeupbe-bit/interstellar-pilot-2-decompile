// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 214
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ScenarioSelectButtonUI : ScrollListItem<ScenarioInfo>
    {
        // ---- Fields ----
        public TextMeshProUGUI ComingSoonText; // 0x38
        public Image[] CompletionImages; // 0x40
        public bool IsScenarioPlayable; // 0x48
        public Text Label; // 0x50
        public bool LoadEngine; // 0x58
        public GameObject LockedObject; // 0x60
        public Text TutorialLabel; // 0x68

        // ---- Methods ----

        // RVA: 0x1F9BD2C Offset: 0x1F9BD2C
        public override void Refresh()
        {
            if ((*(0x3B0B0AE) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>.Refresh()));
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F9BD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>.Refresh()));
            *(0x3B0B0AE) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>.Refresh()));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F9BD8C:
            local_c = 0;
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1F9BDB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_1F9BDB0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F9C070;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ComingSoonText;
                goto L_1F9BDD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ComingSoonText;
            L_1F9BDD8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F9BE08;
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1F9C06C;
            }
            if (this.ComingSoonText == 0) {
                x0 = this.ComingSoonText;
                goto L_1F9C06C;
            }
            UnityEngine.Behaviour.set_enabled(this.ComingSoonText, MEM8(MEM64(this + 0x18) + 0x18));
            L_1F9BE08:
            if (this.TutorialLabel == 0) {
                x0 = this.TutorialLabel;
                goto L_1F9C06C;
            }
            t3 = UnityEngine.Component.get_gameObject(this.TutorialLabel);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_1F9C06C;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1F9C06C;
            }
            UnityEngine.GameObject.SetActive(t3, MEM8(MEM64(this + 0x18) + 0x40));
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F9C06C;
            }
            t4 = Pixelfactor.IP.Engine.ScenarioInfo.GetIsUnlocked(MEM64(this + 0x18));
            if (this.LockedObject == 0) {
                x0 = t4;
                goto L_1F9C06C;
            }
            t5 = UnityEngine.GameObject.get_gameObject(this.LockedObject);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F9C06C;
            }
            UnityEngine.GameObject.SetActive(t5, ((-t4) & 1));
            if (((-t4) & 1) != 0) {
                x0 = MEM64(this + 0x28);
                x20 = t4;
                x21 = (-t4);
                goto L_1F9BE90;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_1F9C06C;
            }
            if (MEM64(this + 0x28) != 0) {
                x0 = MEM64(this + 0x28);
                x1 = (MEM8(MEM64(this + 0x18) + 0x18) == 0 ? 1 : 0);
                x20 = t4;
                x21 = (-t4);
                goto L_1F9BE98;
            }
            x0 = MEM64(this + 0x28);
            x1 = (MEM8(MEM64(this + 0x18) + 0x18) == 0 ? 1 : 0);
            goto L_1F9C06C;
            L_1F9BE90:
            if (x0 == 0) {
                x1 = 0;
                goto L_1F9C06C;
            }
            x1 = 0;
            L_1F9BE98:
            UnityEngine.UI.Selectable.set_interactable(x0, x1);
            if (MEM64(this + 0x18) == 0) goto L_1F9C06C;
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_1F9C06C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.Label) + 0x5E8))(this.Label, MEM64(MEM64(this + 0x18) + 0x88), MEM64(MEM64(this.Label) + 0x5F0), x3, x4, x5, x6, x7);
            local_c = -1;
            if ((x20 & 1) == 0) {
                x0 = t6;
                goto L_1F9C01C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F9C06C;
            }
            t7 = Pixelfactor.IP.Engine.ScenarioInfo.IsCompleted(MEM64(this + 0x18), (sp + 12));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F9C01C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t7;
                goto L_1F9C06C;
            }
            if (MEM8(MEM64(this + 0x18) + 0x78) == 0) {
                x0 = t7;
                goto L_1F9C01C;
            }
            if (MEM8(MEM64(this + 0x18) + 0x79) != 0) {
                x0 = t7;
                goto L_1F9BF04;
            }
            local_c = 0;
            x0 = t7;
            L_1F9BF04:
            if (this.CompletionImages == 0) goto L_1F9C06C;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = 4;
            x23 = 1;
            x24 = 0x3b07000;
            x8 = this.CompletionImages;
            L_1F9BF20:
            if ((x22 - 4) >= MEM32(x8 + 0x18)) goto L_1F9C070;
            if ((x22 - 4) >= MEM32(x8 + 0x18)) goto L_1F9C088;
            if (MEM64(x8[x22]) == 0) {
                x0 = MEM64(x8[x22]);
                goto L_1F9C06C;
            }
            t8 = UnityEngine.Component.get_gameObject(MEM64(x8[x22]));
            if (t8 == 0) {
                x0 = t8;
                goto L_1F9C06C;
            }
            if ((x22 - 4) <= x25) {
                x0 = t8;
                x21 = (x22 - 4);
                goto L_1F9BF68;
            }
            UnityEngine.GameObject.SetActive(t8, 0);
            x21 = (x22 - 4);
            goto L_1F9C00C;
            L_1F9BF68:
            UnityEngine.GameObject.SetActive(x0, 1);
            if (this.CompletionImages == 0) goto L_1F9C06C;
            if (x21 >= MEM32(this.CompletionImages + 0x18)) goto L_1F9C088;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = MEM64(this.CompletionImages[x22]);
                goto L_1F9BF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = MEM64(this.CompletionImages[x22]);
            L_1F9BF9C:
            if (MEM8(x24 + 0xB16) != 0) goto L_1F9BFB0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = x23;
            L_1F9BFB0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9BFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9BFC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9C06C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x230) == 0) goto L_1F9C06C;
            if (0 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x230) + 0x18)) goto L_1F9C088;
            if (x21 == 0) goto L_1F9C06C;
            t9 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2A8))(x21, MEM64(MEM64(x21) + 0x2B0), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            L_1F9C00C:
            if (this.CompletionImages != 0) {
                x22 = (x22 + 1);
                x8 = this.CompletionImages;
                goto L_1F9BF20;
            }
            goto L_1F9C06C;
            L_1F9C01C:
            if (this.CompletionImages == 0) goto L_1F9C06C;
            x20 = 0;
            x8 = this.CompletionImages;
            L_1F9C028:
            if (x20 >= MEM32(x8 + 0x18)) goto L_1F9C070;
            if (x20 >= MEM32(x8 + 0x18)) goto L_1F9C088;
            if (MEM64((x8 + x20) + 0x20) == 0) {
                x0 = MEM64((x8 + x20) + 0x20);
                goto L_1F9C06C;
            }
            t10 = UnityEngine.Component.get_gameObject(MEM64((x8 + x20) + 0x20));
            if (t10 == 0) {
                x0 = t10;
                goto L_1F9C06C;
            }
            UnityEngine.GameObject.SetActive(t10, 0);
            if (this.CompletionImages != 0) {
                x20 = (x20 + 1);
                x8 = this.CompletionImages;
                goto L_1F9C028;
            }
            L_1F9C06C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F9C070:
            return;
            L_1F9C088:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F9C08C Offset: 0x1F9C08C
        private void OnEnable()
        {
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
        }

        // RVA: 0x1F9C098 Offset: 0x1F9C098
        public void .ctor()
        {
            if ((*(0x3B0B0AF) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>..ctor()));
                goto L_1F9C0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>..ctor()));
            *(0x3B0B0AF) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>..ctor()));
            L_1F9C0CC:
            this.IsScenarioPlayable = 1;
            this.LoadEngine = 1;
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
