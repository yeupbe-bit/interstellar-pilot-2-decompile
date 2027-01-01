// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish
// TypeDefIndex: 508
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish
{
    public class SkirmishTeamShipLabel : ScrollListItem<SkirmishShipItem>
    {
        // ---- Fields ----
        public Image IconImage; // 0x38
        public Text NameLabel; // 0x40

        // ---- Methods ----

        // RVA: 0x21B72A4 Offset: 0x21B72A4
        public override void Refresh()
        {
            if ((*(0x3B0C34F) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>.Refresh()));
                goto L_21B730C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(" (You)" /* string literal */);
            *(0x3B0C34F) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>.Refresh()));
            L_21B730C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_21B7478;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x10);
                goto L_21B733C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x10);
            L_21B733C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B7440;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_21B7478;
            }
            t2 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem.GetClassAndSeriesName(MEM64(this + 0x18));
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_21B7478;
            }
            if (MEM8(MEM64(this + 0x18) + 0x20) == 0) {
                x3 = t2;
                goto L_21B738C;
            }
            t3 = System.String.Concat(t2, " (You)" /* string literal */);
            x3 = t3;
            L_21B738C:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_21B7478;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, x3, MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.IconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21B73C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.IconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21B73C4:
            if (*(0x3B067FB) != 0) goto L_21B73E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21B73E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21B73F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21B73F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21B7478;
            if (MEM64(this + 0x18) == 0) goto L_21B7478;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_21B7478;
            }
            t5 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x10));
            if (x20 == 0) {
                x0 = t5;
                goto L_21B7478;
            }
            UnityEngine.UI.Image.set_sprite(x20, t5); // tail call
            return;
            L_21B7440:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_21B7478;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x5E8); // indirect jump / switch
            L_21B7478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B747C Offset: 0x21B747C
        public void .ctor()
        {
            if ((*(0x3B0C350) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>..ctor()));
                goto L_21B74B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>..ctor()));
            *(0x3B0C350) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>..ctor()));
            L_21B74B0:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
