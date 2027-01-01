// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
// TypeDefIndex: 2249
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
{
    public class TruceOption : DynamicCommsStageOption
    {
        // ---- Methods ----

        // RVA: 0x213D9F8 Offset: 0x213D9F8
        public override void Select(ICommsController commsController)
        {
            if ((*(0x3B0BEB4) & 1) != 0) {
                x1 = commsController;
                x19 = commsController;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage));
                goto L_213DA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage));
            *(0x3B0BEB4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage));
            L_213DA44:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213DB70;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.ctor(x0);
            if (commsController == 0) goto L_213DB70;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_213DA94;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213DA7C:
            if (MEM64(x10 - 0x8) == x1) goto L_213DAA4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213DA7C;
            }
            L_213DA94:
            il2cpp_helper_0xB00148(commsController);
            goto L_213DAB4;
            L_213DAA4:
            x0 = ((x8 + (MEM32(x10) + 5)) + 0x138);
            L_213DAB4:
            t1 = INDIRECT_CALL(MEM64(x0))(commsController, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x8 = t1;
                goto L_213DAFC;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t1;
                goto L_213DB74;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t1;
                goto L_213DB74;
            }
            x8 = t1;
            L_213DAFC:
            MEM64(x20 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), x8);
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_213DB3C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213DB24:
            if (MEM64(x10 - 0x8) == x1) goto L_213DB4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213DB24;
            }
            L_213DB3C:
            il2cpp_helper_0xB00148(commsController);
            goto L_213DB58;
            L_213DB4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213DB58:
            goto MEM64(x0); // indirect jump / switch
            L_213DB70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213DB74:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x213C590 Offset: 0x213C590
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
