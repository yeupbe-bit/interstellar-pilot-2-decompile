// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 108
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DialogItemUI : ScrollListItem<ICommsStageOption>
    {
        // ---- Fields ----
        public Text TitleLabel; // 0x38

        // ---- Methods ----

        // RVA: 0x1E67538 Offset: 0x1E67538
        public override void Refresh()
        {
            if ((*(0x3B0A40E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E67580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DialogItemList));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ICommsStageOption>.get_ParentList()));
            *(0x3B0A40E) = 1;
            L_1E67580:
            if (MEM64(this + 0x18) == 0) goto L_1E67610;
            if (MEM64(this + 0x20) == 0) {
                x20 = MEM64(this + 0x20);
                x22 = MEM64(this + 0x18);
                goto L_1E675C4;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.DialogItemList) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.UI.DialogItemList);
                x20 = MEM64(this + 0x20);
                goto L_1E67728;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.DialogItemList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.DialogItemList)) {
                x1 = typeof(Pixelfactor.IP.UI.DialogItemList);
                x20 = MEM64(this + 0x20);
                goto L_1E67728;
            }
            x20 = MEM64(this + 0x20);
            x22 = MEM64(this + 0x18);
            L_1E675C4:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption);
                x21 = this.TitleLabel;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption));
                goto L_1E67600;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x21 = this.TitleLabel;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption));
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1E675E8:
            if (MEM64(x10 - 0x8) == x1) goto L_1E67620;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E675E8;
            }
            L_1E67600:
            il2cpp_helper_0xB00148(x22);
            goto L_1E67630;
            L_1E67610:
            return;
            L_1E67620:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1E67630:
            t1 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t1;
                goto L_1E67724;
            }
            if (t1 <= 0) {
                x0 = t1;
                goto L_1E67660;
            }
            if (x21 != 0) {
                x10 = (x20 + 0x108);
                x11 = (x20 + 0x10c);
                x8 = (x20 + 0x100);
                x9 = (x20 + 0x104);
                goto L_1E67674;
            }
            x0 = t1;
            goto L_1E67724;
            L_1E67660:
            if (x21 == 0) goto L_1E67724;
            x10 = (x20 + 0x118);
            x11 = (x20 + 0x11c);
            x8 = (x20 + 0x110);
            x9 = (x20 + 0x114);
            L_1E67674:
            t2 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2A8))(x21, MEM64(MEM64(x21) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                x20 = MEM64(this + 0x18);
                goto L_1E67724;
            }
            if (MEM16(MEM64(MEM64(this + 0x18)) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x19 = this.TitleLabel;
                x20 = MEM64(this + 0x18);
                goto L_1E676D4;
            }
            x0 = t2;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(MEM64(this + 0x18)) + 0xB0) + 8);
            x19 = this.TitleLabel;
            x20 = MEM64(this + 0x18);
            x8 = MEM64(MEM64(this + 0x18));
            x9 = MEM16(MEM64(MEM64(this + 0x18)) + 0x12A);
            L_1E676BC:
            if (MEM64(x10 - 0x8) == x1) goto L_1E676E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E676BC;
            }
            L_1E676D4:
            il2cpp_helper_0xB00148(x20);
            goto L_1E676F0;
            L_1E676E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E676F0:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x19 == 0) {
                x0 = t3;
                goto L_1E67724;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E67724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E67728:
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1E67730 Offset: 0x1E67730
        public void .ctor()
        {
            if ((*(0x3B0A40F) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ICommsStageOption>..ctor()));
                goto L_1E67764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ICommsStageOption>..ctor()));
            *(0x3B0A40F) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ICommsStageOption>..ctor()));
            L_1E67764:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
