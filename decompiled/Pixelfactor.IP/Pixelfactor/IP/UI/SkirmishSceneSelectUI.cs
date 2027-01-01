// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 268
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SkirmishSceneSelectUI : ScreenBase
    {
        // ---- Fields ----
        private Sector currentSector; // 0xA8
        public ScrollRect DescriptionScrollRect; // 0xB0
        public Button NextSceneButton; // 0xB8
        public Button PlayButton; // 0xC0
        public Button PreviousSceneButton; // 0xC8
        public Text SceneDescriptionLabel; // 0xD0
        public Text SceneNameLabel; // 0xD8
        public RawImage ScenePreviewImage; // 0xE0
        private SkirmishSetupScreen skirmishUI; // 0xE8

        // ---- Methods ----

        // RVA: 0x20AECA0 Offset: 0x20AECA0
        public SkirmishSetupScreen get_SkirmishUI()
        {
            return this.skirmishUI;
        }

        // RVA: 0x20AECA8 Offset: 0x20AECA8
        public void set_SkirmishUI(SkirmishSetupScreen value)
        {
            this.skirmishUI = value;
            IL2CPP_WRITE_BARRIER((this + 0xE8), value); // tail call
            return;
        }

        // RVA: 0x20AECB0 Offset: 0x20AECB0
        public List<Sector> get_AvailableSectors()
        {
            if ((*(0x3B0B98D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20AECEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B98D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20AECEC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20AECFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20AECFC:
            if (*(0x3B07B16) != 0) goto L_20AED1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20AED1C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20AED30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20AED30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20AED58;
            return System.Linq.Enumerable.ToList<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x220)); // tail call
            L_20AED58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AED5C Offset: 0x20AED5C
        public Sector get_CurrentSector()
        {
            return this.currentSector;
        }

        // RVA: 0x20AED64 Offset: 0x20AED64
        public void set_CurrentSector(Sector value)
        {
            if ((*(0x3B0B98E) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20AEDAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B98E) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20AEDAC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0xA8);
                x22 = this.currentSector;
                goto L_20AEDC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0xA8);
            x22 = this.currentSector;
            L_20AEDC4:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_20AEEB0;
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_20AEDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21);
            L_20AEDFC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20AEEB0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.ScenePreviewImage;
                x21 = this.currentSector;
                goto L_20AEE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.ScenePreviewImage;
            x21 = this.currentSector;
            L_20AEE30:
            t3 = Pixelfactor.IP.Engine.EngineASX.LoadSceneTexture(x21);
            if (x20 == 0) {
                x0 = t3;
                goto L_20AEEC0;
            }
            UnityEngine.UI.RawImage.set_texture(x20, t3);
            if (this.currentSector == 0) goto L_20AEEC0;
            if (this.SceneNameLabel == 0) {
                x0 = this.SceneNameLabel;
                goto L_20AEEC0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.SceneNameLabel) + 0x5E8))(this.SceneNameLabel, MEM64(this.currentSector + 0xB0), MEM64(MEM64(this.SceneNameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.currentSector == 0) {
                x0 = t4;
                goto L_20AEEC0;
            }
            if (this.SceneDescriptionLabel == 0) {
                x0 = this.SceneDescriptionLabel;
                goto L_20AEEC0;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.SceneDescriptionLabel) + 0x5E8))(this.SceneDescriptionLabel, MEM64(this.currentSector + 0x88), MEM64(MEM64(this.SceneDescriptionLabel) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Extensions.ScrollRectExtensions.ResetScrollPosition(this.DescriptionScrollRect); // tail call
            return;
            L_20AEEB0:
            return;
            L_20AEEC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AEEC4 Offset: 0x20AEEC4
        protected override void awake()
        {
            if ((*(0x3B0B98F) & 1) != 0) {
                x19 = this;
                goto L_20AEF18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.SkirmishSceneSelectUI.NextScene()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.SkirmishSceneSelectUI.Play()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.SkirmishSceneSelectUI.PreviousScene()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B98F) = 1;
            L_20AEF18:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.NextSceneButton == 0) goto L_20AF010;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20AF010;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.SkirmishSceneSelectUI.NextScene()));
            if (MEM64(this.NextSceneButton + 0xF8) == 0) goto L_20AF010;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NextSceneButton + 0xF8), x0);
            if (this.PreviousSceneButton == 0) goto L_20AF010;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20AF010;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.SkirmishSceneSelectUI.PreviousScene()));
            if (MEM64(this.PreviousSceneButton + 0xF8) == 0) goto L_20AF010;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PreviousSceneButton + 0xF8), x0);
            if (this.PlayButton == 0) goto L_20AF010;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20AF010;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.SkirmishSceneSelectUI.Play()));
            if (MEM64(this.PlayButton + 0xF8) == 0) goto L_20AF010;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PlayButton + 0xF8), x0); // tail call
            return;
            L_20AF010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF014 Offset: 0x20AF014
        protected override void start()
        {
            if ((*(0x3B0B990) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.First<Sector>()));
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindComponent<SkirmishSetupScreen>()));
                goto L_20AF060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindComponent<SkirmishSetupScreen>()));
            *(0x3B0B990) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.First<Sector>()));
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindComponent<SkirmishSetupScreen>()));
            L_20AF060:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            t1 = Pixelfactor.IP.UnityObjectHelper.FindComponent<object>();
            this.skirmishUI = t1;
            IL2CPP_WRITE_BARRIER((this + 0xE8), t1);
            t2 = Pixelfactor.IP.UI.SkirmishSceneSelectUI.get_AvailableSectors(x0);
            t3 = System.Linq.Enumerable.First<object>(t2);
            Pixelfactor.IP.UI.SkirmishSceneSelectUI.set_CurrentSector(this, t3); // tail call
            return;
        }

        // RVA: 0x20AF0A8 Offset: 0x20AF0A8
        private void Play()
        {
            if (this.skirmishUI == 0) {
                x0 = this;
                goto L_20AF0DC;
            }
            MEM64(this.skirmishUI + 0x120) = this.currentSector;
            IL2CPP_WRITE_BARRIER((this.skirmishUI + 0x120), this.currentSector);
            if (this.skirmishUI == 0) {
                x0 = this.skirmishUI;
                goto L_20AF0DC;
            }
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishSetupScreen.Play(this.skirmishUI); // tail call
            return;
            L_20AF0DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF0E0 Offset: 0x20AF0E0
        private void PreviousScene()
        {
        }

        // RVA: 0x20AF1A4 Offset: 0x20AF1A4
        private void NextScene()
        {
            Pixelfactor.IP.UI.SkirmishSceneSelectUI.SwitchScene(this, 1); // tail call
            return;
        }

        // RVA: 0x20AF0E8 Offset: 0x20AF0E8
        private void SwitchScene(int change)
        {
            if ((*(0x3B0B991) & 1) != 0) {
                x0 = this;
                x1 = change;
                x19 = this;
                x20 = change;
                goto L_20AF130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            *(0x3B0B991) = 1;
            L_20AF130:
            t1 = Pixelfactor.IP.UI.SkirmishSceneSelectUI.get_AvailableSectors(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_20AF1A0;
            }
            t2 = System.Collections.Generic.List<object>.IndexOf(t1, this.currentSector);
            t3 = Pixelfactor.IP.UI.SkirmishSceneSelectUI.get_AvailableSectors(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_20AF1A0;
            }
            t4 = Pixelfactor.Maths.WrapValue((t2 + change), 0, MEM32(t3 + 0x18));
            t5 = Pixelfactor.IP.UI.SkirmishSceneSelectUI.get_AvailableSectors(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_20AF1A0;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(t5, t4);
            Pixelfactor.IP.UI.SkirmishSceneSelectUI.set_CurrentSector(this, t6); // tail call
            return;
            L_20AF1A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF1AC Offset: 0x20AF1AC
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
