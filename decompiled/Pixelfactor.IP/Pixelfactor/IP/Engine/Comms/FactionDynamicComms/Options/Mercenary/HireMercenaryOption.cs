// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary
// TypeDefIndex: 2239
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary
{
    public class HireMercenaryOption : DynamicCommsStageOption
    {
        // ---- Methods ----

        // RVA: 0x213A9B0 Offset: 0x213A9B0
        public override void Select(ICommsController commsController)
        {
            if ((*(0x3B0BE8D) & 1) != 0) {
                x1 = commsController;
                x19 = commsController;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage));
                goto L_213A9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            *(0x3B0BE8D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage));
            L_213A9FC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213AB28;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.ctor(x0);
            if (commsController == 0) goto L_213AB28;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_213AA4C;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213AA34:
            if (MEM64(x10 - 0x8) == x1) goto L_213AA5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213AA34;
            }
            L_213AA4C:
            il2cpp_helper_0xB00148(commsController);
            goto L_213AA6C;
            L_213AA5C:
            x0 = ((x8 + (MEM32(x10) + 5)) + 0x138);
            L_213AA6C:
            t1 = INDIRECT_CALL(MEM64(x0))(commsController, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x8 = t1;
                goto L_213AAB4;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t1;
                goto L_213AB2C;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t1;
                goto L_213AB2C;
            }
            x8 = t1;
            L_213AAB4:
            MEM64(x20 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), x8);
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_213AAF4;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213AADC:
            if (MEM64(x10 - 0x8) == x1) goto L_213AB04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213AADC;
            }
            L_213AAF4:
            il2cpp_helper_0xB00148(commsController);
            goto L_213AB10;
            L_213AB04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213AB10:
            goto MEM64(x0); // indirect jump / switch
            L_213AB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213AB2C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x213AB34 Offset: 0x213AB34
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
