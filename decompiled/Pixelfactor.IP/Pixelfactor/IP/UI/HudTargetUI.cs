// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 148
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class HudTargetUI : HudTargetUIBase
    {
        // ---- Fields ----
        public Image BracketsWidget; // 0x58
        public Image UnitIconSprite; // 0x60
        public const float IconSpriteDrawDistance = 300;

        // ---- Methods ----

        // RVA: 0x1E74AD8 Offset: 0x1E74AD8
        public void RefreshBracketsColor()
        {
            t1 = Pixelfactor.IP.UI.HudTargetUIBase.CalculateBracketsColor(this, MEM64(this + 0x50));
            if (this.BracketsWidget == 0) {
                x0 = t1;
                goto L_1E74B00;
            }
            goto MEM64(MEM64(this.BracketsWidget) + 0x2A8); // indirect jump / switch
            L_1E74B00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E74CBC Offset: 0x1E74CBC
        protected override void awake()
        {
            if (this.UnitIconSprite == 0) {
                x0 = this.UnitIconSprite;
                goto L_1E74CD8;
            }
            UnityEngine.Behaviour.set_enabled(this.UnitIconSprite, 0); // tail call
            return;
            L_1E74CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E74CDC Offset: 0x1E74CDC
        protected override void OnNewUnitSet()
        {
        }

        // RVA: 0x1E74CE0 Offset: 0x1E74CE0
        private void RefreshIconSprite()
        {
            if ((*(0x3B0A4A9) & 1) != 0) {
                x19 = this;
                goto L_1E74D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4A9) = 1;
            L_1E74D1C:
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E74E70;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(this + 0x50));
            if (t1 == 2) {
                x0 = t1;
                goto L_1E74D4C;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E74E70;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(this + 0x50));
            if (t2 != 0x80) goto L_1E74DAC;
            x0 = t2;
            L_1E74D4C:
            if (MEM64(this + 0x50) == 0) goto L_1E74E70;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x50) + 0x70);
                goto L_1E74D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x50) + 0x70);
            L_1E74D70:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E74DAC;
            if (MEM64(this + 0x50) == 0) {
                x0 = t3;
                goto L_1E74E70;
            }
            if (MEM64(MEM64(this + 0x50) + 0x70) == 0) {
                x0 = t3;
                goto L_1E74E70;
            }
            x20 = (MEM32(MEM64(MEM64(this + 0x50) + 0x70) + 0x64) > 0x43960000 ? 1 : 0);
            goto L_1E74DB0;
            L_1E74DAC:
            x20 = 0;
            L_1E74DB0:
            if (this.UnitIconSprite == 0) {
                x0 = this.UnitIconSprite;
                goto L_1E74E70;
            }
            UnityEngine.Behaviour.set_enabled(this.UnitIconSprite, x20);
            if (x20 == 0) goto L_1E74E60;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.UnitIconSprite;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E74DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.UnitIconSprite;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E74DE4:
            if (*(0x3B067FB) != 0) goto L_1E74E04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E74E04:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E74E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E74E18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E74E70;
            if (MEM64(this + 0x50) == 0) goto L_1E74E70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E74E70;
            }
            t4 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassThumbnailIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x50) + 0xE0));
            if (x20 == 0) {
                x0 = t4;
                goto L_1E74E70;
            }
            UnityEngine.UI.Image.set_sprite(x20, t4); // tail call
            return;
            L_1E74E60:
            return;
            L_1E74E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E74E74 Offset: 0x1E74E74
        public override void RefreshIconVisibility()
        {
            Pixelfactor.IP.UI.HudTargetUIBase.RefreshIconVisibility(this);
            Pixelfactor.IP.UI.HudTargetUI.RefreshIconSprite(this); // tail call
            return;
        }

        // RVA: 0x1E74F68 Offset: 0x1E74F68
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
