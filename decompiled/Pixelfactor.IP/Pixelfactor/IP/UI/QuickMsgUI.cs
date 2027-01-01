// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 197
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class QuickMsgUI : MonoBehaviour
    {
        // ---- Fields ----
        public Image Bg; // 0x18
        private float defaultBgAlpha; // 0x20
        private float defaultLabelAlpha; // 0x24
        private bool hasSetDefaults; // 0x28
        public TextMeshProUGUI Label; // 0x30
        public HudQuickMsg.QuickMsg Message; // 0x38

        // ---- Methods ----

        // RVA: 0x1F97A3C Offset: 0x1F97A3C
        public void Refresh()
        {
            if (this.Message == 0) {
                x0 = this;
                goto L_1F97A68;
            }
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_1F97A68;
            }
            goto MEM64(MEM64(this.Label) + 0x558); // indirect jump / switch
            L_1F97A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97A6C Offset: 0x1F97A6C
        public void SetAlpha(float alpha)
        {
            if (this.hasSetDefaults != 0) {
                f8 = f0;
                x19 = this;
                goto L_1F97AAC;
            }
            this.hasSetDefaults = 1;
            t1 = Pixelfactor.IP.UI.Extensions.GraphicExtensions.GetAlpha(this.Label);
            this.defaultLabelAlpha = t1;
            t2 = Pixelfactor.IP.UI.Extensions.GraphicExtensions.GetAlpha(this.Bg);
            this.defaultBgAlpha = t2;
            f8 = f0;
            L_1F97AAC:
            Pixelfactor.IP.UI.Extensions.GraphicExtensions.SetAlpha(this.Label, 0);
            Pixelfactor.IP.UI.Extensions.GraphicExtensions.SetAlpha(this.Bg, 0); // tail call
            return;
        }

        // RVA: 0x1F97B14 Offset: 0x1F97B14
        private void Awake()
        {
            this.hasSetDefaults = 1;
            t1 = Pixelfactor.IP.UI.Extensions.GraphicExtensions.GetAlpha(this.Label);
            this.defaultLabelAlpha = t1;
            t2 = Pixelfactor.IP.UI.Extensions.GraphicExtensions.GetAlpha(this.Bg);
            this.defaultBgAlpha = t2;
            return;
        }

        // RVA: 0x1F97ADC Offset: 0x1F97ADC
        private void SetDefaults()
        {
            this.hasSetDefaults = 1;
            t1 = Pixelfactor.IP.UI.Extensions.GraphicExtensions.GetAlpha(this.Label);
            this.defaultLabelAlpha = t1;
            t2 = Pixelfactor.IP.UI.Extensions.GraphicExtensions.GetAlpha(this.Bg);
            this.defaultBgAlpha = t2;
            return;
        }

        // RVA: 0x1F97B4C Offset: 0x1F97B4C
        private void OnClick()
        {
            if ((*(0x3B0B080) & 1) != 0) {
                x19 = this;
                goto L_1F97B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B080) = 1;
            L_1F97B78:
            if (this.Message == 0) goto L_1F97BF4;
            if (MEM64(this.Message + 0x10) == 0) goto L_1F97BF4;
            if (MEM64(MEM64(this.Message + 0x10) + 0x18) == 0) goto L_1F97BF4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F97BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F97BA8:
            if (*(0x3B067FB) != 0) goto L_1F97BC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F97BC8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F97BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F97BDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F97C00;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F97C00;
            }
            L_1F97BF4:
            return;
            L_1F97C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97C04 Offset: 0x1F97C04
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
