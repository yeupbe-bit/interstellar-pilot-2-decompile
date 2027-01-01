// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 157
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class JobBoardListItem : ScrollListItem<MissionSpec>
    {
        // ---- Fields ----
        public Text CreditsRewardLabel; // 0x38
        public Text TitleLabel; // 0x40

        // ---- Methods ----

        // RVA: 0x1E76978 Offset: 0x1E76978
        public override void Refresh()
        {
            if ((*(0x3B0A4C2) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionSpec>.Refresh()));
                goto L_1E769D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionSpec>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} cr" /* string literal */);
            *(0x3B0A4C2) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionSpec>.Refresh()));
            L_1E769D0:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E76AA8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x1C8))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (this.TitleLabel == 0) {
                x0 = t1;
                goto L_1E76AA8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.TitleLabel) + 0x5E8))(this.TitleLabel, t1, MEM64(MEM64(this.TitleLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1E76AA8;
            }
            if (MEM32(MEM64(this + 0x18) + 0x40) < 1) {
                x0 = t2;
                x19 = this.CreditsRewardLabel;
                goto L_1E76A7C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.CreditsRewardLabel;
                x20 = MEM32(MEM64(this + 0x18) + 0x40);
                x21 = &slot("{0} cr" /* string literal */);
                goto L_1E76A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.CreditsRewardLabel;
            x20 = MEM32(MEM64(this + 0x18) + 0x40);
            x21 = &slot("{0} cr" /* string literal */);
            L_1E76A48:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 0);
            t4 = System.String.Format(MEM64(x21), t3);
            if (x19 == 0) {
                x0 = t4;
                goto L_1E76AA8;
            }
            x8 = MEM64(x19);
            goto L_1E76A90;
            L_1E76A7C:
            if (x19 == 0) goto L_1E76AA8;
            x8 = MEM64(x19);
            L_1E76A90:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_1E76AA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E76AAC Offset: 0x1E76AAC
        public void .ctor()
        {
            if ((*(0x3B0A4C3) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionSpec>..ctor()));
                goto L_1E76AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionSpec>..ctor()));
            *(0x3B0A4C3) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionSpec>..ctor()));
            L_1E76AE0:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
