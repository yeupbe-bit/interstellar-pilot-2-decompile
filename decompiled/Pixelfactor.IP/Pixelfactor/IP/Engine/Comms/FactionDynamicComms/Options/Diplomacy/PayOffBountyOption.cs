// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
// TypeDefIndex: 2247
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
{
    public class PayOffBountyOption : DynamicCommsStageOption
    {
        // ---- Methods ----

        // RVA: 0x213CE78 Offset: 0x213CE78
        public override void Select(ICommsController commsController)
        {
            if ((*(0x3B0BEA9) & 1) != 0) {
                x1 = commsController;
                x19 = commsController;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage));
                goto L_213CEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage));
            *(0x3B0BEA9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage));
            L_213CEC4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213CFF0;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage.ctor(x0);
            if (commsController == 0) goto L_213CFF0;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_213CF14;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213CEFC:
            if (MEM64(x10 - 0x8) == x1) goto L_213CF24;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213CEFC;
            }
            L_213CF14:
            il2cpp_helper_0xB00148(commsController);
            goto L_213CF34;
            L_213CF24:
            x0 = ((x8 + (MEM32(x10) + 5)) + 0x138);
            L_213CF34:
            t1 = INDIRECT_CALL(MEM64(x0))(commsController, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x8 = t1;
                goto L_213CF7C;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t1;
                goto L_213CFF4;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t1;
                goto L_213CFF4;
            }
            x8 = t1;
            L_213CF7C:
            MEM64(x20 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), x8);
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_213CFBC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213CFA4:
            if (MEM64(x10 - 0x8) == x1) goto L_213CFCC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213CFA4;
            }
            L_213CFBC:
            il2cpp_helper_0xB00148(commsController);
            goto L_213CFD8;
            L_213CFCC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213CFD8:
            goto MEM64(x0); // indirect jump / switch
            L_213CFF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213CFF4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x213C598 Offset: 0x213C598
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
